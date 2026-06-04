namespace ProyectoMetaCapital.Formularios
{
	partial class FrmTransacciones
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
			lblMovimientos = new Label();
			label1 = new Label();
			btnBuscar = new Button();
			label4 = new Label();
			cmbTipo = new ComboBox();
			label3 = new Label();
			dtpHasta = new DateTimePicker();
			label2 = new Label();
			dtpDesde = new DateTimePicker();
			label5 = new Label();
			cmbCuenta = new ComboBox();
			btnLimpiar = new Button();
			label6 = new Label();
			txtRegistros = new TextBox();
			txtMontoTotal = new TextBox();
			label7 = new Label();
			txtDepositos = new TextBox();
			label8 = new Label();
			txtRetiros = new TextBox();
			label9 = new Label();
			txtTransferencias = new TextBox();
			label10 = new Label();
			dgvClientes = new DataGridView();
			// ── Nuevos controles para "Nuevo Movimiento" ──
			lblCuentaMovimiento = new Label();
			cmbCuentaMovimiento = new ComboBox();
			btnNuevoMovimiento = new Button();
			pnlTitulo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
			SuspendLayout();
			// 
			// pnlTitulo
			// 
			pnlTitulo.Controls.Add(lblMovimientos);
			pnlTitulo.Controls.Add(label1);
			pnlTitulo.Dock = DockStyle.Top;
			pnlTitulo.Location = new Point(0, 0);
			pnlTitulo.Name = "pnlTitulo";
			pnlTitulo.Size = new Size(1222, 106);
			pnlTitulo.TabIndex = 10;
			// 
			// lblMovimientos
			// 
			lblMovimientos.AutoSize = true;
			lblMovimientos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMovimientos.ForeColor = Color.LightSkyBlue;
			lblMovimientos.Location = new Point(31, 21);
			lblMovimientos.Name = "lblMovimientos";
			lblMovimientos.Size = new Size(285, 32);
			lblMovimientos.TabIndex = 6;
			lblMovimientos.Text = "Historial de transacciones";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(31, 53);
			label1.Name = "label1";
			label1.Size = new Size(293, 20);
			label1.TabIndex = 7;
			label1.Text = "Vista global del sistema · todos los clientes";
			// 
			// ── Fila 1: Filtros de búsqueda ──────────────────────────────
			// Desde
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(12, 120);
			label2.Name = "label2";
			label2.Size = new Size(54, 20);
			label2.TabIndex = 19;
			label2.Text = "Desde:";
			// 
			// dtpDesde
			// 
			dtpDesde.CalendarForeColor = SystemColors.InactiveCaption;
			dtpDesde.CalendarMonthBackground = SystemColors.MenuHighlight;
			dtpDesde.CalendarTitleBackColor = Color.SteelBlue;
			dtpDesde.Format = DateTimePickerFormat.Short;
			dtpDesde.Location = new Point(76, 120);
			dtpDesde.Name = "dtpDesde";
			dtpDesde.Size = new Size(109, 23);
			dtpDesde.TabIndex = 20;
			dtpDesde.Value = new DateTime(2026, 5, 18, 21, 9, 28, 0);
			// 
			// Hasta
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(214, 120);
			label3.Name = "label3";
			label3.Size = new Size(50, 20);
			label3.TabIndex = 21;
			label3.Text = "Hasta:";
			// 
			// dtpHasta
			// 
			dtpHasta.CalendarForeColor = SystemColors.InactiveCaption;
			dtpHasta.CalendarMonthBackground = SystemColors.MenuHighlight;
			dtpHasta.CalendarTitleBackColor = Color.SteelBlue;
			dtpHasta.Format = DateTimePickerFormat.Short;
			dtpHasta.Location = new Point(278, 120);
			dtpHasta.Name = "dtpHasta";
			dtpHasta.Size = new Size(109, 23);
			dtpHasta.TabIndex = 22;
			dtpHasta.Value = new DateTime(2026, 5, 18, 21, 9, 28, 0);
			// 
			// Tipo
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(417, 122);
			label4.Name = "label4";
			label4.Size = new Size(42, 20);
			label4.TabIndex = 24;
			label4.Text = "Tipo:";
			// 
			// cmbTipo
			// 
			cmbTipo.FormattingEnabled = true;
			cmbTipo.Location = new Point(476, 121);
			cmbTipo.Name = "cmbTipo";
			cmbTipo.Size = new Size(121, 23);
			cmbTipo.TabIndex = 23;
			// 
			// Cuenta filtro
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label5.ForeColor = SystemColors.InactiveCaption;
			label5.Location = new Point(620, 124);
			label5.Name = "label5";
			label5.Size = new Size(55, 20);
			label5.TabIndex = 26;
			label5.Text = "Cuenta";
			// 
			// cmbCuenta
			// 
			cmbCuenta.FormattingEnabled = true;
			cmbCuenta.Location = new Point(679, 123);
			cmbCuenta.Name = "cmbCuenta";
			cmbCuenta.Size = new Size(121, 23);
			cmbCuenta.TabIndex = 25;
			// 
			// btnBuscar
			// 
			btnBuscar.BackColor = Color.FromArgb(28, 111, 212);
			btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnBuscar.FlatAppearance.BorderSize = 0;
			btnBuscar.FlatStyle = FlatStyle.Flat;
			btnBuscar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnBuscar.ForeColor = Color.White;
			btnBuscar.Location = new Point(826, 118);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(83, 28);
			btnBuscar.TabIndex = 18;
			btnBuscar.Text = "Buscar";
			btnBuscar.UseVisualStyleBackColor = false;
			btnBuscar.Click += btnBuscar_Click;
			// 
			// btnLimpiar
			// 
			btnLimpiar.BackColor = Color.Gray;
			btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnLimpiar.FlatAppearance.BorderSize = 0;
			btnLimpiar.FlatStyle = FlatStyle.Flat;
			btnLimpiar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnLimpiar.ForeColor = Color.White;
			btnLimpiar.Location = new Point(915, 118);
			btnLimpiar.Name = "btnLimpiar";
			btnLimpiar.Size = new Size(83, 28);
			btnLimpiar.TabIndex = 27;
			btnLimpiar.Text = "X Limpiar";
			btnLimpiar.UseVisualStyleBackColor = false;
			btnLimpiar.Click += btnLimpiar_Click;
			// 
			// ── Fila 2: Resumen estadístico ───────────────────────────────
			// Registros
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label6.ForeColor = SystemColors.InactiveCaption;
			label6.Location = new Point(76, 173);
			label6.Name = "label6";
			label6.Size = new Size(73, 20);
			label6.TabIndex = 28;
			label6.Text = "Registros:";
			// 
			txtRegistros.Location = new Point(67, 196);
			txtRegistros.Name = "txtRegistros";
			txtRegistros.Size = new Size(100, 23);
			txtRegistros.TabIndex = 29;
			txtRegistros.ReadOnly = true;
			// 
			// Monto total
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label7.ForeColor = SystemColors.InactiveCaption;
			label7.Location = new Point(236, 173);
			label7.Name = "label7";
			label7.Size = new Size(88, 20);
			label7.TabIndex = 30;
			label7.Text = "Monto total";
			// 
			txtMontoTotal.Location = new Point(214, 196);
			txtMontoTotal.Name = "txtMontoTotal";
			txtMontoTotal.Size = new Size(143, 23);
			txtMontoTotal.TabIndex = 31;
			txtMontoTotal.ReadOnly = true;
			// 
			// Depósitos
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label8.ForeColor = SystemColors.InactiveCaption;
			label8.Location = new Point(416, 173);
			label8.Name = "label8";
			label8.Size = new Size(76, 20);
			label8.TabIndex = 32;
			label8.Text = "Depósitos";
			// 
			txtDepositos.Location = new Point(394, 196);
			txtDepositos.Name = "txtDepositos";
			txtDepositos.Size = new Size(143, 23);
			txtDepositos.TabIndex = 33;
			txtDepositos.ReadOnly = true;
			// 
			// Retiros
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label9.ForeColor = SystemColors.InactiveCaption;
			label9.Location = new Point(602, 173);
			label9.Name = "label9";
			label9.Size = new Size(55, 20);
			label9.TabIndex = 34;
			label9.Text = "Retiros";
			// 
			txtRetiros.Location = new Point(567, 196);
			txtRetiros.Name = "txtRetiros";
			txtRetiros.Size = new Size(143, 23);
			txtRetiros.TabIndex = 35;
			txtRetiros.ReadOnly = true;
			// 
			// Transferencias
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label10.ForeColor = SystemColors.InactiveCaption;
			label10.Location = new Point(746, 173);
			label10.Name = "label10";
			label10.Size = new Size(102, 20);
			label10.TabIndex = 36;
			label10.Text = "Transferencias";
			// 
			txtTransferencias.Location = new Point(731, 196);
			txtTransferencias.Name = "txtTransferencias";
			txtTransferencias.Size = new Size(143, 23);
			txtTransferencias.TabIndex = 37;
			txtTransferencias.ReadOnly = true;
			// 
			// ── Fila 3: Nuevo Movimiento ──────────────────────────────────
			// Label cuenta para movimiento
			// 
			lblCuentaMovimiento.AutoSize = true;
			lblCuentaMovimiento.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblCuentaMovimiento.ForeColor = Color.Lime;
			lblCuentaMovimiento.Location = new Point(12, 232);
			lblCuentaMovimiento.Name = "lblCuentaMovimiento";
			lblCuentaMovimiento.Size = new Size(160, 20);
			lblCuentaMovimiento.TabIndex = 50;
			lblCuentaMovimiento.Text = "Cuenta para movimiento:";
			// 
			// cmbCuentaMovimiento
			// 
			cmbCuentaMovimiento.FormattingEnabled = true;
			cmbCuentaMovimiento.Location = new Point(196, 230);
			cmbCuentaMovimiento.Name = "cmbCuentaMovimiento";
			cmbCuentaMovimiento.Size = new Size(280, 23);
			cmbCuentaMovimiento.TabIndex = 51;
			// 
			// btnNuevoMovimiento
			// 
			btnNuevoMovimiento.BackColor = Color.FromArgb(15, 46, 22);
			btnNuevoMovimiento.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnNuevoMovimiento.FlatAppearance.BorderSize = 0;
			btnNuevoMovimiento.FlatStyle = FlatStyle.Flat;
			btnNuevoMovimiento.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnNuevoMovimiento.ForeColor = Color.Lime;
			btnNuevoMovimiento.Location = new Point(500, 226);
			btnNuevoMovimiento.Name = "btnNuevoMovimiento";
			btnNuevoMovimiento.Size = new Size(185, 30);
			btnNuevoMovimiento.TabIndex = 52;
			btnNuevoMovimiento.Text = "+ Nuevo Movimiento";
			btnNuevoMovimiento.UseVisualStyleBackColor = false;
			btnNuevoMovimiento.Click += btnNuevoMovimiento_Click;
			// 
			// ── DataGridView ──────────────────────────────────────────────
			// 
			dgvClientes.BackgroundColor = SystemColors.Window;
			dgvClientes.BorderStyle = BorderStyle.None;
			dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvClientes.AutoGenerateColumns = true;
			dgvClientes.Location = new Point(31, 270);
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
			dgvClientes.Size = new Size(1177, 270);
			dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvClientes.TabIndex = 42;
			// 
			// FrmTransacciones
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(1222, 580);
			Controls.Add(dgvClientes);
			Controls.Add(btnNuevoMovimiento);
			Controls.Add(cmbCuentaMovimiento);
			Controls.Add(lblCuentaMovimiento);
			Controls.Add(txtTransferencias);
			Controls.Add(label10);
			Controls.Add(txtRetiros);
			Controls.Add(label9);
			Controls.Add(txtDepositos);
			Controls.Add(label8);
			Controls.Add(txtMontoTotal);
			Controls.Add(label7);
			Controls.Add(txtRegistros);
			Controls.Add(label6);
			Controls.Add(btnLimpiar);
			Controls.Add(label5);
			Controls.Add(cmbCuenta);
			Controls.Add(btnBuscar);
			Controls.Add(label4);
			Controls.Add(cmbTipo);
			Controls.Add(label3);
			Controls.Add(dtpHasta);
			Controls.Add(label2);
			Controls.Add(dtpDesde);
			Controls.Add(pnlTitulo);
			Name = "FrmTransacciones";
			Text = "FrmTransacciones";
			Load += FrmTransacciones_Load;
			pnlTitulo.ResumeLayout(false);
			pnlTitulo.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Panel pnlTitulo;
		private Label lblMovimientos;
		private Label label1;
		private Button btnBuscar;
		private Label label4;
		private ComboBox cmbTipo;
		private Label label3;
		private DateTimePicker dtpHasta;
		private Label label2;
		private DateTimePicker dtpDesde;
		private Label label5;
		private ComboBox cmbCuenta;
		private Button btnLimpiar;
		private Label label6;
		private TextBox txtRegistros;
		private TextBox txtMontoTotal;
		private Label label7;
		private TextBox txtDepositos;
		private Label label8;
		private TextBox txtRetiros;
		private Label label9;
		private TextBox txtTransferencias;
		private Label label10;
		private DataGridView dgvClientes;
		// Nuevos controles para Nuevo Movimiento
		private Label lblCuentaMovimiento;
		private ComboBox cmbCuentaMovimiento;
		private Button btnNuevoMovimiento;
	}
}