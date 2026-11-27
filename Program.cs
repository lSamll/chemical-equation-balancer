using BalanceadorCompleto.Centro;
using BalanceadorCompleto.Modelos;
using BalanceadorCompleto.Diagnostico;
using BalanceadorCompleto.Datos;

namespace BalanceadorCompleto;

internal class Program
{
    private static void Main()
    {
        TestLog.VerboseTests = true; // activar/desactivar pruebas unitarias

        Console.WriteLine("Balanceador de Ecuaciones Químicas (con pruebas impresas)");
        Console.Write("Ingresa la ecuación (ej. H2 + O2 -> H2O): ");
        string? entrada = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(entrada))
        {
            Console.WriteLine("⚠ Entrada vacía.");
            return;
        }

        try
        {
            var ecuacion = new Ecuacion<Compuesto>(entrada);
            var balanceador = new Balanceador<Compuesto>(ecuacion.Reactivos, ecuacion.Productos);
            var coeficientes = balanceador.BalancearConPruebas();
            var resultado = balanceador.FormatearResultado(coeficientes);

            Console.WriteLine("✅ Ecuación balanceada:");
            Console.WriteLine(resultado);
            Console.WriteLine("\nElementos identificados en la ecuación:");

            var todosCompuestos = ecuacion.Reactivos.Concat(ecuacion.Productos).ToList();
            var elementosEncontrados = new HashSet<string>();

            foreach (var compuesto in todosCompuestos)
            {
                foreach (var simbolo in compuesto.Elementos.Keys)
                    elementosEncontrados.Add(simbolo);
            }

            foreach (var simbolo in elementosEncontrados.OrderBy(s => s))
            {
                if (TablaPeriodica.PorSimbolo.TryGetValue(simbolo, out var info))
                {
                    Console.WriteLine($"   - {simbolo}: {info.Nombre} (Z={info.NumeroAtomico})");
                }
                else
                {
                    Console.WriteLine($"   - {simbolo}: (nombre desconocido)");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }
}
