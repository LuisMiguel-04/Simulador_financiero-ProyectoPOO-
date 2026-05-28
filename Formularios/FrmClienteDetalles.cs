using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmClienteDetalles : Form
	{
		private int botonModo;
		private int idClienteActual;

		// Modo 1 = Nuevo, Modo 2 = Editar
		public FrmClienteDetalles()
		{
			InitializeComponent();
			botonModo = 1;
			idClienteActual = 0;
		}

		public FrmClienteDetalles(int idCliente)
		{
			InitializeComponent();
			botonModo = 2;
			idClienteActual = idCliente;
		}

		private void FrmClienteDetalles_Load(object sender, EventArgs e)
		{
			// Llenar combo de perfil
			cmbPerfil.Items.Clear();
			cmbPerfil.Items.AddRange(new[] { "CONSERVADOR", "MODERADO", "AGRESIVO" });

			if (botonModo == 1)
			{
				this.Text = "Nuevo Cliente";
				lblTitulo.Text = "MetaCapital - Nuevo Cliente";
				GenerarCodigo();
				txtCodigo.Enabled = false;
			}
			else
			{
				this.Text = "Editar Cliente";
				lblTitulo.Text = "MetaCapital - Editar Cliente";
				CargarClientePorId(idClienteActual);
				txtCodigo.Enabled = false;
			}
		}

		private void GenerarCodigo()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// BUG CORREGIDO: "RROM" → "FROM"
				var cmd = new SqlCommand("SELECT ISNULL(MAX(IdCliente), 0) + 1 FROM Clientes", conn);

				int siguiente = Convert.ToInt32(cmd.ExecuteScalar());

				// BUG CORREGIDO: tenía espacio entre "CLI-" y el número ("CLI- 001")
				txtCodigo.Text = $"CLI-{siguiente:D3}";
			}
			catch
			{
				txtCodigo.Text = "CLI-001";
			}
		}

		private void CargarClientePorId(int idCliente)
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				var cmd = new SqlCommand(
					"SELECT Codigo, Nombres, Apellidos, Email, Telefono, PerfilRiesgo, Activo FROM Clientes WHERE IdCliente = @Id",
					conn);
				cmd.Parameters.AddWithValue("@Id", idCliente);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);

				if (dt.Rows.Count > 0)
					LlenarCampos(dt, 0);
				else
					MessageBox.Show("No se encontró el cliente.", "Error",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error al cargar el cliente: {ex.Message}", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void LlenarCampos(DataTable dt, int index)
		{
			// BUG CORREGIDO: txtCodigo usaba la columna "Nombres" en lugar de "Codigo"
			txtCodigo.Text = dt.Rows[index]["Codigo"].ToString();
			txtNombres.Text = dt.Rows[index]["Nombres"].ToString();
			txtApellidos.Text = dt.Rows[index]["Apellidos"].ToString();
			txtEmail.Text = dt.Rows[index]["Email"].ToString() ?? "";
			txtTelefono.Text = dt.Rows[index]["Telefono"].ToString() ?? "";

			string perfil = dt.Rows[index]["PerfilRiesgo"].ToString();

			// BUG CORREGIDO: "cmbPerfil.SelectedItem = cmbPerfil" → buscar el valor correcto
			int idx = cmbPerfil.Items.IndexOf(perfil);
			cmbPerfil.SelectedIndex = idx >= 0 ? idx : 0;

			chkActivo.Checked = Convert.ToBoolean(dt.Rows[index]["Activo"]);
		}

		private bool ValidarCampos()
		{
			if (string.IsNullOrWhiteSpace(txtNombres.Text))
			{
				MessageBox.Show("El campo 'Nombres' es obligatorio.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNombres.Focus();
				return false;
			}
			if (string.IsNullOrWhiteSpace(txtApellidos.Text))
			{
				MessageBox.Show("El campo 'Apellidos' es obligatorio.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtApellidos.Focus();
				return false;
			}
			// BUG CORREGIDO: el mensaje decía "Email no válido" pero validaba el ComboBox de perfil
			if (cmbPerfil.SelectedIndex == -1)
			{
				MessageBox.Show("Seleccione un perfil de riesgo.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cmbPerfil.Focus();
				return false;
			}
			return true;
		}

		private void btnGuardar_Click(object sender, EventArgs e)
		{
			if (!ValidarCampos())
				return;

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				SqlCommand cmd;

				if (botonModo == 1)
				{
					// INSERTAR
					cmd = new SqlCommand(
						"INSERT INTO Clientes (Codigo, Nombres, Apellidos, Email, Telefono, PerfilRiesgo, Activo) " +
						"VALUES (@Codigo, @Nombres, @Apellidos, @Email, @Telefono, @Perfil, @Activo)",
						conn);

					cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
					cmd.Parameters.AddWithValue("@Nombres", txtNombres.Text.Trim());
					cmd.Parameters.AddWithValue("@Apellidos", txtApellidos.Text.Trim());
					cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
					cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
					cmd.Parameters.AddWithValue("@Perfil", cmbPerfil.SelectedItem.ToString());
					cmd.Parameters.AddWithValue("@Activo", chkActivo.Checked ? 1 : 0);

					cmd.ExecuteNonQuery();

					// BUG CORREGIDO: typo "Cliete" → "Cliente"
					MessageBox.Show("Cliente registrado correctamente.", "Éxito",
						MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{
					// ACTUALIZAR
					// BUG CORREGIDO: tenía @Nombres duplicado y faltaba @Id
					cmd = new SqlCommand(
						"UPDATE Clientes SET Nombres = @Nombres, Apellidos = @Apellidos, " +
						"Email = @Email, Telefono = @Telefono, PerfilRiesgo = @Perfil, " +
						"Activo = @Activo WHERE IdCliente = @Id",
						conn);

					cmd.Parameters.AddWithValue("@Nombres", txtNombres.Text.Trim());
					cmd.Parameters.AddWithValue("@Apellidos", txtApellidos.Text.Trim());
					cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
					cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
					cmd.Parameters.AddWithValue("@Perfil", cmbPerfil.SelectedItem.ToString());
					cmd.Parameters.AddWithValue("@Activo", chkActivo.Checked ? 1 : 0);
					cmd.Parameters.AddWithValue("@Id", idClienteActual); // BUG CORREGIDO: faltaba

					cmd.ExecuteNonQuery();
					MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
						MessageBoxButtons.OK, MessageBoxIcon.Information);
				}

				this.DialogResult = DialogResult.OK;
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error al guardar el cliente: {ex.Message}", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}
	}
}