namespace ProyectoMetaCapital.Formularios
{
	partial class FrmInversiones
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			pnlTitulo = new System.Windows.Forms.Panel();
			btnActualizar = new System.Windows.Forms.Button();
			lblEstado = new System.Windows.Forms.Label();
			lblTitulo = new System.Windows.Forms.Label();
			pnlCuenta = new System.Windows.Forms.Panel();
			lblSaldo = new System.Windows.Forms.Label();
			lblSaldoLabel = new System.Windows.Forms.Label();
			lblCuentaLabel = new System.Windows.Forms.Label();
			cmbCuenta = new System.Windows.Forms.ComboBox();
			grpMercado = new System.Windows.Forms.GroupBox();
			dgvMercado = new System.Windows.Forms.DataGridView();
			grpPortafolio = new System.Windows.Forms.GroupBox();
			dgvPortafolio = new System.Windows.Forms.DataGridView();

			pnlTitulo.SuspendLayout();
			pnlCuenta.SuspendLayout();
			grpMercado.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvMercado).BeginInit();
			grpPortafolio.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvPortafolio).BeginInit();
			this.SuspendLayout();

			// ── pnlTitulo ──────────────────────────────────────────
			pnlTitulo.Controls.Add(btnActualizar);
			pnlTitulo.Controls.Add(lblEstado);
			pnlTitulo.Controls.Add(lblTitulo);
			pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
			pnlTitulo.Location = new System.Drawing.Point(0, 0);
			pnlTitulo.Name = "pnlTitulo";
			pnlTitulo.Size = new System.Drawing.Size(1100, 70);
			pnlTitulo.TabIndex = 0;
			pnlTitulo.Paint += pnlTitulo_Paint;

			// btnActualizar
			btnActualizar.Location = new System.Drawing.Point(560, 23);
			btnActualizar.Name = "btnActualizar";
			btnActualizar.Size = new System.Drawing.Size(98, 30);
			btnActualizar.TabIndex = 1;
			btnActualizar.Text = "Actualizar";
			btnActualizar.UseVisualStyleBackColor = true;
			btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

			// lblEstado
			lblEstado.AutoSize = true;
			lblEstado.ForeColor = System.Drawing.SystemColors.Control;
			lblEstado.Location = new System.Drawing.Point(683, 31);
			lblEstado.Name = "lblEstado";
			lblEstado.Size = new System.Drawing.Size(81, 15);
			lblEstado.TabIndex = 2;
			lblEstado.Text = "⟳ Cargando...";

			// lblTitulo
			lblTitulo.AutoSize = true;
			lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = System.Drawing.SystemColors.Control;
			lblTitulo.Location = new System.Drawing.Point(52, 23);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new System.Drawing.Size(117, 30);
			lblTitulo.TabIndex = 1;
			lblTitulo.Text = "Inversiones";

			// ── pnlCuenta ──────────────────────────────────────────
			pnlCuenta.Controls.Add(lblSaldo);
			pnlCuenta.Controls.Add(lblSaldoLabel);
			pnlCuenta.Controls.Add(lblCuentaLabel);
			pnlCuenta.Controls.Add(cmbCuenta);
			pnlCuenta.Dock = System.Windows.Forms.DockStyle.Top;
			pnlCuenta.Location = new System.Drawing.Point(0, 70);
			pnlCuenta.Name = "pnlCuenta";
			pnlCuenta.Size = new System.Drawing.Size(1100, 70);
			pnlCuenta.TabIndex = 3;
			pnlCuenta.Paint += pnlCuenta_Paint;

			// lblSaldo
			lblSaldo.AutoSize = true;
			lblSaldo.ForeColor = System.Drawing.Color.FromArgb(77, 214, 160);
			lblSaldo.Location = new System.Drawing.Point(560, 36);
			lblSaldo.Name = "lblSaldo";
			lblSaldo.Size = new System.Drawing.Size(19, 15);
			lblSaldo.TabIndex = 6;
			lblSaldo.Text = "$0";

			// lblSaldoLabel
			lblSaldoLabel.AutoSize = true;
			lblSaldoLabel.ForeColor = System.Drawing.SystemColors.Control;
			lblSaldoLabel.Location = new System.Drawing.Point(522, 10);
			lblSaldoLabel.Name = "lblSaldoLabel";
			lblSaldoLabel.Size = new System.Drawing.Size(94, 15);
			lblSaldoLabel.TabIndex = 5;
			lblSaldoLabel.Text = "Saldo disponible";

			// lblCuentaLabel
			lblCuentaLabel.AutoSize = true;
			lblCuentaLabel.ForeColor = System.Drawing.SystemColors.Control;
			lblCuentaLabel.Location = new System.Drawing.Point(52, 10);
			lblCuentaLabel.Name = "lblCuentaLabel";
			lblCuentaLabel.Size = new System.Drawing.Size(112, 15);
			lblCuentaLabel.TabIndex = 4;
			lblCuentaLabel.Text = "Cuenta de inversion";

			// cmbCuenta
			cmbCuenta.FormattingEnabled = true;
			cmbCuenta.Location = new System.Drawing.Point(52, 28);
			cmbCuenta.Name = "cmbCuenta";
			cmbCuenta.Size = new System.Drawing.Size(250, 23);
			cmbCuenta.TabIndex = 4;
			cmbCuenta.SelectedIndexChanged += new System.EventHandler(this.cmbCuenta_SelectedIndexChanged);

			// ── grpMercado ─────────────────────────────────────────
			// Anchor: crece hacia la derecha y hacia abajo con el form
			grpMercado.Controls.Add(dgvMercado);
			grpMercado.ForeColor = System.Drawing.SystemColors.Control;
			grpMercado.Location = new System.Drawing.Point(23, 155);
			grpMercado.Name = "grpMercado";
			grpMercado.Size = new System.Drawing.Size(510, 420);
			grpMercado.TabIndex = 7;
			grpMercado.TabStop = false;
			grpMercado.Text = "Mercado Disponible";
			grpMercado.Anchor = System.Windows.Forms.AnchorStyles.Top
								 | System.Windows.Forms.AnchorStyles.Bottom
								 | System.Windows.Forms.AnchorStyles.Left;

			// dgvMercado
			dgvMercado.AllowUserToAddRows = false;
			dgvMercado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			dgvMercado.BackgroundColor = System.Drawing.Color.FromArgb(15, 37, 64);
			dgvMercado.BorderStyle = System.Windows.Forms.BorderStyle.None;
			dgvMercado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvMercado.Dock = System.Windows.Forms.DockStyle.Fill;
			dgvMercado.Location = new System.Drawing.Point(3, 19);
			dgvMercado.Name = "dgvMercado";
			dgvMercado.ReadOnly = true;
			dgvMercado.RowHeadersVisible = false;   // sin columna fantasma
			dgvMercado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			dgvMercado.Size = new System.Drawing.Size(504, 398);
			dgvMercado.TabIndex = 9;
			dgvMercado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			dgvMercado.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMercado_CellClick);

			// ── grpPortafolio ──────────────────────────────────────
			grpPortafolio.Controls.Add(dgvPortafolio);
			grpPortafolio.ForeColor = System.Drawing.SystemColors.Control;
			grpPortafolio.Location = new System.Drawing.Point(550, 155);
			grpPortafolio.Name = "grpPortafolio";
			grpPortafolio.Size = new System.Drawing.Size(510, 420);
			grpPortafolio.TabIndex = 8;
			grpPortafolio.TabStop = false;
			grpPortafolio.Text = "Mi Portafolio";
			grpPortafolio.Anchor = System.Windows.Forms.AnchorStyles.Top
									| System.Windows.Forms.AnchorStyles.Bottom
									| System.Windows.Forms.AnchorStyles.Left
									| System.Windows.Forms.AnchorStyles.Right;

			// dgvPortafolio
			dgvPortafolio.AllowUserToAddRows = false;
			dgvPortafolio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			dgvPortafolio.BackgroundColor = System.Drawing.Color.FromArgb(15, 37, 64);
			dgvPortafolio.BorderStyle = System.Windows.Forms.BorderStyle.None;
			dgvPortafolio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvPortafolio.Dock = System.Windows.Forms.DockStyle.Fill;
			dgvPortafolio.Location = new System.Drawing.Point(3, 19);
			dgvPortafolio.Name = "dgvPortafolio";
			dgvPortafolio.RowHeadersVisible = false;   // FIX: quita la columna en blanco
			dgvPortafolio.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			dgvPortafolio.Size = new System.Drawing.Size(504, 398);
			dgvPortafolio.TabIndex = 10;
			dgvPortafolio.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			dgvPortafolio.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPortafolio_CellClick);

			// ── FrmInversiones ─────────────────────────────────────
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(13, 27, 46);
			this.ClientSize = new System.Drawing.Size(1100, 600);
			this.Controls.Add(grpPortafolio);
			this.Controls.Add(grpMercado);
			this.Controls.Add(pnlCuenta);
			this.Controls.Add(pnlTitulo);
			this.Name = "FrmInversiones";
			this.Text = "FrmInversiones";
			this.Load += new System.EventHandler(this.FrmInversiones_Load);

			pnlTitulo.ResumeLayout(false);
			pnlTitulo.PerformLayout();
			pnlCuenta.ResumeLayout(false);
			pnlCuenta.PerformLayout();
			grpMercado.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvMercado).EndInit();
			grpPortafolio.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvPortafolio).EndInit();
			this.ResumeLayout(false);
		}

		#endregion

		private System.Windows.Forms.Panel pnlTitulo;
		private System.Windows.Forms.Button btnActualizar;
		private System.Windows.Forms.Label lblEstado;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.Panel pnlCuenta;
		private System.Windows.Forms.ComboBox cmbCuenta;
		private System.Windows.Forms.Label lblSaldo;
		private System.Windows.Forms.Label lblSaldoLabel;
		private System.Windows.Forms.Label lblCuentaLabel;
		private System.Windows.Forms.GroupBox grpMercado;
		private System.Windows.Forms.GroupBox grpPortafolio;
		private System.Windows.Forms.DataGridView dgvMercado;
		private System.Windows.Forms.DataGridView dgvPortafolio;
	}
}