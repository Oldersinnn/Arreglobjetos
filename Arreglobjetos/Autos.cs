using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglobjetos
{
    class Autos
    {
        public Autos()
        {
        }

        public Autos(string nombre, string marca, string modelo, double litros, double costo, int anio)
        {
            Nombre = nombre;
            Marca = marca;
            Modelo = modelo;
            Litros = litros;
            Costo = costo;
            Anio = anio;
        }

        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public double Litros { get; set; }
        public double Costo { get; set; }
        public int Anio { get; set; }

        
    }
}
