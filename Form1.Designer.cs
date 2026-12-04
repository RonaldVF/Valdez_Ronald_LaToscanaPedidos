namespace LaToscanaPedidos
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
            pnlEncabezado = new Panel();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            grpTamano = new GroupBox();
            rbFamiliar = new RadioButton();
            rbMediana = new RadioButton();
            rbPersonal = new RadioButton();
            grpEntrega = new GroupBox();
            rbLocal = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLlevar = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            pnlResumen = new Panel();
            lblTotal = new Label();
            label7 = new Label();
            lblRecargo = new Label();
            lblSubtotal = new Label();
            label9 = new Label();
            label8 = new Label();
            lblDescuento = new Label();
            label6 = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpEntrega.SuspendLayout();
            grpExtras.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.DarkRed;
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(776, 100);
            pnlEncabezado.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(303, 66);
            label2.Name = "label2";
            label2.Size = new Size(148, 21);
            label2.TabIndex = 1;
            label2.Text = "Registro de pedidos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(186, 9);
            label1.Name = "label1";
            label1.Size = new Size(404, 47);
            label1.TabIndex = 0;
            label1.Text = "PIZZERIA LA TOSCANA";
            // 
            // grpCliente
            // 
            grpCliente.BackColor = SystemColors.Control;
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(label3);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.DarkRed;
            grpCliente.Location = new Point(12, 142);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(776, 126);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(522, 75);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(79, 23);
            nudCantidad.TabIndex = 6;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(37, 77);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 5;
            label5.Text = "Telefono:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(452, 77);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 4;
            label4.Text = "Cantidad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(37, 30);
            label3.Name = "label3";
            label3.Size = new Size(108, 15);
            label3.TabIndex = 3;
            label3.Text = "Nombre completo:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(151, 69);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(258, 23);
            txtTelefono.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(151, 27);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(581, 23);
            txtNombre.TabIndex = 0;
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rbFamiliar);
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTamano.ForeColor = Color.DarkRed;
            grpTamano.Location = new Point(12, 304);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(237, 123);
            grpTamano.TabIndex = 2;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño";
            // 
            // rbFamiliar
            // 
            rbFamiliar.AutoSize = true;
            rbFamiliar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbFamiliar.ForeColor = Color.Black;
            rbFamiliar.Location = new Point(25, 95);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Size = new Size(67, 19);
            rbFamiliar.TabIndex = 5;
            rbFamiliar.TabStop = true;
            rbFamiliar.Text = "Familiar";
            rbFamiliar.UseVisualStyleBackColor = true;
            rbFamiliar.CheckedChanged += CambioTamano_CheckedChanged;
            // 
            // rbMediana
            // 
            rbMediana.AutoSize = true;
            rbMediana.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbMediana.ForeColor = Color.Black;
            rbMediana.Location = new Point(25, 60);
            rbMediana.Name = "rbMediana";
            rbMediana.Size = new Size(71, 19);
            rbMediana.TabIndex = 4;
            rbMediana.TabStop = true;
            rbMediana.Text = "Mediana";
            rbMediana.UseVisualStyleBackColor = true;
            rbMediana.CheckedChanged += CambioTamano_CheckedChanged;
            // 
            // rbPersonal
            // 
            rbPersonal.AutoSize = true;
            rbPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbPersonal.ForeColor = Color.Black;
            rbPersonal.Location = new Point(25, 25);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Size = new Size(70, 19);
            rbPersonal.TabIndex = 3;
            rbPersonal.TabStop = true;
            rbPersonal.Text = "Personal";
            rbPersonal.UseVisualStyleBackColor = true;
            rbPersonal.CheckedChanged += CambioTamano_CheckedChanged;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rbLocal);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpEntrega.ForeColor = Color.DarkRed;
            grpEntrega.Location = new Point(551, 304);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(237, 123);
            grpEntrega.TabIndex = 3;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rbLocal
            // 
            rbLocal.AutoSize = true;
            rbLocal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbLocal.ForeColor = Color.Black;
            rbLocal.Location = new Point(25, 95);
            rbLocal.Name = "rbLocal";
            rbLocal.Size = new Size(78, 19);
            rbLocal.TabIndex = 5;
            rbLocal.TabStop = true;
            rbLocal.Text = "En el local";
            rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbDomicilio.ForeColor = Color.Black;
            rbDomicilio.Location = new Point(25, 60);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(86, 19);
            rbDomicilio.TabIndex = 4;
            rbDomicilio.TabStop = true;
            rbDomicilio.Text = "A domicilio";
            rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            rbLlevar.AutoSize = true;
            rbLlevar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbLlevar.ForeColor = Color.Black;
            rbLlevar.Location = new Point(25, 25);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Size = new Size(79, 19);
            rbLlevar.TabIndex = 3;
            rbLlevar.TabStop = true;
            rbLlevar.Text = "Para llevar";
            rbLlevar.UseVisualStyleBackColor = true;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Enabled = false;
            grpExtras.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpExtras.ForeColor = Color.DarkRed;
            grpExtras.Location = new Point(285, 304);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(237, 123);
            grpExtras.TabIndex = 4;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkVegetales.ForeColor = Color.Black;
            chkVegetales.Location = new Point(30, 95);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(75, 19);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkPepperoni.ForeColor = Color.Black;
            chkPepperoni.Location = new Point(30, 61);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(80, 19);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkQueso.ForeColor = Color.Black;
            chkQueso.Location = new Point(30, 25);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(88, 19);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(250, 231, 228);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(label9);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(label6);
            pnlResumen.Location = new Point(12, 455);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(776, 128);
            pnlResumen.TabIndex = 5;
            pnlResumen.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.DarkRed;
            lblTotal.Location = new Point(211, 95);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(102, 30);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "RD$ 0.00";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkRed;
            label7.Location = new Point(25, 95);
            label7.Name = "label7";
            label7.Size = new Size(180, 30);
            label7.TabIndex = 6;
            label7.Text = "TOTAL A PAGAR:";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(151, 70);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(52, 15);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(151, 9);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(52, 15);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(25, 70);
            label9.Name = "label9";
            label9.Size = new Size(53, 15);
            label9.TabIndex = 3;
            label9.Text = "Recargo:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(25, 39);
            label8.Name = "label8";
            label8.Size = new Size(66, 15);
            label8.TabIndex = 2;
            label8.Text = "Descuento:";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(151, 39);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(52, 15);
            lblDescuento.TabIndex = 1;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 9);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 0;
            label6.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(250, 231, 228);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 590);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(776, 56);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Silver;
            btnSalir.Location = new Point(539, 13);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(113, 36);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Silver;
            btnLimpiar.Location = new Point(348, 13);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(113, 36);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Silver;
            btnCalcular.Location = new Point(151, 13);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(113, 36);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 702);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpExtras);
            Controls.Add(grpEntrega);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "La Toscana - Pedidos";
            Load += Form1_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label label2;
        private Label label1;
        private GroupBox grpCliente;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private GroupBox grpTamano;
        private NumericUpDown nudCantidad;
        private RadioButton rbFamiliar;
        private RadioButton rbMediana;
        private RadioButton rbPersonal;
        private GroupBox grpEntrega;
        private RadioButton rbLocal;
        private RadioButton rbDomicilio;
        private RadioButton rbLlevar;
        private GroupBox grpExtras;
        private CheckBox chkVegetales;
        private CheckBox chkPepperoni;
        private CheckBox chkQueso;
        private Panel pnlResumen;
        private Label lblRecargo;
        private Label lblSubtotal;
        private Label label9;
        private Label label8;
        private Label lblDescuento;
        private Label label6;
        private Label lblTotal;
        private Label label7;
        private Panel pnlBotones;
        private Button btnCalcular;
        private Button btnSalir;
        private Button btnLimpiar;
    }
}
