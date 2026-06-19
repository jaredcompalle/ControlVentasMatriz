namespace ControlVentasMatriz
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
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.button1btnCargarMatriz = new System.Windows.Forms.Button();
            this.btnCalcularTotales = new System.Windows.Forms.Button();
            this.lstReporte = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvVentas
            // 
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Location = new System.Drawing.Point(13, 10);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.Size = new System.Drawing.Size(486, 99);
            this.dgvVentas.TabIndex = 0;
            // 
            // button1btnCargarMatriz
            // 
            this.button1btnCargarMatriz.Location = new System.Drawing.Point(13, 115);
            this.button1btnCargarMatriz.Name = "button1btnCargarMatriz";
            this.button1btnCargarMatriz.Size = new System.Drawing.Size(95, 23);
            this.button1btnCargarMatriz.TabIndex = 1;
            this.button1btnCargarMatriz.Text = "Inicializar Tabla";
            this.button1btnCargarMatriz.UseVisualStyleBackColor = true;
            this.button1btnCargarMatriz.Click += new System.EventHandler(this.btnCargarMatriz_Click);
            // 
            // btnCalcularTotales
            // 
            this.btnCalcularTotales.Location = new System.Drawing.Point(13, 257);
            this.btnCalcularTotales.Name = "btnCalcularTotales";
            this.btnCalcularTotales.Size = new System.Drawing.Size(95, 23);
            this.btnCalcularTotales.TabIndex = 2;
            this.btnCalcularTotales.Text = "Calcular Totales";
            this.btnCalcularTotales.UseVisualStyleBackColor = true;
            this.btnCalcularTotales.Click += new System.EventHandler(this.btnCalcularTotales_Click);
            // 
            // lstReporte
            // 
            this.lstReporte.FormattingEnabled = true;
            this.lstReporte.Location = new System.Drawing.Point(12, 144);
            this.lstReporte.Name = "lstReporte";
            this.lstReporte.Size = new System.Drawing.Size(240, 108);
            this.lstReporte.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 281);
            this.Controls.Add(this.lstReporte);
            this.Controls.Add(this.btnCalcularTotales);
            this.Controls.Add(this.button1btnCargarMatriz);
            this.Controls.Add(this.dgvVentas);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.Button button1btnCargarMatriz;
        private System.Windows.Forms.Button btnCalcularTotales;
        private System.Windows.Forms.ListBox lstReporte;
    }
}

