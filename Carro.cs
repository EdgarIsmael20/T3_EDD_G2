using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_EDD_G2
{
    internal class Carro
    {
        public string placa;
        public string color;
        public string tipo;
        public double solesxMin;
        public int vertice;
        public Carro(string placa,
            string color,
            string tipo,
            double soles,
            int vertice)
        {
            placa = placa;
            color = color;
            tipo = tipo;
            solesxMin = solesxMin;
            vertice = vertice;
        }
    }
}
