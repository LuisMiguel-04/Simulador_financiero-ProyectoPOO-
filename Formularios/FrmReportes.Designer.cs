namespace ProyectoMetaCapital.Formularios
{
    partial class FrmReportes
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
            lblTitulo = new Label();
            lblVistaLabel = new Label();
            btnAdmin = new Button();
            btnCliente = new Button();
            pnlTitulo = new Panel();
            lblTipoReporte = new Label();
            panel1 = new Panel();
            btnGenerar = new Button();
            dtpHasta = new DateTimePicker();
            cmbTipoReporte = new ComboBox();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            pnlKpis = new Panel();
            pnlKpi1 = new Panel();
            lblKpi1Valor = new Label();
            lblKpi1Titulo = new Label();
            pnlKpi2 = new Panel();
            lblKpi2Valor = new Label();
            lblKpi2Titulo = new Label();
            pnlKpi3 = new Panel();
            lblKpi3Valor = new Label();
            lblKpi3Titulo = new Label();
            pnlKpi4 = new Panel();
            lblKpi4Valor = new Label();
            lblKpi4Titulo = new Label();
            pnlContenido = new Panel();
            pnlCliente = new Panel();
            pnlDosColumnasCliente = new Panel();
            grpMiPortafolio = new GroupBox();
            dgvMiPortafolio = new DataGridView();
            grpMisCuentas = new GroupBox();
            dgvMisCuentas = new DataGridView();
            grpTransacciones = new GroupBox();
            dgvTransacciones = new DataGridView();
            pnlAdmin = new Panel();
            grpSaldoTipo = new GroupBox();
            dgvSaldoTipo = new DataGridView();
            grpEstadoClientes = new GroupBox();
            dgvEstadoClientes = new DataGridView();
            grpMisTransacciones = new GroupBox();
            dgvMisTransacciones = new DataGridView();
            pnlDosColumnas = new Panel();
            pnlTitulo.SuspendLayout();
            panel1.SuspendLayout();
            pnlKpis.SuspendLayout();
            pnlKpi1.SuspendLayout();
            pnlKpi2.SuspendLayout();
            pnlKpi3.SuspendLayout();
            pnlKpi4.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlCliente.SuspendLayout();
            pnlDosColumnasCliente.SuspendLayout();
            grpMiPortafolio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMiPortafolio).BeginInit();
            grpMisCuentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisCuentas).BeginInit();
            grpTransacciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransacciones).BeginInit();
            pnlAdmin.SuspendLayout();
            grpSaldoTipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSaldoTipo).BeginInit();
            grpEstadoClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstadoClientes).BeginInit();
            grpMisTransacciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisTransacciones).BeginInit();
            pnlDosColumnas.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.Control;
            lblTitulo.Location = new Point(18, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(183, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reportes financieros";
            // 
            // lblVistaLabel
            // 
            lblVistaLabel.AutoSize = true;
            lblVistaLabel.ForeColor = SystemColors.Control;
            lblVistaLabel.Location = new Point(414, 25);
            lblVistaLabel.Name = "lblVistaLabel";
            lblVistaLabel.Size = new Size(69, 15);
            lblVistaLabel.TabIndex = 1;
            lblVistaLabel.Text = "Vista como:";
            // 
            // btnAdmin
            // 
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.ForeColor = SystemColors.Control;
            btnAdmin.Location = new Point(521, 21);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(75, 23);
            btnAdmin.TabIndex = 2;
            btnAdmin.Text = "Admin";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnCliente
            // 
            btnCliente.FlatStyle = FlatStyle.Flat;
            btnCliente.ForeColor = SystemColors.Control;
            btnCliente.Location = new Point(631, 21);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(75, 23);
            btnCliente.TabIndex = 3;
            btnCliente.Text = "Cliente";
            btnCliente.UseVisualStyleBackColor = true;
            btnCliente.Click += btnCliente_Click;
            // 
            // pnlTitulo
            // 
            pnlTitulo.Controls.Add(btnCliente);
            pnlTitulo.Controls.Add(btnAdmin);
            pnlTitulo.Controls.Add(lblVistaLabel);
            pnlTitulo.Controls.Add(lblTitulo);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(800, 65);
            pnlTitulo.TabIndex = 4;
            // 
            // lblTipoReporte
            // 
            lblTipoReporte.AutoSize = true;
            lblTipoReporte.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTipoReporte.ForeColor = SystemColors.Control;
            lblTipoReporte.Location = new Point(18, 12);
            lblTipoReporte.Name = "lblTipoReporte";
            lblTipoReporte.Size = new Size(142, 25);
            lblTipoReporte.TabIndex = 4;
            lblTipoReporte.Text = "Tipo de reporte";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnGenerar);
            panel1.Controls.Add(lblTipoReporte);
            panel1.Controls.Add(dtpHasta);
            panel1.Controls.Add(cmbTipoReporte);
            panel1.Controls.Add(lblDesde);
            panel1.Controls.Add(dtpDesde);
            panel1.Controls.Add(lblHasta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 65);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 65);
            panel1.TabIndex = 4;
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.FromArgb(13, 27, 46);
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.ForeColor = SystemColors.ControlLight;
            btnGenerar.Location = new Point(656, 19);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(101, 25);
            btnGenerar.TabIndex = 5;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(549, 18);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(78, 23);
            dtpHasta.TabIndex = 9;
            // 
            // cmbTipoReporte
            // 
            cmbTipoReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoReporte.FormattingEnabled = true;
            cmbTipoReporte.Location = new Point(166, 14);
            cmbTipoReporte.Name = "cmbTipoReporte";
            cmbTipoReporte.Size = new Size(121, 23);
            cmbTipoReporte.TabIndex = 5;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDesde.ForeColor = SystemColors.Control;
            lblDesde.Location = new Point(319, 14);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(64, 25);
            lblDesde.TabIndex = 6;
            lblDesde.Text = "Desde";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(389, 16);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(78, 23);
            dtpDesde.TabIndex = 8;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHasta.ForeColor = SystemColors.Control;
            lblHasta.Location = new Point(484, 16);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(59, 25);
            lblHasta.TabIndex = 7;
            lblHasta.Text = "Hasta";
            // 
            // pnlKpis
            // 
            pnlKpis.Controls.Add(pnlKpi4);
            pnlKpis.Controls.Add(pnlKpi3);
            pnlKpis.Controls.Add(pnlKpi2);
            pnlKpis.Controls.Add(pnlKpi1);
            pnlKpis.Dock = DockStyle.Top;
            pnlKpis.Location = new Point(0, 130);
            pnlKpis.Name = "pnlKpis";
            pnlKpis.Size = new Size(800, 90);
            pnlKpis.TabIndex = 5;
            // 
            // pnlKpi1
            // 
            pnlKpi1.Controls.Add(lblKpi1Valor);
            pnlKpi1.Controls.Add(lblKpi1Titulo);
            pnlKpi1.Location = new Point(12, 16);
            pnlKpi1.Name = "pnlKpi1";
            pnlKpi1.Size = new Size(190, 60);
            pnlKpi1.TabIndex = 0;
            // 
            // lblKpi1Valor
            // 
            lblKpi1Valor.AutoSize = true;
            lblKpi1Valor.ForeColor = SystemColors.Control;
            lblKpi1Valor.Location = new Point(116, 10);
            lblKpi1Valor.Name = "lblKpi1Valor";
            lblKpi1Valor.Size = new Size(13, 15);
            lblKpi1Valor.TabIndex = 5;
            lblKpi1Valor.Text = "0";
            lblKpi1Valor.Click += label1_Click;
            // 
            // lblKpi1Titulo
            // 
            lblKpi1Titulo.AutoSize = true;
            lblKpi1Titulo.ForeColor = Color.LightSkyBlue;
            lblKpi1Titulo.Location = new Point(12, 10);
            lblKpi1Titulo.Name = "lblKpi1Titulo";
            lblKpi1Titulo.Size = new Size(89, 15);
            lblKpi1Titulo.TabIndex = 4;
            lblKpi1Titulo.Text = "Clientes activos";
            // 
            // pnlKpi2
            // 
            pnlKpi2.Controls.Add(lblKpi2Valor);
            pnlKpi2.Controls.Add(lblKpi2Titulo);
            pnlKpi2.Location = new Point(208, 16);
            pnlKpi2.Name = "pnlKpi2";
            pnlKpi2.Size = new Size(190, 60);
            pnlKpi2.TabIndex = 6;
            // 
            // lblKpi2Valor
            // 
            lblKpi2Valor.AutoSize = true;
            lblKpi2Valor.ForeColor = SystemColors.Control;
            lblKpi2Valor.Location = new Point(116, 10);
            lblKpi2Valor.Name = "lblKpi2Valor";
            lblKpi2Valor.Size = new Size(13, 15);
            lblKpi2Valor.TabIndex = 5;
            lblKpi2Valor.Text = "0";
            // 
            // lblKpi2Titulo
            // 
            lblKpi2Titulo.AutoSize = true;
            lblKpi2Titulo.ForeColor = Color.LightSkyBlue;
            lblKpi2Titulo.Location = new Point(19, 10);
            lblKpi2Titulo.Name = "lblKpi2Titulo";
            lblKpi2Titulo.Size = new Size(77, 15);
            lblKpi2Titulo.TabIndex = 4;
            lblKpi2Titulo.Text = "Total cuentas";
            // 
            // pnlKpi3
            // 
            pnlKpi3.Controls.Add(lblKpi3Valor);
            pnlKpi3.Controls.Add(lblKpi3Titulo);
            pnlKpi3.Location = new Point(406, 16);
            pnlKpi3.Name = "pnlKpi3";
            pnlKpi3.Size = new Size(190, 60);
            pnlKpi3.TabIndex = 6;
            // 
            // lblKpi3Valor
            // 
            lblKpi3Valor.AutoSize = true;
            lblKpi3Valor.BackColor = Color.FromArgb(13, 27, 46);
            lblKpi3Valor.ForeColor = Color.FromArgb(77, 214, 160);
            lblKpi3Valor.Location = new Point(116, 10);
            lblKpi3Valor.Name = "lblKpi3Valor";
            lblKpi3Valor.Size = new Size(13, 15);
            lblKpi3Valor.TabIndex = 5;
            lblKpi3Valor.Text = "0";
            // 
            // lblKpi3Titulo
            // 
            lblKpi3Titulo.AutoSize = true;
            lblKpi3Titulo.ForeColor = Color.LightSkyBlue;
            lblKpi3Titulo.Location = new Point(27, 10);
            lblKpi3Titulo.Name = "lblKpi3Titulo";
            lblKpi3Titulo.Size = new Size(63, 15);
            lblKpi3Titulo.TabIndex = 4;
            lblKpi3Titulo.Text = "Saldo total";
            // 
            // pnlKpi4
            // 
            pnlKpi4.Controls.Add(lblKpi4Valor);
            pnlKpi4.Controls.Add(lblKpi4Titulo);
            pnlKpi4.Location = new Point(602, 16);
            pnlKpi4.Name = "pnlKpi4";
            pnlKpi4.Size = new Size(190, 60);
            pnlKpi4.TabIndex = 7;
            // 
            // lblKpi4Valor
            // 
            lblKpi4Valor.AutoSize = true;
            lblKpi4Valor.BackColor = Color.FromArgb(13, 27, 46);
            lblKpi4Valor.ForeColor = Color.FromArgb(77, 214, 160);
            lblKpi4Valor.Location = new Point(116, 10);
            lblKpi4Valor.Name = "lblKpi4Valor";
            lblKpi4Valor.Size = new Size(13, 15);
            lblKpi4Valor.TabIndex = 5;
            lblKpi4Valor.Text = "0";
            // 
            // lblKpi4Titulo
            // 
            lblKpi4Titulo.AutoSize = true;
            lblKpi4Titulo.ForeColor = Color.LightSkyBlue;
            lblKpi4Titulo.Location = new Point(27, 10);
            lblKpi4Titulo.Name = "lblKpi4Titulo";
            lblKpi4Titulo.Size = new Size(81, 15);
            lblKpi4Titulo.TabIndex = 4;
            lblKpi4Titulo.Text = "Transacciones";
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(pnlAdmin);
            pnlContenido.Controls.Add(pnlCliente);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 220);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(800, 232);
            pnlContenido.TabIndex = 8;
            // 
            // pnlCliente
            // 
            pnlCliente.BackColor = Color.Transparent;
            pnlCliente.Controls.Add(pnlDosColumnasCliente);
            pnlCliente.Dock = DockStyle.Fill;
            pnlCliente.Location = new Point(0, 0);
            pnlCliente.Name = "pnlCliente";
            pnlCliente.Size = new Size(800, 232);
            pnlCliente.TabIndex = 0;
            // 
            // pnlDosColumnasCliente
            // 
            pnlDosColumnasCliente.Controls.Add(grpMisTransacciones);
            pnlDosColumnasCliente.Controls.Add(grpMisCuentas);
            pnlDosColumnasCliente.Controls.Add(grpMiPortafolio);
            pnlDosColumnasCliente.Dock = DockStyle.Top;
            pnlDosColumnasCliente.Location = new Point(0, 0);
            pnlDosColumnasCliente.Name = "pnlDosColumnasCliente";
            pnlDosColumnasCliente.Size = new Size(800, 280);
            pnlDosColumnasCliente.TabIndex = 0;
            // 
            // grpMiPortafolio
            // 
            grpMiPortafolio.Controls.Add(dgvMiPortafolio);
            grpMiPortafolio.ForeColor = SystemColors.Control;
            grpMiPortafolio.Location = new Point(279, 30);
            grpMiPortafolio.Name = "grpMiPortafolio";
            grpMiPortafolio.Size = new Size(200, 138);
            grpMiPortafolio.TabIndex = 2;
            grpMiPortafolio.TabStop = false;
            grpMiPortafolio.Text = "Mi portafolio";
            // 
            // dgvMiPortafolio
            // 
            dgvMiPortafolio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMiPortafolio.Dock = DockStyle.Fill;
            dgvMiPortafolio.Location = new Point(3, 19);
            dgvMiPortafolio.Name = "dgvMiPortafolio";
            dgvMiPortafolio.Size = new Size(194, 116);
            dgvMiPortafolio.TabIndex = 0;
            // 
            // grpMisCuentas
            // 
            grpMisCuentas.Controls.Add(dgvMisCuentas);
            grpMisCuentas.ForeColor = SystemColors.Control;
            grpMisCuentas.Location = new Point(543, 30);
            grpMisCuentas.Name = "grpMisCuentas";
            grpMisCuentas.Size = new Size(200, 138);
            grpMisCuentas.TabIndex = 3;
            grpMisCuentas.TabStop = false;
            grpMisCuentas.Text = "Estado de mis cuentas";
            // 
            // dgvMisCuentas
            // 
            dgvMisCuentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMisCuentas.Dock = DockStyle.Fill;
            dgvMisCuentas.Location = new Point(3, 19);
            dgvMisCuentas.Name = "dgvMisCuentas";
            dgvMisCuentas.Size = new Size(194, 116);
            dgvMisCuentas.TabIndex = 0;
            // 
            // grpTransacciones
            // 
            grpTransacciones.Controls.Add(dgvTransacciones);
            grpTransacciones.ForeColor = SystemColors.Control;
            grpTransacciones.Location = new Point(28, 48);
            grpTransacciones.Name = "grpTransacciones";
            grpTransacciones.Size = new Size(235, 138);
            grpTransacciones.TabIndex = 9;
            grpTransacciones.TabStop = false;
            grpTransacciones.Text = "Transacciones recientes";
            // 
            // dgvTransacciones
            // 
            dgvTransacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransacciones.Dock = DockStyle.Fill;
            dgvTransacciones.Location = new Point(3, 19);
            dgvTransacciones.Name = "dgvTransacciones";
            dgvTransacciones.Size = new Size(229, 116);
            dgvTransacciones.TabIndex = 0;
            // 
            // pnlAdmin
            // 
            pnlAdmin.BackColor = Color.Transparent;
            pnlAdmin.Controls.Add(pnlDosColumnas);
            pnlAdmin.Dock = DockStyle.Fill;
            pnlAdmin.Location = new Point(0, 0);
            pnlAdmin.Name = "pnlAdmin";
            pnlAdmin.Size = new Size(800, 232);
            pnlAdmin.TabIndex = 0;
            // 
            // grpSaldoTipo
            // 
            grpSaldoTipo.Controls.Add(dgvSaldoTipo);
            grpSaldoTipo.ForeColor = SystemColors.Control;
            grpSaldoTipo.Location = new Point(285, 48);
            grpSaldoTipo.Name = "grpSaldoTipo";
            grpSaldoTipo.Size = new Size(239, 138);
            grpSaldoTipo.TabIndex = 10;
            grpSaldoTipo.TabStop = false;
            grpSaldoTipo.Text = "Saldo por tipo de cuenta";
            // 
            // dgvSaldoTipo
            // 
            dgvSaldoTipo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaldoTipo.Dock = DockStyle.Fill;
            dgvSaldoTipo.Location = new Point(3, 19);
            dgvSaldoTipo.Name = "dgvSaldoTipo";
            dgvSaldoTipo.Size = new Size(233, 116);
            dgvSaldoTipo.TabIndex = 0;
            // 
            // grpEstadoClientes
            // 
            grpEstadoClientes.Controls.Add(dgvEstadoClientes);
            grpEstadoClientes.ForeColor = SystemColors.Control;
            grpEstadoClientes.Location = new Point(549, 48);
            grpEstadoClientes.Name = "grpEstadoClientes";
            grpEstadoClientes.Size = new Size(239, 138);
            grpEstadoClientes.TabIndex = 11;
            grpEstadoClientes.TabStop = false;
            grpEstadoClientes.Text = "Estado de todos los clientes";
            // 
            // dgvEstadoClientes
            // 
            dgvEstadoClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstadoClientes.Dock = DockStyle.Fill;
            dgvEstadoClientes.Location = new Point(3, 19);
            dgvEstadoClientes.Name = "dgvEstadoClientes";
            dgvEstadoClientes.Size = new Size(233, 116);
            dgvEstadoClientes.TabIndex = 0;
            // 
            // grpMisTransacciones
            // 
            grpMisTransacciones.Controls.Add(dgvMisTransacciones);
            grpMisTransacciones.ForeColor = SystemColors.Control;
            grpMisTransacciones.Location = new Point(52, 30);
            grpMisTransacciones.Name = "grpMisTransacciones";
            grpMisTransacciones.Size = new Size(200, 138);
            grpMisTransacciones.TabIndex = 1;
            grpMisTransacciones.TabStop = false;
            grpMisTransacciones.Text = "Mis transacciones";
            // 
            // dgvMisTransacciones
            // 
            dgvMisTransacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMisTransacciones.Dock = DockStyle.Fill;
            dgvMisTransacciones.Location = new Point(3, 19);
            dgvMisTransacciones.Name = "dgvMisTransacciones";
            dgvMisTransacciones.Size = new Size(194, 116);
            dgvMisTransacciones.TabIndex = 0;
            // 
            // pnlDosColumnas
            // 
            pnlDosColumnas.Controls.Add(grpEstadoClientes);
            pnlDosColumnas.Controls.Add(grpSaldoTipo);
            pnlDosColumnas.Controls.Add(grpTransacciones);
            pnlDosColumnas.Dock = DockStyle.Fill;
            pnlDosColumnas.Location = new Point(0, 0);
            pnlDosColumnas.Name = "pnlDosColumnas";
            pnlDosColumnas.Size = new Size(800, 232);
            pnlDosColumnas.TabIndex = 0;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 27, 46);
            ClientSize = new Size(800, 452);
            Controls.Add(pnlContenido);
            Controls.Add(pnlKpis);
            Controls.Add(panel1);
            Controls.Add(pnlTitulo);
            Name = "FrmReportes";
            Text = "FrmReportes";
            Load += FrmReportes_Load;
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlKpis.ResumeLayout(false);
            pnlKpi1.ResumeLayout(false);
            pnlKpi1.PerformLayout();
            pnlKpi2.ResumeLayout(false);
            pnlKpi2.PerformLayout();
            pnlKpi3.ResumeLayout(false);
            pnlKpi3.PerformLayout();
            pnlKpi4.ResumeLayout(false);
            pnlKpi4.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlCliente.ResumeLayout(false);
            pnlDosColumnasCliente.ResumeLayout(false);
            grpMiPortafolio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMiPortafolio).EndInit();
            grpMisCuentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisCuentas).EndInit();
            grpTransacciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTransacciones).EndInit();
            pnlAdmin.ResumeLayout(false);
            grpSaldoTipo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSaldoTipo).EndInit();
            grpEstadoClientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEstadoClientes).EndInit();
            grpMisTransacciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMisTransacciones).EndInit();
            pnlDosColumnas.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblVistaLabel;
        private Button btnAdmin;
        private Button btnCliente;
        private Panel pnlTitulo;
        private Label lblTipoReporte;
        private Panel panel1;
        private Button btnGenerar;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private Label lblDesde;
        private ComboBox cmbTipoReporte;
        private Panel pnlKpis;
        private Panel pnlKpi1;
        private Label lblKpi1Titulo;
        private Label lblKpi1Valor;
        private Panel pnlKpi3;
        private Label lblKpi3Valor;
        private Label lblKpi3Titulo;
        private Panel pnlKpi2;
        private Label lblKpi2Valor;
        private Label lblKpi2Titulo;
        private Panel pnlKpi4;
        private Label lblKpi4Valor;
        private Label lblKpi4Titulo;
        private Panel pnlContenido;
        private Panel pnlCliente;
        private Panel pnlDosColumnasCliente;
        private GroupBox grpMisCuentas;
        private DataGridView dgvMisCuentas;
        private GroupBox grpMiPortafolio;
        private DataGridView dgvMiPortafolio;
        private Panel pnlAdmin;
        private Panel pnlDosColumnas;
        private GroupBox grpMisTransacciones;
        private DataGridView dgvMisTransacciones;
        private GroupBox grpEstadoClientes;
        private DataGridView dgvEstadoClientes;
        private GroupBox grpSaldoTipo;
        private DataGridView dgvSaldoTipo;
        private GroupBox grpTransacciones;
        private DataGridView dgvTransacciones;
    }
}