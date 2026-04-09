using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micros
{
    public class fiacas:pasajeros
    {
        public override bool quiereSubirse(micro micro)
        {
            if (micro.m > 0)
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
            return "el pasajero no subio porque no habia asientos libres";
        }
        public fiacas(string posicion) 
        {
            this.posicion = posicion;
        }
        public override void preferenciaSubir(micro micro)
        {
            micro.n--;
            Console.WriteLine("el pasajero viajo sentado");        
        }
    }
}
