namespace ProyectoMetaCapital.Formularios
{
	partial class FrmLogin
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
			pnlLogin = new Panel();
			lblError = new Label();
			linkLabel1 = new LinkLabel();
			btnLogin = new Button();
			txtContraseña = new TextBox();
			txtUsuario = new TextBox();
			label4 = new Label();
			label3 = new Label();
			lblSubtitulo = new Label();
			lblTitulo = new Label();
			pictureBox1 = new PictureBox();
			pnlLogin.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// pnlLogin
			// 
			pnlLogin.BackColor = Color.FromArgb(27, 58, 107);
			pnlLogin.Controls.Add(lblError);
			pnlLogin.Controls.Add(pictureBox1);
			pnlLogin.Controls.Add(linkLabel1);
			pnlLogin.Controls.Add(btnLogin);
			pnlLogin.Controls.Add(txtContraseña);
			pnlLogin.Controls.Add(txtUsuario);
			pnlLogin.Controls.Add(label4);
			pnlLogin.Controls.Add(label3);
			pnlLogin.Controls.Add(lblSubtitulo);
			pnlLogin.Controls.Add(lblTitulo);
			pnlLogin.ForeColor = Color.FromArgb(28, 111, 212);
			pnlLogin.Location = new Point(63, 70);
			pnlLogin.Name = "pnlLogin";
			pnlLogin.Size = new Size(348, 530);
			pnlLogin.TabIndex = 0;
			// 
			// lblError
			// 
			lblError.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblError.ForeColor = Color.White;
			lblError.Location = new Point(58, 245);
			lblError.Name = "lblError";
			lblError.Size = new Size(222, 34);
			lblError.TabIndex = 9;
			lblError.Text = "Usuario incorrecto";
			lblError.TextAlign = ContentAlignment.MiddleCenter;
			lblError.Visible = false;
			// 
			// linkLabel1
			// 
			linkLabel1.AutoSize = true;
			linkLabel1.DisabledLinkColor = Color.FromArgb(27, 58, 107);
			linkLabel1.ForeColor = Color.FromArgb(28, 111, 212);
			linkLabel1.LinkColor = Color.FromArgb(28, 111, 212);
			linkLabel1.Location = new Point(114, 473);
			linkLabel1.Name = "linkLabel1";
			linkLabel1.Size = new Size(128, 15);
			linkLabel1.TabIndex = 8;
			linkLabel1.TabStop = true;
			linkLabel1.Text = "¿Olvido su contraseña?";
			linkLabel1.LinkClicked += linkLabel1_LinkClicked;
			// 
			// btnLogin
			// 
			btnLogin.BackColor = Color.FromArgb(28, 111, 212);
			btnLogin.Cursor = Cursors.Hand;
			btnLogin.FlatAppearance.BorderSize = 0;
			btnLogin.FlatStyle = FlatStyle.Flat;
			btnLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnLogin.ForeColor = Color.White;
			btnLogin.Location = new Point(34, 418);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(280, 40);
			btnLogin.TabIndex = 7;
			btnLogin.Text = "Iniciar sesión";
			btnLogin.UseVisualStyleBackColor = false;
			btnLogin.Click += btnLogin_Click;
			// 
			// txtContraseña
			// 
			txtContraseña.BackColor = Color.FromArgb(13, 27, 46);
			txtContraseña.BorderStyle = BorderStyle.FixedSingle;
			txtContraseña.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtContraseña.ForeColor = Color.White;
			txtContraseña.Location = new Point(34, 373);
			txtContraseña.Name = "txtContraseña";
			txtContraseña.PasswordChar = '●';
			txtContraseña.Size = new Size(280, 25);
			txtContraseña.TabIndex = 6;
			// 
			// txtUsuario
			// 
			txtUsuario.BackColor = Color.FromArgb(13, 27, 46);
			txtUsuario.BorderStyle = BorderStyle.FixedSingle;
			txtUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtUsuario.ForeColor = Color.White;
			txtUsuario.Location = new Point(34, 299);
			txtUsuario.Name = "txtUsuario";
			txtUsuario.Size = new Size(280, 25);
			txtUsuario.TabIndex = 5;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.White;
			label4.Location = new Point(34, 340);
			label4.Name = "label4";
			label4.Size = new Size(91, 17);
			label4.TabIndex = 4;
			label4.Text = "CONTRASEÑA";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.ForeColor = Color.White;
			label3.Location = new Point(34, 279);
			label3.Name = "label3";
			label3.Size = new Size(62, 17);
			label3.TabIndex = 3;
			label3.Text = "USUARIO";
			// 
			// lblSubtitulo
			// 
			lblSubtitulo.AutoSize = true;
			lblSubtitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSubtitulo.ForeColor = Color.White;
			lblSubtitulo.Location = new Point(81, 228);
			lblSubtitulo.Name = "lblSubtitulo";
			lblSubtitulo.Size = new Size(184, 17);
			lblSubtitulo.TabIndex = 2;
			lblSubtitulo.Text = "Simulador Financiero Personal";
			lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
			lblSubtitulo.Click += label2_Click;
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = Color.White;
			lblTitulo.Location = new Point(105, 198);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(137, 30);
			lblTitulo.TabIndex = 1;
			lblTitulo.Text = "Meta Capital";
			// 
			// pictureBox1
			// 
			pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
			pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
			pictureBox1.BorderStyle = BorderStyle.FixedSingle;
			pictureBox1.Location = new Point(58, 3);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(242, 175);
			pictureBox1.TabIndex = 0;
			pictureBox1.TabStop = false;
			// 
			// FrmLogin
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(13, 27, 46);
			ClientSize = new Size(458, 628);
			Controls.Add(pnlLogin);
			Name = "FrmLogin";
			Text = "FrmLogin";
			Load += FrmLogin_Load;
			pnlLogin.ResumeLayout(false);
			pnlLogin.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel pnlLogin;
		private Label lblTitulo;
		private PictureBox pictureBox1;
		private Label lblSubtitulo;
		private TextBox txtUsuario;
		private Label label4;
		private Label label3;
		private Button btnLogin;
		private TextBox txtContraseña;
		private LinkLabel linkLabel1;
		private Label lblError;
	}
}