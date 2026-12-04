
using System;
using System.Windows.Forms;

namespace PizzeriaLaToscana
{
    public partial class Form1 : Form
    {
        // Constantes de precios
        const decimal PRECIO_PERSONAL = 250m;
        const decimal PRECIO_MEDIANA = 450m;
        const decimal PRECIO_FAMILIAR = 700m;

        const decimal PRECIO_QUESO = 80m;
        const decimal PRECIO_PEPPERONI = 100m;
        const decimal PRECIO_VEGETALES = 60m;

        const decimal DESCUENTO_LLEVAR = 0.05m;
        const decimal RECARGO_DOMICILIO = 150m;

        public Form1()
        {
            InitializeComponent();

            
            Load += Form1_Load;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            rbPersonal.CheckedChanged += Tamano_CheckedChanged;
            rbMediana.CheckedChanged += Tamano_CheckedChanged;
            rbFamiliar.CheckedChanged += Tamano_CheckedChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        private void Tamano_CheckedChanged(
            object sender, EventArgs e)
        {
            grpExtras.Enabled =
                rbPersonal.Checked ||
                rbMediana.Checked ||
                rbFamiliar.Checked;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    "Ingrese el nombre del cliente.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show(
                    "Ingrese el teléfono del cliente.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTelefono.Focus();
                return false;
            }

            if (!rbPersonal.Checked &&
                !rbMediana.Checked &&
                !rbFamiliar.Checked)
            {
                MessageBox.Show(
                    "Seleccione el tamaño de la pizza.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!rbLlevar.Checked &&
                !rbDomicilio.Checked &&
                !rbLocal.Checked)
            {
                MessageBox.Show(
                    "Seleccione el tipo de entrega.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private decimal ObtenerPrecioTamano()
        {
            if (rbPersonal.Checked)
            {
                return PRECIO_PERSONAL;
            }
            else if (rbMediana.Checked)
            {
                return PRECIO_MEDIANA;
            }
            else if (rbFamiliar.Checked)
            {
                return PRECIO_FAMILIAR;
            }

            return 0m;
        }

        private decimal ObtenerPrecioExtras()
        {
            decimal extras = 0m;

            if (chkQueso.Checked)
            {
                extras += PRECIO_QUESO;
            }

            if (chkPepperoni.Checked)
            {
                extras += PRECIO_PEPPERONI;
            }

            if (chkVegetales.Checked)
            {
                extras += PRECIO_VEGETALES;
            }

            return extras;
        }

        private void btnCalcular_Click(
            object sender, EventArgs e)
        {
            pnlResumen.Visible = false;

            if (!ValidarDatos())
            {
                return;
            }

            decimal precioTamano = ObtenerPrecioTamano();
            decimal precioExtras = ObtenerPrecioExtras();
            int cantidad = (int)nudCantidad.Value;

            decimal subtotal =
                (precioTamano + precioExtras) * cantidad;

            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * DESCUENTO_LLEVAR;
            }

            if (rbDomicilio.Checked)
            {
                recargo = RECARGO_DOMICILIO;
            }

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = FormatoMoneda(subtotal);

            lblDescuento.Text = FormatoMoneda(descuento);

            lblRecargo.Text = FormatoMoneda(recargo);

            lblTotal.Text =
                "TOTAL A PAGAR: " + FormatoMoneda(total);

            pnlResumen.Visible = true;
        }

        private string FormatoMoneda(decimal valor)
        {
            return "RD$ " + valor.ToString(
                "N2",
                System.Globalization.CultureInfo
                    .GetCultureInfo("en-US"));
        }

        private void btnLimpiar_Click(
            object sender, EventArgs e)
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

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            grpExtras.Enabled = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(
            object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
