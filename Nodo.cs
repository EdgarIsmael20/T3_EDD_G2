using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_EDD_G2
{
    internal class Nodo
    {
        public int Destino;
        public double Distancia;
        public double Tiempo;
        public Nodo Siguiente;
        public Nodo(int destino,
            double distancia,
            double tiempo)
        {
            Destino= destino;
            Distancia= distancia;
            Tiempo= tiempo;
            Siguiente = null;
        }
    }
}
