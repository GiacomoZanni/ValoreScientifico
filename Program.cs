namespace ValoreScientifico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CValoreScientifico v = new CTemperatura(50, "K");
            v.Converti();
            v = new CLunghezza(50, "m");
            v.Converti();
            v = new CPeso(50, "kg");
            v.Converti();
        }
    }
}