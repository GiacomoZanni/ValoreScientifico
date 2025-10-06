using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValoreScientifico
{
    public class CTemperatura : CValoreScientifico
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

        public void Converti()
        {
            Console.WriteLine("Inserisci l'unità di misura nella quale vuoi convertire il valore");
            string conversione = Console.ReadLine();
            if (unitàdimisura == "Celsius")
            {
                for (int i = 0; i == 1;)
                {
                    if (conversione == "Kelvin")
                    {
                        valore += 273.15;
                        i = 1;
                    }
                    else if (conversione == "Fahrenheit")
                    {
                        valore = (valore * 9 / 5) + 32;
                        i = 1;
                    }
                }
                Console.WriteLine($"Dopo la conversione la temperatura è di {valore} gradi {unitàdimisura}");
            }
            else if (unitàdimisura == "Kelvin")
            {
                for (int i = 0; i == 1;)
                {
                    if (conversione == "Celsius")
                    {
                        valore -= 273.15;
                        i = 1;
                    }
                    else if (conversione == "Fahrenheit")
                    {
                        valore = (valore - 32) * 5 / 9;
                        i = 1;
                    }
                }
                Console.WriteLine($"Dopo la conversione la temperatura è di {valore} gradi {unitàdimisura}");
            }
            else if (unitàdimisura == "Celsius")
            {
                for (int i = 0; i == 1;)
                {
                    if (conversione == "Kelvin")
                    {
                        valore += 273.15;
                        i = 1;
                    }
                    else if (conversione == "Fahrenheit")
                    {
                        valore = (valore * 9 / 5) + 32;
                        i = 1;
                    }
                }
                Console.WriteLine($"Dopo la conversione la temperatura è di {valore} gradi {unitàdimisura}");
            }
        }
    }
}
