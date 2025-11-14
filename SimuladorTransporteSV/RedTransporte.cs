using System;
using System.Collections.Generic;
using System.Linq;

namespace SimuladorTransporteSV
{
    public class RedTransporte
    {
        public Dictionary<string, Estacion> Estaciones { get; set; }

        public RedTransporte()
        {
            Estaciones = new Dictionary<string, Estacion>();
            InicializarMapaSanSalvador();
        }

        // Modificado para aceptar coordenadas
        public void AgregarEstacion(string nombre, int x, int y)
        {
            if (!Estaciones.ContainsKey(nombre))
            {
                Estaciones.Add(nombre, new Estacion(nombre, x, y));
            }
        }

        public void AgregarConexion(string origen, string destino, int tiempo)
        {
            if (Estaciones.ContainsKey(origen) && Estaciones.ContainsKey(destino))
            {
                Estacion estOrigen = Estaciones[origen];
                Estacion estDestino = Estaciones[destino];

                // Grafo dirigido: A -> B
                estOrigen.AgregarRuta(new Ruta(estDestino, tiempo));
            }
        }

        // --- Carga Inicial de Datos (Mapa de San Salvador) ---
        private void InicializarMapaSanSalvador()
        {
            // NOTA: AJUSTA ESTAS COORDENADAS (X, Y) para que coincidan con la ubicación en tu imagen.
            // X e Y son coordenadas en píxeles dentro del PictureBox.
            AgregarEstacion("Terminal del Sur", 100, 400);
            AgregarEstacion("Plaza Salvador del Mundo", 50, 150);
            AgregarEstacion("Metrocentro", 200, 100);
            AgregarEstacion("Universidad de El Salvador (UES)", 350, 200);
            AgregarEstacion("Centro Histórico", 450, 300);
            AgregarEstacion("Soyapango (Terminal)", 600, 450);
            AgregarEstacion("Aeropuerto Intl. (SAL)", 50, 600);

            // 2. Agregar Rutas (Conexiones y Tiempos en minutos)
            AgregarConexion("Terminal del Sur", "Metrocentro", 25);
            AgregarConexion("Metrocentro", "Plaza Salvador del Mundo", 15);
            AgregarConexion("Plaza Salvador del Mundo", "Centro Histórico", 20);
            AgregarConexion("Metrocentro", "UES", 10);
            AgregarConexion("UES", "Terminal del Sur", 18);
            AgregarConexion("Centro Histórico", "Soyapango (Terminal)", 30);
            AgregarConexion("Soyapango (Terminal)", "Centro Histórico", 35);
            AgregarConexion("Terminal del Sur", "Aeropuerto Intl. (SAL)", 90);
        }

        // --- Algoritmos de Grafo ---

        // Método para explorar todas las estaciones accesibles usando DFS
        public List<string> ExplorarEstacionesDFS(string inicio)
        {
            List<string> visitadas = new List<string>();
            if (!Estaciones.ContainsKey(inicio)) return visitadas;

            Stack<Estacion> pila = new Stack<Estacion>();
            pila.Push(Estaciones[inicio]);
            visitadas.Add(inicio);

            while (pila.Count > 0)
            {
                Estacion actual = pila.Pop();

                foreach (var ruta in actual.RutasSalientes)
                {
                    if (!visitadas.Contains(ruta.Destino.Nombre))
                    {
                        visitadas.Add(ruta.Destino.Nombre);
                        pila.Push(ruta.Destino);
                    }
                }
            }
            return visitadas;
        }

        // Implementación del Algoritmo de Dijkstra para encontrar la ruta más corta
        public Tuple<int, List<string>> EncontrarRutaMasCorta(string inicio, string fin)
        {
            if (!Estaciones.ContainsKey(inicio) || !Estaciones.ContainsKey(fin))
            {
                return Tuple.Create(0, new List<string> { "Estación no encontrada." });
            }

            // 1. Inicialización
            var distancias = new Dictionary<Estacion, int>();
            var noVisitadas = new HashSet<Estacion>();

            foreach (var estacion in Estaciones.Values)
            {
                distancias[estacion] = int.MaxValue;
                estacion.Anterior = null;
                noVisitadas.Add(estacion);
            }

            Estacion estInicio = Estaciones[inicio];
            distancias[estInicio] = 0;

            // 2. Proceso de búsqueda
            while (noVisitadas.Count > 0)
            {
                Estacion u = noVisitadas.OrderBy(e => distancias[e]).FirstOrDefault();

                if (u == null || distancias[u] == int.MaxValue) break;

                noVisitadas.Remove(u);

                if (u.Nombre == fin) break;

                // 3. Relajación de aristas
                foreach (var ruta in u.RutasSalientes)
                {
                    Estacion v = ruta.Destino;
                    if (noVisitadas.Contains(v))
                    {
                        int nuevoTiempo = distancias[u] + ruta.TiempoViaje;

                        if (nuevoTiempo < distancias[v])
                        {
                            distancias[v] = nuevoTiempo;
                            v.Anterior = u;
                        }
                    }
                }
            }

            // 4. Reconstrucción de la ruta
            List<string> camino = new List<string>();
            Estacion estFin = Estaciones[fin];

            if (!distancias.ContainsKey(estFin) || distancias[estFin] == int.MaxValue)
            {
                return Tuple.Create(0, new List<string> { "Ruta inalcanzable." });
            }

            Estacion actual = estFin;
            while (actual != null)
            {
                camino.Add(actual.Nombre);
                actual = actual.Anterior;
            }

            camino.Reverse();

            return Tuple.Create(distancias[estFin], camino);
        }
    }
}