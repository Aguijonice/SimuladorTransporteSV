# SimuladorTransporteSV

MANUAL DE USUARIO SIMULADOR DE 
TRASPORTE SV. 
1. Introducción 
El Sistema de Planificación de Transporte es una aplicación de escritorio diseñada para 
simular la red de rutas y estaciones de la ciudad de [Nombre de la Ciudad/Departamento, ej: 
San Salvador]. Utilizando la teoría de grafos, la herramienta permite a los usuarios explorar 
la accesibilidad de las estaciones y encontrar la ruta más corta basada en el tiempo de viaje 
(minutos).Esta aplicación es útil para planificadores, operadores de transporte y usuarios 
finales que buscan optimizar sus trayectos. 
2. Enunciado de la Problemática 
La ciudad de [Nombre de la Ciudad/Departamento] 
requiere un sistema robusto y visual que permita: 
• Modelar su red de transporte (estaciones y rutas) como un grafo, donde cada ruta 
tiene un tiempo de viaje asociado. 
• Permitir la exploración (a través de algoritmos como DFS/BFS) para conocer 
todas las estaciones accesibles desde un punto de origen dado. 
• Calcular la ruta óptima (a través del algoritmo de Dijkstra) para encontrar el 
camino más corto en tiempo entre dos estaciones específicas. 
• Visualizar el grafo y las rutas seleccionadas directamente sobre un mapa. 
3. Desarrollo del Manual de Usuario 
3.1. Acceso al Sistema 
1. Ejecución: Localice el archivo ejecutable (.exe) de la aplicación dentro de la 
carpeta de proyecto (/bin/Debug/). 
2. Inicio: Haga doble clic en el archivo para iniciar la aplicación. 
3.2. Descripción de la Interfaz Principal 
La interfaz se divide en dos áreas principales: 
Área Elementos Función 
A. Panel de 
Control (Izquierda) 
Origen/Destino 
(ComboBox) 
Listas desplegables para selección manual de 
estaciones. 
 
Botones 
(Explorar/Buscar 
Ruta) 
Ejecutan los algoritmos de búsqueda. 
 Resultados (ListBox) Muestra la lista de estaciones accesibles o el 
camino óptimo. 
 Tiempo Total (Label) Muestra el tiempo total en minutos de la ruta 
más corta. 
Área Elementos Función 
B. Mapa Visual 
(Derecha) pbMapa 
Muestra el mapa base de la ciudad con las 
estaciones (nodos) y rutas (aristas) dibujadas 
encima. 
 
3.3. Uso de la Funcionalidad de Búsqueda de Rutas  
La aplicación ofrece dos métodos para seleccionar las estaciones: usando el mapa o usando 
las listas desplegables. 
Opción A: Selección Interactiva en el Mapa  
Este método es el más rápido y visual: 
1. Selección de Origen: Haga clic izquierdo sobre el círculo (nodo) que representa la 
estación de inicio deseada. 
o Indicador: La estación de origen se iluminará en verde. El mensaje en el 
panel de control indicará que se ha seleccionado el origen. 
2. Selección de Destino: Haga clic izquierdo sobre el círculo (nodo) que representa la 
estación de destino deseada. 
o Indicador: La estación de destino se iluminará en amarillo. 
o Ejecución Automática: Una vez seleccionado el destino, el sistema ejecuta 
el algoritmo de Dijkstra automáticamente. 
3. Resultado: 
o La Ruta Óptima se dibuja en rojo sobre el mapa. 
o La lista de estaciones del camino óptimo y el Tiempo Total en minutos se 
muestran en los paneles de resultados de la izquierda. 
 
 
 
Opción B: Selección Manual con Listas 
1. Seleccione la estación de Origen en el ComboBox de origen. 
2. Seleccione la estación de Destino en el ComboBox de destino. 
3. Haga clic en el botón "Buscar Ruta Más Corta". 
4. El resultado es el mismo que en la Opción A. 
 
3.4. Uso de la Funcionalidad de Exploración  
Esta función muestra todas las estaciones a las que se puede llegar desde un punto de 
partida, independientemente de si la ruta es óptima. 
1. Selección de Origen: Seleccione una estación de origen usando el ComboBox o 
haciendo clic sobre un nodo en el mapa (solo el origen). 
2. Ejecución: Haga clic en el botón "Explorar Estaciones". 
3. Resultado: El ListBox de resultados mostrará una lista completa de todas las 
estaciones accesibles desde el punto de origen seleccionado. 
 
3.5. Funcionalidades Adicionales  
• Modificación de Rutas: Si el sistema permite la edición de pesos (tiempos de ruta) 
para simular el tráfico, use los campos de entrada [Mencionar aquí los campos si 
existen] para actualizar los valores y luego ejecute una nueva búsqueda. 
