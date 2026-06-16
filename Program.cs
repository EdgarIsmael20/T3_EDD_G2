using System;
namespace T3_EDD_G2
{
    class Program
    {
        static Random Random = new Random();
        static void Main(string[] args)
        {
            Grafo grafo = new Grafo(10);
            grafo.AgregarArista(0, 1, 2, 5);
            grafo.AgregarArista(1, 2, 3, 6);
            grafo.AgregarArista(2, 3, 4, 7);
            grafo.AgregarArista(3, 4, 2, 4);
            grafo.AgregarArista(4, 5, 5, 10);
            grafo.AgregarArista(5, 6, 3, 5);
            grafo.AgregarArista(6, 7, 2, 4);
            grafo.AgregarArista(7, 8, 6, 11);
            grafo.AgregarArista(8, 9, 4, 8);
            grafo.AgregarArista(0, 9, 7, 12);
            Carro[] carros = new Carro[10];
            int cantidadCarros = 0;

            //Datos de Prueba
            carros[cantidadCarros++] = new Carro("AAA111", "Rojo", "Taxi", 1.5, 0);
            carros[cantidadCarros++] = new Carro("BBB222", "Azul", "Taxi", 2.0, 2);
            carros[cantidadCarros++] = new Carro("CCC333", "Negro", "Taxi", 1.8, 5);
            carros[cantidadCarros++] = new Carro("DDD444", "Blanco", "Taxi", 2.2, 7);
            carros[cantidadCarros++] = new Carro("EEE555", "Gris", "Particular", 0,- 1);

            int opcion;
            do
            {
                Console.WriteLine("\n========= APP UBER =========");
                Console.WriteLine("1. Agregar Carro ");
                Console.WriteLine("2. Modificar Tipo Carro ");
                Console.WriteLine("3. Agregar Arista ");
                Console.WriteLine("4. Asignar Ubicaciones a Taxis ");
                Console.WriteLine("5. Buscar Taxis Cercanos ");
                Console.WriteLine("6. Distancia entre 2 puntos ");
                Console.WriteLine("7. Tomar Taxi ");
                Console.WriteLine("8. Mostrar Grafo ");
                Console.Write("9. Salir ");
                Console.Write("Seleccione opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        AgregarCarro(carros, ref cantidadCarros, grafo);
                        break;
                    case 2:
                        ModificarCarro(carros, cantidadCarros, grafo);
                        break;
                    case 3:
                        AgregarArista(grafo);
                        break;
                    case 4:
                        AsignarUbicaciones(carros, cantidadCarros, grafo);
                        break;
                    case 5:
                        BuscarTaxis(carros, cantidadCarros, grafo);
                        break;
                    case 6:
                        DistanciaEntrePuntos(grafo);
                        break;
                    case 7:
                        TomarTaxi(carros, cantidadCarros, grafo);
                        break;
                    case 8:
                        grafo.MostrarGrafo();
                        break;
                    case 9:
                        Console.WriteLine("Programa finalizado.");
                        break;
                    default:
                        Console.WriteLine("Opción incorrecta. ");
                        break;
                }
            } while (opcion != 9);
        }
        static void AgregarCarro(Carro[]carros, ref int cantidad, Grafo grafo)
        {
            Console.Write("Placa: ");
                string placa=Console.ReadLine();
            Console.Write("Color: ");
            string color=Console.ReadLine();
            Console.Write("Tipo (Taxi/Particular): ");
            string tipo=Console.ReadLine();
            double soles = 0;
            int vertice = -1;
            if (tipo.ToLower() == "taxi")
            {
                Console.Write("Soles por minuto: ");
                soles=double.Parse(Console.ReadLine());
                vertice = Random.Next(0, grafo.CantidadVertices);
            }
            carros[cantidad]=new Carro(placa, color, tipo, soles, vertice);
            cantidad++;
            Console.WriteLine("Carro agregado correctamente. ");
        }
        static void ModificarCarro(Carro[]carros, int cantidad, Grafo grafo)
        {
            Console.Write("Ingrese placa: ");
            string placa=Console.ReadLine();
            for (int i=0; i<cantidad; i++)
            {
                if (carros[i].placa == placa)
                {
                    Console.Write("Nuevo tipo (Taxi/Particular): ");
                    string tipo = Console.ReadLine();
                    carros[i].tipo = tipo;
                    if (tipo.ToLower() == "taxi")
                    {
                        Console.Write("Nuevo soles x minuto: ");
                        carros[i].solesxMin=double.Parse(Console.ReadLine());
                        carros[i].vertice = Random.Next(0, grafo.CantidadVertices);
                    }
                    else
                    {
                        carros[i].solesxMin = 0;
                        carros[i].vertice = -1;
                    }
                    Console.WriteLine("Carro modificado. ");
                    return;
                }
            }
            Console.WriteLine("Carro no encontrado. ");
        }
        static void AgregarArista(Grafo grafo)
        {
            Console.Write("Vertice origen: ");
            int origen =int.Parse(Console.ReadLine());
            Console.Write("Vertice destino: ");
            int destino=int.Parse(Console.ReadLine());
            Console.Write("Distancia KM: ");
            double distancia=double.Parse(Console.ReadLine());
            Console.Write("Tiempo Min: ");
            double tiempo=double.Parse(Console.ReadLine());
            if (grafo.ExisteArista(origen, destino))
            {
                grafo.AgregarArista(origen, destino, distancia, tiempo);
                Console.WriteLine("Arista agregada. ");
            }
            else
            {
                {
                    Console.WriteLine("La arista ya existe. ");
                }
            }
        }
        static void AsignarUbicaciones(Carro[] carros, int cantidad, Grafo grafo)
        {
            for(int i=0; i < cantidad; i++)
            {
                if (carros[i].tipo.ToLower() == "taxi")
                {
                    carros[i].vertice = Random.Next(0, grafo.CantidadVertices);
                }
            }
            Console.WriteLine("Ubicaciones asignadas. ");
        }
        static void BuscarTaxis(Carro[] carros, int cantidad, Grafo grafo)
        {
            Console.Write("Ingrese vertice: ");
            int vertice = int.Parse(Console.ReadLine());
            Console.WriteLine("\n=== TAXIS CERCANOS ===");
            for (int i = 0; i < cantidad; i++)
            {
                if (carros[i].tipo.ToLower() == "Taxi")
                {
                    if (grafo.BuscarHasta2Niveles(vertice,carros[i].vertice))
                    {
                        Console.WriteLine("Placa: " + carros[i].placa + "| Vertice: " + carros[i].vertice);
                    }
                }
            }
        }
        static void DistanciaEntrePuntos(Grafo grafo)
        {
            Console.Write("Origen: ");
            int origen=int.Parse(Console.ReadLine());
            Console.Write("Destino: ");
            int destino=int.Parse(Console.ReadLine());
            if (grafo.BuscarHasta3Niveles(origen, destino))
            {
                Console.WriteLine("Si estan conectados. ");
            }
            else
            {
                Console.WriteLine("No estan conectados. ");
            }
        }
        static void TomarTaxi(Carro[]carros, int cantidad, Grafo grafo)
        {
            Console.Write("Origen: ");
            int origen =int.Parse(Console.ReadLine());
            Console.Write("Destino: ");
            int destino=int.Parse(Console.ReadLine()) ;
            if (!grafo.BuscarHasta3Niveles(origen, destino))
            {
                Console.WriteLine("Destino muy lejano. ");
                return;
            }
            Console.WriteLine("\n=== TAXIS DISPONIBLES ===");
            for(int i=0; i < cantidad; i++)
            {
                if (carros[i].tipo.ToLower() == "taxi")
                {
                    if (grafo.BuscarHasta2Niveles(origen, carros[i].vertice))
                    {
                        double costo = carros[i].solesxMin * 10;
                        Console.WriteLine(i + "-" + carros[i].placa + "| Costo: S/" + costo);
                    }
                }
            }
            Console.Write("Seleccione taxi: ");
            int op=int.Parse(Console.ReadLine());
            Console.WriteLine("Realice el yape al conductor. "); 
        }

    }
}