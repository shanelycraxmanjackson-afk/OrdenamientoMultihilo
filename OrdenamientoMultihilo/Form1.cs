using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace OrdenamientoMultihilo
{
    public partial class Form1 : Form
    {
        // Variables de almacenamiento de tiempo (para el Formulario de Gráficos)
        private long tiempoFinalBurbuja = 0;
        private long tiempoFinalQuickSort = 0;
        private long tiempoFinalMergeSort = 0;
        private long tiempoFinalSelectionSort = 0;

        // Variables para contar las iteraciones/operaciones
        private long iteracionesBurbuja = 0;
        private long iteracionesSelectionSort = 0;
        private long operacionesQuickSort = 0; // Contará particiones
        private long operacionesMergeSort = 0; // Contará llamadas a Merge

        private List<int> listaOriginal;
        private List<int> listaBurbuja;
        private List<int> listaQuick;
        private List<int> listaMerge;
        private List<int> listaSelection;

        // BackgroundWorkers (asumidos en el diseñador)
        // Stopwatches
        private Stopwatch relojBurbuja = new Stopwatch();
        private Stopwatch relojQuick = new Stopwatch();
        private Stopwatch relojMergeSort = new Stopwatch();
        private Stopwatch relojSelectionSort = new Stopwatch();

        // Contador para saber cuándo han terminado los 4 procesos
        private int procesosPendientes = 0;

        // Lock único para evitar escritura concurrente en los archivos Word
        private static readonly object informeLock = new object();

        public Form1()
        {
            InitializeComponent();

            // Configuración y Enlace de Eventos Comunes para los 4 Workers
            SetupWorker(backgroundWorkerBurbuja);
            SetupWorker(backgroundWorkerQuickSort);
            SetupWorker(backgroundWorkerMergeSort);
            SetupWorker(backgroundWorkerSelectionSort);
        }

        private void SetupWorker(BackgroundWorker worker)
        {
            worker.WorkerReportsProgress = true;
            worker.WorkerSupportsCancellation = true;

            // Enlace de Eventos: Asume que ya están configurados o usa el método auxiliar:
            worker.DoWork += GetWorkerDoWorkHandler(worker);
            worker.ProgressChanged += GetWorkerProgressChangedHandler(worker);
            worker.RunWorkerCompleted += backgroundWorker_RunWorkerCompleted;
        }

        // --- Manejadores Auxiliares de Enlace ---
        private DoWorkEventHandler GetWorkerDoWorkHandler(BackgroundWorker worker)
        {
            if (worker == backgroundWorkerBurbuja) return backgroundWorkerBurbuja_DoWork;
            if (worker == backgroundWorkerQuickSort) return backgroundWorkerQuickSort_DoWork;
            if (worker == backgroundWorkerMergeSort) return backgroundWorkerMergeSort_DoWork;
            if (worker == backgroundWorkerSelectionSort) return backgroundWorkerSelectionSort_DoWork;
            return null;
        }

        private ProgressChangedEventHandler GetWorkerProgressChangedHandler(BackgroundWorker worker)
        {
            if (worker == backgroundWorkerBurbuja) return backgroundWorkerBurbuja_ProgressChanged;
            if (worker == backgroundWorkerQuickSort) return backgroundWorkerQuickSort_ProgressChanged;
            if (worker == backgroundWorkerMergeSort) return backgroundWorkerMergeSort_ProgressChanged;
            if (worker == backgroundWorkerSelectionSort) return backgroundWorkerSelectionSort_ProgressChanged;
            return null;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            listaOriginal = new List<int>();

            for (int i = 0; i < 100000; i++)
                listaOriginal.Add(rnd.Next(0, 1000000));

            MessageBox.Show("Lista generada correctamente con 100,000 números.");

            // Reinicia visualmente la interfaz y habilita el botón de inicio
            // Reiniciar barras de progreso
            // Debes asegurar que estas barras y labels existen:
            // progressBurbuja.Value = 0; progressQuickSort.Value = 0; progressBar1.Value = 0; progressBar2.Value = 0;

            lblBurbuja.Text = "Burbuja: Lista";
            lblQuickSort.Text = "QuickSort: Lista";
            lbMergeSort.Text = "Merge-Sort: Lista";
            lbSelectionSort.Text = "SelectionSort: Lista";

            btnIniciar.Enabled = true;
            btnDetener.Enabled = false;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (listaOriginal == null || listaOriginal.Count == 0)
            {
                MessageBox.Show("Primero genera los datos.");
                return;
            }

            if (backgroundWorkerBurbuja.IsBusy || backgroundWorkerQuickSort.IsBusy ||
                backgroundWorkerMergeSort.IsBusy || backgroundWorkerSelectionSort.IsBusy)
            {
                MessageBox.Show("Un proceso de ordenamiento ya está en curso. Espera a que termine.");
                return;
            }

            // Resetear contadores de operaciones y tiempos
            iteracionesBurbuja = 0;
            iteracionesSelectionSort = 0;
            operacionesQuickSort = 0;
            operacionesMergeSort = 0;

            // Deshabilitar el botón de inicio y habilitar el de detener
            btnIniciar.Enabled = false;
            btnDetener.Enabled = true;
            procesosPendientes = 4; // ¡CUATRO PROCESOS!

            // 1. QuickSort (lista completa)
            listaQuick = new List<int>(listaOriginal);
            backgroundWorkerQuickSort.RunWorkerAsync(listaQuick);

            // 2. MergeSort (lista completa)
            listaMerge = new List<int>(listaOriginal);
            backgroundWorkerMergeSort.RunWorkerAsync(listaMerge);

            // ⚠️ 3. Burbuja (máximo 5,000 elementos o menos si no hay suficientes)
            int cantidadBurbuja = Math.Min(5000, listaOriginal.Count);
            listaBurbuja = listaOriginal.GetRange(0, cantidadBurbuja);
            backgroundWorkerBurbuja.RunWorkerAsync(listaBurbuja);

            // ⚠️ 4. SelectionSort (máximo 5,000 elementos o menos si no hay suficientes)
            int cantidadSelection = Math.Min(5000, listaOriginal.Count);
            listaSelection = listaOriginal.GetRange(0, cantidadSelection);
            backgroundWorkerSelectionSort.RunWorkerAsync(listaSelection);
        }
 
        private void btnDetener_Click(object sender, EventArgs e)
        {
            btnDetener.Enabled = false;

            // Solicita cancelación a todos los workers activos
            if (backgroundWorkerBurbuja.IsBusy) backgroundWorkerBurbuja.CancelAsync();
            if (backgroundWorkerQuickSort.IsBusy) backgroundWorkerQuickSort.CancelAsync();
            if (backgroundWorkerMergeSort.IsBusy) backgroundWorkerMergeSort.CancelAsync();
            if (backgroundWorkerSelectionSort.IsBusy) backgroundWorkerSelectionSort.CancelAsync();
        }

        // ----------------------------------------------------------------------
        // LÓGICA DE ORDENAMIENTOS
        // ----------------------------------------------------------------------

        private void Intercambiar(List<int> lista, int i, int j)
        {
            int temp = lista[i];
            lista[i] = lista[j];
            lista[j] = temp;
        }

        // --- BURBUJA (O(n^2)) ---
        private void OrdenarBurbuja(List<int> lista, BackgroundWorker worker)
        {
            int n = lista.Count;
            for (int i = 0; i < n - 1; i++)
            {
                if (worker.CancellationPending) return;

                for (int j = 0; j < n - i - 1; j++)
                {
                    iteracionesBurbuja++;
                    if (lista[j] > lista[j + 1])
                    {
                        Intercambiar(lista, j, j + 1);
                    }
                }

                if (i % 100 == 0)
                {
                    int progreso = (int)((i / (float)n) * 100);
                    worker.ReportProgress(Math.Min(progreso, 100));
                }
            }
            if (!worker.CancellationPending) worker.ReportProgress(100);
        }

        // --- SELECTION SORT (O(n^2)) ---
        private void OrdenarSelectionSort(List<int> lista, BackgroundWorker worker)
        {
            int n = lista.Count;
            for (int i = 0; i < n - 1; i++)
            {
                if (worker.CancellationPending) return;

                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    iteracionesSelectionSort++;
                    if (lista[j] < lista[minIdx])
                    {
                        minIdx = j;
                    }
                }

                Intercambiar(lista, i, minIdx);

                if (i % 50 == 0)
                {
                    int progreso = (int)(((float)i / n) * 100);
                    worker.ReportProgress(Math.Min(progreso, 100));
                }
            }
            if (!worker.CancellationPending) worker.ReportProgress(100);
        }

        // --- MERGE SORT (O(n log n)) ---
        private void OrdenarMergeSort(List<int> lista, BackgroundWorker worker)
        {
            if (worker.CancellationPending) return;
            MergeSort(lista, 0, lista.Count - 1, worker);
            if (!worker.CancellationPending) worker.ReportProgress(100);
        }

        private void MergeSort(List<int> lista, int izquierda, int derecha, BackgroundWorker worker)
        {
            if (izquierda < derecha)
            {
                if (worker.CancellationPending) return;

                int medio = (izquierda + derecha) / 2;
                MergeSort(lista, izquierda, medio, worker);
                MergeSort(lista, medio + 1, derecha, worker);
                Merge(lista, izquierda, medio, derecha);

                operacionesMergeSort++;
            }
        }

        private void Merge(List<int> lista, int izquierda, int medio, int derecha)
        {
            int n1 = medio - izquierda + 1;
            int n2 = derecha - medio;
            int[] L = new int[n1];
            int[] R = new int[n2];
            for (int i = 0; i < n1; ++i) L[i] = lista[izquierda + i];
            for (int j = 0; j < n2; ++j) R[j] = lista[medio + 1 + j];
            int i_idx = 0, j_idx = 0;
            int k_idx = izquierda;
            while (i_idx < n1 && j_idx < n2)
            {
                if (L[i_idx] <= R[j_idx])
                {
                    lista[k_idx] = L[i_idx];
                    i_idx++;
                }
                else
                {
                    lista[k_idx] = R[j_idx];
                    j_idx++;
                }
                k_idx++;
            }
            while (i_idx < n1) { lista[k_idx] = L[i_idx]; i_idx++; k_idx++; }
            while (j_idx < n2) { lista[k_idx] = R[j_idx]; j_idx++; k_idx++; }
        }

        // --- QUICKSORT (O(n log n)) ---
        private void QuickSort(List<int> lista, int izquierda, int derecha, BackgroundWorker worker)
        {
            // Tail Recursion Optimization
            while (izquierda < derecha)
            {
                if (worker.CancellationPending) return;

                int pivot = Particionar(lista, izquierda, derecha, worker);
                operacionesQuickSort++; // Contar cada partición

                if (pivot - izquierda < derecha - pivot)
                {
                    QuickSort(lista, izquierda, pivot - 1, worker);
                    izquierda = pivot + 1;
                }
                else
                {
                    QuickSort(lista, pivot + 1, derecha, worker);
                    derecha = pivot - 1;
                }
            }
        }

        private int Particionar(List<int> lista, int izquierda, int derecha, BackgroundWorker worker)
        {
            // Lógica de Mediana de Tres y Partición Hoare
            int centro = (izquierda + derecha) / 2;
            if (lista[izquierda] > lista[centro]) Intercambiar(lista, izquierda, centro);
            if (lista[izquierda] > lista[derecha]) Intercambiar(lista, izquierda, derecha);
            if (lista[centro] > lista[derecha]) Intercambiar(lista, centro, derecha);
            Intercambiar(lista, centro, derecha - 1);
            int pivote = lista[derecha - 1];

            int i = izquierda;
            int j = derecha - 1;

            while (true)
            {
                while (lista[++i] < pivote) ;
                while (j > izquierda && lista[--j] > pivote) ;
                if (i >= j) break;
                Intercambiar(lista, i, j);
            }
            Intercambiar(lista, i, derecha - 1);
            return i;
        }

        // ----------------------------------------------------------------------
        // MÉTODOS DoWork Y ProgressChanged
        // ----------------------------------------------------------------------

        private void backgroundWorkerSelectionSort_DoWork(object sender, DoWorkEventArgs e)
        {
            relojSelectionSort.Restart();
            OrdenarSelectionSort((List<int>)e.Argument, (BackgroundWorker)sender);
        }

        private void backgroundWorkerMergeSort_DoWork(object sender, DoWorkEventArgs e)
        {
            relojMergeSort.Restart();
            OrdenarMergeSort((List<int>)e.Argument, (BackgroundWorker)sender);
        }

        private void backgroundWorkerQuickSort_DoWork(object sender, DoWorkEventArgs e)
        {
            relojQuick.Restart();
            List<int> lista = (List<int>)e.Argument;
            BackgroundWorker worker = (BackgroundWorker)sender;

            if (worker.CancellationPending) { e.Cancel = true; return; }

            QuickSort(lista, 0, lista.Count - 1, worker);

            if (!e.Cancel)
            {
                backgroundWorkerQuickSort.ReportProgress(100);
            }
        }

        private void backgroundWorkerBurbuja_DoWork(object sender, DoWorkEventArgs e)
        {
            relojBurbuja.Restart();
            OrdenarBurbuja((List<int>)e.Argument, (BackgroundWorker)sender);
        }

        // --- ProgressChanged (Usando nombres del diseñador) ---
        private void backgroundWorkerBurbuja_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // Asegúrate de que progressBurbuja y lblBurbuja existen
            // progressBurbuja.Value = e.ProgressPercentage;
            // lblBurbuja.Text = $"Burbuja: {e.ProgressPercentage}%";
        }
        private void backgroundWorkerSelectionSort_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // Usando progressBar2 y lbSelectionSort
            // progressBar2.Value = e.ProgressPercentage;
            // lbSelectionSort.Text = $"SelectionSort: {e.ProgressPercentage}%";
        }
        private void backgroundWorkerMergeSort_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // Usando progressBar1 y lbMergeSort
            // progressBar1.Value = e.ProgressPercentage;
            // lbMergeSort.Text = $"Merge-Sort: {e.ProgressPercentage}%";
        }
        private void backgroundWorkerQuickSort_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // Usando progressQuickSort y lblQuickSort
            // progressQuickSort.Value = e.ProgressPercentage;
            // lblQuickSort.Text = $"QuickSort: {e.ProgressPercentage}%";
        }

        // ----------------------------------------------------------------------
        // HANDLER DE FINALIZACIÓN COMÚN
        // ----------------------------------------------------------------------

        private void backgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            BackgroundWorker worker = (BackgroundWorker)sender;
            Stopwatch reloj;
            Label label;

            // 1. IDENTIFICAR, DETENER Y CAPTURAR TIEMPO FINAL
            if (worker == backgroundWorkerBurbuja)
            {
                reloj = relojBurbuja; label = lblBurbuja; relojBurbuja.Stop();
                tiempoFinalBurbuja = relojBurbuja.ElapsedMilliseconds;
                GenerarInformeIndividual("Burbuja");
            }
            else if (worker == backgroundWorkerQuickSort)
            {
                reloj = relojQuick; label = lblQuickSort; relojQuick.Stop();
                tiempoFinalQuickSort = relojQuick.ElapsedMilliseconds;
                GenerarInformeIndividual("QuickSort");
            }
            else if (worker == backgroundWorkerMergeSort)
            {
                reloj = relojMergeSort; label = lbMergeSort; relojMergeSort.Stop();
                tiempoFinalMergeSort = relojMergeSort.ElapsedMilliseconds;
                GenerarInformeIndividual("MergeSort");
            }
            else // backgroundWorkerSelectionSort
            {
                reloj = relojSelectionSort; label = lbSelectionSort; relojSelectionSort.Stop();
                tiempoFinalSelectionSort = relojSelectionSort.ElapsedMilliseconds;
                GenerarInformeIndividual("SelectionSort");
            }

            // 2. MANEJO DE ESTADOS Y ACTUALIZACIÓN DE UI
            if (e.Cancelled)
            {
                label.Text = $"{label.Text.Split(':')[0]}: CANCELADO";
            }
            else if (e.Error != null)
            {
                label.Text = $"{label.Text.Split(':')[0]}: ¡ERROR! ({e.Error.Message})";
            }
            else
            {
                label.Text = $"{label.Text.Split(':')[0]}: Completado en {reloj.ElapsedMilliseconds} ms";
            }

            // 3. SINCRONIZACIÓN Y DESBLOQUEO
            Interlocked.Decrement(ref procesosPendientes);

            if (procesosPendientes == 0)
            {
                btnIniciar.Enabled = true;
                btnDetener.Enabled = false;

                MessageBox.Show("Todos los algoritmos han terminado y se generaron los informes individuales.",
                                "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ----------------------------------------------------------------------
        // GENERACIÓN DE INFORMES: cada algoritmo usa su archivo fijo
        // Se añade una nueva página por cada ejecución
        // ----------------------------------------------------------------------

        private void GenerarInformeIndividual(string algoritmo)
        {
            // Ruta del archivo según el algoritmo
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string fileName;
            switch (algoritmo)
            {
                case "Burbuja":
                    fileName = "Informe_Burbuja.docx";
                    break;
                case "SelectionSort":
                    fileName = "Informe_SelectionSort.docx";
                    break;
                case "MergeSort":
                    fileName = "Informe_MergeSort.docx";
                    break;
                case "QuickSort":
                    fileName = "Informe_QuickSort.docx";
                    break;
                default:
                    fileName = $"Informe_{algoritmo}.docx";
                    break;
            }

            string filePath = Path.Combine(documentsPath, fileName);

            lock (informeLock)
            {
                try
                {
                    // Si no existe, crear documento vacío
                    if (!File.Exists(filePath))
                    {
                        using (WordprocessingDocument doc =
                            WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
                        {
                            MainDocumentPart mainPart = doc.AddMainDocumentPart();
                            mainPart.Document = new Document(new Body());
                            mainPart.Document.Save();
                        }
                    }

                    // Abrir documento existente
                    using (WordprocessingDocument wordDocument = WordprocessingDocument.Open(filePath, true))
                    {
                        MainDocumentPart mainPart = wordDocument.MainDocumentPart ?? wordDocument.AddMainDocumentPart();
                        if (mainPart.Document == null)
                            mainPart.Document = new Document(new Body());

                        Body body = mainPart.Document.Body ?? new Body();

                        // Agregar salto de página si ya hay contenido
                        if (body.HasChildren)
                        {
                            body.AppendChild(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));
                        }

                        // 🔹 TÍTULO
                        Paragraph tituloParrafo = new Paragraph(
                            new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
                            new Run(
                                new RunProperties(
                                    new Bold(),
                                    new FontSize() { Val = "28" }),
                                new Text($"INFORME - {algoritmo.ToUpper()}")
                            )
                        );
                        body.AppendChild(tituloParrafo);

                        // 🔹 FECHA
                        body.AppendChild(new Paragraph(new Run(new Text($"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"))));

                        // 🔹 SEPARADOR
                        body.AppendChild(new Paragraph(new Run(new Text("--------------------------------------------------------"))));

                        // 🔹 Contenido del algoritmo
                        switch (algoritmo)
                        {
                            case "Burbuja":
                                body.AppendChild(new Paragraph(new Run(new Text("Complejidad Teórica: O(n²)"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tamaño de Datos: {listaBurbuja?.Count ?? 0} elementos"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tiempo de Ejecución: {tiempoFinalBurbuja:N0} ms"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Comparaciones Totales: {iteracionesBurbuja:N0}"))));
                                break;

                            case "SelectionSort":
                                body.AppendChild(new Paragraph(new Run(new Text("Complejidad Teórica: O(n²)"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tamaño de Datos: {listaSelection?.Count ?? 0} elementos"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tiempo de Ejecución: {tiempoFinalSelectionSort:N0} ms"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Comparaciones Totales: {iteracionesSelectionSort:N0}"))));
                                break;

                            case "MergeSort":
                                body.AppendChild(new Paragraph(new Run(new Text("Complejidad Teórica: O(n log n)"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tamaño de Datos: {listaMerge?.Count ?? 0} elementos"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tiempo de Ejecución: {tiempoFinalMergeSort:N0} ms"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Llamadas a Merge: {operacionesMergeSort:N0}"))));
                                break;

                            case "QuickSort":
                                body.AppendChild(new Paragraph(new Run(new Text("Complejidad Teórica: O(n log n)"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tamaño de Datos: {listaQuick?.Count ?? 0} elementos"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Tiempo de Ejecución: {tiempoFinalQuickSort:N0} ms"))));
                                body.AppendChild(new Paragraph(new Run(new Text($"Llamadas a Particionar: {operacionesQuickSort:N0}"))));
                                break;

                            default:
                                body.AppendChild(new Paragraph(new Run(new Text("Datos no disponibles para este algoritmo."))));
                                break;
                        }

                        // 🔹 OBSERVACIONES
                        body.AppendChild(new Paragraph(new Run(new Text("Observaciones:"))));
                        body.AppendChild(new Paragraph(new Run(new Text("El rendimiento varía según el tamaño de los datos y el tipo de algoritmo."))));

                        // Guardar cambios
                        mainPart.Document.Save();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al generar informe de {algoritmo}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGraficaa_Click(object sender, EventArgs e)
        {
            if (tiempoFinalBurbuja == 0 && tiempoFinalQuickSort == 0 && tiempoFinalMergeSort == 0 && tiempoFinalSelectionSort == 0)
            {
                MessageBox.Show("Por favor, inicia y espera a que terminen los ordenamientos antes de ver la gráfica.");
                return;
            }

            Graficos_tiempo nuevoFormulario = new Graficos_tiempo(
                this.tiempoFinalBurbuja,
                this.tiempoFinalQuickSort,
                this.tiempoFinalMergeSort,
                this.tiempoFinalSelectionSort
            );

            nuevoFormulario.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txbNumero_TextChanged(object sender, EventArgs e)
        {

        }

        private void btGener_Click(object sender, EventArgs e)
        {
            int cantidad;

            // Validar que el usuario escribió un número entero válido
            if (!int.TryParse(txbNumero.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Por favor ingrese un número entero positivo válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Random rnd = new Random();
            listaOriginal = new List<int>();

            for (int i = 0; i < cantidad; i++)
                listaOriginal.Add(rnd.Next(0, 1000000)); // Reinicia visualmente la interfaz
            lblBurbuja.Text = "Burbuja: Lista";
            lblQuickSort.Text = "QuickSort: Lista";
            lbMergeSort.Text = "Merge-Sort: Lista";
            lbSelectionSort.Text = "SelectionSort: Lista";

            // Habilitar el botón de inicio
            btnIniciar.Enabled = true;
            btnDetener.Enabled = false;
        }
    }
}
