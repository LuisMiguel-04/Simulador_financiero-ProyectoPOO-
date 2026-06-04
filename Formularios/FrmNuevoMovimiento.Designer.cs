namespace ProyectoMetaCapital.Formularios
{
	partial class FrmNuevoMovimiento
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
			btnSalir = new Button();
			lblCuenta = new Label();
			lblMovimientos = new Label();
			label1 = new Label();
			cmbTipo = new ComboBox();
			label2 = new Label();
			label3 = new Label();
			txtMonto = new TextBox();
			txtDescripcion = new TextBox();
			btnGuardar = new Button();
			btnCancelar = new Button();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.Controls.Add(btnSalir);
			panel1.Controls.Add(lblCuenta);
			panel1.Controls.Add(lblMovimientos);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(520, 101);
			panel1.TabIndex = 0;
			// 
			// btnSalir
			// 
			btnSalir.BackColor = SystemColors.ControlDarkDark;
			btnSalir.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnSalir.FlatAppearance.BorderSize = 0;
			btnSalir.FlatStyle = FlatStyle.Flat;
			btnSalir.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSalir.ForeColor = Color.White;
			btnSalir.Location = new Point(447, 27);
			btnSalir.Name = "btnSalir";
			btnSalir.Size = new Size(37, 32);
			btnSalir.TabIndex = 17;
			btnSalir.Text = "X";
			btnSalir.UseVisualStyleBackColor = false;
			btnSalir.Click += btnCancelar_Click;
			// 
			// lblCuenta
			// 
			lblCuenta.AutoSize = true;
			lblCuenta.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblCuenta.ForeColor = SystemColors.InactiveCaption;
			lblCuenta.Location = new Point(12, 51);
			lblCuenta.Name = "lblCuenta";
			lblCuenta.Size = new Size(0, 20);
			lblCuenta.TabIndex = 8;
			// 
			// lblMovimientos
			// 
			lblMovimientos.AutoSize = true;
			lblMovimientos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMovimientos.ForeColor = Color.LightSkyBlue;
			lblMovimientos.Location = new Point(12, 9);
			lblMovimientos.Name = "lblMovimientos";
			lblMovimientos.Size = new Size(242, 32);
			lblMovimientos.TabIndex = 7;
			lblMovimientos.Text = "Registrar movimiento";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.InactiveCaption;
			label1.Location = new Point(29, 123);
			label1.Name = "label1";
			label1.Size = new Size(158, 20);
			label1.TabIndex = 8;
			label1.Text = "TIPO DE MOVIMIENTO";
			// 
			// cmbTipo
			// 
			cmbTipo.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTipo.ForeColor = SystemColors.InactiveCaption;
			cmbTipo.FormattingEnabled = true;
			cmbTipo.Location = new Point(29, 146);
			cmbTipo.Name = "cmbTipo";
			cmbTipo.Size = new Size(455, 38);
			cmbTipo.TabIndex = 9;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.ForeColor = SystemColors.InactiveCaption;
			label2.Location = new Point(29, 211);
			label2.Name = "label2";
			label2.Size = new Size(84, 20);
			label2.TabIndex = 10;
			label2.Text = "MONTO ($)";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = SystemColors.InactiveCaption;
			label3.Location = new Point(29, 297);
			label3.Name = "label3";
			label3.Size = new Size(186, 20);
			label3.TabIndex = 12;
			label3.Text = "DESCRIPCION (OPCIONAL)";
			// 
			// txtMonto
			// 
			txtMonto.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtMonto.ForeColor = SystemColors.InactiveCaption;
			txtMonto.Location = new Point(29, 234);
			txtMonto.Name = "txtMonto";
			txtMonto.Size = new Size(455, 35);
			txtMonto.TabIndex = 13;
			// 
			// txtDescripcion
			// 
			txtDescripcion.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtDescripcion.ForeColor = SystemColors.InactiveCaption;
			txtDescripcion.Location = new Point(29, 330);
			txtDescripcion.Name = "txtDescripcion";
			txtDescripcion.Size = new Size(455, 35);
			txtDescripcion.TabIndex = 14;
			// 
			// btnGuardar
			// 
			btnGuardar.BackColor = Color.FromArgb(28, 111, 212);
			btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnGuardar.FlatAppearance.BorderSize = 0;
			btnGuardar.FlatStyle = FlatStyle.Flat;
			btnGuardar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnGuardar.ForeColor = Color.White;
			btnGuardar.Location = new Point(363, 390);
			btnGuardar.Name = "btnGuardar";
			btnGuardar.Size = new Size(121, 33);
			btnGuardar.TabIndex = 15;
			btnGuardar.Text = "Guardar";
			btnGuardar.UseVisualStyleBackColor = false;
			btnGuardar.Click += btnGuardar_Click;
			// 
			// btnCancelar
			// 
			btnCancelar.BackColor = SystemColors.ControlDarkDark;
			btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
			btnCancelar.FlatAppearance.BorderSize = 0;
			btnCancelar.FlatStyle = FlatStyle.Flat;
			btnCancelar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnCancelar.ForeColor = Color.White;
			btnCancelar.Location = new Point(236, 390);
			btnCancelar.Name = "btnCancelar";
			btnCancelar.Size = new Size(121, 33);
			btnCancelar.TabIndex = 16;
			btnCancelar.Text = "Cancelar";
			btnCancelar.UseVisualStyleBackColor = false;
			btnCancelar.Click += btnCancelar_Click;
			// 
			// FrmNuevoMovimiento
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(520, 446);
			Controls.Add(btnCancelar);
			Controls.Add(btnGuardar);
			Controls.Add(txtDescripcion);
			Controls.Add(txtMonto);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(cmbTipo);
			Controls.Add(label1);
			Controls.Add(panel1);
			Name = "FrmNuevoMovimiento";
			Text = "FrmNuevoMovimiento";
			Load += FrmNuevoMovimiento_Load;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Panel panel1;
		private Label lblMovimientos;
		private Label lblCuenta;
		private Label label1;
		private ComboBox cmbTipo;
		private Label label2;
		private Label label3;
		private TextBox txtMonto;
		private TextBox txtDescripcion;
		private Button btnSalir;
		private Button btnGuardar;
		private Button btnCancelar;
	}
}