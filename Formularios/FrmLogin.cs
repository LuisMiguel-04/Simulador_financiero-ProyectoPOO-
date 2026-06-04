using System;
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
				int idCliente = 0;
				string nombreUsuario = "";
				string rol = "";
				bool loginOk = false;

				using (var conn = ConexionDB.ObtenerConexion())
				{
					conn.Open();

					// Buscamos el usuario por email y contraseña
					string sql = "SELECT IdUsuario, NombreUsuario, Rol, Email " +
								 "FROM Usuarios " +
								 "WHERE Email = @Email AND Contraseña = @Contraseña AND Activo = 1";

					using (var cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@Email", email);
						cmd.Parameters.AddWithValue("@Contraseña", contraseña);

						using (var reader = cmd.ExecuteReader())
						{
							if (reader.Read())
							{
								idUsuario = Convert.ToInt32(reader["IdUsuario"]);
								nombreUsuario = reader["NombreUsuario"].ToString();
								rol = reader["Rol"].ToString();
								loginOk = true;
							}
						}
					}

					if (loginOk)
					{
						int idClienteDirecto = 0;

						// Primero intentamos leer IdCliente desde la columna directa (si ya existe)
						try
						{
							using var cmdId = new SqlCommand(
								"SELECT ISNULL(IdCliente, 0) FROM Usuarios WHERE IdUsuario = @Id", conn);
							cmdId.Parameters.AddWithValue("@Id", idUsuario);
							var resId = cmdId.ExecuteScalar();
							if (resId != null && resId != DBNull.Value)
								idClienteDirecto = Convert.ToInt32(resId);
						}
						catch { /* columna aún no existe, ignoramos */ }

						// Si no encontramos por columna directa, buscamos el cliente por email
						if (idClienteDirecto == 0)
						{
							using var cmdCli = new SqlCommand(
								"SELECT ISNULL(IdCliente, 0) FROM Clientes WHERE Email = @Email AND Activo = 1", conn);
							cmdCli.Parameters.AddWithValue("@Email", email);
							var res = cmdCli.ExecuteScalar();
							idCliente = (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 0;
						}
						else
						{
							idCliente = idClienteDirecto;
						}
					}

					// Registramos el acceso en el log si el usuario existe
					if (idUsuario > 0)
						RegistrarAcceso(conn, idUsuario, loginOk,
							loginOk ? "Acceso exitoso" : "Contraseña incorrecta");
				}

				if (loginOk)
				{
					// Guardamos los datos del usuario en la sesión global
					UsuarioSesion.IdUsuario = idUsuario;
					UsuarioSesion.IdCliente = idCliente;
					UsuarioSesion.NombreUsuario = nombreUsuario;
					UsuarioSesion.Rol = rol;
					UsuarioSesion.Email = email;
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

		// Guarda un registro en el log cada vez que alguien intenta entrar
		private void RegistrarAcceso(SqlConnection conn, int idUsuario, bool exitoso, string detalle)
		{
			try
			{
				string sql = "INSERT INTO LogAccesos (IdUsuario, Exitoso, Detalle) VALUES (@Id, @Exitoso, @Detalle)";
				using var cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@Id", idUsuario);
				cmd.Parameters.AddWithValue("@Exitoso", exitoso ? 1 : 0);
				cmd.Parameters.AddWithValue("@Detalle", detalle);
				cmd.ExecuteNonQuery();
			}
			catch { /* si el log falla no bloqueamos el login */ }
		}

		//recuperación de contraseña cuando el usuario hace clic en el link
		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string email = txtUsuario.Text.Trim();

			// Pedimos el email si no lo escribieron antes
			if (string.IsNullOrEmpty(email))
			{
				MessageBox.Show(
					"Escriba su correo en el campo 'Usuario' y luego haga clic en '¿Olvidó su contraseña?'.",
					"Recuperar contraseña", MessageBoxButtons.OK, MessageBoxIcon.Information);
				txtUsuario.Focus();
				return;
			}

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Verificamos que el correo exista y esté activo
				using var cmd = new SqlCommand(
					"SELECT IdUsuario, NombreUsuario FROM Usuarios WHERE Email = @Email AND Activo = 1", conn);
				cmd.Parameters.AddWithValue("@Email", email);
				using var reader = cmd.ExecuteReader();

				if (!reader.Read())
				{
					MessageBox.Show(
						"No se encontró ninguna cuenta activa con ese correo.",
						"Correo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				int idUsuario = Convert.ToInt32(reader["IdUsuario"]);
				string nombre = reader["NombreUsuario"].ToString();
				reader.Close();

				// Generamos el código de 6 dígitos con expiración de 15 minutos
				string token = new Random().Next(100000, 999999).ToString();
				DateTime expira = DateTime.Now.AddMinutes(15);

				// Abrimos el formulario de recuperación que muestra el código y permite cambiarlo
				var dlg = new FrmRecuperarContrasena(idUsuario, nombre, token, expira);
				dlg.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al procesar la solicitud:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void FrmLogin_Load(object sender, EventArgs e) { }
		private void label2_Click(object sender, EventArgs e) { }
	}
}