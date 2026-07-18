namespace HDLS
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            cmbProductos = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            Tamanio = new GroupBox();
            rbGrande = new RadioButton();
            rbMediano = new RadioButton();
            rbPequeño = new RadioButton();
            NombreCliente = new Label();
            txtNombre = new TextBox();
            Productos = new Label();
            CantidadProducto = new Label();
            Extras = new GroupBox();
            cbCanela = new CheckBox();
            cbLeche = new CheckBox();
            cbAzucar = new CheckBox();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            lblResumen = new Label();
            lblPrecio = new Label();
            lblValorMonetario = new Label();
            lblEtiquetaTamaño = new Label();
            lblNombreTamaño = new Label();
            listBox1 = new ListBox();
            lbExtras = new Label();
            lblEtiquetaCantidad = new Label();
            lblCantidad = new Label();
            toolTip1 = new ToolTip(components);
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            Tamanio.SuspendLayout();
            Extras.SuspendLayout();
            SuspendLayout();
            // 
            // cmbProductos
            // 
            cmbProductos.FormattingEnabled = true;
            cmbProductos.Items.AddRange(new object[] { "Café", "Capuccino", "Té", "Chocolate" });
            cmbProductos.Location = new Point(313, 122);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(151, 28);
            cmbProductos.TabIndex = 0;
            toolTip1.SetToolTip(cmbProductos, "Elija el producto que desee adquirir ");
            cmbProductos.SelectedIndexChanged += cmbProductos_SelectedIndexChanged;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(314, 209);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 1;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // Tamanio
            // 
            Tamanio.Controls.Add(rbGrande);
            Tamanio.Controls.Add(rbMediano);
            Tamanio.Controls.Add(rbPequeño);
            Tamanio.Location = new Point(333, 256);
            Tamanio.Name = "Tamanio";
            Tamanio.Size = new Size(99, 116);
            Tamanio.TabIndex = 2;
            Tamanio.TabStop = false;
            Tamanio.Text = "Tamaño";
            toolTip1.SetToolTip(Tamanio, "Elija el tamaño de la bebida que adquerira");
            // 
            // rbGrande
            // 
            rbGrande.AutoSize = true;
            rbGrande.Location = new Point(0, 86);
            rbGrande.Name = "rbGrande";
            rbGrande.Size = new Size(78, 24);
            rbGrande.TabIndex = 2;
            rbGrande.TabStop = true;
            rbGrande.Text = "Grande";
            rbGrande.UseVisualStyleBackColor = true;
            rbGrande.CheckedChanged += rbGrande_CheckedChanged;
            // 
            // rbMediano
            // 
            rbMediano.AutoSize = true;
            rbMediano.Location = new Point(0, 56);
            rbMediano.Name = "rbMediano";
            rbMediano.Size = new Size(89, 24);
            rbMediano.TabIndex = 1;
            rbMediano.TabStop = true;
            rbMediano.Text = "Mediano";
            rbMediano.UseVisualStyleBackColor = true;
            rbMediano.CheckedChanged += rbMediano_CheckedChanged;
            // 
            // rbPequeño
            // 
            rbPequeño.AutoSize = true;
            rbPequeño.Location = new Point(0, 26);
            rbPequeño.Name = "rbPequeño";
            rbPequeño.Size = new Size(87, 24);
            rbPequeño.TabIndex = 0;
            rbPequeño.TabStop = true;
            rbPequeño.Text = "Pequeño";
            rbPequeño.UseVisualStyleBackColor = true;
            rbPequeño.CheckedChanged += rbPequeño_CheckedChanged;
            // 
            // NombreCliente
            // 
            NombreCliente.AutoSize = true;
            NombreCliente.Location = new Point(363, 9);
            NombreCliente.Name = "NombreCliente";
            NombreCliente.Size = new Size(64, 20);
            NombreCliente.TabIndex = 3;
            NombreCliente.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(273, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(244, 27);
            txtNombre.TabIndex = 4;
            toolTip1.SetToolTip(txtNombre, "Debe de escribir su nombre completo aqui");
            txtNombre.TextChanged += txtNombre_TextChanged;
            txtNombre.KeyPress += txtNombre_KeyPress;
            // 
            // Productos
            // 
            Productos.AutoSize = true;
            Productos.Location = new Point(357, 81);
            Productos.Name = "Productos";
            Productos.Size = new Size(75, 20);
            Productos.TabIndex = 5;
            Productos.Text = "Productos";
            // 
            // CantidadProducto
            // 
            CantidadProducto.AutoSize = true;
            CantidadProducto.Location = new Point(358, 173);
            CantidadProducto.Name = "CantidadProducto";
            CantidadProducto.Size = new Size(69, 20);
            CantidadProducto.TabIndex = 6;
            CantidadProducto.Text = "Cantidad";
            // 
            // Extras
            // 
            Extras.Controls.Add(cbCanela);
            Extras.Controls.Add(cbLeche);
            Extras.Controls.Add(cbAzucar);
            Extras.Location = new Point(333, 404);
            Extras.Name = "Extras";
            Extras.Size = new Size(99, 101);
            Extras.TabIndex = 7;
            Extras.TabStop = false;
            Extras.Text = "Extras";
            toolTip1.SetToolTip(Extras, "Seleccione los extras que desea añadir a su compra");
            // 
            // cbCanela
            // 
            cbCanela.AutoSize = true;
            cbCanela.Location = new Point(5, 71);
            cbCanela.Name = "cbCanela";
            cbCanela.Size = new Size(76, 24);
            cbCanela.TabIndex = 2;
            cbCanela.Text = "Canela";
            cbCanela.UseVisualStyleBackColor = true;
            cbCanela.CheckedChanged += cbCanela_CheckedChanged;
            // 
            // cbLeche
            // 
            cbLeche.AutoSize = true;
            cbLeche.Location = new Point(6, 50);
            cbLeche.Name = "cbLeche";
            cbLeche.Size = new Size(69, 24);
            cbLeche.TabIndex = 1;
            cbLeche.Text = "Leche";
            cbLeche.UseVisualStyleBackColor = true;
            cbLeche.CheckedChanged += cbLeche_CheckedChanged;
            // 
            // cbAzucar
            // 
            cbAzucar.AutoSize = true;
            cbAzucar.Location = new Point(5, 31);
            cbAzucar.Name = "cbAzucar";
            cbAzucar.Size = new Size(76, 24);
            cbAzucar.TabIndex = 0;
            cbAzucar.Text = "Azucar";
            cbAzucar.UseVisualStyleBackColor = true;
            cbAzucar.CheckedChanged += cbAzucar_CheckedChanged;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(2, 535);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(159, 29);
            btnCalcular.TabIndex = 8;
            btnCalcular.Text = "Calcular";
            toolTip1.SetToolTip(btnCalcular, "Obten un resumen de todos los datos adquiridos de su compra");
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            btnCalcular.MouseLeave += btnCalcular_MouseLeave;
            btnCalcular.MouseHover += btnCalcular_MouseHover;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(353, 535);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            toolTip1.SetToolTip(btnLimpiar, "Reinicia todos los datos de la interfaz");
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(705, 535);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            toolTip1.SetToolTip(btnSalir, "Te saca del programa solo si aceptas ");
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(353, 612);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(69, 20);
            lblResumen.TabIndex = 11;
            lblResumen.Text = "Resumen";
            toolTip1.SetToolTip(lblResumen, "No se que hace esto realmente");
            lblResumen.DoubleClick += lblResumen_DoubleClick;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(625, 32);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(50, 20);
            lblPrecio.TabIndex = 12;
            lblPrecio.Text = "Precio";
            // 
            // lblValorMonetario
            // 
            lblValorMonetario.AutoSize = true;
            lblValorMonetario.Location = new Point(643, 67);
            lblValorMonetario.Name = "lblValorMonetario";
            lblValorMonetario.Size = new Size(17, 20);
            lblValorMonetario.TabIndex = 13;
            lblValorMonetario.Text = "0";
            // 
            // lblEtiquetaTamaño
            // 
            lblEtiquetaTamaño.AutoSize = true;
            lblEtiquetaTamaño.Location = new Point(625, 125);
            lblEtiquetaTamaño.Name = "lblEtiquetaTamaño";
            lblEtiquetaTamaño.Size = new Size(61, 20);
            lblEtiquetaTamaño.TabIndex = 14;
            lblEtiquetaTamaño.Text = "Tamaño";
            // 
            // lblNombreTamaño
            // 
            lblNombreTamaño.AutoSize = true;
            lblNombreTamaño.Location = new Point(625, 162);
            lblNombreTamaño.Name = "lblNombreTamaño";
            lblNombreTamaño.Size = new Size(50, 20);
            lblNombreTamaño.TabIndex = 15;
            lblNombreTamaño.Text = "label1";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(587, 256);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(150, 104);
            listBox1.TabIndex = 16;
            // 
            // lbExtras
            // 
            lbExtras.AutoSize = true;
            lbExtras.Location = new Point(587, 216);
            lbExtras.Name = "lbExtras";
            lbExtras.Size = new Size(147, 20);
            lbExtras.TabIndex = 17;
            lbExtras.Text = "Extras Seleccionados";
            // 
            // lblEtiquetaCantidad
            // 
            lblEtiquetaCantidad.AutoSize = true;
            lblEtiquetaCantidad.Location = new Point(643, 404);
            lblEtiquetaCantidad.Name = "lblEtiquetaCantidad";
            lblEtiquetaCantidad.Size = new Size(69, 20);
            lblEtiquetaCantidad.TabIndex = 18;
            lblEtiquetaCantidad.Text = "Cantidad";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(675, 439);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(0, 20);
            lblCantidad.TabIndex = 19;
            // 
            // toolTip1
            // 
            toolTip1.IsBalloon = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(611, 67);
            label1.Name = "label1";
            label1.Size = new Size(26, 20);
            label1.TabIndex = 20;
            label1.Text = "C$";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 742);
            Controls.Add(label1);
            Controls.Add(lblCantidad);
            Controls.Add(lblEtiquetaCantidad);
            Controls.Add(lbExtras);
            Controls.Add(listBox1);
            Controls.Add(lblNombreTamaño);
            Controls.Add(lblEtiquetaTamaño);
            Controls.Add(lblValorMonetario);
            Controls.Add(lblPrecio);
            Controls.Add(lblResumen);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCalcular);
            Controls.Add(Extras);
            Controls.Add(CantidadProducto);
            Controls.Add(Productos);
            Controls.Add(txtNombre);
            Controls.Add(NombreCliente);
            Controls.Add(Tamanio);
            Controls.Add(numericUpDown1);
            Controls.Add(cmbProductos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            Tamanio.ResumeLayout(false);
            Tamanio.PerformLayout();
            Extras.ResumeLayout(false);
            Extras.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProductos;
        private NumericUpDown numericUpDown1;
        private GroupBox Tamanio;
        private RadioButton rbGrande;
        private RadioButton rbMediano;
        private RadioButton rbPequeño;
        private Label NombreCliente;
        private TextBox txtNombre;
        private Label Productos;
        private Label CantidadProducto;
        private GroupBox Extras;
        private CheckBox cbCanela;
        private CheckBox cbLeche;
        private CheckBox cbAzucar;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;
        private Label lblResumen;
        private Label lblPrecio;
        private Label lblValorMonetario;
        private Label lblEtiquetaTamaño;
        private Label lblNombreTamaño;
        private ListBox listBox1;
        private Label lbExtras;
        private Label lblEtiquetaCantidad;
        private Label lblCantidad;
        private ToolTip toolTip1;
        private Label label1;
    }
}
