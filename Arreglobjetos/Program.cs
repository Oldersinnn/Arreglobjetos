using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglobjetos
{
    class Program
    {
        public enum MenuAutos
        {
            Agregar=1,Mostrar,ContarAutos,ContarLitros,CostoTotal,AutosNuevos,Exportar ,Salir
        }
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            while (true)
            {
                switch (Menu())
                {
                    case MenuAutos.Agregar:
                        acciones.Agregar();
                        break;
                    case MenuAutos.Mostrar:
                        acciones.Mostrar();
                        break;
                    case MenuAutos.ContarAutos:
                        acciones.ContarAutos();
                        break;
                    case MenuAutos.ContarLitros:
                        acciones.ContarLitros();
                        break;
                    case MenuAutos.CostoTotal:
                        acciones.CostoTotal();
                        break;
                    case MenuAutos.AutosNuevos:
                        acciones.AnioMayorA2000();
                        break;
                    case MenuAutos.Exportar:
                            acciones.Exportar();
                        break;
                    case MenuAutos.Salir:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }
            }
                
        }
        static MenuAutos Menu()
        {
            Console.WriteLine("1. Agregar auto");
            Console.WriteLine("2. Mostrar autos");
            Console.WriteLine("3. Contar autos");
            Console.WriteLine("4. Contar litros");
            Console.WriteLine("5. Costo total");
            Console.WriteLine("6. Autos nuevos");
            Console.WriteLine("7. Exportar a excel");
            Console.WriteLine("8. Salir");
            Console.Write("Seleccione una opcion:");
            MenuAutos opc = (MenuAutos)Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
