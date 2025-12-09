namespace ConsumirLogin
{
    partial class FrmPredicciones
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelPredicciones = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.gbStockBajo = new System.Windows.Forms.GroupBox();
            this.lvStockBajo = new System.Windows.Forms.ListView();
            this.Medicamentos = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.StockActual = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.gbMenosVendido = new System.Windows.Forms.GroupBox();
            this.gbMasVendido = new System.Windows.Forms.GroupBox();
            this.lbTitulo = new System.Windows.Forms.Label();
            this.lvMenosVendido = new System.Windows.Forms.ListView();
            this.Medicamneto = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Totalvendido = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvMasVendido = new System.Windows.Forms.ListView();
            this.Medicamento = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Totalvendio = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelPredicciones.SuspendLayout();
            this.gbStockBajo.SuspendLayout();
            this.gbMenosVendido.SuspendLayout();
            this.gbMasVendido.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPredicciones
            // 
            this.panelPredicciones.BackColor = System.Drawing.Color.Silver;
            this.panelPredicciones.Controls.Add(this.button1);
            this.panelPredicciones.Controls.Add(this.gbStockBajo);
            this.panelPredicciones.Controls.Add(this.gbMenosVendido);
            this.panelPredicciones.Controls.Add(this.gbMasVendido);
            this.panelPredicciones.Controls.Add(this.lbTitulo);
            this.panelPredicciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPredicciones.Location = new System.Drawing.Point(0, 0);
            this.panelPredicciones.Name = "panelPredicciones";
            this.panelPredicciones.Size = new System.Drawing.Size(864, 507);
            this.panelPredicciones.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(334, 428);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 45);
            this.button1.TabIndex = 8;
            this.button1.Text = "Volver";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // gbStockBajo
            // 
            this.gbStockBajo.BackColor = System.Drawing.Color.OldLace;
            this.gbStockBajo.Controls.Add(this.lvStockBajo);
            this.gbStockBajo.Location = new System.Drawing.Point(592, 96);
            this.gbStockBajo.Name = "gbStockBajo";
            this.gbStockBajo.Size = new System.Drawing.Size(242, 263);
            this.gbStockBajo.TabIndex = 6;
            this.gbStockBajo.TabStop = false;
            this.gbStockBajo.Text = "Stock Medicamentos";
            // 
            // lvStockBajo
            // 
            this.lvStockBajo.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Medicamentos,
            this.StockActual});
            this.lvStockBajo.FullRowSelect = true;
            this.lvStockBajo.GridLines = true;
            this.lvStockBajo.HideSelection = false;
            this.lvStockBajo.Location = new System.Drawing.Point(21, 42);
            this.lvStockBajo.Name = "lvStockBajo";
            this.lvStockBajo.Size = new System.Drawing.Size(203, 195);
            this.lvStockBajo.TabIndex = 0;
            this.lvStockBajo.UseCompatibleStateImageBehavior = false;
            this.lvStockBajo.View = System.Windows.Forms.View.Details;
            // 
            // Medicamentos
            // 
            this.Medicamentos.Text = "Medicamentos";
            this.Medicamentos.Width = 200;
            // 
            // StockActual
            // 
            this.StockActual.Text = "Stock Actual";
            this.StockActual.Width = 100;
            // 
            // gbMenosVendido
            // 
            this.gbMenosVendido.BackColor = System.Drawing.Color.OldLace;
            this.gbMenosVendido.Controls.Add(this.lvMenosVendido);
            this.gbMenosVendido.Location = new System.Drawing.Point(317, 96);
            this.gbMenosVendido.Name = "gbMenosVendido";
            this.gbMenosVendido.Size = new System.Drawing.Size(246, 263);
            this.gbMenosVendido.TabIndex = 5;
            this.gbMenosVendido.TabStop = false;
            this.gbMenosVendido.Text = "Predicciones  menos vendido";
            // 
            // gbMasVendido
            // 
            this.gbMasVendido.BackColor = System.Drawing.Color.OldLace;
            this.gbMasVendido.Controls.Add(this.lvMasVendido);
            this.gbMasVendido.Location = new System.Drawing.Point(24, 96);
            this.gbMasVendido.Name = "gbMasVendido";
            this.gbMasVendido.Size = new System.Drawing.Size(248, 263);
            this.gbMasVendido.TabIndex = 1;
            this.gbMasVendido.TabStop = false;
            this.gbMasVendido.Text = "Prediccion Proximo Mes ";
            // 
            // lbTitulo
            // 
            this.lbTitulo.AutoSize = true;
            this.lbTitulo.Font = new System.Drawing.Font("Showcard Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitulo.Location = new System.Drawing.Point(172, 9);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(490, 50);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Predicciones del mes ";
            // 
            // lvMenosVendido
            // 
            this.lvMenosVendido.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Medicamneto,
            this.Totalvendido});
            this.lvMenosVendido.FullRowSelect = true;
            this.lvMenosVendido.GridLines = true;
            this.lvMenosVendido.HideSelection = false;
            this.lvMenosVendido.Location = new System.Drawing.Point(17, 42);
            this.lvMenosVendido.Name = "lvMenosVendido";
            this.lvMenosVendido.Size = new System.Drawing.Size(203, 195);
            this.lvMenosVendido.TabIndex = 1;
            this.lvMenosVendido.UseCompatibleStateImageBehavior = false;
            this.lvMenosVendido.View = System.Windows.Forms.View.Details;
            // 
            // Medicamneto
            // 
            this.Medicamneto.Text = "Medicamento";
            this.Medicamneto.Width = 220;
            // 
            // Totalvendido
            // 
            this.Totalvendido.Text = "Total Vendido";
            this.Totalvendido.Width = 150;
            // 
            // lvMasVendido
            // 
            this.lvMasVendido.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Medicamento,
            this.Totalvendio});
            this.lvMasVendido.FullRowSelect = true;
            this.lvMasVendido.GridLines = true;
            this.lvMasVendido.HideSelection = false;
            this.lvMasVendido.Location = new System.Drawing.Point(20, 49);
            this.lvMasVendido.Name = "lvMasVendido";
            this.lvMasVendido.Size = new System.Drawing.Size(203, 195);
            this.lvMasVendido.TabIndex = 2;
            this.lvMasVendido.UseCompatibleStateImageBehavior = false;
            this.lvMasVendido.View = System.Windows.Forms.View.Details;
            // 
            // Medicamento
            // 
            this.Medicamento.Text = "Medicamento";
            this.Medicamento.Width = 220;
            // 
            // Totalvendio
            // 
            this.Totalvendio.Text = "Total Venido";
            this.Totalvendio.Width = 150;
            // 
            // FrmPredicciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(864, 507);
            this.Controls.Add(this.panelPredicciones);
            this.Name = "FrmPredicciones";
            this.Text = "FrmPredicciones";
            this.panelPredicciones.ResumeLayout(false);
            this.panelPredicciones.PerformLayout();
            this.gbStockBajo.ResumeLayout(false);
            this.gbMenosVendido.ResumeLayout(false);
            this.gbMasVendido.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelPredicciones;
        private System.Windows.Forms.GroupBox gbMasVendido;
        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.GroupBox gbMenosVendido;
        private System.Windows.Forms.GroupBox gbStockBajo;
        private System.Windows.Forms.ListView lvStockBajo;
        private System.Windows.Forms.ColumnHeader Medicamentos;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ColumnHeader StockActual;
        private System.Windows.Forms.ListView lvMenosVendido;
        private System.Windows.Forms.ColumnHeader Medicamneto;
        private System.Windows.Forms.ColumnHeader Totalvendido;
        private System.Windows.Forms.ListView lvMasVendido;
        private System.Windows.Forms.ColumnHeader Medicamento;
        private System.Windows.Forms.ColumnHeader Totalvendio;
    }
}