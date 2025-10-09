using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValoreScientifico
{
    internal class CTemperatura : CValoreScientifico
    {
        private double _Valore;
        private string _UnitàDiMisura;

        public double valore
        {
            get { return _Valore; }
            set { _Valore = value; }
        }
        public string unitàdimisura
        {
            get { return _UnitàDiMisura; }
            set { _UnitàDiMisura = value; }
        }
        public CTemperatura(double val, string udm) : base(val, udm)
        {
            unitàdimisura = udm;
            valore = val;
        }

        public override void Converti()
        {
            Console.WriteLine("Inserisci l'unità di misura nella quale vuoi convertire il valore");
            string conversione = Console.ReadLine();
            switch (unitàdimisura)
            {
                case "K":
                    switch (conversione)
                    {
                        case "C":
                            valore -= 273.15;
                            break;
                        case "F":
                            valore = (valore - 273.15) * 5 / 9 + 32;
                            break;
                    }
                    break;
                case "C":
                    switch (conversione)
                    {
                        case "K":
                            valore += 273.15;
                            break;
                        case "F":
                            valore = (valore * 9 / 5) + 32;
                            break;
                    }
                    break;
                case "F":
                    switch (conversione)
                    {
                        case "C":
                            valore = (valore - 32) * 5 / 9;
                            break;
                        case "K":
                            valore = (valore - 32) * 5 / 9 + 273.15;
                            break;
                    }
                    break;
            }
            Console.WriteLine($"La temperatura dopo la conversione è di {valore} gradi {conversione}");
        }
    }
}
