using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micros
{

	public abstract class pasajeros
	{
		private string _posicion;
		public string posicion
		{
			get { return _posicion; }
			set { _posicion = value; }
		}
		private pasajeros _jefe;

		public pasajeros jefe
		{
			get { return _jefe; }
			set { _jefe = value; }
		}
		private pasajeros _empleado;

		public pasajeros empleado
		{
			get { return _empleado; }
			set { empleado = value; }
		}
		public void agregarJefe_Empleado(pasajeros p) 
		{
			if (this.posicion.ToLower() == "jefe")
			{
				this.empleado = p;
			}
			else 
			{
				this.jefe = p;
			}
		}

		public virtual bool quiereSubirse(micro micro)
		{
			return true;
		}
		public virtual string noSubio(micro micro)
		{
			return "";
		}
		public virtual void preferenciaSubir(micro micro) 
		{
            if (micro.n > 0)
            {
                micro.n--;
				Console.WriteLine("el pasajero viajo sentado");
            }
            else
            {
                micro.m--;
                Console.WriteLine("el pasajero viajo parado");
            }
        }
		public bool esJefe() 
		{
			if (posicion.ToLower() == "jefe")
			{
				return true;
			}
			else 
			{
				return false;
			}
		}
	}
}