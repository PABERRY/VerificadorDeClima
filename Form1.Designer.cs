namespace VerificadorDeClima
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbltitulo = new System.Windows.Forms.Label();
            this.lblTemperadura = new System.Windows.Forms.Label();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.txbTemperatura = new System.Windows.Forms.TextBox();
            this.pibTemperatura = new System.Windows.Forms.PictureBox();
            this.lblDataAtual = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pibTemperatura)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltitulo
            // 
            this.lbltitulo.AutoSize = true;
            this.lbltitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitulo.Location = new System.Drawing.Point(223, 44);
            this.lbltitulo.Name = "lbltitulo";
            this.lbltitulo.Size = new System.Drawing.Size(251, 31);
            this.lbltitulo.TabIndex = 0;
            this.lbltitulo.Text = "Verificador de clima";
            // 
            // lblTemperadura
            // 
            this.lblTemperadura.AutoSize = true;
            this.lblTemperadura.Location = new System.Drawing.Point(87, 138);
            this.lblTemperadura.Name = "lblTemperadura";
            this.lblTemperadura.Size = new System.Drawing.Size(136, 13);
            this.lblTemperadura.TabIndex = 0;
            this.lblTemperadura.Text = "Digite a temperatura em ºC:";
            // 
            // btnVerificar
            // 
            this.btnVerificar.Location = new System.Drawing.Point(229, 190);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(227, 66);
            this.btnVerificar.TabIndex = 1;
            this.btnVerificar.Text = "Verificar clima";
            this.btnVerificar.UseVisualStyleBackColor = true;
            this.btnVerificar.Click += new System.EventHandler(this.button1_Click);
            // 
            // txbTemperatura
            // 
            this.txbTemperatura.Location = new System.Drawing.Point(229, 135);
            this.txbTemperatura.Name = "txbTemperatura";
            this.txbTemperatura.Size = new System.Drawing.Size(227, 20);
            this.txbTemperatura.TabIndex = 2;
            // 
            // pibTemperatura
            // 
            this.pibTemperatura.Location = new System.Drawing.Point(229, 283);
            this.pibTemperatura.Name = "pibTemperatura";
            this.pibTemperatura.Size = new System.Drawing.Size(227, 98);
            this.pibTemperatura.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibTemperatura.TabIndex = 3;
            this.pibTemperatura.TabStop = false;
            // 
            // lblDataAtual
            // 
            this.lblDataAtual.AutoSize = true;
            this.lblDataAtual.Location = new System.Drawing.Point(337, 93);
            this.lblDataAtual.Name = "lblDataAtual";
            this.lblDataAtual.Size = new System.Drawing.Size(0, 13);
            this.lblDataAtual.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(676, 479);
            this.Controls.Add(this.pibTemperatura);
            this.Controls.Add(this.txbTemperatura);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.lblDataAtual);
            this.Controls.Add(this.lblTemperadura);
            this.Controls.Add(this.lbltitulo);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Verificador de Clima";
            ((System.ComponentModel.ISupportInitialize)(this.pibTemperatura)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitulo;
        private System.Windows.Forms.Label lblTemperadura;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.TextBox txbTemperatura;
        private System.Windows.Forms.PictureBox pibTemperatura;
        private System.Windows.Forms.Label lblDataAtual;
    }
}

