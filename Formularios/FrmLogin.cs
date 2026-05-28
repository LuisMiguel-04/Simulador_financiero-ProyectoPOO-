using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmLogin : Form
	{
		public FrmLogin()
		{
			InitializeComponent();
			this.BackColor = ColorTranslator.FromHtml("#0D1117");
		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
			string email = txtUsuario.Text.Trim();
			string contraseña = txtContraseña.Text;

			if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(contraseña))
			{
				lblError.Text = "Complete usuario y contraseña";
				lblError.Visible = true;
				return;
			}

			try
			{
				int idUsuario = 0;
				string nombreUsuario = "";
				bool loginOk = false;

				using (SqlConnection conn = ConexionDB.ObtenerConexion())
				{
					conn.Open();

					// Solo columnas que existen: IdUsuario y NombreUsuario
					string sql = "SELECT IdUsuario, NombreUsuario FROM Usuarios " +
					             "WHERE Email = @Email AND Contraseña = @Contraseña AND Activo = 1";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@Email", email);
						cmd.Parameters.AddWithValue("@Contraseña", contraseña);

						using (SqlDataReader reader = cmd.ExecuteReader())
						{
							if (reader.Read())
							{
								idUsuario     = Convert.ToInt32(reader["IdUsuario"]);
								nombreUsuario = reader["NombreUsuario"].ToString();
								loginOk       = true;
							}
						}
					}

					if (idUsuario > 0)
						RegistrarAcceso(conn, idUsuario, loginOk,
							loginOk ? "Acceso exitoso" : "Contraseña incorrecta");
				}

				if (loginOk)
				{
					UsuarioSesion.IdUsuario        = idUsuario;
					UsuarioSesion.NombreUsuario    = nombreUsuario;
					UsuarioSesion.Rol              = "Admin"; // tabla no tiene columna Rol
					UsuarioSesion.HaSesionIniciada = true;

					var dash = new FrmDashboard();
					dash.Show();
					this.Hide();
					dash.FormClosed += (s, args) => this.Close();
				}
				else
				{
					lblError.Text = "Usuario o contraseña incorrectos.";
					lblError.Visible = true;
					txtContraseña.Clear();
					txtContraseña.Focus();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al conectar con la base de datos:\n\n" + ex.Message,
						"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void RegistrarAcceso(SqlConnection conn, int idUsuario, bool exitoso, string detalle)
		{
			try
			{
				string sql = @"INSERT INTO LogAccesos (IdUsuario, Exitoso, Detalle) VALUES (@Id, @Exitoso, @Detalle)";
				using SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@Id", idUsuario);
				cmd.Parameters.AddWithValue("@Exitoso", exitoso ? 1 : 0);
				cmd.Parameters.AddWithValue("@Detalle", detalle);
				cmd.ExecuteNonQuery();
			}
			catch { }
		}

		private void FrmLogin_Load(object sender, EventArgs e) { }
		private void label2_Click(object sender, EventArgs e) { }
	}
}
