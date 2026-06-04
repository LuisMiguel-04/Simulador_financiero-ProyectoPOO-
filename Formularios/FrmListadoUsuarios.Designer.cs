namespace ProyectoMetaCapital.Formularios
{
	partial class FrmListadoUsuarios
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
			pnlTitulo = new Panel();
			btnCerrar = new Button();
			lblTitulo = new Label();
			label1 = new Label();
			label3 = new Label();
			txtBuscar = new TextBox();
			label2 = new Label();
			cmbEstado = new ComboBox();
			cmbRol = new ComboBox();
			label4 = new Label();
			btnBuscar = new Button();
			dgvClientes = new DataGridView();
			pnlTitulo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
			SuspendLayout();
			// 
			// pnlTitulo
			// 
			pnlTitulo.Controls.Add(btnCerrar);
			pnlTitulo.Controls.Add(lblTitulo);
			pnlTitulo.Controls.Add(label1);
			pnlTitulo.Dock = DockStyle.Top;
			pnlTitulo.Location = new Point(0, 0);
			pnlTitulo.Name = "pnlTitulo";
			pnlTitulo.Size = new Size(1143, 106);
			pnlTitulo.TabIndex = 10;
			// 
			// btnCerrar
			// 
			btnCerrar.BackColor = Color.FromArgb(15, 46, 22);
			btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnCerrar.FlatAppearance.BorderSize = 0;
			btnCerrar.FlatStyle = FlatStyle.Flat;
			btnCerrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCerrar.ForeColor = Color.Lime;
			btnCerrar.Location = new Point(915, 40);
			btnCerrar.Name = "btnCerrar";
			btnCerrar.Size = new Size(152, 33);
			btnCerrar.TabIndex = 8;
			btnCerrar.Text = "+Nuevo usuario";
			btnCerrar.UseVisualStyleBackColor = false;
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = Color.LightSkyBlue;
			lblTitulo.Location = new Point(31, 21);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(351, 32);
			lblTitulo.TabIndex = 6;
			lblTitulo.Text = "Gestión de usuarios del sistema";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(31, 53);
			label1.Name = "label1";
			label1.Size = new Size(355, 20);
			label1.TabIndex = 7;
			label1.Text = "Administra cuentas de acceso y vínculos con clientes";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(31, 138);
			label3.MaximumSize = new Size(400, 0);
			label3.Name = "label3";
			label3.Size = new Size(46, 17);
			label3.TabIndex = 19;
			label3.Text = "Buscar";
			// 
			// txtBuscar
			// 
			txtBuscar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtBuscar.ForeColor = SystemColors.InactiveCaption;
			txtBuscar.Location = new Point(83, 125);
			txtBuscar.Name = "txtBuscar";
			txtBuscar.Size = new Size(232, 35);
			txtBuscar.TabIndex = 35;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(351, 138);
			label2.Name = "label2";
			label2.Size = new Size(48, 17);
			label2.TabIndex = 36;
			label2.Text = "Estado";
			// 
			// cmbEstado
			// 
			cmbEstado.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbEstado.ForeColor = SystemColors.InactiveCaption;
			cmbEstado.FormattingEnabled = true;
			cmbEstado.Location = new Point(405, 125);
			cmbEstado.Name = "cmbEstado";
			cmbEstado.Size = new Size(128, 38);
			cmbEstado.TabIndex = 37;
			// 
			// cmbRol
			// 
			cmbRol.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbRol.ForeColor = SystemColors.InactiveCaption;
			cmbRol.FormattingEnabled = true;
			cmbRol.Location = new Point(626, 125);
			cmbRol.Name = "cmbRol";
			cmbRol.Size = new Size(128, 38);
			cmbRol.TabIndex = 39;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(572, 138);
			label4.Name = "label4";
			label4.Size = new Size(27, 17);
			label4.TabIndex = 38;
			label4.Text = "Rol";
			// 
			// btnBuscar
			// 
			btnBuscar.BackColor = Color.FromArgb(28, 111, 212);
			btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnBuscar.FlatAppearance.BorderSize = 0;
			btnBuscar.FlatStyle = FlatStyle.Flat;
			btnBuscar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnBuscar.ForeColor = Color.White;
			btnBuscar.Location = new Point(799, 132);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(83, 28);
			btnBuscar.TabIndex = 40;
			btnBuscar.Text = "Buscar";
			btnBuscar.UseVisualStyleBackColor = false;
			btnBuscar.Click += btnBuscar_Click;
			btnCerrar.Click += btnNuevoUsuario_Click;
			// 
			// dgvClientes
			// 
			dgvClientes.BackgroundColor = SystemColors.Window;
			dgvClientes.BorderStyle = BorderStyle.None;
			dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvClientes.AutoGenerateColumns = true;
			// columns built dynamically in ConfigurarColumnas()
			dgvClientes.Location = new Point(74, 189);
			dgvClientes.Name = "dgvClientes";
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = SystemColors.Control;
			dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
			dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			dgvClientes.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
			dgvClientes.RowHeadersVisible = false;
			dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
			dataGridViewCellStyle2.SelectionForeColor = Color.LightSteelBlue;
			dgvClientes.RowsDefaultCellStyle = dataGridViewCellStyle2;
			dgvClientes.Size = new Size(977, 268);
			dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvClientes.TabIndex = 41;
			dgvClientes.CellContentClick += dgvClientes_CellContentClick;
			// 
			// FrmListadoUsuarios
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(1143, 537);
			Controls.Add(dgvClientes);
			Controls.Add(btnBuscar);
			Controls.Add(cmbRol);
			Controls.Add(label4);
			Controls.Add(cmbEstado);
			Controls.Add(label2);
			Controls.Add(txtBuscar);
			Controls.Add(label3);
			Controls.Add(pnlTitulo);
			Name = "FrmListadoUsuarios";
			Text = "FrmListadoUsuarios";
			Load += FrmListadoUsuarios_Load;
			pnlTitulo.ResumeLayout(false);
			pnlTitulo.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Panel pnlTitulo;
		private Button btnCerrar;
		private Label lblTitulo;
		private Label label1;
		private Label label3;
		private TextBox txtBuscar;
		private Label label2;
		private ComboBox cmbEstado;
		private ComboBox cmbRol;
		private Label label4;
		private Button btnBuscar;
		private DataGridView dgvClientes;
		// columns built dynamically
	}
}