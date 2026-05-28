namespace ProyectoMetaCapital.Formularios
{
    partial class FrmClienteDetalles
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
            grpDatos = new GroupBox();
            chkActivo = new CheckBox();
            label8 = new Label();
            label7 = new Label();
            txtTelefono = new TextBox();
            label6 = new Label();
            txtEmail = new TextBox();
            cmbPerfil = new ComboBox();
            label5 = new Label();
            txtApellidos = new TextBox();
            txtCodigo = new TextBox();
            txtNombres = new TextBox();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            txtContraseña = new TextBox();
            lblContraseña = new Label();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.InactiveCaption;
            lblTitulo.Location = new Point(299, 85);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(0, 32);
            lblTitulo.TabIndex = 30;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblContraseña);
            grpDatos.Controls.Add(txtContraseña);
            grpDatos.Controls.Add(chkActivo);
            grpDatos.Controls.Add(label8);
            grpDatos.Controls.Add(label7);
            grpDatos.Controls.Add(txtTelefono);
            grpDatos.Controls.Add(label6);
            grpDatos.Controls.Add(txtEmail);
            grpDatos.Controls.Add(cmbPerfil);
            grpDatos.Controls.Add(label5);
            grpDatos.Controls.Add(txtApellidos);
            grpDatos.Controls.Add(txtCodigo);
            grpDatos.Controls.Add(txtNombres);
            grpDatos.Controls.Add(label4);
            grpDatos.Controls.Add(label2);
            grpDatos.Controls.Add(label3);
            grpDatos.ForeColor = SystemColors.InactiveCaption;
            grpDatos.Location = new Point(116, 158);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(707, 279);
            grpDatos.TabIndex = 31;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos Personales";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkActivo.Location = new Point(367, 241);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(83, 29);
            chkActivo.TabIndex = 32;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.InactiveCaption;
            label8.Location = new Point(17, 223);
            label8.Name = "label8";
            label8.Size = new Size(90, 15);
            label8.TabIndex = 16;
            label8.Text = "Perfil de riesgo*";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.InactiveCaption;
            label7.Location = new Point(473, 93);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 15;
            label7.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.FromArgb(64, 64, 64);
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelefono.ForeColor = Color.Silver;
            txtTelefono.Location = new Point(473, 111);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(209, 32);
            txtTelefono.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.InactiveCaption;
            label6.Location = new Point(17, 93);
            label6.Name = "label6";
            label6.Size = new Size(36, 15);
            label6.TabIndex = 13;
            label6.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(64, 64, 64);
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.Silver;
            txtEmail.Location = new Point(17, 111);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(450, 32);
            txtEmail.TabIndex = 12;
            // 
            // cmbPerfil
            // 
            cmbPerfil.FormattingEnabled = true;
            cmbPerfil.Items.AddRange(new object[] { "AGRESIVO", "MODERADO", "CONSERVADOR" });
            cmbPerfil.Location = new Point(17, 241);
            cmbPerfil.Name = "cmbPerfil";
            cmbPerfil.Size = new Size(329, 23);
            cmbPerfil.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.InactiveCaption;
            label5.Location = new Point(408, 28);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 11;
            label5.Text = "Apellidos*";
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = Color.FromArgb(64, 64, 64);
            txtApellidos.BorderStyle = BorderStyle.None;
            txtApellidos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApellidos.ForeColor = Color.Silver;
            txtApellidos.Location = new Point(408, 47);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(274, 32);
            txtApellidos.TabIndex = 10;
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.White;
            txtCodigo.BorderStyle = BorderStyle.None;
            txtCodigo.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigo.ForeColor = Color.Silver;
            txtCodigo.Location = new Point(17, 47);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(95, 32);
            txtCodigo.TabIndex = 7;
            // 
            // txtNombres
            // 
            txtNombres.BackColor = Color.FromArgb(64, 64, 64);
            txtNombres.BorderStyle = BorderStyle.None;
            txtNombres.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombres.ForeColor = Color.Silver;
            txtNombres.Location = new Point(118, 47);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(274, 32);
            txtNombres.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.InactiveCaption;
            label4.Location = new Point(312, 47);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.InactiveCaption;
            label2.Location = new Point(17, 28);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 2;
            label2.Text = "Codigo*";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.InactiveCaption;
            label3.Location = new Point(118, 28);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 3;
            label3.Text = "Nombres*";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(28, 111, 212);
            btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(702, 443);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(121, 33);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(28, 111, 212);
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(575, 443);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(121, 33);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = Color.FromArgb(64, 64, 64);
            txtContraseña.BorderStyle = BorderStyle.None;
            txtContraseña.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContraseña.ForeColor = Color.Silver;
            txtContraseña.Location = new Point(17, 173);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(450, 32);
            txtContraseña.TabIndex = 33;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContraseña.ForeColor = SystemColors.InactiveCaption;
            lblContraseña.Location = new Point(17, 155);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(67, 15);
            lblContraseña.TabIndex = 34;
            lblContraseña.Text = "Contraseña";
            // 
            // FrmClienteDetalles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 27, 46);
            ClientSize = new Size(955, 617);
            Controls.Add(btnGuardar);
            Controls.Add(grpDatos);
            Controls.Add(btnCancelar);
            Controls.Add(lblTitulo);
            Name = "FrmClienteDetalles";
            Text = "FrmClienteDetalles";
            Load += FrmClienteDetalles_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblContraseña;
		private GroupBox grpDatos;
		private Button btnGuardar;
		private Button btnNuevoCliente;
		private TextBox txtCodigo;
		private Button btnCancelar;
		private Button btnBuscar;
		private Label label4;
		private ComboBox cmbPerfil;
		private Label label3;
		private Label label2;
		private Label label7;
		private TextBox txtTelefono;
		private Label label6;
		private TextBox txtEmail;
		private Label label5;
		private TextBox txtApellidos;
		private TextBox txtNombres;
		private CheckBox chkActivo;
		private Label label8;
		private Label lblTitulo;
        private TextBox txtContraseña;
    }
}