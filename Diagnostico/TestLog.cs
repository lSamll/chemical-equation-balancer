namespace BalanceadorCompleto.Diagnostico;

public static class TestLog
{
    public static bool VerboseTests = true;
    private static int _n = 1;

    public static bool Step(string nombre, bool ok, string detalle = "")
    {
        if (!VerboseTests) return ok;
        Console.WriteLine($"Prueba {_n++} | {nombre}: {(ok ? "Exitosa" : "Fallida")}{(string.IsNullOrWhiteSpace(detalle) ? "" : $" — {detalle}")}");
        return ok;
    }

    public static void Info(string titulo, string contenido)
    {
        if (!VerboseTests) return;
        Console.WriteLine($"   • {titulo}: {contenido}");
    }

    public static void Separator()
    {
        if (VerboseTests) Console.WriteLine(new string('-', 80));
    }
}
