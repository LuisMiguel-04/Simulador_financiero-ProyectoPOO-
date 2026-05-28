namespace ProyectoMetaCapital.Formularios
{
	partial class FrmCuentaDetalle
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
			btnGuardar = new Button();
			grpDatosCuenta = new GroupBox();
			label8 = new Label();
			label7 = new Label();
			txtCuenta = new TextBox();
			label4 = new Label();
			label2 = new Label();
			cmbCliente = new ComboBox();
			btnCancelar = new Button();
			lblTitulo = new Label();
			cmbTipoCuenta = new ComboBox();
			txtTasa = new TextBox();
			txtSaldo = new TextBox();
			label11 = new Label();
			label10 = new Label();
			lblTasa = new Label();
			groupBox1 = new GroupBox();
			chkActiva = new CheckBox();
			cmbMercado = new ComboBox();
			txtActivos = new TextBox();
			txtLimiteSobregiro = new TextBox();
			lblActivos = new Label();
			lblMercado = new Label();
			lblLimiteSobregiro = new Label();
			grpDatosCuenta.SuspendLayout();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// btnGuardar
			// 
			btnGuardar.BackColor = Color.FromArgb(28, 111, 212);
			btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnGuardar.FlatAppearance.BorderSize = 0;
			btnGuardar.FlatStyle = FlatStyle.Flat;
			btnGuardar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnGuardar.ForeColor = Color.White;
			btnGuardar.Location = new Point(709, 440);
			btnGuardar.Name = "btnGuardar";
			btnGuardar.Size = new Size(121, 33);
			btnGuardar.TabIndex = 33;
			btnGuardar.Text = "Guardar";
			btnGuardar.UseVisualStyleBackColor = false;
			btnGuardar.Click += btnGuardar_Click;
			// 
			// grpDatosCuenta
			// 
			grpDatosCuenta.Controls.Add(label8);
			grpDatosCuenta.Controls.Add(label7);
			grpDatosCuenta.Controls.Add(txtCuenta);
			grpDatosCuenta.Controls.Add(label4);
			grpDatosCuenta.Controls.Add(label2);
			grpDatosCuenta.Controls.Add(cmbCliente);
			grpDatosCuenta.ForeColor = SystemColors.InactiveCaption;
			grpDatosCuenta.Location = new Point(122, 126);
			grpDatosCuenta.Name = "grpDatosCuenta";
			grpDatosCuenta.Size = new Size(707, 100);
			grpDatosCuenta.TabIndex = 34;
			grpDatosCuenta.TabStop = false;
			grpDatosCuenta.Text = "Datos Cuenta";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label8.ForeColor = SystemColors.InactiveCaption;
			label8.Location = new Point(178, 28);
			label8.Name = "label8";
			label8.Size = new Size(49, 15);
			label8.TabIndex = 16;
			label8.Text = "Cliente*";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label7.ForeColor = SystemColors.InactiveCaption;
			label7.Location = new Point(505, 28);
			label7.Name = "label7";
			label7.Size = new Size(92, 15);
			label7.TabIndex = 15;
			label7.Text = "Tipo de Cuenta*";
			// 
			// txtCuenta
			// 
			txtCuenta.BackColor = Color.White;
			txtCuenta.BorderStyle = BorderStyle.None;
			txtCuenta.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCuenta.ForeColor = Color.Silver;
			txtCuenta.Location = new Point(17, 47);
			txtCuenta.Name = "txtCuenta";
			txtCuenta.Size = new Size(158, 32);
			txtCuenta.TabIndex = 7;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(312, 48);
			label4.Name = "label4";
			label4.Size = new Size(0, 15);
			label4.TabIndex = 5;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(17, 28);
			label2.Name = "label2";
			label2.Size = new Size(94, 15);
			label2.TabIndex = 2;
			label2.Text = "N° Cuenta(auto)";
			// 
			// cmbCliente
			// 
			cmbCliente.FormattingEnabled = true;
			cmbCliente.Location = new Point(183, 48);
			cmbCliente.Name = "cmbCliente";
			cmbCliente.Size = new Size(302, 23);
			cmbCliente.TabIndex = 2;
			cmbCliente.Text = "Seleccione el cliente...";
			// 
			// btnCancelar
			// 
			btnCancelar.BackColor = Color.FromArgb(28, 111, 212);
			btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnCancelar.FlatAppearance.BorderSize = 0;
			btnCancelar.FlatStyle = FlatStyle.Flat;
			btnCancelar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCancelar.ForeColor = Color.White;
			btnCancelar.Location = new Point(562, 440);
			btnCancelar.Name = "btnCancelar";
			btnCancelar.Size = new Size(121, 33);
			btnCancelar.TabIndex = 32;
			btnCancelar.Text = "Cancelar";
			btnCancelar.UseVisualStyleBackColor = false;
			btnCancelar.Click += btnCancelar_Click;
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = SystemColors.InactiveCaption;
			lblTitulo.Location = new Point(273, 56);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(0, 32);
			lblTitulo.TabIndex = 35;
			// 
			// cmbTipoCuenta
			// 
			cmbTipoCuenta.FormattingEnabled = true;
			cmbTipoCuenta.Location = new Point(627, 174);
			cmbTipoCuenta.Name = "cmbTipoCuenta";
			cmbTipoCuenta.Size = new Size(181, 23);
			cmbTipoCuenta.TabIndex = 17;
			cmbTipoCuenta.SelectedIndexChanged += cmbTipoCuenta_SelectedIndexChanged;
			// 
			// txtTasa
			// 
			txtTasa.BackColor = Color.FromArgb(64, 64, 64);
			txtTasa.BorderStyle = BorderStyle.None;
			txtTasa.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtTasa.ForeColor = Color.Silver;
			txtTasa.Location = new Point(356, 47);
			txtTasa.Name = "txtTasa";
			txtTasa.Size = new Size(329, 32);
			txtTasa.TabIndex = 9;
			// 
			// txtSaldo
			// 
			txtSaldo.BackColor = Color.FromArgb(64, 64, 64);
			txtSaldo.BorderStyle = BorderStyle.None;
			txtSaldo.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtSaldo.ForeColor = Color.Silver;
			txtSaldo.Location = new Point(17, 49);
			txtSaldo.Name = "txtSaldo";
			txtSaldo.Size = new Size(323, 32);
			txtSaldo.TabIndex = 10;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label11.ForeColor = SystemColors.InactiveCaption;
			label11.Location = new Point(17, 29);
			label11.Name = "label11";
			label11.Size = new Size(87, 15);
			label11.TabIndex = 2;
			label11.Text = "Saldo Inicial ($)";
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label10.ForeColor = SystemColors.InactiveCaption;
			label10.Location = new Point(312, 49);
			label10.Name = "label10";
			label10.Size = new Size(0, 15);
			label10.TabIndex = 5;
			// 
			// lblTasa
			// 
			lblTasa.AutoSize = true;
			lblTasa.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTasa.ForeColor = SystemColors.InactiveCaption;
			lblTasa.Location = new Point(356, 29);
			lblTasa.Name = "lblTasa";
			lblTasa.Size = new Size(139, 15);
			lblTasa.TabIndex = 15;
			lblTasa.Text = "Tasa de Interes anual (%) ";
			lblTasa.Click += label9_Click;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(chkActiva);
			groupBox1.Controls.Add(cmbMercado);
			groupBox1.Controls.Add(txtActivos);
			groupBox1.Controls.Add(txtLimiteSobregiro);
			groupBox1.Controls.Add(lblActivos);
			groupBox1.Controls.Add(lblMercado);
			groupBox1.Controls.Add(lblLimiteSobregiro);
			groupBox1.Controls.Add(lblTasa);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(txtSaldo);
			groupBox1.Controls.Add(txtTasa);
			groupBox1.ForeColor = SystemColors.HotTrack;
			groupBox1.Location = new Point(122, 232);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(707, 202);
			groupBox1.TabIndex = 35;
			groupBox1.TabStop = false;
			groupBox1.Text = "Parámetros";
			groupBox1.Enter += groupBox1_Enter;
			// 
			// chkActiva
			// 
			chkActiva.AutoSize = true;
			chkActiva.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkActiva.ForeColor = SystemColors.InactiveCaption;
			chkActiva.Location = new Point(562, 160);
			chkActiva.Name = "chkActiva";
			chkActiva.Size = new Size(72, 25);
			chkActiva.TabIndex = 36;
			chkActiva.Text = "Activo";
			chkActiva.UseVisualStyleBackColor = true;
			// 
			// cmbMercado
			// 
			cmbMercado.FormattingEnabled = true;
			cmbMercado.Items.AddRange(new object[] { "AGRESIVO", "MODERADO", "CONSERVADOR" });
			cmbMercado.Location = new Point(356, 110);
			cmbMercado.Name = "cmbMercado";
			cmbMercado.Size = new Size(329, 23);
			cmbMercado.TabIndex = 36;
			// 
			// txtActivos
			// 
			txtActivos.BackColor = Color.FromArgb(64, 64, 64);
			txtActivos.BorderStyle = BorderStyle.None;
			txtActivos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtActivos.ForeColor = Color.Silver;
			txtActivos.Location = new Point(192, 160);
			txtActivos.Name = "txtActivos";
			txtActivos.Size = new Size(329, 32);
			txtActivos.TabIndex = 21;
			// 
			// txtLimiteSobregiro
			// 
			txtLimiteSobregiro.BackColor = Color.FromArgb(64, 64, 64);
			txtLimiteSobregiro.BorderStyle = BorderStyle.None;
			txtLimiteSobregiro.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtLimiteSobregiro.ForeColor = Color.Silver;
			txtLimiteSobregiro.Location = new Point(17, 110);
			txtLimiteSobregiro.Name = "txtLimiteSobregiro";
			txtLimiteSobregiro.Size = new Size(323, 32);
			txtLimiteSobregiro.TabIndex = 19;
			// 
			// lblActivos
			// 
			lblActivos.AutoSize = true;
			lblActivos.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblActivos.ForeColor = SystemColors.InactiveCaption;
			lblActivos.Location = new Point(326, 142);
			lblActivos.Name = "lblActivos";
			lblActivos.Size = new Size(46, 15);
			lblActivos.TabIndex = 18;
			lblActivos.Text = "Activos";
			// 
			// lblMercado
			// 
			lblMercado.AutoSize = true;
			lblMercado.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMercado.ForeColor = SystemColors.InactiveCaption;
			lblMercado.Location = new Point(356, 92);
			lblMercado.Name = "lblMercado";
			lblMercado.Size = new Size(54, 15);
			lblMercado.TabIndex = 17;
			lblMercado.Text = "Mercado";
			// 
			// lblLimiteSobregiro
			// 
			lblLimiteSobregiro.AutoSize = true;
			lblLimiteSobregiro.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblLimiteSobregiro.ForeColor = SystemColors.InactiveCaption;
			lblLimiteSobregiro.Location = new Point(17, 92);
			lblLimiteSobregiro.Name = "lblLimiteSobregiro";
			lblLimiteSobregiro.Size = new Size(95, 15);
			lblLimiteSobregiro.TabIndex = 16;
			lblLimiteSobregiro.Text = "Limite SobreGiro";
			// 
			// FrmCuentaDetalle
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(952, 515);
			Controls.Add(groupBox1);
			Controls.Add(cmbTipoCuenta);
			Controls.Add(lblTitulo);
			Controls.Add(btnGuardar);
			Controls.Add(grpDatosCuenta);
			Controls.Add(btnCancelar);
			Margin = new Padding(3, 2, 3, 2);
			Name = "FrmCuentaDetalle";
			Text = "FrmCuentaDetalle";
			Load += FrmCuentaDetalle_Load;
			grpDatosCuenta.ResumeLayout(false);
			grpDatosCuenta.PerformLayout();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button btnGuardar;
		private GroupBox grpDatosCuenta;
		private CheckBox chkActivo;
		private Label label8;
		private Label label7;
		private ComboBox cmbCliente;
		private TextBox txtTelefono;
		private Label label6;
		private TextBox txtEmail;
		private ComboBox cmbPerfil;
		private Label label5;
		private TextBox txtApellidos;
		private TextBox txtCuenta;
		private Label label4;
		private Label label2;
		private Label label3;
		private Button btnCancelar;
		private Label lblTitulo;
		private ComboBox cmbTipoCuenta;
		private TextBox txtTasa;
		private TextBox txtSaldo;
		private Label label11;
		private Label label10;
		private Label lblTasa;
		private GroupBox groupBox1;
		private Label lblMercado;
		private Label lblLimiteSobregiro;
		private Label lblActivos;
		private TextBox txtActivos;
		private TextBox txtLimiteSobregiro;
		private ComboBox cmbMercado;
		private CheckBox chkActiva;
	}
}