using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micros
{
    public class micro
    {
		private int _cantParado;
		public int cantParado
		{
			get { return _cantParado; }
			set { _cantParado = value; }
		}
		private int _cantSentado;
		public int cantSentado
		{
			get { return _cantSentado; }
			set { _cantSentado = value; }
		}
		public int n;
		public int m;
        private double _volumen;
        public double volumen
        {
            get { return _volumen; }
            set { _volumen = value; }
        }

        public micro(int sentado,int parado,double volumen) 
		{
			this.cantParado = parado;
			this.n = sentado;
			this.cantSentado = sentado;
			this.m = parado;
			this.volumen = volumen;
		}
		public List<pasajeros> listaPasajeros = new List<pasajeros>();
        public bool hayLugar()
        {
            int lugarTotal = n+m;
            int lugarRestante = lugarTotal - listaPasajeros.Count();
            if (lugarRestante > 0)
            {
                return true;

            }
            else
            {
                return false;
            }

        }
        public bool quiereSubir(pasajeros p) 
        {
            if (p.quiereSubirse(this))
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
        public bool puedeSubir(pasajeros p) 
        {
            if (hayLugar() && quiereSubir(p))
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
        public void subirPasajero(pasajeros p) 
        {
            if (hayLugar())
            {
                if (quiereSubir(p))
                {
                    listaPasajeros.Add(p);
                    Console.WriteLine("el pasajero se subio");
                    p.preferenciaSubir(this);
                }
                else
                {
                    Console.WriteLine("el pasajero no se subio");
                    Console.WriteLine(p.noSubio(this));
                }
            }
            else 
            {
                Console.WriteLine("no habia suficiente espacio disponible");
            }
        }
        public void bajarPasajero(pasajeros p) 
        {
            if (listaPasajeros.Count() == 0)
            {
                Console.WriteLine("el micro esta vacio");
            }
            else 
            {
                listaPasajeros.Remove(p);
                Console.WriteLine($"el pasajero  se bajo del micro");
            }
        }
        public pasajeros primeroEnSubirse() 
        {
            if (listaPasajeros.Count == 0) 
            {
                return null;
            }
            else 
            {
                return listaPasajeros[0];
            }
        }
    }

}
