using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorTransporteSV
{
    public class Estacion
    {
        public string Nombre { get; set; }
        public List<Ruta> RutasSalientes { get; set; }

        // Propiedades para el dibujo en Windows Forms:
        public int CoordenadaX { get; set; }
        public int CoordenadaY { get; set; }

        // Propiedad auxiliar para Dijkstra:
        public Estacion Anterior { get; set; }

        // Constructor modificado para incluir coordenadas
        public Estacion(string nombre, int x, int y)
        {
            Nombre = nombre;
            RutasSalientes = new List<Ruta>();
            Anterior = null;
            CoordenadaX = x;
            CoordenadaY = y;
        }

        public void AgregarRuta(Ruta ruta)
        {
            RutasSalientes.Add(ruta);
        }
    }
}
  