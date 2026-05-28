namespace ProyectoMetaCapital.Formularios
{
	partial class FrmMovimientos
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
			lblMovimientos = new Label();
			label1 = new Label();
			btnCerrar = new Button();
			pnlTitulo = new Panel();
			pnlInformacion = new Panel();
			lblSaldo = new Label();
			lblInfo = new Label();
			dtpDesde = new DateTimePicker();
			label2 = new Label();
			label3 = new Label();
			dtpHasta = new DateTimePicker();
			cmbTipo = new ComboBox();
			label4 = new Label();
			btnFiltrar = new Button();
			btnNuevoMovimiento = new Button();
			dgvMovimientos = new DataGridView();
			lblRegistro = new Label();
			btnAnterior = new Button();
			btnSiguiente = new Button();
			pnlTitulo.SuspendLayout();
			pnlInformacion.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
			SuspendLayout();
			// 
			// lblMovimientos
			// 
			lblMovimientos.AutoSize = true;
			lblMovimientos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMovimientos.ForeColor = Color.LightSkyBlue;
			lblMovimientos.Location = new Point(31, 21);
			lblMovimientos.Name = "lblMovimientos";
			lblMovimientos.Size = new Size(154, 32);
			lblMovimientos.TabIndex = 6;
			lblMovimientos.Text = "Movimientos";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(31, 53);
			label1.Name = "label1";
			label1.Size = new Size(264, 20);
			label1.TabIndex = 7;
			label1.Text = "Historial de transacciones de la cuenta";
			// 
			// btnCerrar
			// 
			btnCerrar.BackColor = Color.FromArgb(28, 111, 212);
			btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnCerrar.FlatAppearance.BorderSize = 0;
			btnCerrar.FlatStyle = FlatStyle.Flat;
			btnCerrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCerrar.ForeColor = Color.White;
			btnCerrar.Location = new Point(915, 40);
			btnCerrar.Name = "btnCerrar";
			btnCerrar.Size = new Size(121, 33);
			btnCerrar.TabIndex = 8;
			btnCerrar.Text = "Cerrar";
			btnCerrar.UseVisualStyleBackColor = false;
			// 
			// pnlTitulo
			// 
			pnlTitulo.Controls.Add(btnCerrar);
			pnlTitulo.Controls.Add(lblMovimientos);
			pnlTitulo.Controls.Add(label1);
			pnlTitulo.Dock = DockStyle.Top;
			pnlTitulo.Location = new Point(0, 0);
			pnlTitulo.Name = "pnlTitulo";
			pnlTitulo.Size = new Size(1094, 106);
			pnlTitulo.TabIndex = 9;
			// 
			// pnlInformacion
			// 
			pnlInformacion.Controls.Add(lblSaldo);
			pnlInformacion.Controls.Add(lblInfo);
			pnlInformacion.Dock = DockStyle.Top;
			pnlInformacion.Location = new Point(0, 106);
			pnlInformacion.Name = "pnlInformacion";
			pnlInformacion.Size = new Size(1094, 86);
			pnlInformacion.TabIndex = 10;
			// 
			// lblSaldo
			// 
			lblSaldo.AutoSize = true;
			lblSaldo.BackColor = Color.FromArgb(15, 46, 22);
			lblSaldo.BorderStyle = BorderStyle.FixedSingle;
			lblSaldo.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSaldo.ForeColor = Color.Lime;
			lblSaldo.Location = new Point(873, 30);
			lblSaldo.Name = "lblSaldo";
			lblSaldo.Size = new Size(126, 27);
			lblSaldo.TabIndex = 12;
			lblSaldo.Text = "Saldo actual: ";
			lblSaldo.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lblInfo
			// 
			lblInfo.AutoSize = true;
			lblInfo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblInfo.ForeColor = SystemColors.InactiveCaption;
			lblInfo.Location = new Point(12, 37);
			lblInfo.Name = "lblInfo";
			lblInfo.Size = new Size(58, 20);
			lblInfo.TabIndex = 9;
			lblInfo.Text = "Cliente:";
			// 
			// dtpDesde
			// 
			dtpDesde.CalendarForeColor = SystemColors.InactiveCaption;
			dtpDesde.CalendarMonthBackground = SystemColors.MenuHighlight;
			dtpDesde.CalendarTitleBackColor = Color.SteelBlue;
			dtpDesde.Format = DateTimePickerFormat.Short;
			dtpDesde.Location = new Point(76, 210);
			dtpDesde.Name = "dtpDesde";
			dtpDesde.Size = new Size(109, 23);
			dtpDesde.TabIndex = 13;
			dtpDesde.Value = new DateTime(2026, 5, 18, 21, 9, 28, 0);
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(12, 210);
			label2.Name = "label2";
			label2.Size = new Size(54, 20);
			label2.TabIndex = 13;
			label2.Text = "Desde:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(214, 210);
			label3.Name = "label3";
			label3.Size = new Size(50, 20);
			label3.TabIndex = 14;
			label3.Text = "Hasta:";
			// 
			// dtpHasta
			// 
			dtpHasta.CalendarForeColor = SystemColors.InactiveCaption;
			dtpHasta.CalendarMonthBackground = SystemColors.MenuHighlight;
			dtpHasta.CalendarTitleBackColor = Color.SteelBlue;
			dtpHasta.Format = DateTimePickerFormat.Short;
			dtpHasta.Location = new Point(278, 210);
			dtpHasta.Name = "dtpHasta";
			dtpHasta.Size = new Size(109, 23);
			dtpHasta.TabIndex = 15;
			dtpHasta.Value = new DateTime(2026, 5, 18, 21, 9, 28, 0);
			// 
			// cmbTipo
			// 
			cmbTipo.FormattingEnabled = true;
			cmbTipo.Location = new Point(476, 211);
			cmbTipo.Name = "cmbTipo";
			cmbTipo.Size = new Size(121, 23);
			cmbTipo.TabIndex = 16;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = SystemColors.InactiveCaption;
			label4.Location = new Point(417, 212);
			label4.Name = "label4";
			label4.Size = new Size(42, 20);
			label4.TabIndex = 17;
			label4.Text = "Tipo:";
			// 
			// btnFiltrar
			// 
			btnFiltrar.BackColor = Color.FromArgb(28, 111, 212);
			btnFiltrar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnFiltrar.FlatAppearance.BorderSize = 0;
			btnFiltrar.FlatStyle = FlatStyle.Flat;
			btnFiltrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnFiltrar.ForeColor = Color.White;
			btnFiltrar.Location = new Point(642, 208);
			btnFiltrar.Name = "btnFiltrar";
			btnFiltrar.Size = new Size(83, 28);
			btnFiltrar.TabIndex = 9;
			btnFiltrar.Text = "Filtrar";
			btnFiltrar.UseVisualStyleBackColor = false;
			btnFiltrar.Click += btnFiltrar_Click;
			// 
			// btnNuevoMovimiento
			// 
			btnNuevoMovimiento.BackColor = Color.FromArgb(15, 46, 22);
			btnNuevoMovimiento.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnNuevoMovimiento.FlatAppearance.BorderSize = 0;
			btnNuevoMovimiento.FlatStyle = FlatStyle.Flat;
			btnNuevoMovimiento.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnNuevoMovimiento.ForeColor = Color.Lime;
			btnNuevoMovimiento.Location = new Point(873, 204);
			btnNuevoMovimiento.Name = "btnNuevoMovimiento";
			btnNuevoMovimiento.Size = new Size(163, 28);
			btnNuevoMovimiento.TabIndex = 18;
			btnNuevoMovimiento.Text = "+ Nuevo Movimiento";
			btnNuevoMovimiento.UseVisualStyleBackColor = false;
			btnNuevoMovimiento.Click += btnNuevoMovimiento_Click;
			// 
			// dgvMovimientos
			// 
			dgvMovimientos.BackgroundColor = Color.FromArgb(13, 27, 46);
			dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvMovimientos.AutoGenerateColumns = true;
			// columns generated dynamically from SQL DataTable
			dgvMovimientos.Location = new Point(0, 239);
			dgvMovimientos.Name = "dgvMovimientos";
			dgvMovimientos.RowHeadersVisible = false;
			dgvMovimientos.Size = new Size(1094, 253);
			dgvMovimientos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvMovimientos.TabIndex = 19;
			// 
			// lblRegistro
			// 
			lblRegistro.AutoSize = true;
			lblRegistro.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblRegistro.ForeColor = SystemColors.InactiveCaption;
			lblRegistro.Location = new Point(12, 515);
			lblRegistro.Name = "lblRegistro";
			lblRegistro.Size = new Size(0, 20);
			lblRegistro.TabIndex = 13;
			// 
			// btnAnterior
			// 
			btnAnterior.BackColor = Color.FromArgb(28, 111, 212);
			btnAnterior.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnAnterior.FlatAppearance.BorderSize = 0;
			btnAnterior.FlatStyle = FlatStyle.Flat;
			btnAnterior.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnAnterior.ForeColor = Color.White;
			btnAnterior.Location = new Point(984, 506);
			btnAnterior.Name = "btnAnterior";
			btnAnterior.Size = new Size(46, 39);
			btnAnterior.TabIndex = 9;
			btnAnterior.Text = "<";
			btnAnterior.UseVisualStyleBackColor = false;
			// 
			// btnSiguiente
			// 
			btnSiguiente.BackColor = Color.FromArgb(28, 111, 212);
			btnSiguiente.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnSiguiente.FlatAppearance.BorderSize = 0;
			btnSiguiente.FlatStyle = FlatStyle.Flat;
			btnSiguiente.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSiguiente.ForeColor = Color.White;
			btnSiguiente.Location = new Point(1036, 506);
			btnSiguiente.Name = "btnSiguiente";
			btnSiguiente.Size = new Size(46, 39);
			btnSiguiente.TabIndex = 20;
			btnSiguiente.Text = ">";
			btnSiguiente.UseVisualStyleBackColor = false;
			// 
			// FrmMovimientos
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(1094, 560);
			Controls.Add(btnSiguiente);
			Controls.Add(btnAnterior);
			Controls.Add(lblRegistro);
			Controls.Add(dgvMovimientos);
			Controls.Add(btnNuevoMovimiento);
			Controls.Add(btnFiltrar);
			Controls.Add(label4);
			Controls.Add(cmbTipo);
			Controls.Add(label3);
			Controls.Add(dtpHasta);
			Controls.Add(label2);
			Controls.Add(dtpDesde);
			Controls.Add(pnlInformacion);
			Controls.Add(pnlTitulo);
			Name = "FrmMovimientos";
			Text = "FrmMovimientos";
			Load += FrmMovimientos_Load;
			pnlTitulo.ResumeLayout(false);
			pnlTitulo.PerformLayout();
			pnlInformacion.ResumeLayout(false);
			pnlInformacion.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblMovimientos;
		private Label label1;
		private Button btnCerrar;
		private Panel pnlTitulo;
		private Panel panel1;
		private Panel pnlInformacion;
		private Label lblInfo;
		private Label lblSaldo;
		private DateTimePicker dtpDesde;
		private Label label2;
		private Label label3;
		private DateTimePicker dtpHasta;
		private ComboBox cmbTipo;
		private Label label4;
		private Button btnFiltrar;
		private Button btnNuevoMovimiento;
		private DataGridView dgvMovimientos;
		private Label lblRegistro;
		private Button btnAnterior;
		private Button btnSiguiente;
	}
}