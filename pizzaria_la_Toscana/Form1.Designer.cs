
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace PizzeriaLaToscana
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        
        private Panel pnlEncabezado;
        private Panel pnlResumen;
        private Panel pnlBotones;

        
        private GroupBox grpCliente;
        private GroupBox grpTamano;
        private GroupBox grpExtras;
        private GroupBox grpEntrega;

        
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private NumericUpDown nudCantidad;

        
        private RadioButton rbPersonal;
        private RadioButton rbMediana;
        private RadioButton rbFamiliar;

        
        private CheckBox chkQueso;
        private CheckBox chkPepperoni;
        private CheckBox chkVegetales;

        
        private RadioButton rbLlevar;
        private RadioButton rbDomicilio;
        private RadioButton rbLocal;

        
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;

        
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;

        
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblNombre;
        private Label lblTelefono;
        private Label lblCantidad;
        private Label lblTituloSubtotal;
        private Label lblTituloDescuento;
        private Label lblTituloRecargo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            pnlResumen = new Panel();
            pnlBotones = new Panel();

            grpCliente = new GroupBox();
            grpTamano = new GroupBox();
            grpExtras = new GroupBox();
            grpEntrega = new GroupBox();

            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            nudCantidad = new NumericUpDown();

            rbPersonal = new RadioButton();
            rbMediana = new RadioButton();
            rbFamiliar = new RadioButton();

            chkQueso = new CheckBox();
            chkPepperoni = new CheckBox();
            chkVegetales = new CheckBox();

            rbLlevar = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLocal = new RadioButton();

            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();

            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();

            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblNombre = new Label();
            lblTelefono = new Label();
            lblCantidad = new Label();

            lblTituloSubtotal = new Label();
            lblTituloDescuento = new Label();
            lblTituloRecargo = new Label();

            SuspendLayout();

            

            Name = "Form1";
            Text = "La Toscana - Pedidos";
            ClientSize = new Size(800, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 245, 241);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            

            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Location = new Point(15, 15);
            pnlEncabezado.Size = new Size(770, 95);
            pnlEncabezado.BackColor =
                Color.FromArgb(130, 30, 40);

            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "PIZZERÍA LA TOSCANA";
            lblTitulo.Location = new Point(0, 15);
            lblTitulo.Size = new Size(770, 40);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.TextAlign =
                ContentAlignment.MiddleCenter;

            lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI", 22F, FontStyle.Bold);

            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Registro de pedidos";
            lblSubtitulo.Location = new Point(0, 57);
            lblSubtitulo.Size = new Size(770, 25);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);

            

            grpCliente.Name = "grpCliente";
            grpCliente.Text = "Datos del pedido";
            grpCliente.Location = new Point(15, 125);
            grpCliente.Size = new Size(770, 115);

            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre completo:";
            lblNombre.Location = new Point(15, 32);
            lblNombre.AutoSize = true;

            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(155, 28);
            txtNombre.Size = new Size(590, 27);

            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono:";
            lblTelefono.Location = new Point(15, 76);
            lblTelefono.AutoSize = true;

            txtTelefono.Name = "txtTelefono";
            txtTelefono.Location = new Point(155, 72);
            txtTelefono.Size = new Size(270, 27);

            lblCantidad.Name = "lblCantidad";
            lblCantidad.Text = "Cantidad:";
            lblCantidad.Location = new Point(475, 76);
            lblCantidad.AutoSize = true;

            nudCantidad.Name = "nudCantidad";
            nudCantidad.Location = new Point(580, 72);
            nudCantidad.Size = new Size(100, 27);
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblCantidad);
            grpCliente.Controls.Add(nudCantidad);

            

            grpTamano.Name = "grpTamano";
            grpTamano.Text = "Tamaño";
            grpTamano.Location = new Point(15, 255);
            grpTamano.Size = new Size(245, 155);

            rbPersonal.Name = "rbPersonal";
            rbPersonal.Text = "Personal - RD$250";
            rbPersonal.Location = new Point(15, 35);
            rbPersonal.AutoSize = true;

            rbMediana.Name = "rbMediana";
            rbMediana.Text = "Mediana - RD$450";
            rbMediana.Location = new Point(15, 75);
            rbMediana.AutoSize = true;

            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Text = "Familiar - RD$700";
            rbFamiliar.Location = new Point(15, 115);
            rbFamiliar.AutoSize = true;

            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbFamiliar);

            

            grpExtras.Name = "grpExtras";
            grpExtras.Text = "Ingredientes extras";
            grpExtras.Location = new Point(275, 255);
            grpExtras.Size = new Size(245, 155);
            grpExtras.Enabled = false;

            chkQueso.Name = "chkQueso";
            chkQueso.Text = "Queso extra - RD$80";
            chkQueso.Location = new Point(15, 35);
            chkQueso.AutoSize = true;

            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Text = "Pepperoni - RD$100";
            chkPepperoni.Location = new Point(15, 75);
            chkPepperoni.AutoSize = true;

            chkVegetales.Name = "chkVegetales";
            chkVegetales.Text = "Vegetales - RD$60";
            chkVegetales.Location = new Point(15, 115);
            chkVegetales.AutoSize = true;

            grpExtras.Controls.Add(chkQueso);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkVegetales);


            grpEntrega.Name = "grpEntrega";
            grpEntrega.Text = "Tipo de entrega";
            grpEntrega.Location = new Point(535, 255);
            grpEntrega.Size = new Size(250, 155);

            rbLlevar.Name = "rbLlevar";
            rbLlevar.Text = "Para llevar (-5%)";
            rbLlevar.Location = new Point(15, 35);
            rbLlevar.AutoSize = true;

            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Text = "A domicilio (+RD$150)";
            rbDomicilio.Location = new Point(15, 75);
            rbDomicilio.AutoSize = true;

            rbLocal.Name = "rbLocal";
            rbLocal.Text = "En el local";
            rbLocal.Location = new Point(15, 115);
            rbLocal.AutoSize = true;

            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLocal);


            pnlResumen.Name = "pnlResumen";
            pnlResumen.Location = new Point(15, 425);
            pnlResumen.Size = new Size(770, 145);
            pnlResumen.BackColor =
                Color.FromArgb(250, 233, 224);
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Visible = false;

            lblTituloSubtotal.Name = "lblTituloSubtotal";
            lblTituloSubtotal.Text = "Subtotal:";
            lblTituloSubtotal.Location = new Point(20, 15);
            lblTituloSubtotal.AutoSize = true;

            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Text = "RD$ 0.00";
            lblSubtotal.Location = new Point(180, 15);
            lblSubtotal.AutoSize = true;

            lblTituloDescuento.Name = "lblTituloDescuento";
            lblTituloDescuento.Text = "Descuento:";
            lblTituloDescuento.Location = new Point(20, 45);
            lblTituloDescuento.AutoSize = true;

            lblDescuento.Name = "lblDescuento";
            lblDescuento.Text = "RD$ 0.00";
            lblDescuento.Location = new Point(180, 45);
            lblDescuento.AutoSize = true;

            lblTituloRecargo.Name = "lblTituloRecargo";
            lblTituloRecargo.Text = "Recargo:";
            lblTituloRecargo.Location = new Point(20, 75);
            lblTituloRecargo.AutoSize = true;

            lblRecargo.Name = "lblRecargo";
            lblRecargo.Text = "RD$ 0.00";
            lblRecargo.Location = new Point(180, 75);
            lblRecargo.AutoSize = true;

            lblTotal.Name = "lblTotal";
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";
            lblTotal.Location = new Point(20, 105);
            lblTotal.AutoSize = true;
            lblTotal.ForeColor =
                Color.FromArgb(130, 30, 40);

            lblTotal.Font = new System.Drawing.Font(
                "Segoe UI", 15F, FontStyle.Bold);

            pnlResumen.Controls.Add(lblTituloSubtotal);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTituloDescuento);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblTituloRecargo);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);


            pnlBotones.Name = "pnlBotones";
            pnlBotones.Location = new Point(15, 585);
            pnlBotones.Size = new Size(770, 50);
            pnlBotones.BackColor =
                Color.FromArgb(235, 225, 216);

            btnCalcular.Name = "btnCalcular";
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(15, 7);
            btnCalcular.Size = new Size(235, 36);
            btnCalcular.BackColor =
                Color.FromArgb(130, 30, 40);
            btnCalcular.ForeColor = Color.White;
            btnCalcular.FlatStyle = FlatStyle.Flat;

            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(267, 7);
            btnLimpiar.Size = new Size(235, 36);

            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(519, 7);
            btnSalir.Size = new Size(235, 36);

            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);


            Controls.Add(pnlEncabezado);
            Controls.Add(grpCliente);
            Controls.Add(grpTamano);
            Controls.Add(grpExtras);
            Controls.Add(grpEntrega);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);

            ResumeLayout(false);
        }
    }
}
