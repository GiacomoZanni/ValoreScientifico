using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValoreScientifico
{
    abstract class CValoreScientifico : IValore
    {
        private double _valore;
        private string _unitàdimisura;

        public double Valore
        {
            get { return _valore; }
            set { _valore = value; }
        }
        public string UnitàDiMisura
        {
            get { return _unitàdimisura; }
            set { _unitàdimisura = value; }
        }

        public CValoreScientifico(double val, string udm)
        {
            Valore = val;
            UnitàDiMisura = udm;
        }

        public abstract void Converti();
    }
}
