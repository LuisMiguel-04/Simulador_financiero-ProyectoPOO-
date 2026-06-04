namespace ProyectoMetaCapital.Formularios
{
	partial class FrmRecuperarContrasena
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
			pnlTokenGenerado = new System.Windows.Forms.GroupBox();
			lblInfoUsuario = new System.Windows.Forms.Label();
			lblTokenTitulo = new System.Windows.Forms.Label();
			lblTokenValor = new System.Windows.Forms.Label();
			lblExpiracion = new System.Windows.Forms.Label();
			pnlCambioContrasena = new System.Windows.Forms.GroupBox();
			lblEstado = new System.Windows.Forms.Label();
			lblCodigo = new System.Windows.Forms.Label();
			txtCodigo = new System.Windows.Forms.TextBox();
			lblNuevaClave = new System.Windows.Forms.Label();
			txtNuevaClave = new System.Windows.Forms.TextBox();
			lblConfirmar = new System.Windows.Forms.Label();
			txtConfirmar = new System.Windows.Forms.TextBox();
			lblMensajeError = new System.Windows.Forms.Label();
			btnCancelar = new System.Windows.Forms.Button();
			btnCambiar = new System.Windows.Forms.Button();

			pnlTokenGenerado.SuspendLayout();
			pnlCambioContrasena.SuspendLayout();
			this.SuspendLayout();

			// pnlTokenGenerado
			pnlTokenGenerado.Controls.Add(lblInfoUsuario);
			pnlTokenGenerado.Controls.Add(lblTokenTitulo);
			pnlTokenGenerado.Controls.Add(lblTokenValor);
			pnlTokenGenerado.Controls.Add(lblExpiracion);
			pnlTokenGenerado.Location = new System.Drawing.Point(14, 14);
			pnlTokenGenerado.Name = "pnlTokenGenerado";
			pnlTokenGenerado.Size = new System.Drawing.Size(390, 190);
			pnlTokenGenerado.TabIndex = 0;
			pnlTokenGenerado.TabStop = false;
			pnlTokenGenerado.Text = "Código de recuperación generado";
			pnlTokenGenerado.ForeColor = System.Drawing.Color.FromArgb(122, 168, 216);
			pnlTokenGenerado.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblInfoUsuario
			lblInfoUsuario.Location = new System.Drawing.Point(12, 22);
			lblInfoUsuario.Name = "lblInfoUsuario";
			lblInfoUsuario.Size = new System.Drawing.Size(366, 72);
			lblInfoUsuario.TabIndex = 0;
			lblInfoUsuario.Text = "(usuario)";
			lblInfoUsuario.ForeColor = System.Drawing.Color.FromArgb(138, 176, 212);
			lblInfoUsuario.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblTokenTitulo
			lblTokenTitulo.Location = new System.Drawing.Point(12, 100);
			lblTokenTitulo.Name = "lblTokenTitulo";
			lblTokenTitulo.AutoSize = true;
			lblTokenTitulo.TabIndex = 1;
			lblTokenTitulo.Text = "Código temporal (válido 15 min):";
			lblTokenTitulo.ForeColor = System.Drawing.Color.FromArgb(90, 138, 184);
			lblTokenTitulo.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblTokenValor - grande y en azul para que sea fácil de leer
			lblTokenValor.Location = new System.Drawing.Point(12, 122);
			lblTokenValor.Name = "lblTokenValor";
			lblTokenValor.AutoSize = true;
			lblTokenValor.TabIndex = 2;
			lblTokenValor.Text = "------";
			lblTokenValor.ForeColor = System.Drawing.Color.FromArgb(74, 158, 255);
			lblTokenValor.Font = new System.Drawing.Font("Consolas", 22F, System.Drawing.FontStyle.Bold);

			// lblExpiracion
			lblExpiracion.Location = new System.Drawing.Point(12, 160);
			lblExpiracion.Name = "lblExpiracion";
			lblExpiracion.AutoSize = true;
			lblExpiracion.TabIndex = 3;
			lblExpiracion.Text = "Expira en 15 minutos";
			lblExpiracion.ForeColor = System.Drawing.Color.FromArgb(58, 106, 154);
			lblExpiracion.Font = new System.Drawing.Font("Segoe UI", 8.5F);

			// pnlCambioContrasena
			pnlCambioContrasena.Controls.Add(lblEstado);
			pnlCambioContrasena.Controls.Add(lblCodigo);
			pnlCambioContrasena.Controls.Add(txtCodigo);
			pnlCambioContrasena.Controls.Add(lblNuevaClave);
			pnlCambioContrasena.Controls.Add(txtNuevaClave);
			pnlCambioContrasena.Controls.Add(lblConfirmar);
			pnlCambioContrasena.Controls.Add(txtConfirmar);
			pnlCambioContrasena.Controls.Add(lblMensajeError);
			pnlCambioContrasena.Controls.Add(btnCancelar);
			pnlCambioContrasena.Controls.Add(btnCambiar);
			pnlCambioContrasena.Location = new System.Drawing.Point(14, 216);
			pnlCambioContrasena.Name = "pnlCambioContrasena";
			pnlCambioContrasena.Size = new System.Drawing.Size(390, 220);
			pnlCambioContrasena.TabIndex = 1;
			pnlCambioContrasena.TabStop = false;
			pnlCambioContrasena.Text = "Cambiar contraseña";
			pnlCambioContrasena.ForeColor = System.Drawing.Color.FromArgb(122, 168, 216);
			pnlCambioContrasena.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblEstado - cambia de color cuando la operación es exitosa
			lblEstado.Location = new System.Drawing.Point(12, 24);
			lblEstado.Name = "lblEstado";
			lblEstado.AutoSize = true;
			lblEstado.TabIndex = 0;
			lblEstado.Text = "Pendiente de verificación";
			lblEstado.ForeColor = System.Drawing.Color.FromArgb(74, 158, 255);
			lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblCodigo
			lblCodigo.Location = new System.Drawing.Point(12, 54);
			lblCodigo.Name = "lblCodigo";
			lblCodigo.AutoSize = true;
			lblCodigo.TabIndex = 1;
			lblCodigo.Text = "Código recibido:";
			lblCodigo.ForeColor = System.Drawing.Color.FromArgb(122, 160, 200);
			lblCodigo.Font = new System.Drawing.Font("Segoe UI", 9F);

			// txtCodigo - solo acepta 6 caracteres
			txtCodigo.Location = new System.Drawing.Point(150, 51);
			txtCodigo.Name = "txtCodigo";
			txtCodigo.Size = new System.Drawing.Size(228, 23);
			txtCodigo.TabIndex = 2;
			txtCodigo.MaxLength = 6;
			txtCodigo.Font = new System.Drawing.Font("Consolas", 11F);

			// lblNuevaClave
			lblNuevaClave.Location = new System.Drawing.Point(12, 88);
			lblNuevaClave.Name = "lblNuevaClave";
			lblNuevaClave.AutoSize = true;
			lblNuevaClave.TabIndex = 3;
			lblNuevaClave.Text = "Nueva contraseña:";
			lblNuevaClave.ForeColor = System.Drawing.Color.FromArgb(122, 160, 200);
			lblNuevaClave.Font = new System.Drawing.Font("Segoe UI", 9F);

			// txtNuevaClave - oculta los caracteres
			txtNuevaClave.Location = new System.Drawing.Point(150, 85);
			txtNuevaClave.Name = "txtNuevaClave";
			txtNuevaClave.Size = new System.Drawing.Size(228, 23);
			txtNuevaClave.TabIndex = 4;
			txtNuevaClave.PasswordChar = '●';
			txtNuevaClave.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblConfirmar
			lblConfirmar.Location = new System.Drawing.Point(12, 122);
			lblConfirmar.Name = "lblConfirmar";
			lblConfirmar.AutoSize = true;
			lblConfirmar.TabIndex = 5;
			lblConfirmar.Text = "Confirmar:";
			lblConfirmar.ForeColor = System.Drawing.Color.FromArgb(122, 160, 200);
			lblConfirmar.Font = new System.Drawing.Font("Segoe UI", 9F);

			// txtConfirmar
			txtConfirmar.Location = new System.Drawing.Point(150, 119);
			txtConfirmar.Name = "txtConfirmar";
			txtConfirmar.Size = new System.Drawing.Size(228, 23);
			txtConfirmar.TabIndex = 6;
			txtConfirmar.PasswordChar = '●';
			txtConfirmar.Font = new System.Drawing.Font("Segoe UI", 9F);

			// lblMensajeError - invisible hasta que haya un error
			lblMensajeError.Location = new System.Drawing.Point(12, 152);
			lblMensajeError.Name = "lblMensajeError";
			lblMensajeError.Size = new System.Drawing.Size(366, 18);
			lblMensajeError.TabIndex = 7;
			lblMensajeError.Text = "";
			lblMensajeError.ForeColor = System.Drawing.Color.Tomato;
			lblMensajeError.Visible = false;
			lblMensajeError.Font = new System.Drawing.Font("Segoe UI", 8.5F);

			// btnCancelar
			btnCancelar.Location = new System.Drawing.Point(12, 180);
			btnCancelar.Name = "btnCancelar";
			btnCancelar.Size = new System.Drawing.Size(88, 30);
			btnCancelar.TabIndex = 8;
			btnCancelar.Text = "Cancelar";
			btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			btnCancelar.ForeColor = System.Drawing.Color.FromArgb(122, 160, 200);
			btnCancelar.BackColor = System.Drawing.Color.Transparent;
			btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(30, 53, 88);
			btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

			// btnCambiar
			btnCambiar.Location = new System.Drawing.Point(108, 180);
			btnCambiar.Name = "btnCambiar";
			btnCambiar.Size = new System.Drawing.Size(270, 30);
			btnCambiar.TabIndex = 9;
			btnCambiar.Text = "Cambiar contraseña";
			btnCambiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			btnCambiar.ForeColor = System.Drawing.Color.FromArgb(200, 228, 255);
			btnCambiar.BackColor = System.Drawing.Color.FromArgb(23, 88, 184);
			btnCambiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(29, 106, 191);
			btnCambiar.Click += new System.EventHandler(this.btnCambiar_Click);

			// FrmRecuperarContrasena
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(418, 450);
			this.Controls.Add(pnlTokenGenerado);
			this.Controls.Add(pnlCambioContrasena);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FrmRecuperarContrasena";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Recuperar contraseña";
			this.BackColor = System.Drawing.Color.FromArgb(13, 27, 46);

			pnlTokenGenerado.ResumeLayout(false);
			pnlTokenGenerado.PerformLayout();
			pnlCambioContrasena.ResumeLayout(false);
			pnlCambioContrasena.PerformLayout();
			this.ResumeLayout(false);
		}

		#endregion

		private System.Windows.Forms.GroupBox pnlTokenGenerado;
		private System.Windows.Forms.Label lblInfoUsuario;
		private System.Windows.Forms.Label lblTokenTitulo;
		private System.Windows.Forms.Label lblTokenValor;
		private System.Windows.Forms.Label lblExpiracion;
		private System.Windows.Forms.GroupBox pnlCambioContrasena;
		private System.Windows.Forms.Label lblEstado;
		private System.Windows.Forms.Label lblCodigo;
		private System.Windows.Forms.TextBox txtCodigo;
		private System.Windows.Forms.Label lblNuevaClave;
		private System.Windows.Forms.TextBox txtNuevaClave;
		private System.Windows.Forms.Label lblConfirmar;
		private System.Windows.Forms.TextBox txtConfirmar;
		private System.Windows.Forms.Label lblMensajeError;
		private System.Windows.Forms.Button btnCancelar;
		private System.Windows.Forms.Button btnCambiar;
	}
}