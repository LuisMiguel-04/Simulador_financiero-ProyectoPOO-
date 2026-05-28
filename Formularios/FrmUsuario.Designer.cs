namespace ProyectoMetaCapital.Formularios
{
	partial class FrmUsuario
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
			panel1 = new Panel();
			btnListado = new Button();
			label1 = new Label();
			lblMovimientos = new Label();
			pnlDatos = new Panel();
			txtNombreUsuario = new TextBox();
			chkActivo = new CheckBox();
			cmbRol = new ComboBox();
			label8 = new Label();
			label7 = new Label();
			txtConfirmarContra = new TextBox();
			label6 = new Label();
			txtContra = new TextBox();
			label5 = new Label();
			txtCorreo = new TextBox();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label9 = new Label();
			panel2 = new Panel();
			label10 = new Label();
			label11 = new Label();
			cmbCliente = new ComboBox();
			panel3 = new Panel();
			lblInfoCliente = new Label();
			lblCliente = new Label();
			dgvInfoCliente = new DataGridView();
			EmailCliente = new DataGridViewTextBoxColumn();
			CuentasActivas = new DataGridViewTextBoxColumn();
			SaldoTotal = new DataGridViewTextBoxColumn();
			btnCancelar = new Button();
			btnGuardar = new Button();
			panel1.SuspendLayout();
			pnlDatos.SuspendLayout();
			panel2.SuspendLayout();
			panel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvInfoCliente).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.Controls.Add(btnListado);
			panel1.Controls.Add(label1);
			panel1.Controls.Add(lblMovimientos);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(1305, 94);
			panel1.TabIndex = 0;
			// 
			// btnListado
			// 
			btnListado.BackColor = SystemColors.ControlDarkDark;
			btnListado.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnListado.FlatAppearance.BorderSize = 0;
			btnListado.FlatStyle = FlatStyle.Flat;
			btnListado.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnListado.ForeColor = Color.White;
			btnListado.Location = new Point(1059, 40);
			btnListado.Name = "btnListado";
			btnListado.Size = new Size(164, 33);
			btnListado.TabIndex = 17;
			btnListado.Text = "<--- Volver al listado";
			btnListado.UseVisualStyleBackColor = false;
			btnListado.Click += btnListado_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(33, 53);
			label1.Name = "label1";
			label1.Size = new Size(382, 20);
			label1.TabIndex = 9;
			label1.Text = "Complete los datos de acceso y el vinvulo con un cliente";
			// 
			// lblMovimientos
			// 
			lblMovimientos.AutoSize = true;
			lblMovimientos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMovimientos.ForeColor = Color.LightSkyBlue;
			lblMovimientos.Location = new Point(33, 21);
			lblMovimientos.Name = "lblMovimientos";
			lblMovimientos.Size = new Size(170, 32);
			lblMovimientos.TabIndex = 8;
			lblMovimientos.Text = "Nuevo usuario";
			// 
			// pnlDatos
			// 
			pnlDatos.Controls.Add(txtNombreUsuario);
			pnlDatos.Controls.Add(chkActivo);
			pnlDatos.Controls.Add(cmbRol);
			pnlDatos.Controls.Add(label8);
			pnlDatos.Controls.Add(label7);
			pnlDatos.Controls.Add(txtConfirmarContra);
			pnlDatos.Controls.Add(label6);
			pnlDatos.Controls.Add(txtContra);
			pnlDatos.Controls.Add(label5);
			pnlDatos.Controls.Add(txtCorreo);
			pnlDatos.Controls.Add(label4);
			pnlDatos.Controls.Add(label3);
			pnlDatos.Controls.Add(label2);
			pnlDatos.Dock = DockStyle.Left;
			pnlDatos.Location = new Point(0, 94);
			pnlDatos.Name = "pnlDatos";
			pnlDatos.Size = new Size(627, 499);
			pnlDatos.TabIndex = 1;
			// 
			// txtNombreUsuario
			// 
			txtNombreUsuario.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtNombreUsuario.ForeColor = SystemColors.InactiveCaption;
			txtNombreUsuario.Location = new Point(33, 114);
			txtNombreUsuario.Name = "txtNombreUsuario";
			txtNombreUsuario.Size = new Size(556, 35);
			txtNombreUsuario.TabIndex = 34;
			// 
			// chkActivo
			// 
			chkActivo.AutoSize = true;
			chkActivo.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkActivo.ForeColor = SystemColors.InactiveCaption;
			chkActivo.Location = new Point(374, 436);
			chkActivo.Name = "chkActivo";
			chkActivo.Size = new Size(151, 29);
			chkActivo.TabIndex = 33;
			chkActivo.Text = "Usuario activo";
			chkActivo.UseVisualStyleBackColor = true;
			// 
			// cmbRol
			// 
			cmbRol.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbRol.ForeColor = SystemColors.InactiveCaption;
			cmbRol.FormattingEnabled = true;
			cmbRol.Location = new Point(33, 427);
			cmbRol.Name = "cmbRol";
			cmbRol.Size = new Size(314, 38);
			cmbRol.TabIndex = 28;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label8.ForeColor = SystemColors.InactiveCaption;
			label8.Location = new Point(33, 393);
			label8.Name = "label8";
			label8.Size = new Size(32, 17);
			label8.TabIndex = 27;
			label8.Text = "ROL";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label7.ForeColor = SystemColors.InactiveCaption;
			label7.Location = new Point(33, 341);
			label7.Name = "label7";
			label7.Size = new Size(107, 17);
			label7.TabIndex = 26;
			label7.Text = "Min. 6caracteres.";
			// 
			// txtConfirmarContra
			// 
			txtConfirmarContra.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtConfirmarContra.ForeColor = SystemColors.InactiveCaption;
			txtConfirmarContra.Location = new Point(333, 290);
			txtConfirmarContra.Name = "txtConfirmarContra";
			txtConfirmarContra.PasswordChar = '●';
			txtConfirmarContra.Size = new Size(256, 35);
			txtConfirmarContra.TabIndex = 25;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label6.ForeColor = SystemColors.InactiveCaption;
			label6.Location = new Point(334, 256);
			label6.Name = "label6";
			label6.Size = new Size(81, 17);
			label6.TabIndex = 24;
			label6.Text = "CONFIRMAR";
			// 
			// txtContra
			// 
			txtContra.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtContra.ForeColor = SystemColors.InactiveCaption;
			txtContra.Location = new Point(33, 290);
			txtContra.Name = "txtContra";
			txtContra.PasswordChar = '●';
			txtContra.Size = new Size(256, 35);
			txtContra.TabIndex = 23;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label5.ForeColor = SystemColors.InactiveCaption;
			label5.Location = new Point(33, 256);
			label5.Name = "label5";
			label5.Size = new Size(91, 17);
			label5.TabIndex = 22;
			label5.Text = "CONTRASEÑA";
			// 
			// txtCorreo
			// 
			txtCorreo.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCorreo.ForeColor = SystemColors.InactiveCaption;
			txtCorreo.Location = new Point(33, 196);
			txtCorreo.Name = "txtCorreo";
			txtCorreo.Size = new Size(556, 35);
			txtCorreo.TabIndex = 21;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(33, 163);
			label4.Name = "label4";
			label4.Size = new Size(145, 17);
			label4.TabIndex = 20;
			label4.Text = "EMAIL (PARA EL LOGIN)";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(33, 84);
			label3.Name = "label3";
			label3.Size = new Size(140, 17);
			label3.TabIndex = 18;
			label3.Text = "NOMBRE DE USUARIO";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.LightSkyBlue;
			label2.Location = new Point(33, 25);
			label2.Name = "label2";
			label2.Size = new Size(223, 32);
			label2.TabIndex = 18;
			label2.Text = "DATOS DE ACCESO ";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label9.ForeColor = Color.LightSkyBlue;
			label9.Location = new Point(646, 119);
			label9.Name = "label9";
			label9.Size = new Size(263, 32);
			label9.TabIndex = 34;
			label9.Text = "VÍNCULO CON CLIENTE";
			// 
			// panel2
			// 
			panel2.Controls.Add(label10);
			panel2.Location = new Point(646, 154);
			panel2.Name = "panel2";
			panel2.Size = new Size(647, 61);
			panel2.TabIndex = 35;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label10.ForeColor = SystemColors.InactiveCaption;
			label10.Location = new Point(13, 13);
			label10.Name = "label10";
			label10.Size = new Size(599, 34);
			label10.TabIndex = 34;
			label10.Text = "Al vincular este usuario con un cliente, podrá ver sus propias cuentas y movimientos al iniciar sesión. \r\nLos usuarios sin vínculo solo ven la vista administrativa.";
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label11.ForeColor = SystemColors.InactiveCaption;
			label11.Location = new Point(646, 238);
			label11.Name = "label11";
			label11.Size = new Size(142, 17);
			label11.TabIndex = 34;
			label11.Text = "SELECCIONAR CLIENTE";
			// 
			// cmbCliente
			// 
			cmbCliente.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCliente.ForeColor = SystemColors.InactiveCaption;
			cmbCliente.FormattingEnabled = true;
			cmbCliente.Location = new Point(646, 258);
			cmbCliente.Name = "cmbCliente";
			cmbCliente.Size = new Size(647, 38);
			cmbCliente.TabIndex = 34;
			cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
			// 
			// panel3
			// 
			panel3.Controls.Add(lblInfoCliente);
			panel3.Controls.Add(lblCliente);
			panel3.Controls.Add(dgvInfoCliente);
			panel3.Location = new Point(646, 319);
			panel3.Name = "panel3";
			panel3.Size = new Size(647, 185);
			panel3.TabIndex = 35;
			// 
			// lblInfoCliente
			// 
			lblInfoCliente.AutoSize = true;
			lblInfoCliente.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblInfoCliente.ForeColor = SystemColors.InactiveCaption;
			lblInfoCliente.Location = new Point(121, 48);
			lblInfoCliente.Name = "lblInfoCliente";
			lblInfoCliente.Size = new Size(0, 20);
			lblInfoCliente.TabIndex = 18;
			// 
			// lblCliente
			// 
			lblCliente.AutoSize = true;
			lblCliente.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblCliente.ForeColor = Color.LightSkyBlue;
			lblCliente.Location = new Point(184, 16);
			lblCliente.Name = "lblCliente";
			lblCliente.Size = new Size(0, 32);
			lblCliente.TabIndex = 36;
			// 
			// dgvInfoCliente
			// 
			dgvInfoCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvInfoCliente.Columns.AddRange(new DataGridViewColumn[] { EmailCliente, CuentasActivas, SaldoTotal });
			dgvInfoCliente.Location = new Point(104, 86);
			dgvInfoCliente.Name = "dgvInfoCliente";
			dgvInfoCliente.RowHeadersVisible = false;
			dgvInfoCliente.Size = new Size(454, 64);
			dgvInfoCliente.TabIndex = 0;
			// 
			// EmailCliente
			// 
			EmailCliente.HeaderText = "Email Cliente";
			EmailCliente.Name = "EmailCliente";
			EmailCliente.Width = 200;
			// 
			// CuentasActivas
			// 
			CuentasActivas.HeaderText = "Cuentas Activas";
			CuentasActivas.Name = "CuentasActivas";
			// 
			// SaldoTotal
			// 
			SaldoTotal.HeaderText = "Saldo total";
			SaldoTotal.Name = "SaldoTotal";
			SaldoTotal.Width = 150;
			// 
			// btnCancelar
			// 
			btnCancelar.BackColor = SystemColors.ControlDarkDark;
			btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnCancelar.FlatAppearance.BorderSize = 0;
			btnCancelar.FlatStyle = FlatStyle.Flat;
			btnCancelar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCancelar.ForeColor = Color.White;
			btnCancelar.Location = new Point(1015, 548);
			btnCancelar.Name = "btnCancelar";
			btnCancelar.Size = new Size(107, 33);
			btnCancelar.TabIndex = 18;
			btnCancelar.Text = "Cancelar";
			btnCancelar.UseVisualStyleBackColor = false;
			btnCancelar.Click += btnCancelar_Click;
			// 
			// btnGuardar
			// 
			btnGuardar.BackColor = Color.FromArgb(28, 111, 212);
			btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnGuardar.FlatAppearance.BorderSize = 0;
			btnGuardar.FlatStyle = FlatStyle.Flat;
			btnGuardar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnGuardar.ForeColor = Color.White;
			btnGuardar.Location = new Point(1137, 548);
			btnGuardar.Name = "btnGuardar";
			btnGuardar.Size = new Size(156, 33);
			btnGuardar.TabIndex = 36;
			btnGuardar.Text = "Guardar usuario";
			btnGuardar.UseVisualStyleBackColor = false;
			btnGuardar.Click += btnGuardar_Click;
			// 
			// FrmUsuario
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(1305, 593);
			Controls.Add(btnGuardar);
			Controls.Add(btnCancelar);
			Controls.Add(panel3);
			Controls.Add(cmbCliente);
			Controls.Add(label11);
			Controls.Add(panel2);
			Controls.Add(label9);
			Controls.Add(pnlDatos);
			Controls.Add(panel1);
			Name = "FrmUsuario";
			Text = "FrmUsuarioDetalle";
			Load += FrmUsuario_Load;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			pnlDatos.ResumeLayout(false);
			pnlDatos.PerformLayout();
			panel2.ResumeLayout(false);
			panel2.PerformLayout();
			panel3.ResumeLayout(false);
			panel3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvInfoCliente).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Panel panel1;
		private Label lblMovimientos;
		private Button btnListado;
		private Label label1;
		private Panel pnlDatos;
		private Label label3;
		private TextBox txtNombreUsuario;
		private Label label2;
		private Label label4;
		private Label label5;
		private TextBox txtContra;
		private TextBox txtCorreo;
		private Label label8;
		private Label label7;
		private TextBox txtConfirmarContra;
		private Label label6;
		private ComboBox cmbRol;
		private CheckBox chkActivo;
		private Label label9;
		private Panel panel2;
		private Label label10;
		private Label label11;
		private ComboBox cmbCliente;
		private Panel panel3;
		private DataGridView dgvInfoCliente;
		private Label lblInfoCliente;
		private Label lblCliente;
		private DataGridViewTextBoxColumn EmailCliente;
		private DataGridViewTextBoxColumn CuentasActivas;
		private DataGridViewTextBoxColumn SaldoTotal;
		private Button btnCancelar;
		private Button btnGuardar;
	}
}