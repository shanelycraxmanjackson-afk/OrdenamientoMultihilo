namespace OrdenamientoMultihilo
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.progressBurbuja = new System.Windows.Forms.ProgressBar();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.progressQuickSort = new System.Windows.Forms.ProgressBar();
            this.lblBurbuja = new System.Windows.Forms.Label();
            this.lblQuickSort = new System.Windows.Forms.Label();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.backgroundWorkerQuickSort = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerBurbuja = new System.ComponentModel.BackgroundWorker();
            this.btnGraficaa = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.lbMergeSort = new System.Windows.Forms.Label();
            this.lbSelectionSort = new System.Windows.Forms.Label();
            this.backgroundWorkerMergeSort = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorkerSelectionSort = new System.ComponentModel.BackgroundWorker();
            this.btGener = new System.Windows.Forms.Button();
            this.txbNumero = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // progressBurbuja
            // 
            this.progressBurbuja.Location = new System.Drawing.Point(23, 133);
            this.progressBurbuja.Name = "progressBurbuja";
            this.progressBurbuja.Size = new System.Drawing.Size(187, 25);
            this.progressBurbuja.TabIndex = 0;
            this.progressBurbuja.Tag = "";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // progressQuickSort
            // 
            this.progressQuickSort.Location = new System.Drawing.Point(250, 133);
            this.progressQuickSort.Name = "progressQuickSort";
            this.progressQuickSort.Size = new System.Drawing.Size(194, 25);
            this.progressQuickSort.TabIndex = 1;
            this.progressQuickSort.Tag = "";
            // 
            // lblBurbuja
            // 
            this.lblBurbuja.AutoSize = true;
            this.lblBurbuja.Location = new System.Drawing.Point(28, 199);
            this.lblBurbuja.Name = "lblBurbuja";
            this.lblBurbuja.Size = new System.Drawing.Size(95, 20);
            this.lblBurbuja.TabIndex = 2;
            this.lblBurbuja.Text = "Burbuja: 0%";
            // 
            // lblQuickSort
            // 
            this.lblQuickSort.AutoSize = true;
            this.lblQuickSort.Location = new System.Drawing.Point(280, 199);
            this.lblQuickSort.Name = "lblQuickSort";
            this.lblQuickSort.Size = new System.Drawing.Size(110, 20);
            this.lblQuickSort.TabIndex = 3;
            this.lblQuickSort.Text = "QuickSort: 0%";
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(32, 22);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(127, 33);
            this.btnGenerar.TabIndex = 4;
            this.btnGenerar.Text = "Generar datos";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(303, 20);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(203, 37);
            this.btnIniciar.TabIndex = 5;
            this.btnIniciar.Text = "Iniciar ordenamiento";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnGraficaa
            // 
            this.btnGraficaa.Location = new System.Drawing.Point(23, 387);
            this.btnGraficaa.Name = "btnGraficaa";
            this.btnGraficaa.Size = new System.Drawing.Size(124, 38);
            this.btnGraficaa.TabIndex = 6;
            this.btnGraficaa.Text = "Ver Grafica";
            this.btnGraficaa.UseVisualStyleBackColor = true;
            this.btnGraficaa.Click += new System.EventHandler(this.btnGraficaa_Click);
            // 
            // btnDetener
            // 
            this.btnDetener.Location = new System.Drawing.Point(576, 24);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(115, 33);
            this.btnDetener.TabIndex = 7;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(525, 133);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(194, 25);
            this.progressBar1.TabIndex = 8;
            this.progressBar1.Tag = "";
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(23, 250);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(194, 25);
            this.progressBar2.TabIndex = 9;
            this.progressBar2.Tag = "";
            // 
            // lbMergeSort
            // 
            this.lbMergeSort.AutoSize = true;
            this.lbMergeSort.Location = new System.Drawing.Point(572, 199);
            this.lbMergeSort.Name = "lbMergeSort";
            this.lbMergeSort.Size = new System.Drawing.Size(120, 20);
            this.lbMergeSort.TabIndex = 10;
            this.lbMergeSort.Text = "Merge-Sort: 0%";
            // 
            // lbSelectionSort
            // 
            this.lbSelectionSort.AutoSize = true;
            this.lbSelectionSort.Location = new System.Drawing.Point(41, 310);
            this.lbSelectionSort.Name = "lbSelectionSort";
            this.lbSelectionSort.Size = new System.Drawing.Size(136, 20);
            this.lbSelectionSort.TabIndex = 11;
            this.lbSelectionSort.Text = "SelectionSort: 0%";
            // 
            // backgroundWorkerMergeSort
            // 
            this.backgroundWorkerMergeSort.WorkerReportsProgress = true;
            this.backgroundWorkerMergeSort.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerMergeSort_DoWork);
            this.backgroundWorkerMergeSort.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorkerMergeSort_ProgressChanged);
            this.backgroundWorkerMergeSort.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker_RunWorkerCompleted);
            // 
            // backgroundWorkerSelectionSort
            // 
            this.backgroundWorkerSelectionSort.WorkerReportsProgress = true;
            this.backgroundWorkerSelectionSort.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerSelectionSort_DoWork);
            this.backgroundWorkerSelectionSort.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorkerSelectionSort_ProgressChanged);
            this.backgroundWorkerSelectionSort.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker_RunWorkerCompleted);
            // 
            // btGener
            // 
            this.btGener.Location = new System.Drawing.Point(595, 310);
            this.btGener.Name = "btGener";
            this.btGener.Size = new System.Drawing.Size(96, 34);
            this.btGener.TabIndex = 12;
            this.btGener.Text = "Generar";
            this.btGener.UseVisualStyleBackColor = true;
            this.btGener.Click += new System.EventHandler(this.btGener_Click);
            // 
            // txbNumero
            // 
            this.txbNumero.Location = new System.Drawing.Point(396, 304);
            this.txbNumero.Name = "txbNumero";
            this.txbNumero.Size = new System.Drawing.Size(100, 26);
            this.txbNumero.TabIndex = 13;
            this.txbNumero.TextChanged += new System.EventHandler(this.txbNumero_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(401, 266);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 20);
            this.label1.TabIndex = 14;
            this.label1.Text = "Ingrese numero";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txbNumero);
            this.Controls.Add(this.btGener);
            this.Controls.Add(this.lbSelectionSort);
            this.Controls.Add(this.lbMergeSort);
            this.Controls.Add(this.progressBar2);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.btnGraficaa);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.lblQuickSort);
            this.Controls.Add(this.lblBurbuja);
            this.Controls.Add(this.progressQuickSort);
            this.Controls.Add(this.progressBurbuja);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBurbuja;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Label lblQuickSort;
        private System.Windows.Forms.Label lblBurbuja;
        private System.Windows.Forms.ProgressBar progressQuickSort;
        private System.ComponentModel.BackgroundWorker backgroundWorkerQuickSort;
        private System.ComponentModel.BackgroundWorker backgroundWorkerBurbuja;
        private System.Windows.Forms.Button btnGraficaa;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Label lbMergeSort;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lbSelectionSort;
        private System.ComponentModel.BackgroundWorker backgroundWorkerMergeSort;
        private System.ComponentModel.BackgroundWorker backgroundWorkerSelectionSort;
        private System.Windows.Forms.Button btGener;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbNumero;
    }
}

