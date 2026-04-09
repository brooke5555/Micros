using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micros
{
    public class claustrofobicos:pasajeros
    {
        public override bool quiereSubirse(micro micro)
        {
            if (micro.volumen > 120) 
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
            return "el pasajero era claustrofobico y no habia suficiente espacio";
        }
        public claustrofobicos(string posicion) 
        {
            this.posicion = posicion;
        }
    }
}
