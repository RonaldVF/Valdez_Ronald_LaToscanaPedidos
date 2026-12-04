namespace LaToscanaPedidos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        // Habilitar grpExtras solo cuando se seleccione un tamaño
        private void CambioTamano_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
        }

        // Validaciones
        private void btnCalcular_Click(object sender, EventArgs e)
        {
     
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre completo del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, ingrese el teléfono del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

          
            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MessageBox.Show("Debe seleccionar un tamaño de pizza.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar un tipo de entrega.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           // Calculos
            decimal precioTamano = 0;
            if (rbPersonal.Checked) precioTamano = 250m;
            else if (rbMediana.Checked) precioTamano = 450m;
            else if (rbFamiliar.Checked) precioTamano = 700m;

            
            decimal precioExtras = 0;
            if (chkQueso.Checked) precioExtras += 80m;
            if (chkPepperoni.Checked) precioExtras += 100m;
            if (chkVegetales.Checked) precioExtras += 60m;

           
            int cantidad = (int)nudCantidad.Value;
            decimal subtotal = (precioTamano + precioExtras) * cantidad;

            
            decimal descuento = 0;
            decimal recargo = 0;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbDomicilio.Checked)
            {
                recargo = 150m; 
            }
            

            
            decimal total = subtotal - descuento + recargo;

            
            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuento:N2}";
            lblRecargo.Text = $"RD$ {recargo:N2}";
            lblTotal.Text = $"RD$ {total:N2}";

           // Hacer que el panel resumen sea visible
            pnlResumen.Visible = true;
        }

        
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        private void ReiniciarFormulario()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            grpExtras.Enabled = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        // Confirmacion para salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}