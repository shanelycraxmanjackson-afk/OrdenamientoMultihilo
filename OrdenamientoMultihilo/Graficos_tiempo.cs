using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace OrdenamientoMultihilo
{
    public partial class Graficos_tiempo : Form
    {
        // Campos para almacenar los tiempos (Todos deben ser utilizados)
        private readonly long tiempoBurbuja;
        private readonly long tiempoQuickSort;
        private readonly long tiempoMergeSort;
        private readonly long tiempoSelectionSort;

        // CONSTRUCTOR PRINCIPAL CORREGIDO (acepta los 4 argumentos de tipo long)
        public Graficos_tiempo(long tiempoBurbuja, long tiempoQuickSort, long tiempoMergeSort, long tiempoSelectionSort)
        {
            InitializeComponent();

            this.tiempoBurbuja = tiempoBurbuja;
            this.tiempoQuickSort = tiempoQuickSort;
            this.tiempoMergeSort = tiempoMergeSort; // Almacenamiento correcto
            this.tiempoSelectionSort = tiempoSelectionSort; // Almacenamiento correcto

            // Llama a la función de gráfico automáticamente al cargar
            this.Load += Graficos_tiempo_Load;
        }

        // NOTA: EL CONSTRUCTOR DE 2 ARGUMENTOS HA SIDO ELIMINADO
        // Ya que la clase Form1.cs solo llama al constructor de 4 argumentos.

        private void Graficos_tiempo_Load(object sender, EventArgs e)
        {
            MostrarTiemposEnGrafica();
        }

        private void MostrarTiemposEnGrafica()
        {
            // Asegúrate de que tienes un control Chart en el diseñador llamado Grafica
            var chart = Grafica;
            chart.Series.Clear();

            Series serie = new Series("Tiempos de Ordenamiento");
            serie.ChartType = SeriesChartType.Bar;
            serie.IsValueShownAsLabel = true; // Para mostrar el valor de tiempo en cada barra
            serie.Font = new Font("Arial", 10f, FontStyle.Bold);

            // 🛑 CORRECCIÓN: Añadir los 4 puntos de datos
            // Burbuja (5K) - O(n^2)
            serie.Points.AddXY("Burbuja (5K)", this.tiempoBurbuja);
            // QuickSort (100K) - O(n log n)
            serie.Points.AddXY("QuickSort (100K)", this.tiempoQuickSort);
            // Merge-Sort (100K) - O(n log n)
            serie.Points.AddXY("Merge-Sort (100K)", this.tiempoMergeSort);
            // SelectionSort (5K) - O(n^2)
            serie.Points.AddXY("SelectionSort (5K)", this.tiempoSelectionSort);

            // Personalización visual de los 4 puntos
            serie.Points[0].Color = Color.Red;      // Burbuja (Lento, O(n^2))
            serie.Points[1].Color = Color.Green;    // QuickSort (Rápido, O(n log n))
            serie.Points[2].Color = Color.Blue;     // Merge-Sort (Rápido, O(n log n))
            serie.Points[3].Color = Color.Orange;   // SelectionSort (Lento, O(n^2))

            chart.Series.Add(serie);

            // Título del Eje Y y del Gráfico
            chart.ChartAreas[0].AxisY.Title = "Tiempo (milisegundos)";
            chart.Titles.Clear();
            chart.Titles.Add("Comparación de Tiempos de Algoritmos");
        }
    }
}