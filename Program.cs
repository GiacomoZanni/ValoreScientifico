namespace ValoreScientifico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CValoreScientifico[] V = new CValoreScientifico[10];
            V[0] = CValoreScientificoFactory.CreaValore(CValoreScientificoFactory.TipoValore.Peso);
            V[1] = CValoreScientificoFactory.CreaValore(CValoreScientificoFactory.TipoValore.Lunghezza);
            V[2] = CValoreScientificoFactory.CreaValore(CValoreScientificoFactory.TipoValore.Temperatura);
            CValoreScientifico v = new CTemperatura(50, "K");
            v.Converti();
            v = new CLunghezza(50, "m");
            v.Converti();
            v = new CPeso(50, "kg");
            v.Converti();
        }
    }
}