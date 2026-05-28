namespace ProyectoMetaCapital.Formularios
{
	partial class FrmCuenta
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
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			lblTotal = new Label();
			dgvCuentas = new DataGridView();
			Codigo = new DataGridViewTextBoxColumn();
			Nombres = new DataGridViewTextBoxColumn();
			Apellidos = new DataGridViewTextBoxColumn();
			Email = new DataGridViewTextBoxColumn();
			Perfil = new DataGridViewTextBoxColumn();
			Estado = new DataGridViewTextBoxColumn();
			Acciones = new DataGridViewTextBoxColumn();
			label1 = new Label();
			grpFiltros = new GroupBox();
			cmbCliente = new ComboBox();
			btnNuevaCuenta = new Button();
			btnBuscar = new Button();
			cmbEstado = new ComboBox();
			label4 = new Label();
			cmbTipoCuenta = new ComboBox();
			label3 = new Label();
			label2 = new Label();
			((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
			grpFiltros.SuspendLayout();
			SuspendLayout();
			// 
			// lblTotal
			// 
			lblTotal.AutoSize = true;
			lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTotal.ForeColor = SystemColors.InactiveCaption;
			lblTotal.Location = new Point(156, 440);
			lblTotal.Name = "lblTotal";
			lblTotal.Size = new Size(0, 32);
			lblTotal.TabIndex = 7;
			// 
			// dgvCuentas
			// 
			dgvCuentas.BackgroundColor = SystemColors.Window;
			dgvCuentas.BorderStyle = BorderStyle.None;
			dgvCuentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvCuentas.Columns.AddRange(new DataGridViewColumn[] { Codigo, Nombres, Apellidos, Email, Perfil, Estado, Acciones });
			dgvCuentas.Location = new Point(156, 270);
			dgvCuentas.Name = "dgvCuentas";
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = SystemColors.Control;
			dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
			dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			dgvCuentas.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
			dgvCuentas.RowHeadersVisible = false;
			dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
			dataGridViewCellStyle2.SelectionForeColor = Color.LightSteelBlue;
			dgvCuentas.RowsDefaultCellStyle = dataGridViewCellStyle2;
			dgvCuentas.Size = new Size(707, 350);
			dgvCuentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvCuentas.TabIndex = 6;
			dgvCuentas.CellContentClick += dgvCuentas_CellContentClick;
			// 
			// Codigo
			// 
			Codigo.HeaderText = "Código";
			Codigo.Name = "Codigo";
			Codigo.Width = 70;
			// 
			// Nombres
			// 
			Nombres.HeaderText = "Nombres";
			Nombres.Name = "Nombres";
			Nombres.Width = 120;
			// 
			// Apellidos
			// 
			Apellidos.HeaderText = "Apellidos";
			Apellidos.Name = "Apellidos";
			Apellidos.Width = 120;
			// 
			// Email
			// 
			Email.HeaderText = "Email";
			Email.Name = "Email";
			Email.Width = 120;
			// 
			// Perfil
			// 
			Perfil.HeaderText = "Perfil";
			Perfil.Name = "Perfil";
			// 
			// Estado
			// 
			Estado.HeaderText = "Estado";
			Estado.Name = "Estado";
			Estado.Width = 75;
			// 
			// Acciones
			// 
			Acciones.HeaderText = "Acciones";
			Acciones.Name = "Acciones";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(331, 56);
			label1.Name = "label1";
			label1.Size = new Size(374, 32);
			label1.TabIndex = 5;
			label1.Text = "MetaCapital - Gestión de Cuentas";
			// 
			// grpFiltros
			// 
			grpFiltros.Controls.Add(cmbCliente);
			grpFiltros.Controls.Add(btnNuevaCuenta);
			grpFiltros.Controls.Add(btnBuscar);
			grpFiltros.Controls.Add(cmbEstado);
			grpFiltros.Controls.Add(label4);
			grpFiltros.Controls.Add(cmbTipoCuenta);
			grpFiltros.Controls.Add(label3);
			grpFiltros.Controls.Add(label2);
			grpFiltros.ForeColor = SystemColors.InactiveCaption;
			grpFiltros.Location = new Point(156, 132);
			grpFiltros.Name = "grpFiltros";
			grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			grpFiltros.Size = new Size(707, 123);
			grpFiltros.TabIndex = 4;
			grpFiltros.TabStop = false;
			grpFiltros.Text = "FILTROS";
			// 
			// cmbCliente
			// 
			cmbCliente.FormattingEnabled = true;
			cmbCliente.Items.AddRange(new object[] { "Todos", "Activo", "Inactivo" });
			cmbCliente.Location = new Point(17, 65);
			cmbCliente.Name = "cmbCliente";
			cmbCliente.Size = new Size(170, 23);
			cmbCliente.TabIndex = 9;
			// 
			// btnNuevaCuenta
			// 
			btnNuevaCuenta.BackColor = Color.FromArgb(28, 111, 212);
			btnNuevaCuenta.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnNuevaCuenta.FlatAppearance.BorderSize = 0;
			btnNuevaCuenta.FlatStyle = FlatStyle.Flat;
			btnNuevaCuenta.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnNuevaCuenta.ForeColor = Color.White;
			btnNuevaCuenta.Location = new Point(568, 55);
			btnNuevaCuenta.Name = "btnNuevaCuenta";
			btnNuevaCuenta.Size = new Size(121, 33);
			btnNuevaCuenta.TabIndex = 8;
			btnNuevaCuenta.Text = "Nueva Cuenta";
			btnNuevaCuenta.UseVisualStyleBackColor = false;
			btnNuevaCuenta.Click += btnNuevaCuenta_Click;
			// 
			// btnBuscar
			// 
			btnBuscar.BackColor = Color.FromArgb(28, 111, 212);
			btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnBuscar.FlatAppearance.BorderSize = 0;
			btnBuscar.FlatStyle = FlatStyle.Flat;
			btnBuscar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnBuscar.ForeColor = Color.White;
			btnBuscar.Location = new Point(427, 55);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(121, 33);
			btnBuscar.TabIndex = 6;
			btnBuscar.Text = "Buscar..";
			btnBuscar.UseVisualStyleBackColor = false;
			btnBuscar.Click += btnBuscar_Click;
			// 
			// cmbEstado
			// 
			cmbEstado.FormattingEnabled = true;
			cmbEstado.Items.AddRange(new object[] { "Todas", "Activas", "Inactivas" });
			cmbEstado.Location = new Point(312, 65);
			cmbEstado.Name = "cmbEstado";
			cmbEstado.Size = new Size(97, 23);
			cmbEstado.TabIndex = 4;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(312, 47);
			label4.Name = "label4";
			label4.Size = new Size(42, 15);
			label4.TabIndex = 5;
			label4.Text = "Estado";
			// 
			// cmbTipoCuenta
			// 
			cmbTipoCuenta.FormattingEnabled = true;
			// Items loaded from DB in CargarComboTipoCuenta()
			cmbTipoCuenta.Location = new Point(209, 65);
			cmbTipoCuenta.Name = "cmbTipoCuenta";
			cmbTipoCuenta.Size = new Size(97, 23);
			cmbTipoCuenta.TabIndex = 2;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(209, 47);
			label3.Name = "label3";
			label3.Size = new Size(68, 15);
			label3.TabIndex = 3;
			label3.Text = "TipoCuenta";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(17, 47);
			label2.Name = "label2";
			label2.Size = new Size(44, 15);
			label2.TabIndex = 2;
			label2.Text = "Cliente";
			label2.Enter += Cuenta;
			// 
			// FrmCuenta
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(1019, 528);
			Controls.Add(lblTotal);
			Controls.Add(dgvCuentas);
			Controls.Add(label1);
			Controls.Add(grpFiltros);
			Name = "FrmCuenta";
			Text = "FrmCuenta";
			Load += FrmCuenta_Load;
			((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
			grpFiltros.ResumeLayout(false);
			grpFiltros.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		private void Cuenta(object sender, EventArgs e) => throw new NotImplementedException();

		#endregion

		private Label lblTotal;
		private DataGridView dgvCuentas;
		private DataGridViewTextBoxColumn Codigo;
		private DataGridViewTextBoxColumn Nombres;
		private DataGridViewTextBoxColumn Apellidos;
		private DataGridViewTextBoxColumn Email;
		private DataGridViewTextBoxColumn Perfil;
		private DataGridViewTextBoxColumn Estado;
		private DataGridViewTextBoxColumn Acciones;
		private Label label1;
		private GroupBox grpFiltros;
		private Button btnNuevoCliente;
		private TextBox txtBuscar;
		private Button btnBuscar;
		private ComboBox cmbEstado;
		private ComboBox cmbPerfil;
		private Label label4;
		private ComboBox cmbTipoCuenta;
		private Label label3;
		private Label label2;
		private ComboBox cmbCliente;
		private Button btnNuevaCuenta;
	}
}