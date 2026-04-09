using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micros
{
    public class moderados:pasajeros
    {
        private int _x;

        public int x
        {
            get { return _x; }
            set { _x = value; }
        }

        public override bool quiereSubirse(micro micro)
        {
            if (micro.cantSentado + micro.cantParado >= x)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
        public override string noSubio(micro micro)
        {
            int total = micro.cantSentado + micro.cantParado;

            return $"el pasajero no subio por que no habia suficientes lugares libres";
        }
        public moderados(string posicion,int x) 
        {
            this.posicion = posicion;
            this.x = x;
        }
    }
}
