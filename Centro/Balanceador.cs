using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Double;
using BalanceadorCompleto.Diagnostico;
using BalanceadorCompleto.Modelos;

namespace BalanceadorCompleto.Centro;

public class Balanceador<T> where T : Compuesto
{
    private readonly List<T> _reactivos;
    private readonly List<T> _productos;

    private const double Eps = 1e-10;

    public Balanceador(List<T> reactivos, List<T> productos)
    {
        _reactivos = reactivos;
        _productos = productos;
    }

    public List<int> BalancearConPruebas()
    {
        TestLog.Separator();

        //Funciones anonimas
        Func<double, bool> esCasiCero = x => Math.Abs(x) < Eps;
        Func<IEnumerable<int>, int> gcdDeLista = xs => xs.Where(x => x != 0).DefaultIfEmpty(1).Aggregate(GCD);
        Func<int, string> nombreCol = col => col < _reactivos.Count
            ? _reactivos[col].Formula
            : _productos[col - _reactivos.Count].Formula;

        // Lista de pruebas
        Action<IEnumerable<(string nombre, Func<bool> test, Func<string> detalle)>> ejecutarPruebas = pruebas =>
        {
            foreach (var (nombre, test, detalle) in pruebas)
                TestLog.Step(nombre, test(), detalle());
        };

        //Parseo
        bool okParseo = _reactivos.Count > 0 && _productos.Count > 0 &&
                        _reactivos.All(r => r.Elementos.Count > 0) &&
                        _productos.All(p => p.Elementos.Count > 0);
        TestLog.Step("Parseo de compuestos", okParseo, $"Reactivos={_reactivos.Count}, Productos={_productos.Count}");
        if (okParseo)
        {
            _reactivos.ForEach(r => TestLog.Info("Reactivo", r.ToString()));
            _productos.ForEach(p => TestLog.Info("Producto", p.ToString()));
        }

        //Matriz de elementos
        var todos = _reactivos.Concat(_productos).ToList();
        var elementos = todos.SelectMany(c => c.Elementos.Keys).Distinct().OrderBy(x => x).ToList();
        var matriz = DenseMatrix.Create(elementos.Count, todos.Count, 0);

        for (int i = 0; i < elementos.Count; i++)
        {
            string elem = elementos[i];
            for (int j = 0; j < todos.Count; j++)
            {
                if (todos[j].Elementos.TryGetValue(elem, out int cant))
                    matriz[i, j] = (j < _reactivos.Count) ? -cant : cant; // (-Reactivos) + (Productos) = 0
            }
        }

        // Pruebas por lambdas
        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Construcción de matriz",
                () => matriz.RowCount == elementos.Count && matriz.ColumnCount == todos.Count,
                () => $"Dimensiones = {matriz.RowCount}x{matriz.ColumnCount}"),
        });

        TestLog.Info("Elementos (filas)", string.Join(", ", elementos));
        TestLog.Info("Compuestos (columnas)", string.Join(" | ", todos.Select(c => c.Formula)));

        //Kernel
        var kernel = matriz.Kernel();
        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Cálculo del núcleo (Kernel)", () => kernel.Length > 0, () => $"Vectores en núcleo = {kernel.Length}")
        });
        if (kernel.Length == 0) throw new Exception("No se pudo balancear (núcleo vacío).");

        var v = kernel[0].ToArray();
        TestLog.Info("Vector base del núcleo", $"[{string.Join(", ", v.Select(x => x.ToString("0.######")))}]");

        //Limpieza de ruido numérico
        for (int i = 0; i < v.Length; i++)
            if (esCasiCero(v[i])) v[i] = 0;

        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Limpieza de ruido numérico",
                () => v.Any(x => !esCasiCero(x)),
                () => $"Vector tras limpieza: [{string.Join(", ", v.Select(x => x.ToString("0.######")))}]")
        });

        //Redondeo a enteros
        var noCero = v.Where(x => !esCasiCero(x)).Select(Math.Abs).ToList();
        if (noCero.Count == 0) throw new Exception("La solución es trivial (todo cero).");

        double escala = 1.0 / noCero.Min();
        var ints = v.Select(x => (int)Math.Round(x * escala)).ToList();
        if (ints.All(x => x == 0))
            ints = v.Select(x => (int)Math.Round(x * escala * 10)).ToList();

        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Escalado a enteros",
                () => ints.Any(x => x != 0),
                () => $"Coef (bruto) = [{string.Join(", ", ints)}]")
        });

        //Minimo común divisor
        int mcd = gcdDeLista(ints);
        var intsReducidos = ints.Select(x => x / mcd).ToList();

        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Reducción por MCD",
                () => mcd >= 1,
                () => $"MCD = {mcd}; Coef = [{string.Join(", ", intsReducidos)}]")
        });

        var norm = new List<int>(intsReducidos);
        if (norm.All(c => c < 0)) norm = norm.Select(c => -c).ToList();
        int idxPrimero = norm.FindIndex(c => c != 0);
        if (idxPrimero >= 0 && norm[idxPrimero] < 0) norm = norm.Select(c => -c).ToList();

        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Normalización de signo",
                () => norm.Any(c => c != 0) && (idxPrimero < 0 || norm[idxPrimero] > 0),
                () => $"Coef = [{string.Join(", ", norm)}]")
        });

        bool ladoReactOk = !norm.Take(_reactivos.Count).All(c => c == 0);
        bool ladoProdOk  = !norm.Skip(_reactivos.Count).All(c => c == 0);
        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Validación de lados no vacíos",
                () => ladoReactOk && ladoProdOk,
                () => "")
        });

        var zeros = norm.Select((c, i) => (coef: c, idx: i)).Where(t => t.coef == 0).Select(t => t.idx).ToList();
        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Coeficientes no nulos para compuestos ingresados",
                () => zeros.Count == 0,
                () => zeros.Count == 0 ? "" : "Ceros en: " + string.Join(", ", zeros.Select(nombreCol)))
        });
        if (zeros.Count > 0)
            throw new Exception("No es posible balancear manteniendo todos los compuestos con coeficientes positivos. " +
                                "Revisa fórmulas y que los elementos existan en ambos lados.");

        // --- Paso 8: Verificación A·x = 0
        var coefVector = DenseVector.OfEnumerable(norm.Select(d => (double)d));
        var resultado = matriz * coefVector;

        ejecutarPruebas(new (string, Func<bool>, Func<string>)[]
        {
            ("Verificación balance (A·x = 0)",
                () => resultado.ToArray().All(val => Math.Abs(val) < 1e-9),
                () => $"Resultado filas = [{string.Join(", ", resultado.ToArray().Select(x => x.ToString("0.######")))}]")
        });

        TestLog.Separator();
        return norm;
    }

    public string FormatearResultado(List<int> coef)
    {
        // función anónima para mapear cada lado
        Func<List<T>, int, string> lado =
            (compuestos, offset) => string.Join(" + ",
                compuestos
                    .Select((c, i) => (coef: coef[i + offset], formula: c.Formula))
                    .Where(t => t.coef != 0)
                    .Select(t => $"{(t.coef != 1 ? t.coef.ToString() : "")}{t.formula}")
            );

        return $"{lado(_reactivos, 0)} -> {lado(_productos, _reactivos.Count)}";
    }

    private static int GCD(int a, int b)
    {
        a = Math.Abs(a); b = Math.Abs(b);
        while (b != 0) { int t = b; b = a % b; a = t; }
        return a == 0 ? 1 : a;
    }
}
