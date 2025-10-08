using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValoreScientifico
{
    internal class CLunghezza : CValoreScientifico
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
        public CLunghezza(double val, string udm) : base(val, udm)
        {
            unitàdimisura = udm;
            valore = val;
        }

        public override void Converti()
        {
            Console.WriteLine("Inserisci l'unità di misura nella quale vuoi convertire il valore");
            string conversione = Console.ReadLine();
            switch (conversione)
            {
                case "mm":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore *= 1;
                            break;
                        case "cm":
                            valore *= 10;
                            break;
                        case "dm":
                            valore *= 100;
                            break;
                        case "m":
                            valore *= 1000;
                            break;
                        case "dam":
                            valore *= 10000;
                            break;
                        case "hm":
                            valore *= 100000;
                            break;
                        case "km":
                            valore *= 1000000;
                            break;
                    }
                    break;
                case "cm":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore /= 10;
                            break;
                        case "cm":
                            valore *= 1;
                            break;
                        case "dm":
                            valore *= 10;
                            break;
                        case "m":
                            valore *= 100;
                            break;
                        case "dam":
                            valore *= 1000;
                            break;
                        case "hm":
                            valore *= 10000;
                            break;
                        case "km":
                            valore *= 100000;
                            break;
                    }
                    break;
                case "dm":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore /= 100;
                            break;
                        case "cm":
                            valore /= 10;
                            break;
                        case "dm":
                            valore *= 1;
                            break;
                        case "m":
                            valore *= 10;
                            break;
                        case "dam":
                            valore *= 100;
                            break;
                        case "hm":
                            valore *= 1000;
                            break;
                        case "km":
                            valore *= 10000;
                            break;
                    }
                    break;
                case "m":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore /= 1000;
                            break;
                        case "cm":
                            valore /= 100;
                            break;
                        case "dm":
                            valore /= 10;
                            break;
                        case "m":
                            valore *= 1;
                            break;
                        case "dam":
                            valore *= 10;
                            break;
                        case "hm":
                            valore *= 100;
                            break;
                        case "km":
                            valore *= 1000;
                            break;
                    }
                    break;
                case "dam":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore /= 10000;
                            break;
                        case "cm":
                            valore /= 1000;
                            break;
                        case "dm":
                            valore /= 100;
                            break;
                        case "m":
                            valore /= 10;
                            break;
                        case "dam":
                            valore *= 1;
                            break;
                        case "hm":
                            valore *= 10;
                            break;
                        case "km":
                            valore *= 100;
                            break;
                    }
                    break;
                case "hm":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore /= 100000;
                            break;
                        case "cm":
                            valore /= 10000;
                            break;
                        case "dm":
                            valore /= 1000;
                            break;
                        case "m":
                            valore /= 100;
                            break;
                        case "dam":
                            valore /= 10;
                            break;
                        case "hm":
                            valore *= 1;
                            break;
                        case "km":
                            valore *= 10;
                            break;
                    }
                    break;
                case "km":
                    switch (unitàdimisura)
                    {
                        case "mm":
                            valore /= 1000000;
                            break;
                        case "cm":
                            valore /= 100000;
                            break;
                        case "dm":
                            valore /= 10000;
                            break;
                        case "m":
                            valore /= 1000;
                            break;
                        case "dam":
                            valore /= 100;
                            break;
                        case "hm":
                            valore /= 10;
                            break;
                        case "km":
                            valore *= 1;
                            break;
                    }
                    break;
            }
            Console.WriteLine($"La nuova lunghezza è di {valore} {conversione}");
        }
    }
}