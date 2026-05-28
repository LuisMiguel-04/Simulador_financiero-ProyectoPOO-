namespace ProyectoMetaCapital.Formularios
{
	partial class FrmDashboard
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSlider = new Panel();
            pnlCuenta = new Panel();
            btnIngresoCuenta = new Button();
            btnInformeCuenta = new Button();
            btnMovimientos = new Button();
            btnTransacciones = new Button();
            btnUsuarios = new Button();
            pnlCliente = new Panel();
            btnIngresoClientes = new Button();
            btnInformeClientes = new Button();
            label2 = new Label();
            btnClientes = new Button();
            label1 = new Label();
            btnReportes = new Button();
            btnInversiones = new Button();
            btnCuentas = new Button();
            btnDash = new Button();
            btnCerrarSesion = new Button();
            pnlContenido = new Panel();
            label4 = new Label();
            dvgTransacciones = new DataGridView();
            Cuenta = new DataGridViewTextBoxColumn();
            Titular = new DataGridViewTextBoxColumn();
            Tipo = new DataGridViewTextBoxColumn();
            Monto = new DataGridViewTextBoxColumn();
            panel4 = new Panel();
            lblValorPanel4 = new Label();
            lblTituloPanel4 = new Label();
            panel3 = new Panel();
            lblValorPanel3 = new Label();
            lblTituloPanel3 = new Label();
            panel2 = new Panel();
            lblValorPanel2 = new Label();
            lblTituloPanel2 = new Label();
            panel1 = new Panel();
            lblValorPanel1 = new Label();
            lblTituloPanel1 = new Label();
            label3 = new Label();
            pnlSlider.SuspendLayout();
            pnlCuenta.SuspendLayout();
            pnlCliente.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgTransacciones).BeginInit();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSlider
            // 
            pnlSlider.BackColor = Color.FromArgb(13, 27, 46);
            pnlSlider.Controls.Add(pnlCuenta);
            pnlSlider.Controls.Add(btnMovimientos);
            pnlSlider.Controls.Add(btnTransacciones);
            pnlSlider.Controls.Add(btnUsuarios);
            pnlSlider.Controls.Add(pnlCliente);
            pnlSlider.Controls.Add(label2);
            pnlSlider.Controls.Add(btnClientes);
            pnlSlider.Controls.Add(label1);
            pnlSlider.Controls.Add(btnReportes);
            pnlSlider.Controls.Add(btnInversiones);
            pnlSlider.Controls.Add(btnCuentas);
            pnlSlider.Controls.Add(btnDash);
            pnlSlider.Controls.Add(btnCerrarSesion);
            pnlSlider.Dock = DockStyle.Left;
            pnlSlider.ForeColor = SystemColors.ControlDark;
            pnlSlider.Location = new Point(0, 0);
            pnlSlider.Name = "pnlSlider";
            pnlSlider.Size = new Size(210, 734);
            pnlSlider.TabIndex = 0;
            pnlSlider.Paint += pnlSlider_Paint;
            // 
            // pnlCuenta
            // 
            pnlCuenta.Controls.Add(btnIngresoCuenta);
            pnlCuenta.Controls.Add(btnInformeCuenta);
            pnlCuenta.Location = new Point(5, 295);
            pnlCuenta.Name = "pnlCuenta";
            pnlCuenta.Size = new Size(200, 74);
            pnlCuenta.TabIndex = 16;
            pnlCuenta.Paint += pnlCuenta_Paint;
            // 
            // btnIngresoCuenta
            // 
            btnIngresoCuenta.BackColor = Color.Transparent;
            btnIngresoCuenta.Cursor = Cursors.Hand;
            btnIngresoCuenta.FlatAppearance.BorderSize = 0;
            btnIngresoCuenta.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnIngresoCuenta.FlatStyle = FlatStyle.Flat;
            btnIngresoCuenta.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIngresoCuenta.ForeColor = Color.LightSteelBlue;
            btnIngresoCuenta.Location = new Point(6, 41);
            btnIngresoCuenta.Name = "btnIngresoCuenta";
            btnIngresoCuenta.Size = new Size(194, 32);
            btnIngresoCuenta.TabIndex = 3;
            btnIngresoCuenta.Text = "➕  Ingreso Cuentas";
            btnIngresoCuenta.TextAlign = ContentAlignment.MiddleLeft;
            btnIngresoCuenta.UseVisualStyleBackColor = false;
            btnIngresoCuenta.Click += btnIngresoCuenta_Click;
            // 
            // btnInformeCuenta
            // 
            btnInformeCuenta.BackColor = Color.Transparent;
            btnInformeCuenta.Cursor = Cursors.Hand;
            btnInformeCuenta.FlatAppearance.BorderSize = 0;
            btnInformeCuenta.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnInformeCuenta.FlatStyle = FlatStyle.Flat;
            btnInformeCuenta.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInformeCuenta.ForeColor = Color.LightSteelBlue;
            btnInformeCuenta.Location = new Point(6, 3);
            btnInformeCuenta.Name = "btnInformeCuenta";
            btnInformeCuenta.Size = new Size(194, 32);
            btnInformeCuenta.TabIndex = 2;
            btnInformeCuenta.Text = "📊  Informe Cuentas";
            btnInformeCuenta.TextAlign = ContentAlignment.MiddleLeft;
            btnInformeCuenta.UseVisualStyleBackColor = false;
            btnInformeCuenta.Click += btnInformeCuenta_Click;
            // 
            // btnMovimientos
            // 
            btnMovimientos.BackColor = Color.Transparent;
            btnMovimientos.Cursor = Cursors.Hand;
            btnMovimientos.FlatAppearance.BorderSize = 0;
            btnMovimientos.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnMovimientos.FlatStyle = FlatStyle.Flat;
            btnMovimientos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMovimientos.ForeColor = Color.LightSteelBlue;
            btnMovimientos.Location = new Point(10, 414);
            btnMovimientos.Name = "btnMovimientos";
            btnMovimientos.Size = new Size(194, 32);
            btnMovimientos.TabIndex = 15;
            btnMovimientos.Text = "↔  Movimientos";
            btnMovimientos.TextAlign = ContentAlignment.MiddleLeft;
            btnMovimientos.UseVisualStyleBackColor = false;
            btnMovimientos.Click += btnMovimientos_Click;
            // 
            // btnTransacciones
            // 
            btnTransacciones.BackColor = Color.Transparent;
            btnTransacciones.Cursor = Cursors.Hand;
            btnTransacciones.FlatAppearance.BorderSize = 0;
            btnTransacciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnTransacciones.FlatStyle = FlatStyle.Flat;
            btnTransacciones.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTransacciones.ForeColor = Color.LightSteelBlue;
            btnTransacciones.Location = new Point(11, 376);
            btnTransacciones.Name = "btnTransacciones";
            btnTransacciones.Size = new Size(194, 32);
            btnTransacciones.TabIndex = 14;
            btnTransacciones.Text = "💳  Transacciones";
            btnTransacciones.TextAlign = ContentAlignment.MiddleLeft;
            btnTransacciones.UseVisualStyleBackColor = false;
            btnTransacciones.Click += btnTransacciones_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.BackColor = Color.Transparent;
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsuarios.ForeColor = Color.LightSteelBlue;
            btnUsuarios.Location = new Point(10, 528);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(194, 32);
            btnUsuarios.TabIndex = 13;
            btnUsuarios.Text = "🔑  Usuarios";
            btnUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuarios.UseVisualStyleBackColor = false;
            btnUsuarios.Click += btnUsuarios_Click_1;
            // 
            // pnlCliente
            // 
            pnlCliente.Controls.Add(btnIngresoClientes);
            pnlCliente.Controls.Add(btnInformeClientes);
            pnlCliente.Location = new Point(4, 178);
            pnlCliente.Name = "pnlCliente";
            pnlCliente.Size = new Size(200, 74);
            pnlCliente.TabIndex = 12;
            // 
            // btnIngresoClientes
            // 
            btnIngresoClientes.BackColor = Color.Transparent;
            btnIngresoClientes.Cursor = Cursors.Hand;
            btnIngresoClientes.FlatAppearance.BorderSize = 0;
            btnIngresoClientes.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnIngresoClientes.FlatStyle = FlatStyle.Flat;
            btnIngresoClientes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIngresoClientes.ForeColor = Color.LightSteelBlue;
            btnIngresoClientes.Location = new Point(6, 41);
            btnIngresoClientes.Name = "btnIngresoClientes";
            btnIngresoClientes.Size = new Size(194, 32);
            btnIngresoClientes.TabIndex = 3;
            btnIngresoClientes.Text = "👤  Ingreso Clientes";
            btnIngresoClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnIngresoClientes.UseVisualStyleBackColor = false;
            btnIngresoClientes.Click += btnIngresoClientes_Click;
            // 
            // btnInformeClientes
            // 
            btnInformeClientes.BackColor = Color.Transparent;
            btnInformeClientes.Cursor = Cursors.Hand;
            btnInformeClientes.FlatAppearance.BorderSize = 0;
            btnInformeClientes.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnInformeClientes.FlatStyle = FlatStyle.Flat;
            btnInformeClientes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInformeClientes.ForeColor = Color.LightSteelBlue;
            btnInformeClientes.Location = new Point(6, 3);
            btnInformeClientes.Name = "btnInformeClientes";
            btnInformeClientes.Size = new Size(194, 32);
            btnInformeClientes.TabIndex = 2;
            btnInformeClientes.Text = "📋  Informe Clientes";
            btnInformeClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnInformeClientes.UseVisualStyleBackColor = false;
            btnInformeClientes.Click += btnInformeClientes_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.LightSteelBlue;
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(97, 17);
            label2.TabIndex = 6;
            label2.Text = "Slimulador v1.0";
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.Transparent;
            btnClientes.Cursor = Cursors.Hand;
            btnClientes.FlatAppearance.BorderSize = 0;
            btnClientes.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClientes.ForeColor = Color.LightSteelBlue;
            btnClientes.Location = new Point(10, 141);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(194, 32);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "👥  Clientes";
            btnClientes.TextAlign = ContentAlignment.MiddleLeft;
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(10, 22);
            label1.Name = "label1";
            label1.Size = new Size(114, 25);
            label1.TabIndex = 5;
            label1.Text = "MetaCapital";
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.Transparent;
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = Color.LightSteelBlue;
            btnReportes.Location = new Point(10, 490);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(194, 32);
            btnReportes.TabIndex = 4;
            btnReportes.Text = "📑  Reportes";
            btnReportes.TextAlign = ContentAlignment.MiddleLeft;
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnInversiones
            // 
            btnInversiones.BackColor = Color.Transparent;
            btnInversiones.Cursor = Cursors.Hand;
            btnInversiones.FlatAppearance.BorderSize = 0;
            btnInversiones.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnInversiones.FlatStyle = FlatStyle.Flat;
            btnInversiones.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInversiones.ForeColor = Color.LightSteelBlue;
            btnInversiones.Location = new Point(10, 452);
            btnInversiones.Name = "btnInversiones";
            btnInversiones.Size = new Size(194, 32);
            btnInversiones.TabIndex = 3;
            btnInversiones.Text = "📈  Inversiones";
            btnInversiones.TextAlign = ContentAlignment.MiddleLeft;
            btnInversiones.UseVisualStyleBackColor = false;
            btnInversiones.Click += btnInversiones_Click;
            // 
            // btnCuentas
            // 
            btnCuentas.BackColor = Color.Transparent;
            btnCuentas.Cursor = Cursors.Hand;
            btnCuentas.FlatAppearance.BorderSize = 0;
            btnCuentas.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnCuentas.FlatStyle = FlatStyle.Flat;
            btnCuentas.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCuentas.ForeColor = Color.LightSteelBlue;
            btnCuentas.Location = new Point(10, 257);
            btnCuentas.Name = "btnCuentas";
            btnCuentas.Size = new Size(194, 32);
            btnCuentas.TabIndex = 2;
            btnCuentas.Text = "🏦  Cuentas";
            btnCuentas.TextAlign = ContentAlignment.MiddleLeft;
            btnCuentas.UseVisualStyleBackColor = false;
            btnCuentas.Click += btnCuentas_Click;
            // 
            // btnDash
            // 
            btnDash.BackColor = Color.Transparent;
            btnDash.Cursor = Cursors.Hand;
            btnDash.FlatAppearance.BorderSize = 0;
            btnDash.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 58, 107);
            btnDash.FlatStyle = FlatStyle.Flat;
            btnDash.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDash.ForeColor = Color.LightSteelBlue;
            btnDash.Location = new Point(10, 103);
            btnDash.Name = "btnDash";
            btnDash.Size = new Size(194, 32);
            btnDash.TabIndex = 0;
            btnDash.Text = "⊞  Dashboard";
            btnDash.TextAlign = ContentAlignment.MiddleLeft;
            btnDash.UseVisualStyleBackColor = false;
            btnDash.Click += btnDash_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.Transparent;
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 30, 30);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCerrarSesion.ForeColor = Color.IndianRed;
            btnCerrarSesion.Location = new Point(10, 690);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(194, 32);
            btnCerrarSesion.TabIndex = 99;
            btnCerrarSesion.Text = "⏻  Cerrar Sesión";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(19, 34, 56);
            pnlContenido.Controls.Add(label4);
            pnlContenido.Controls.Add(dvgTransacciones);
            pnlContenido.Controls.Add(panel4);
            pnlContenido.Controls.Add(panel3);
            pnlContenido.Controls.Add(panel2);
            pnlContenido.Controls.Add(panel1);
            pnlContenido.Controls.Add(label3);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(210, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 20, 20);
            pnlContenido.Size = new Size(874, 734);
            pnlContenido.TabIndex = 1;
            pnlContenido.Paint += pnlContenido_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.LightSteelBlue;
            label4.Location = new Point(40, 63);
            label4.Name = "label4";
            label4.Size = new Size(135, 17);
            label4.TabIndex = 7;
            label4.Text = "Resumen del sistema ";
            // 
            // dvgTransacciones
            // 
            dvgTransacciones.AllowUserToAddRows = false;
            dvgTransacciones.BackgroundColor = Color.FromArgb(19, 34, 56);
            dvgTransacciones.BorderStyle = BorderStyle.None;
            dvgTransacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgTransacciones.Columns.AddRange(new DataGridViewColumn[] { Cuenta, Titular, Tipo, Monto });
            dvgTransacciones.EnableHeadersVisualStyles = false;
            dvgTransacciones.GridColor = Color.FromArgb(26, 46, 68);
            dvgTransacciones.Location = new Point(40, 230);
            dvgTransacciones.Name = "dvgTransacciones";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(27, 58, 107);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dvgTransacciones.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dvgTransacciones.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(27, 58, 107);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.Blue;
            dvgTransacciones.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dvgTransacciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgTransacciones.Size = new Size(813, 430);
            dvgTransacciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dvgTransacciones.TabIndex = 10;
            dvgTransacciones.CellContentClick += dvgTransacciones_CellContentClick;
            // 
            // Cuenta
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 58, 107);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(28, 111, 212);
            Cuenta.DefaultCellStyle = dataGridViewCellStyle1;
            Cuenta.HeaderText = "Cuenta";
            Cuenta.Name = "Cuenta";
            Cuenta.Width = 150;
            // 
            // Titular
            // 
            Titular.HeaderText = "Titular";
            Titular.Name = "Titular";
            Titular.Width = 150;
            // 
            // Tipo
            // 
            Tipo.HeaderText = "Tipo";
            Tipo.Name = "Tipo";
            Tipo.Width = 150;
            // 
            // Monto
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.TopRight;
            Monto.DefaultCellStyle = dataGridViewCellStyle2;
            Monto.HeaderText = "Monto";
            Monto.Name = "Monto";
            Monto.Width = 332;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(lblValorPanel4);
            panel4.Controls.Add(lblTituloPanel4);
            panel4.Location = new Point(641, 123);
            panel4.Name = "panel4";
            panel4.Size = new Size(182, 80);
            panel4.TabIndex = 9;
            // 
            // lblValorPanel4
            // 
            lblValorPanel4.AutoSize = true;
            lblValorPanel4.ForeColor = Color.FromArgb(142, 68, 173);
            lblValorPanel4.Location = new Point(12, 31);
            lblValorPanel4.Name = "lblValorPanel4";
            lblValorPanel4.Size = new Size(19, 15);
            lblValorPanel4.TabIndex = 7;
            lblValorPanel4.Text = "$0";
            // 
            // lblTituloPanel4
            // 
            lblTituloPanel4.AutoSize = true;
            lblTituloPanel4.ForeColor = Color.LightSteelBlue;
            lblTituloPanel4.Location = new Point(12, 9);
            lblTituloPanel4.Name = "lblTituloPanel4";
            lblTituloPanel4.Size = new Size(62, 15);
            lblTituloPanel4.TabIndex = 6;
            lblTituloPanel4.Text = "SaldoTotal";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblValorPanel3);
            panel3.Controls.Add(lblTituloPanel3);
            panel3.Location = new Point(444, 123);
            panel3.Name = "panel3";
            panel3.Size = new Size(182, 80);
            panel3.TabIndex = 9;
            // 
            // lblValorPanel3
            // 
            lblValorPanel3.AutoSize = true;
            lblValorPanel3.ForeColor = Color.FromArgb(230, 126, 34);
            lblValorPanel3.Location = new Point(13, 31);
            lblValorPanel3.Name = "lblValorPanel3";
            lblValorPanel3.Size = new Size(13, 15);
            lblValorPanel3.TabIndex = 5;
            lblValorPanel3.Text = "0";
            // 
            // lblTituloPanel3
            // 
            lblTituloPanel3.AutoSize = true;
            lblTituloPanel3.ForeColor = Color.LightSteelBlue;
            lblTituloPanel3.Location = new Point(13, 9);
            lblTituloPanel3.Name = "lblTituloPanel3";
            lblTituloPanel3.Size = new Size(81, 15);
            lblTituloPanel3.TabIndex = 4;
            lblTituloPanel3.Text = "Transacciones";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblValorPanel2);
            panel2.Controls.Add(lblTituloPanel2);
            panel2.Location = new Point(242, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(182, 80);
            panel2.TabIndex = 9;
            // 
            // lblValorPanel2
            // 
            lblValorPanel2.AutoSize = true;
            lblValorPanel2.ForeColor = Color.FromArgb(39, 174, 96);
            lblValorPanel2.Location = new Point(12, 30);
            lblValorPanel2.Name = "lblValorPanel2";
            lblValorPanel2.Size = new Size(13, 15);
            lblValorPanel2.TabIndex = 3;
            lblValorPanel2.Text = "0";
            // 
            // lblTituloPanel2
            // 
            lblTituloPanel2.AutoSize = true;
            lblTituloPanel2.ForeColor = Color.LightSteelBlue;
            lblTituloPanel2.Location = new Point(12, 8);
            lblTituloPanel2.Name = "lblTituloPanel2";
            lblTituloPanel2.Size = new Size(50, 15);
            lblTituloPanel2.TabIndex = 2;
            lblTituloPanel2.Text = "Cuentas";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblValorPanel1);
            panel1.Controls.Add(lblTituloPanel1);
            panel1.Location = new Point(40, 123);
            panel1.Name = "panel1";
            panel1.Size = new Size(182, 80);
            panel1.TabIndex = 8;
            // 
            // lblValorPanel1
            // 
            lblValorPanel1.AutoSize = true;
            lblValorPanel1.ForeColor = Color.FromArgb(28, 111, 212);
            lblValorPanel1.Location = new Point(8, 30);
            lblValorPanel1.Name = "lblValorPanel1";
            lblValorPanel1.Size = new Size(13, 15);
            lblValorPanel1.TabIndex = 1;
            lblValorPanel1.Text = "0";
            // 
            // lblTituloPanel1
            // 
            lblTituloPanel1.AutoSize = true;
            lblTituloPanel1.ForeColor = Color.LightSteelBlue;
            lblTituloPanel1.Location = new Point(8, 8);
            lblTituloPanel1.Name = "lblTituloPanel1";
            lblTituloPanel1.Size = new Size(49, 15);
            lblTituloPanel1.TabIndex = 0;
            lblTituloPanel1.Text = "Clientes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(40, 22);
            label3.Name = "label3";
            label3.Size = new Size(173, 25);
            label3.TabIndex = 7;
            label3.Text = "Dashboard general";
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 734);
            Controls.Add(pnlContenido);
            Controls.Add(pnlSlider);
            Name = "FrmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MetaCapital";
            Load += FrmDashboard_Load;
            pnlSlider.ResumeLayout(false);
            pnlSlider.PerformLayout();
            pnlCuenta.ResumeLayout(false);
            pnlCliente.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgTransacciones).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSlider;
		private Button btnDash;
		private Panel pnlContenido;
		private Button btnReportes;
		private Button btnInversiones;
		private Button btnCuentas;
		private Button btnClientes;
		private Label label2;
		private Label label1;
		private Panel panel1;
		private Label label4;
		private Label label3;
		private DataGridView dvgTransacciones;
		private Panel panel4;
		private Panel panel3;
		private Panel panel2;
		private DataGridViewTextBoxColumn Cuenta;
		private DataGridViewTextBoxColumn Titular;
		private DataGridViewTextBoxColumn Tipo;
		private DataGridViewTextBoxColumn Monto;
		private Label lblValorPanel2;
		private Label lblTituloPanel2;
		private Label lblValorPanel1;
		private Label lblTituloPanel1;
		private Label lblValorPanel4;
		private Label lblTituloPanel4;
		private Label lblValorPanel3;
		private Label lblTituloPanel3;
        private Panel pnlCliente;
        private Button btnIngresoClientes;
        private Button btnInformeClientes;
		private Button btnTransacciones;
		private Button btnUsuarios;
		private Button btnMovimientos;
        private Panel pnlCuenta;
        private Button btnIngresoCuenta;
        private Button btnInformeCuenta;
        private Button btnCerrarSesion;
    }
}