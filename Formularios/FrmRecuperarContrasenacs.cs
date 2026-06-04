using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmRecuperarContrasena : Form
	{
		private readonly int _idUsuario;
		private readonly string _token;
		private readonly DateTime _expira;

		public FrmRecuperarContrasena(int idUsuario, string nombreUsuario, string token, DateTime expira)
		{
			InitializeComponent();
			_idUsuario = idUsuario;
			_token = token;
			_expira = expira;

			// Mostramos el nombre del usuario y el código en los labels correspondientes
			lblInfoUsuario.Text = $"Se generó un código temporal para:\n{nombreUsuario}\n\n" +
								  "Entregue este código al usuario por un canal\n" +
								  "seguro (llamada, presencial o mensaje directo).";
			lblTokenValor.Text = token;
		}

		// Cuando el usuario hace clic en "Cambiar contraseña"
		private void btnCambiar_Click(object sender, EventArgs e)
		{
			lblMensajeError.Visible = false;

			// Verificamos que el código ingresado sea el correcto
			if (txtCodigo.Text.Trim() != _token)
			{
				MostrarError("Código incorrecto.");
				return;
			}

			// Verificamos que el código no haya expirado
			if (DateTime.Now > _expira)
			{
				MostrarError("El código ha expirado. Cierre esta ventana y solicite uno nuevo.");
				return;
			}

			// Validamos la nueva contraseña
			if (string.IsNullOrWhiteSpace(txtNuevaClave.Text) || txtNuevaClave.Text.Length < 6)
			{
				MostrarError("La contraseña debe tener al menos 6 caracteres.");
				return;
			}

			if (txtNuevaClave.Text != txtConfirmar.Text)
			{
				MostrarError("Las contraseñas no coinciden.");
				return;
			}

			// Todo bien, actualizamos en la base de datos
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					"UPDATE Usuarios SET Contraseña = @Nueva WHERE IdUsuario = @Id", conn);
				cmd.Parameters.AddWithValue("@Nueva", txtNuevaClave.Text);
				cmd.Parameters.AddWithValue("@Id", _idUsuario);
				cmd.ExecuteNonQuery();

				// Actualizamos el label de estado para dar feedback visual
				lblEstado.Text = "✔ Contraseña actualizada";
				lblEstado.ForeColor = System.Drawing.Color.FromArgb(0, 180, 100);

				MessageBox.Show(
					"Contraseña actualizada correctamente.\n" +
					"Ya puede iniciar sesión con la nueva contraseña.",
					"Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

				this.Close();
			}
			catch (Exception ex)
			{
				MostrarError("Error al actualizar: " + ex.Message);
			}
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Muestra un mensaje de error debajo de los campos
		private void MostrarError(string msg)
		{
			lblMensajeError.Text = msg;
			lblMensajeError.Visible = true;
		}
	}
}