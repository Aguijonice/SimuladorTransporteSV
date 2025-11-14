namespace SimuladorTransporteSV
{
    public partial class From1 : Form
    {
        private RedTransporte mapaSanSalvador;

        private List<string> rutaActualParaDibujo = new List<string>();
        private Estacion estacionSeleccionadaOrigen = null;
        private Estacion estacionSeleccionadaDestino = null;
        public From1()
        {
            InitializeComponent();
            mapaSanSalvador = new RedTransporte();
            CargarComboBox();
            pbMapa.Invalidate();

            ;
        }

        private void CargarComboBox()
        {
            cmbOrigen.Items.Clear();
            cmbDestino.Items.Clear();

            foreach (var nombreEstacion in mapaSanSalvador.Estaciones.Keys)
            {
                cmbOrigen.Items.Add(nombreEstacion);
                cmbDestino.Items.Add(nombreEstacion);
            }

            if (cmbOrigen.Items.Count > 1)
            {
                cmbOrigen.SelectedIndex = 0;
                cmbDestino.SelectedIndex = 1;
            }
            lblTiempoTotal.Text = "Seleccione Origen y Destino en el mapa o en las listas.";
        }

        private void pbMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Define los estilos de línea y color
            Pen lapizNormal = new Pen(Color.Gray, 2);
            Pen lapizRutaOptima = new Pen(Color.Red, 4);
            SolidBrush brochaEstacion = new SolidBrush(Color.Blue);
            SolidBrush brochaTexto = new SolidBrush(Color.Black);
            Font fuente = new Font("Arial", 8, FontStyle.Bold);

            // 1. DIBUJAR TODAS LAS RUTAS (Normales)
            foreach (Estacion origen in mapaSanSalvador.Estaciones.Values)
            {
                foreach (Ruta ruta in origen.RutasSalientes)
                {
                    Estacion destino = ruta.Destino;

                    // Solo dibuja la ruta normal si no es parte del camino óptimo
                    if (!EsParteDeRutaOptima(origen.Nombre, destino.Nombre))
                    {
                        g.DrawLine(lapizNormal,
                                   origen.CoordenadaX, origen.CoordenadaY,
                                   destino.CoordenadaX, destino.CoordenadaY);
                    }

                    // Dibuja el peso (tiempo)
                    int midX = (origen.CoordenadaX + destino.CoordenadaX) / 2;
                    int midY = (origen.CoordenadaY + destino.CoordenadaY) / 2;
                    g.DrawString(ruta.TiempoViaje + "m", fuente, brochaTexto, midX + 5, midY + 5);
                }
            }

            // 2. DIBUJAR RUTA ÓPTIMA 
            if (rutaActualParaDibujo.Count > 1)
            {
                for (int i = 0; i < rutaActualParaDibujo.Count - 1; i++)
                {
                    string nombreOrigen = rutaActualParaDibujo[i];
                    string nombreDestino = rutaActualParaDibujo[i + 1];

                    // Asegurarse de que las estaciones existen antes de dibujar
                    if (mapaSanSalvador.Estaciones.ContainsKey(nombreOrigen) && mapaSanSalvador.Estaciones.ContainsKey(nombreDestino))
                    {
                        Estacion origen = mapaSanSalvador.Estaciones[nombreOrigen];
                        Estacion destino = mapaSanSalvador.Estaciones[nombreDestino];

                        g.DrawLine(lapizRutaOptima,
                                   origen.CoordenadaX, origen.CoordenadaY,
                                   destino.CoordenadaX, destino.CoordenadaY);
                    }
                }
            }

            // 3. DIBUJAR TODAS LAS ESTACIONES (Nodos)
            foreach (Estacion estacion in mapaSanSalvador.Estaciones.Values)
            {
                int radio = 8;
                SolidBrush brochaNodo;

                // 1. Marcar Origen (Verde)
                if (estacion == estacionSeleccionadaOrigen)
                {
                    brochaNodo = new SolidBrush(Color.LimeGreen);
                    radio = 10;
                }
                // 2. Marcar Destino (Amarillo)
                else if (estacion == estacionSeleccionadaDestino)
                {
                    brochaNodo = new SolidBrush(Color.Gold);
                    radio = 10;
                }
                // 3. Marcar Ruta Óptima (Naranja)
                else if (rutaActualParaDibujo.Contains(estacion.Nombre))
                {
                    brochaNodo = new SolidBrush(Color.Orange);
                }
                // 4. Estación Normal (Azul)
                else
                {
                    brochaNodo = new SolidBrush(Color.Blue);
                }

                g.FillEllipse(brochaNodo,
                              estacion.CoordenadaX - radio,
                              estacion.CoordenadaY - radio,
                              radio * 2, radio * 2);

                // Dibuja el nombre
                g.DrawString(estacion.Nombre, fuente, brochaTexto, estacion.CoordenadaX + 10, estacion.CoordenadaY - 5);
            }
        }
        
        private bool EsParteDeRutaOptima(string origen, string destino)
        {
            if (rutaActualParaDibujo.Count < 2) return false;

            for (int i = 0; i < rutaActualParaDibujo.Count - 1; i++)
            {
                if (rutaActualParaDibujo[i] == origen && rutaActualParaDibujo[i + 1] == destino)
                {
                    return true;
                }
            }
            return false;
        }

        private void cmbOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnExplorar_Click(object sender, EventArgs e)
        {
            if (cmbOrigen.SelectedItem == null) return;

            string origen = cmbOrigen.SelectedItem.ToString();
            List<string> accesibles = mapaSanSalvador.ExplorarEstacionesDFS(origen);

            lstResultados.Items.Clear();
            lstResultados.Items.Add($"ESTACIONES ACCESIBLES DESDE: {origen}");
            lstResultados.Items.Add("------------------------------------");
            foreach (var estacion in accesibles)
            {
                lstResultados.Items.Add(estacion);
            }
            lblTiempoTotal.Text = "Exploración completa (DFS).";

            // Limpia la ruta para el dibujo y refresca el mapa
            rutaActualParaDibujo.Clear();
            estacionSeleccionadaDestino = null;
            estacionSeleccionadaOrigen = mapaSanSalvador.Estaciones[origen];
            pbMapa.Invalidate();
        }

        private void btnBuscarRuta_Click(object sender, EventArgs e)
        {
            EjecutarBusquedaRutaManual();
        }
        private Estacion ObtenerEstacionEnCoordenadas(int clickX, int clickY)
        {
            int tolerancia = 15;

            foreach (Estacion estacion in mapaSanSalvador.Estaciones.Values)
            {
                int distCuadrada = (clickX - estacion.CoordenadaX) * (clickX - estacion.CoordenadaX) +
                                   (clickY - estacion.CoordenadaY) * (clickY - estacion.CoordenadaY);

                if (distCuadrada <= tolerancia * tolerancia)
                {
                    return estacion;
                }
            }
            return null;
        }
        private void EjecutarBusquedaRutaManual()
        {
            if (cmbOrigen.SelectedItem == null || cmbDestino.SelectedItem == null) return;

            string origen = cmbOrigen.SelectedItem.ToString();
            string destino = cmbDestino.SelectedItem.ToString();

            estacionSeleccionadaOrigen = mapaSanSalvador.Estaciones[origen];
            estacionSeleccionadaDestino = mapaSanSalvador.Estaciones[destino];

            EjecutarDijkstra(origen, destino);
        }

        private void EjecutarBusquedaRutaAutomatica()
        {
            if (estacionSeleccionadaOrigen == null || estacionSeleccionadaDestino == null) return;

            string origen = estacionSeleccionadaOrigen.Nombre;
            string destino = estacionSeleccionadaDestino.Nombre;

            EjecutarDijkstra(origen, destino);
        }

        private void EjecutarDijkstra(string origen, string destino)
        {
            if (origen == destino)
            {
                MessageBox.Show("Origen y Destino no pueden ser la misma estación.");
                rutaActualParaDibujo.Clear();
                pbMapa.Invalidate();
                return;
            }

            var resultado = mapaSanSalvador.EncontrarRutaMasCorta(origen, destino);
            int tiempoTotal = resultado.Item1;
            rutaActualParaDibujo = resultado.Item2;

            // Mostrar resultados en ListBox
            lstResultados.Items.Clear();
            lstResultados.Items.Add($"RUTA MÁS CORTA: {origen} -> {destino}");
            lstResultados.Items.Add("------------------------------------");

            if (tiempoTotal > 0)
            {
                foreach (var estacion in rutaActualParaDibujo)
                {
                    lstResultados.Items.Add($"-> {estacion}");
                }
                lblTiempoTotal.Text = $"Tiempo Total: {tiempoTotal} minutos.";
            }
            else
            {
                lstResultados.Items.Add(rutaActualParaDibujo.First());
                lblTiempoTotal.Text = "Ruta no encontrada o inalcanzable.";
            }

            pbMapa.Invalidate();
        }


        private void lstResultados_Click(object sender, EventArgs e)
        {

        }

        private void pbMapa_MouseClick(object sender, MouseEventArgs e)
        {
            Estacion estacionClickeada = ObtenerEstacionEnCoordenadas(e.X, e.Y);

            if (estacionClickeada != null)
            {
                // Si la estación clickeada es la misma que el origen
                if (estacionClickeada == estacionSeleccionadaOrigen)
                {
                    estacionSeleccionadaOrigen = null;
                    cmbOrigen.SelectedItem = null;
                    lblTiempoTotal.Text = "Origen deseleccionado. Clickee el Origen.";
                }
                // Si la estación clickeada es la misma que el destino
                else if (estacionClickeada == estacionSeleccionadaDestino)
                {
                    estacionSeleccionadaDestino = null;
                    cmbDestino.SelectedItem = null;
                    lblTiempoTotal.Text = "Destino deseleccionado. Clickee el Destino.";
                }
                // Si no hemos seleccionado el origen, o si ya tenemos destino y queremos seleccionar un nuevo origen
                else if (estacionSeleccionadaOrigen == null || estacionSeleccionadaDestino != null)
                {
                    // Seleccionar como Origen
                    estacionSeleccionadaOrigen = estacionClickeada;
                    estacionSeleccionadaDestino = null; // Reiniciar Destino

                    cmbOrigen.SelectedItem = estacionClickeada.Nombre;
                    cmbDestino.SelectedItem = null;
                    lblTiempoTotal.Text = $"Origen seleccionado: {estacionClickeada.Nombre}. Clickee el Destino.";
                }
                else // Si ya tenemos Origen y seleccionamos una estación diferente
                {
                    // Seleccionar como Destino
                    estacionSeleccionadaDestino = estacionClickeada;
                    cmbDestino.SelectedItem = estacionClickeada.Nombre;
                    lblTiempoTotal.Text = $"Ruta de {estacionSeleccionadaOrigen.Nombre} a {estacionSeleccionadaDestino.Nombre} lista.";
                }

                pbMapa.Invalidate();

                if (estacionSeleccionadaOrigen != null && estacionSeleccionadaDestino != null)
                {
                    EjecutarBusquedaRutaAutomatica();
                }
                else
                {
                    rutaActualParaDibujo.Clear();
                }
            }
        }
    }
}
