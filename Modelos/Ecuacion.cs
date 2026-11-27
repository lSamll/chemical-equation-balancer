namespace BalanceadorCompleto.Modelos;

public class Ecuacion<T> where T : Compuesto
{
    public List<T> Reactivos { get; }
    public List<T> Productos { get; }

    public Ecuacion(string ecuacion)
    {
        var partes = ecuacion.Split("->");
        if (partes.Length != 2) throw new ArgumentException("Formato inválido. Usa '->' para separar.");

        Reactivos = partes[0].Split('+')
            .Select(s => (T?)Activator.CreateInstance(typeof(T), s.Trim()))
            .Where(x => x is not null)!.Select(x => x!).ToList();

        Productos = partes[1].Split('+')
            .Select(s => (T?)Activator.CreateInstance(typeof(T), s.Trim()))
            .Where(x => x is not null)!.Select(x => x!).ToList();
    }
}
