namespace ProyectoMetaCapital.Formularios
{
    partial class FrmInversiones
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
            pnlTitulo = new Panel();
            btnActualizar = new Button();
            lblEstado = new Label();
            lblTitulo = new Label();
            pnlCuenta = new Panel();
            lblSaldo = new Label();
            lblSaldoLabel = new Label();
            lblCuentaLabel = new Label();
            cmbCuenta = new ComboBox();
            grpMercado = new GroupBox();
            dgvMercado = new DataGridView();
            grpPortafolio = new GroupBox();
            dgvPortafolio = new DataGridView();
            pnlTitulo.SuspendLayout();
            pnlCuenta.SuspendLayout();
            grpMercado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMercado).BeginInit();
            grpPortafolio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPortafolio).BeginInit();
            SuspendLayout();
            // 
            // pnlTitulo
            // 
            pnlTitulo.Controls.Add(btnActualizar);
            pnlTitulo.Controls.Add(lblEstado);
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(800, 70);
            pnlTitulo.TabIndex = 0;
            pnlTitulo.Paint += pnlTitulo_Paint;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(669, 23);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(98, 30);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = SystemColors.Control;
            lblEstado.Location = new Point(568, 31);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(81, 15);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "⟳ Cargando...";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.Control;
            lblTitulo.Location = new Point(52, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(117, 30);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Inversiones";
            // 
            // pnlCuenta
            // 
            pnlCuenta.Controls.Add(lblSaldo);
            pnlCuenta.Controls.Add(lblSaldoLabel);
            pnlCuenta.Controls.Add(lblCuentaLabel);
            pnlCuenta.Controls.Add(cmbCuenta);
            pnlCuenta.Dock = DockStyle.Top;
            pnlCuenta.Location = new Point(0, 70);
            pnlCuenta.Name = "pnlCuenta";
            pnlCuenta.Size = new Size(800, 70);
            pnlCuenta.TabIndex = 3;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.ForeColor = Color.FromArgb(77, 214, 160);
            lblSaldo.Location = new Point(560, 36);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(19, 15);
            lblSaldo.TabIndex = 6;
            lblSaldo.Text = "$0";
            // 
            // lblSaldoLabel
            // 
            lblSaldoLabel.AutoSize = true;
            lblSaldoLabel.ForeColor = SystemColors.Control;
            lblSaldoLabel.Location = new Point(522, 10);
            lblSaldoLabel.Name = "lblSaldoLabel";
            lblSaldoLabel.Size = new Size(94, 15);
            lblSaldoLabel.TabIndex = 5;
            lblSaldoLabel.Text = "Saldo disponible";
            // 
            // lblCuentaLabel
            // 
            lblCuentaLabel.AutoSize = true;
            lblCuentaLabel.ForeColor = SystemColors.Control;
            lblCuentaLabel.Location = new Point(52, 10);
            lblCuentaLabel.Name = "lblCuentaLabel";
            lblCuentaLabel.Size = new Size(112, 15);
            lblCuentaLabel.TabIndex = 4;
            lblCuentaLabel.Text = "Cuenta de inversion";
            // 
            // cmbCuenta
            // 
            cmbCuenta.FormattingEnabled = true;
            cmbCuenta.Location = new Point(52, 28);
            cmbCuenta.Name = "cmbCuenta";
            cmbCuenta.Size = new Size(198, 23);
            cmbCuenta.TabIndex = 4;
            cmbCuenta.SelectedIndexChanged += cmbCuenta_SelectedIndexChanged;
            // 
            // grpMercado
            // 
            grpMercado.Controls.Add(dgvMercado);
            grpMercado.ForeColor = SystemColors.Control;
            grpMercado.Location = new Point(23, 183);
            grpMercado.Name = "grpMercado";
            grpMercado.Size = new Size(372, 207);
            grpMercado.TabIndex = 7;
            grpMercado.TabStop = false;
            grpMercado.Text = "Mercado Disponible";
            // 
            // dgvMercado
            // 
            dgvMercado.AllowUserToAddRows = false;
            dgvMercado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMercado.BackgroundColor = Color.FromArgb(15, 37, 64);
            dgvMercado.BorderStyle = BorderStyle.None;
            dgvMercado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMercado.Dock = DockStyle.Fill;
            dgvMercado.Location = new Point(3, 19);
            dgvMercado.Name = "dgvMercado";
            dgvMercado.ReadOnly = true;
            dgvMercado.RowHeadersVisible = false;
            dgvMercado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMercado.Size = new Size(366, 185);
            dgvMercado.TabIndex = 9;
            dgvMercado.CellClick += dgvMercado_CellClick;
            // 
            // grpPortafolio
            // 
            grpPortafolio.Controls.Add(dgvPortafolio);
            grpPortafolio.ForeColor = SystemColors.Control;
            grpPortafolio.Location = new Point(414, 183);
            grpPortafolio.Name = "grpPortafolio";
            grpPortafolio.Size = new Size(353, 207);
            grpPortafolio.TabIndex = 8;
            grpPortafolio.TabStop = false;
            grpPortafolio.Text = "Mi Portafolio";
            // 
            // dgvPortafolio
            // 
            dgvPortafolio.BackgroundColor = Color.FromArgb(15, 37, 64);
            dgvPortafolio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPortafolio.Dock = DockStyle.Fill;
            dgvPortafolio.Location = new Point(3, 19);
            dgvPortafolio.Name = "dgvPortafolio";
            dgvPortafolio.Size = new Size(347, 185);
            dgvPortafolio.TabIndex = 10;
            dgvPortafolio.CellClick += dgvPortafolio_CellClick;
            // 
            // FrmInversiones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 27, 46);
            ClientSize = new Size(800, 442);
            Controls.Add(grpPortafolio);
            Controls.Add(grpMercado);
            Controls.Add(pnlCuenta);
            Controls.Add(pnlTitulo);
            Name = "FrmInversiones";
            Text = "FrmInversiones";
            Load += FrmInversiones_Load;
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            pnlCuenta.ResumeLayout(false);
            pnlCuenta.PerformLayout();
            grpMercado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMercado).EndInit();
            grpPortafolio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPortafolio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitulo;
        private Button btnActualizar;
        private Label lblEstado;
        private Label lblTitulo;
        private Panel pnlCuenta;
        private ComboBox cmbCuenta;
        private Label lblSaldo;
        private Label lblSaldoLabel;
        private Label lblCuentaLabel;
        private GroupBox grpMercado;
        private GroupBox grpPortafolio;
        private DataGridView dgvMercado;
        private DataGridView dgvPortafolio;
    }
}