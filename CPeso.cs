using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValoreScientifico
{
    internal class CPeso : CValoreScientifico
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
        public CPeso(double val, string udm) : base(val, udm)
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
                case "mg":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore *= 1;
                            break;
                        case "cg":
                            valore *= 10;
                            break;
                        case "dg":
                            valore *= 100;
                            break;
                        case "g":
                            valore *= 1000;
                            break;
                        case "dag":
                            valore *= 10000;
                            break;
                        case "hg":
                            valore *= 100000;
                            break;
                        case "kg":
                            valore *= 1000000;
                            break;
                    }
                    break;
                case "cg":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore /= 10;
                            break;
                        case "cg":
                            valore *= 1;
                            break;
                        case "dg":
                            valore *= 10;
                            break;
                        case "g":
                            valore *= 100;
                            break;
                        case "dag":
                            valore *= 1000;
                            break;
                        case "hg":
                            valore *= 10000;
                            break;
                        case "kg":
                            valore *= 100000;
                            break;
                    }
                    break;
                case "dg":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore /= 100;
                            break;
                        case "cg":
                            valore /= 10;
                            break;
                        case "dg":
                            valore *= 1;
                            break;
                        case "g":
                            valore *= 10;
                            break;
                        case "dag":
                            valore *= 100;
                            break;
                        case "hg":
                            valore *= 1000;
                            break;
                        case "kg":
                            valore *= 10000;
                            break;
                    }
                    break;
                case "g":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore /= 1000;
                            break;
                        case "cg":
                            valore /= 100;
                            break;
                        case "dg":
                            valore /= 10;
                            break;
                        case "g":
                            valore *= 1;
                            break;
                        case "dag":
                            valore *= 10;
                            break;
                        case "hg":
                            valore *= 100;
                            break;
                        case "kg":
                            valore *= 1000;
                            break;
                    }
                    break;
                case "dag":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore /= 10000;
                            break;
                        case "cg":
                            valore /= 1000;
                            break;
                        case "dg":
                            valore /= 100;
                            break;
                        case "g":
                            valore /= 10;
                            break;
                        case "dag":
                            valore *= 1;
                            break;
                        case "hg":
                            valore *= 10;
                            break;
                        case "kg":
                            valore *= 100;
                            break;
                    }
                    break;
                case "hg":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore /= 100000;
                            break;
                        case "cg":
                            valore /= 10000;
                            break;
                        case "dg":
                            valore /= 1000;
                            break;
                        case "g":
                            valore /= 100;
                            break;
                        case "dag":
                            valore /= 10;
                            break;
                        case "hg":
                            valore *= 1;
                            break;
                        case "kg":
                            valore *= 10;
                            break;
                    }
                    break;
                case "kg":
                    switch (unitàdimisura)
                    {
                        case "mg":
                            valore /= 1000000;
                            break;
                        case "cg":
                            valore /= 100000;
                            break;
                        case "dg":
                            valore /= 10000;
                            break;
                        case "g":
                            valore /= 1000;
                            break;
                        case "dag":
                            valore /= 100;
                            break;
                        case "hg":
                            valore /= 10;
                            break;
                        case "kg":
                            valore *= 1;
                            break;
                    }
                    break;
            }
            Console.WriteLine($"Il peso dopo la conversione è di {valore} {conversione}");
        }
    }
}   