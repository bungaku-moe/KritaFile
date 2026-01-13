using Kra;

public class Program
{
    public static void Main(string[] args)
    {
        KraDocument doc = new();
        doc.Save(Path.Combine(Environment.CurrentDirectory, "test.zip"));
    }
}
