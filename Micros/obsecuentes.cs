using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micros
{
    public  class obsecuentes:pasajeros
    {
        public override bool quiereSubirse(micro micro)
        {
            if (this.jefe is not null)
            {
                if (this.jefe.quiereSubirse(micro))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else 
            {
                Console.WriteLine("no se le fue asignado un jefe!");
                return false;
            }
        }
        public override string noSubio(micro micro)
        {
            return $"el pasajero no subio porque su jefe  no se subio";
        }
        public obsecuentes(string posicion) 
        {
            this.posicion = posicion;
        }
    }
}
