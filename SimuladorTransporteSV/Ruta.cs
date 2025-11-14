using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SimuladorTransporteSV
{
    public class Ruta
    {
        // Estación de destino de esta ruta
        public Estacion Destino { get; set; }

        // Peso o costo de la ruta (tiempo de viaje en minutos)
        public int TiempoViaje { get; set; }

        public Ruta(Estacion destino, int tiempo)
        {
            Destino = destino;
            TiempoViaje = tiempo;
        }
    }
}