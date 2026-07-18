namespace HDLS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string? a;
        private string? _nombre;
        private string? _producto;
        private int _cantidad;


        private void Form1_Load(object sender, EventArgs e)
        {
            //cmbProductos.Text = (cmbProductos.SelectedIndex = 1).ToString();
            cmbProductos.SelectedIndex = 0;
            Tamanio.TabIndex = 0;
            lblResumen.Text = "Bienvenido";
            a = btnCalcular.Text;
        }

        List<string> Extra_Form1 = new List<string>();

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text.Count() >= 15)
            {
                txtNombre.ForeColor = Color.Red;
            }
            else
            {
                txtNombre.ForeColor = Color.Black;
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                // Como no es una letra válida, bloqueamos la tecla
                e.Handled = true;
            }
        }

        private void cmbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {



            switch (cmbProductos.Text)
            {
                case "Café":
                    precioBase = 25;
                    break;

                case "Capuccino":
                    precioBase = 35;
                    break;

                case "Té":
                    precioBase = 20;
                    break;

                case "Chocolate":
                    precioBase = 10;
                    break;
            }

            ActualizarPrecio();
            //if (cmbProductos.SelectedIndex == 0)
            //{
            //    lblValorMonetario.Text = "25";

            //}
            //else if (cmbProductos.SelectedIndex == 1)
            //{
            //    lblValorMonetario.Text = "15";

            //}
            //else if (cmbProductos.SelectedIndex == 2)
            //{
            //    lblValorMonetario.Text = "40";
            //}
            //else
            //{
            //    lblValorMonetario.Text = "10";
            //}

        }
        private double precioBase;



        private void ActualizarPrecio()
        {

            double a;
            double precio = precioBase;

            if (rbMediano.Checked)
                precio *= 1.30;

            if (rbGrande.Checked)
                precio *= 1.60;

            precio *= (double)numericUpDown1.Value;
            a = (double)numericUpDown1.Value;

            if (cbAzucar.Checked)
            {
                precio += 10*a;
                //precio *= (double)numericUpDown1.Value;
            }
            if (cbLeche.Checked)
            {
                precio += 25*a;
                //precio *= (double)numericUpDown1.Value;
            } 
            if (cbCanela.Checked)
            {
                precio += 5*a;
                //precio *= (double)numericUpDown1.Value;
            }




            lblValorMonetario.Text = precio.ToString("0.00");
        }
        //
        private void rbMediano_CheckedChanged(object sender, EventArgs e)
        {
            Tamaño_CheckedChanged(sender, e);
            ActualizarPrecio();
        }

        private void rbGrande_CheckedChanged(object sender, EventArgs e)
        {
            Tamaño_CheckedChanged(sender, e);
            ActualizarPrecio();
        }

        private void rbPequeño_CheckedChanged(object sender, EventArgs e)
        {
            Tamaño_CheckedChanged(sender, e);
            ActualizarPrecio();
        }
        //

        private void Tamaño_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            if (rb.Checked)
                lblNombreTamaño.Text = rb.Text;
        }

        double valor;

        //private void rbPequeño_CheckedChanged(object sender, EventArgs e)
        //{
        //    Tamaño_CheckedChanged(sender, e);


        //    //lblNombreTamaño.Text = rbPequeño.Text;

        //}

        //private void rbMediano_CheckedChanged(object sender, EventArgs e)
        //{
        //    Tamaño_CheckedChanged(sender, e);


        //    //lblNombreTamaño.Text = rbMediano.Text;
        //}

        //private void rbGrande_CheckedChanged(object sender, EventArgs e)
        //{
        //    Tamaño_CheckedChanged(sender, e);
        //    //lblNombreTamaño.Text = rbGrande.Text;
        //}

        private void cbAzucar_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAzucar.Checked)
            {
                Extra_Form1.Add(cbAzucar.Text);
                listBox1.Items.Add(cbAzucar.Text);

            }
            else
            {
                Extra_Form1.Remove(cbAzucar.Text);
                listBox1.Items.Remove(cbAzucar.Text);
            }

            ActualizarPrecio();
        }

        private void cbLeche_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLeche.Checked)
            {
                Extra_Form1.Add(cbLeche.Text);
                listBox1.Items.Add(cbLeche.Text);

            }
            else
            {
                Extra_Form1.Remove(cbLeche.Text);
                listBox1.Items.Remove(cbLeche.Text);
            }
            ActualizarPrecio();
        }

        private void cbCanela_CheckedChanged(object sender, EventArgs e)
        {
            //listBox1.Items.Add(cbCanela.Text);
            if (cbCanela.Checked)
            {
                Extra_Form1.Add(cbCanela.Text);
                listBox1.Items.Add(cbCanela.Text);

            }
            else
            {
                Extra_Form1.Remove(cbCanela.Text);
                listBox1.Items.Remove(cbCanela.Text);
            }
            ActualizarPrecio();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            //lblCantidad.Text = numericUpDown1.Value.ToString();
            lblCantidad.Text = numericUpDown1.Value.ToString();
            ActualizarPrecio();
        }

        private void btnCalcular_MouseHover(object sender, EventArgs e)
        {
            btnCalcular.Text = "Click para Calcular";
        }

        private void btnCalcular_MouseLeave(object sender, EventArgs e)
        {
            btnCalcular.Text = a;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNombre.Text) && numericUpDown1.Value != 0)
            {

                if (rbGrande.Checked == true)
                {
                    Form2 form2 = new Form2(txtNombre.Text, cmbProductos.Text, numericUpDown1.Value.ToString(), rbGrande.Text, Extra_Form1);
                    form2.ShowDialog();
                }
                else if (rbMediano.Checked == true)
                {
                    Form2 form2 = new Form2(txtNombre.Text, cmbProductos.Text, numericUpDown1.Value.ToString(), rbMediano.Text, Extra_Form1);
                    form2.ShowDialog();
                }
                else
                {

                    Form2 form2 = new Form2(txtNombre.Text, cmbProductos.Text, numericUpDown1.Value.ToString(), rbPequeño.Text, Extra_Form1);
                    form2.ShowDialog();
                }




            }
        }

        private void lblResumen_DoubleClick(object sender, EventArgs e)
        {
            lblResumen.Text = string.Empty;
        }

        //Metodo Propio de Limpieza

        private void Limpieza()
        {
            foreach (Control ctrl in Tamanio.Controls)
            {
                if (ctrl is RadioButton comodin)
                {
                    comodin.Checked = false;

                }
            }

            rbMediano.Checked = true;

            //Segundo for each


            foreach (Control ctrl2 in Extras.Controls)
            {
                if (ctrl2 is CheckBox chbx)
                {
                    chbx.Checked = false;
                }
            }


            numericUpDown1.Value = 0;
            txtNombre.Text = string.Empty;
            listBox1.Items.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpieza();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea Salir?", "Atencion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {

            }
        }
    }
}
