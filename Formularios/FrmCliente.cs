using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmCliente : Form
	{
		public FrmCliente()
		{
			InitializeComponent();
		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void dtgClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void FrmCliente_Load(object sender, EventArgs e)
		{
			dgvClientes.Columns.Clear();
			dgvClientes.AutoGenerateColumns = true;
			cmbEstado.Items.AddRange(new[] { "Todos", "Activo", "Inactivo" });
			cmbEstado.SelectedIndex = 0;
			cmbPerfil.Items.AddRange(new[] { "Todos", "CONSERVADOR", "MODERADO", "AGRESIVO" });
			cmbPerfil.SelectedIndex = 0;
			CargarClientes();
		}

		private void CargarClientes()
		{
			string filtroNombre = txtBuscar.Text.Trim();
			string filtroEstado = cmbEstado.SelectedItem?.ToString() ?? "Todos";
			string filtroPerfil = cmbPerfil.SelectedItem?.ToString() ?? "Todos";


			string sql = @"SELECT IdCliente, Codigo, Nombres, Apellidos, Email, Telefono, 
                   PerfilRiesgo, FechaRegistro, Activo 
                   FROM Clientes 
                   WHERE (@Nombre = '' OR Nombres LIKE '%'+@Nombre+'%' 
                      OR Apellidos LIKE '%'+@Nombre+'%' 
                      OR Email LIKE '%'+@Nombre+'%' 
                      OR Codigo LIKE '%'+@Nombre+'%')
                   AND (@Perfil = 'Todos' OR PerfilRiesgo = @Perfil)
                   AND (@Estado = 'Todos' 
                      OR (@Estado = 'Activo' AND Activo = 1) 
                      OR (@Estado = 'Inactivo' AND Activo = 0))
                   ORDER BY Nombres";

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@Nombre", filtroNombre);
				cmd.Parameters.AddWithValue("@Perfil", filtroPerfil);
				cmd.Parameters.AddWithValue("@Estado", filtroEstado);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);


				if (!dt.Columns.Contains("EstadoTexto"))
				{
					dt.Columns.Add("EstadoTexto", typeof(string));
					foreach (DataRow row in dt.Rows)
						row["EstadoTexto"] = row["Activo"] == DBNull.Value || !Convert.ToBoolean(row["Activo"])
											 ? "Inactivo" : "Activo";
				}

				dgvClientes.DataSource = dt;
				ConfigurarColumnas();
				lblTotal.Text = $"{dt.Rows.Count} cliente(s) encontrado(s)";
			}
			catch (Exception ex)
			{

				MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ConfigurarColumnas()
		{
			if (!dgvClientes.Columns.Contains("IdCliente")) return;

			dgvClientes.Columns["IdCliente"].Visible = false;
			dgvClientes.Columns["Activo"].Visible = false;

			dgvClientes.Columns["Codigo"].HeaderText = "Código";
			dgvClientes.Columns["Nombres"].HeaderText = "Nombres";
			dgvClientes.Columns["Apellidos"].HeaderText = "Apellidos";
			dgvClientes.Columns["Email"].HeaderText = "Email";
			dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
			dgvClientes.Columns["PerfilRiesgo"].HeaderText = "Perfil";
			dgvClientes.Columns["FechaRegistro"].HeaderText = "Registro";
			dgvClientes.Columns["EstadoTexto"].HeaderText = "Estado";

			// Botones de acción 
			if (!dgvClientes.Columns.Contains("Editar"))
			{
				dgvClientes.Columns.Add(new DataGridViewButtonColumn
				{
					Name = "Editar",
					HeaderText = "",
					Text = "✏ Editar",
					UseColumnTextForButtonValue = true
				});
				dgvClientes.Columns.Add(new DataGridViewButtonColumn
				{
					Name = "Inactivar",
					HeaderText = "",
					Text = "✖ Inactivar",
					UseColumnTextForButtonValue = true
				});
			}

			// Llenar todo el ancho sin espacio en blanco
			dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvClientes.Columns["Codigo"].FillWeight = 8;
			dgvClientes.Columns["Nombres"].FillWeight = 13;
			dgvClientes.Columns["Apellidos"].FillWeight = 13;
			dgvClientes.Columns["Email"].FillWeight = 18;
			dgvClientes.Columns["Telefono"].FillWeight = 10;
			dgvClientes.Columns["PerfilRiesgo"].FillWeight = 10;
			dgvClientes.Columns["FechaRegistro"].FillWeight = 12;
			dgvClientes.Columns["EstadoTexto"].FillWeight = 8;
			dgvClientes.Columns["Editar"].FillWeight = 7;
			dgvClientes.Columns["Inactivar"].FillWeight = 8;
		}

		private void button2_Click(object sender, EventArgs e) => CargarClientes();

		private void btnNuevoCliente_Click(object sender, EventArgs e)
		{
			using var frm = new FrmClienteDetalles();
			if (frm.ShowDialog() == DialogResult.OK)
				CargarClientes();
		}

		private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			int idCliente = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["IdCliente"].Value);

			if (dgvClientes.Columns[e.ColumnIndex].Name == "Editar")
			{
				using var frm = new FrmClienteDetalles(idCliente);
				if (frm.ShowDialog() == DialogResult.OK) CargarClientes();
			}
			else if (dgvClientes.Columns[e.ColumnIndex].Name == "Inactivar")
			{
				var valorActivo = dgvClientes.Rows[e.RowIndex].Cells["Activo"].Value;

				bool activo = valorActivo != DBNull.Value && Convert.ToBoolean(valorActivo);
				string accion = activo ? "inactivar" : "activar";

				if (MessageBox.Show($"¿Desea {accion} este cliente?", "Confirmar",
					MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					CambiarEstadoCliente(idCliente, !activo);
					CargarClientes();
				}
			}
		}

		private void CambiarEstadoCliente(int idCliente, bool activar)
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					"UPDATE Clientes SET Activo = @Activo WHERE IdCliente = @Id", conn);
				cmd.Parameters.AddWithValue("@Activo", activar ? 1 : 0);
				cmd.Parameters.AddWithValue("@Id", idCliente);
				cmd.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cambiar estado:\n\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void grpFiltros_Enter(object sender, EventArgs e)
		{

		}
	}
}