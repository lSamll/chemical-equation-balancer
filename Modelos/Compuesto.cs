using System.Text.RegularExpressions;

namespace BalanceadorCompleto.Modelos;

public class Compuesto
{
    public string Formula { get; }
    public Dictionary<string, int> Elementos { get; }

    public Compuesto(string formula)
    {
        Formula = formula;
        Elementos = AnalizarFormula(formula);
    }

    private static Dictionary<string, int> AnalizarFormula(string formula)
    {
        var elementos = new Dictionary<string, int>();
        var regex = new Regex(@"([A-Z][a-z]?)(\d*)");
        foreach (Match m in regex.Matches(formula))
        {
            string simbolo = m.Groups[1].Value;
            int cantidad = string.IsNullOrEmpty(m.Groups[2].Value) ? 1 : int.Parse(m.Groups[2].Value);
            if (!elementos.TryAdd(simbolo, cantidad))
                elementos[simbolo] += cantidad;
        }
        return elementos;
    }

    public override string ToString()
        => $"{Formula} [{string.Join(", ", Elementos.Select(kv => $"{kv.Key}:{kv.Value}"))}]";


    public string DescribirConNombres()
    {
        var partes = Elementos.Select(kv =>
        {
            Datos.TablaPeriodica.PorSimbolo.TryGetValue(kv.Key, out var info);
            var nombre = info?.Nombre ?? "(desconocido)";
            return $"{kv.Key} ({nombre}) x {kv.Value}";
        });
        return $"{Formula}: " + string.Join(", ", partes);
    }
}
