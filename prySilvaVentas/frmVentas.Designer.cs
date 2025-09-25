namespace prySilvaVentas
{
    partial class frmVentas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstProducto = new ComboBox();
            lblDollar = new Label();
            lblFecha = new Label();
            lblCantidad = new Label();
            lblPrecio = new Label();
            lblProducto = new Label();
            numPrecio = new NumericUpDown();
            numCantidad = new NumericUpDown();
            dateFecha = new DateTimePicker();
            cmdAceptar = new Button();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            SuspendLayout();
            // 
            // lstProducto
            // 
            lstProducto.FormattingEnabled = true;
            lstProducto.Items.AddRange(new object[] { "Mesa", "Silla", "Ping Pong\t" });
            lstProducto.Location = new Point(173, 115);
            lstProducto.Name = "lstProducto";
            lstProducto.Size = new Size(232, 23);
            lstProducto.TabIndex = 22;
            lstProducto.SelectedIndexChanged += lstProducto_SelectedIndexChanged;
            // 
            // lblDollar
            // 
            lblDollar.AutoSize = true;
            lblDollar.Location = new Point(257, 205);
            lblDollar.Name = "lblDollar";
            lblDollar.Size = new Size(13, 15);
            lblDollar.TabIndex = 21;
            lblDollar.Text = "$";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(115, 300);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(38, 15);
            lblFecha.TabIndex = 20;
            lblFecha.Text = "Fecha";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(44, 173);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 19;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(257, 173);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(101, 15);
            lblPrecio.TabIndex = 18;
            lblPrecio.Text = "Precio por unidad";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(31, 118);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(98, 15);
            lblProducto.TabIndex = 17;
            lblProducto.Text = "Tipo de producto";
            // 
            // numPrecio
            // 
            numPrecio.Location = new Point(276, 203);
            numPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(94, 23);
            numPrecio.TabIndex = 16;
            // 
            // numCantidad
            // 
            numCantidad.Enabled = false;
            numCantidad.Location = new Point(60, 205);
            numCantidad.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(114, 23);
            numCantidad.TabIndex = 15;
            // 
            // dateFecha
            // 
            dateFecha.Location = new Point(179, 294);
            dateFecha.Name = "dateFecha";
            dateFecha.Size = new Size(226, 23);
            dateFecha.TabIndex = 14;
            // 
            // cmdAceptar
            // 
            cmdAceptar.Font = new Font("Segoe UI", 12F);
            cmdAceptar.Location = new Point(173, 355);
            cmdAceptar.Name = "cmdAceptar";
            cmdAceptar.Size = new Size(109, 35);
            cmdAceptar.TabIndex = 13;
            cmdAceptar.Text = "Aceptar";
            cmdAceptar.UseVisualStyleBackColor = true;
            cmdAceptar.Click += cmdAceptar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13F);
            lblTitulo.Location = new Point(104, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(240, 25);
            lblTitulo.TabIndex = 12;
            lblTitulo.Text = "Complete los datos de venta";
            // 
            // frmVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 411);
            Controls.Add(lstProducto);
            Controls.Add(lblDollar);
            Controls.Add(lblFecha);
            Controls.Add(lblCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(lblProducto);
            Controls.Add(numPrecio);
            Controls.Add(numCantidad);
            Controls.Add(dateFecha);
            Controls.Add(cmdAceptar);
            Controls.Add(lblTitulo);
            Name = "frmVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Formulario de venta";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox lstProducto;
        private Label lblDollar;
        private Label lblFecha;
        private Label lblCantidad;
        private Label lblPrecio;
        private Label lblProducto;
        private NumericUpDown numPrecio;
        private NumericUpDown numCantidad;
        private DateTimePicker dateFecha;
        private Button cmdAceptar;
        private Label lblTitulo;
    }
}
