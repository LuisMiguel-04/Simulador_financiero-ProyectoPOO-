namespace ProyectoMetaCapital.Formularios
{
	partial class FrmCliente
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
			grpFiltros = new GroupBox();
			btnNuevoCliente = new Button();
			txtBuscar = new TextBox();
			btnBuscar = new Button();
			cmbPerfil = new ComboBox();
			label4 = new Label();
			cmbEstado = new ComboBox();
			label3 = new Label();
			label2 = new Label();
			dgvClientes = new DataGridView();
			Codigo = new DataGridViewTextBoxColumn();
			Nombres = new DataGridViewTextBoxColumn();
			Apellidos = new DataGridViewTextBoxColumn();
			Email = new DataGridViewTextBoxColumn();
			Perfil = new DataGridViewTextBoxColumn();
			Estado = new DataGridViewTextBoxColumn();
			Acciones = new DataGridViewTextBoxColumn();
			label1 = new Label();
			lblTotal = new Label();
			grpFiltros.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
			SuspendLayout();
			// 
			// grpFiltros
			// 
			grpFiltros.Controls.Add(btnNuevoCliente);
			grpFiltros.Controls.Add(txtBuscar);
			grpFiltros.Controls.Add(btnBuscar);
			grpFiltros.Controls.Add(cmbPerfil);
			grpFiltros.Controls.Add(label4);
			grpFiltros.Controls.Add(cmbEstado);
			grpFiltros.Controls.Add(label3);
			grpFiltros.Controls.Add(label2);
			grpFiltros.ForeColor = SystemColors.InactiveCaption;
			grpFiltros.Location = new Point(113, 121);
			grpFiltros.Name = "grpFiltros";
			grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			grpFiltros.Size = new Size(707, 123);
			grpFiltros.TabIndex = 0;
			grpFiltros.TabStop = false;
			grpFiltros.Text = "FILTROS";
			grpFiltros.Enter += grpFiltros_Enter;
			// 
			// btnNuevoCliente
			// 
			btnNuevoCliente.BackColor = Color.FromArgb(28, 111, 212);
			btnNuevoCliente.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnNuevoCliente.FlatAppearance.BorderSize = 0;
			btnNuevoCliente.FlatStyle = FlatStyle.Flat;
			btnNuevoCliente.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnNuevoCliente.ForeColor = Color.White;
			btnNuevoCliente.Location = new Point(568, 55);
			btnNuevoCliente.Name = "btnNuevoCliente";
			btnNuevoCliente.Size = new Size(121, 33);
			btnNuevoCliente.TabIndex = 8;
			btnNuevoCliente.Text = "Nuevo Cliente";
			btnNuevoCliente.UseVisualStyleBackColor = false;
			btnNuevoCliente.Click += btnNuevoCliente_Click;
			// 
			// txtBuscar
			// 
			txtBuscar.BackColor = Color.FromArgb(64, 64, 64);
			txtBuscar.BorderStyle = BorderStyle.None;
			txtBuscar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtBuscar.ForeColor = Color.Silver;
			txtBuscar.Location = new Point(17, 56);
			txtBuscar.Name = "txtBuscar";
			txtBuscar.Size = new Size(177, 32);
			txtBuscar.TabIndex = 7;
			txtBuscar.Text = "Buscar...";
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
			btnBuscar.Click += button2_Click;
			// 
			// cmbPerfil
			// 
			cmbPerfil.FormattingEnabled = true;
			cmbPerfil.Items.AddRange(new object[] { "Todos", "Agresivo", "Moderado", "Conservador" });
			cmbPerfil.Location = new Point(312, 65);
			cmbPerfil.Name = "cmbPerfil";
			cmbPerfil.Size = new Size(97, 23);
			cmbPerfil.TabIndex = 4;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(312, 47);
			label4.Name = "label4";
			label4.Size = new Size(85, 15);
			label4.TabIndex = 5;
			label4.Text = "Perfil de riesgo";
			// 
			// cmbEstado
			// 
			cmbEstado.FormattingEnabled = true;
			cmbEstado.Items.AddRange(new object[] { "Todos", "Activo", "Inactivo" });
			cmbEstado.Location = new Point(209, 65);
			cmbEstado.Name = "cmbEstado";
			cmbEstado.Size = new Size(97, 23);
			cmbEstado.TabIndex = 2;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(209, 47);
			label3.Name = "label3";
			label3.Size = new Size(42, 15);
			label3.TabIndex = 3;
			label3.Text = "Estado";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(17, 28);
			label2.Name = "label2";
			label2.Size = new Size(177, 15);
			label2.TabIndex = 2;
			label2.Text = "Buscar (nombre/ código/ email)";
			label2.Click += label2_Click;
			// 
			// dgvClientes
			// 
			dgvClientes.BackgroundColor = SystemColors.Window;
			dgvClientes.BorderStyle = BorderStyle.None;
			dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvClientes.AutoGenerateColumns = true;
			// columns generated dynamically in CargarClientes()
			dgvClientes.Location = new Point(113, 259);
			dgvClientes.Name = "dgvClientes";
			dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = SystemColors.Control;
			dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
			dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
			dgvClientes.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			dgvClientes.RowHeadersVisible = false;
			dataGridViewCellStyle4.BackColor = Color.LightSteelBlue;
			dataGridViewCellStyle4.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			dataGridViewCellStyle4.ForeColor = SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionBackColor = Color.LightSteelBlue;
			dataGridViewCellStyle4.SelectionForeColor = Color.LightSteelBlue;
			dgvClientes.RowsDefaultCellStyle = dataGridViewCellStyle4;
			dgvClientes.Size = new Size(707, 350);
			dgvClientes.TabIndex = 2;
			dgvClientes.CellClick += dgvClientes_CellClick;
			dgvClientes.CellContentClick += dtgClientes_CellContentClick;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(288, 45);
			label1.Name = "label1";
			label1.Size = new Size(373, 32);
			label1.TabIndex = 1;
			label1.Text = "MetaCapital - Gestión de Clientes";
			// 
			// lblTotal
			// 
			lblTotal.AutoSize = true;
			lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTotal.ForeColor = SystemColors.InactiveCaption;
			lblTotal.Location = new Point(113, 429);
			lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			lblTotal.Name = "lblTotal";
			lblTotal.Size = new Size(0, 32);
			lblTotal.TabIndex = 3;
			// 
			// FrmCliente
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(1017, 494);
			Controls.Add(lblTotal);
			Controls.Add(dgvClientes);
			Controls.Add(label1);
			Controls.Add(grpFiltros);
			Name = "FrmCliente";
			Text = "FrmCliente";
			Load += FrmCliente_Load;
			grpFiltros.ResumeLayout(false);
			grpFiltros.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private GroupBox grpFiltros;
		private Label label2;
		private ComboBox cmbEstado;
		private Label label3;
		private ComboBox cmbPerfil;
		private Label label4;
		private TextBox txtBuscar;
		private Button btnBuscar;
		private Button btnNuevoCliente;
		private DataGridView dgvClientes;
		private DataGridViewTextBoxColumn Codigo;
		private DataGridViewTextBoxColumn Nombres;
		private DataGridViewTextBoxColumn Apellidos;
		private DataGridViewTextBoxColumn Email;
		private DataGridViewTextBoxColumn Perfil;
		private DataGridViewTextBoxColumn Estado;
		private DataGridViewTextBoxColumn Acciones;
		private Label label1;
		private Label lblTotal;
	}
}