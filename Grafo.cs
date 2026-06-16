using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_EDD_G2
{
    internal class Grafo
    {
        public Nodo[] Lista;
        public int CantidadVertices;
        public Grafo(int vertices)
        {
            CantidadVertices = vertices;
            Lista=new Nodo[vertices];
            for(int i = 0; i < vertices; i++)
            {
                Lista[i] = null;
            }
        }
        public void AgregarArista (int origen,
            int destino,
            double distancia,
            double tiempo)
        {
            Nodo nuevo = new Nodo(destino,
                distancia,
                tiempo);
            nuevo.Siguiente = Lista[origen];
            Lista[origen] = nuevo;
            Nodo nuevo2 = new Nodo(origen,
                distancia,
                tiempo);
            nuevo2.Siguiente = Lista[destino];
            Lista[destino] = nuevo2;
        }
        public bool ExisteArista(int origen,
            int destino)
        {
            Nodo aux =Lista[origen];
            while (aux != null)
            {
                if (aux.Destino == destino)
                {
                    return true;
                }
                aux = aux.Siguiente;
            }
            return false;
        }
        public bool BuscarHasta2Niveles(int origen,
            int destino)
        {
            Nodo aux = Lista[origen];
            while (aux !=null)
            {
                if (aux.Destino == destino)
                {
                    return true;
                }
            }
            //Nivel 2
            Nodo aux2 = Lista[aux.Destino];
            while (aux2 != null)
            {
                if(aux2.Destino == destino)
                {
                    return true;
                }
            }
            aux2 = aux2.Siguiente;
            {
                aux = aux.Siguiente;
            }
            return false;
        }
        //Buscar Hasta 3 Niveles
        public bool BuscarHasta3Niveles(int origen,
            int destino)
        {
            Nodo aux = Lista[origen];
            //Nivel 1
            while (aux != null)
            {
                if(aux.Destino == destino)
                {
                    return true;
                }
                Nodo aux2 = Lista[aux.Destino];
                //Nivel 2
                while (aux2 != null)
                {
                    if(aux2.Destino== destino)
                    {
                        return true;
                    }
                    Nodo aux3 = Lista[aux2.Destino];
                    //Nivel 3
                    while (aux3 != null)
                    {
                        if(aux3.Destino== destino)
                        {
                            return true;
                        }
                        aux3=aux3.Siguiente;
                    }
                    aux2=aux2.Siguiente;
                }
                aux=aux.Siguiente;
            }
            return false;
        }
        public void MostrarGrafo()
        {
            Console.WriteLine("\n==== GRAFO ====");
            for(int i=0; i<CantidadVertices; i++)
            {
                Console.Write("Vertice " + i + "->");
                Nodo aux=Lista[i];
                while (aux != null)
                {
                    Console.Write("[" +
                        aux.Destino +
                        " | KM:" +
                        aux.Distancia +
                        " | MIN:" +
                        aux.Tiempo +
                        "|");
                    aux=aux.Siguiente;
                }
                Console.WriteLine();
            }
        }
    }
}
