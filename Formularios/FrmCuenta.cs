using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmCuenta : Form
	{
		public FrmCuenta()
		{
			InitializeComponent();
		}

		private void FrmCuenta_Load(object sender, EventArgs e)
		{
			bool esAdmin = UsuarioSesion.EsAdmin();

			if (esAdmin)
			{
				CargarComboClientes();
			}
			else
			{
				// Ocultar el filtro de cliente para clientes normales
				cmbCliente.Visible = false;
				
			}

			CargarComboTipoCuenta();

			cmbEstado.Items.Clear();
			cmbEstado.Items.AddRange(new[] { "Todas", "Activas", "Inactivas" });
			cmbEstado.SelectedIndex = 0;

			CargarCuentas();
		}

		private void CargarComboClientes()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					"SELECT IdCliente, Nombres + ' ' + Apellidos AS NombreCompleto " +
					"FROM Clientes WHERE Activo = 1 ORDER BY Nombres", conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				var top = new DataTable();
				top.Columns.Add("IdCliente", typeof(int));
				top.Columns.Add("NombreCompleto", typeof(string));
				top.Rows.Add(0, "Todos los clientes");
				foreach (DataRow row in dt.Rows) top.ImportRow(row);

				cmbCliente.DataSource = top;
				cmbCliente.DisplayMember = "NombreCompleto";
				cmbCliente.ValueMember = "IdCliente";
				cmbCliente.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CargarComboTipoCuenta()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					"SELECT IdTipo, Nombre FROM TiposCuenta ORDER BY Nombre", conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				var top = new DataTable();
				top.Columns.Add("IdTipo", typeof(int));
				top.Columns.Add("Nombre", typeof(string));
				top.Rows.Add(0, "Todos los tipos");
				foreach (DataRow row in dt.Rows) top.ImportRow(row);

				cmbTipoCuenta.DataSource = top;
				cmbTipoCuenta.DisplayMember = "Nombre";
				cmbTipoCuenta.ValueMember = "IdTipo";
				cmbTipoCuenta.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar tipos de cuenta: " + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CargarCuentas()
		{
			bool esAdmin = UsuarioSesion.EsAdmin();

			// si no es admin, forzar el filtro al IdCliente de la sesión
			int idCliente = esAdmin
				? (cmbCliente.SelectedValue is int id ? id : 0)
				: UsuarioSesion.IdCliente;

			int idTipo = cmbTipoCuenta.SelectedValue is int t ? t : 0;
			string estado = cmbEstado.SelectedItem?.ToString() ?? "Todas";

			string sql = @"SELECT
                    c.IdCuenta,
                    c.NumeroCuenta,
                    cl.Nombres + ' ' + cl.Apellidos AS Cliente,
                    tc.Nombre  AS TipoCuenta,
                    tc.Codigo  AS CodigoTipo,
                    c.Saldo,
                    c.FechaApertura,
                    c.Activa
                FROM Cuentas c
                INNER JOIN Clientes   cl ON c.IdCliente = cl.IdCliente
                INNER JOIN TiposCuenta tc ON c.IdTipo   = tc.IdTipo
                WHERE (@IdCliente = 0 OR c.IdCliente = @IdCliente)
                  AND (@IdTipo    = 0 OR c.IdTipo    = @IdTipo)
                  AND (@Estado = 'Todas'
                      OR (@Estado = 'Activas'   AND c.Activa = 1)
                      OR (@Estado = 'Inactivas' AND c.Activa = 0))
                ORDER BY c.NumeroCuenta";

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@IdCliente", idCliente);
				cmd.Parameters.AddWithValue("@IdTipo", idTipo);
				cmd.Parameters.AddWithValue("@Estado", estado);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);

				if (!dt.Columns.Contains("EstadoTexto"))
				{
					dt.Columns.Add("EstadoTexto", typeof(string));
					foreach (DataRow row in dt.Rows)
						row["EstadoTexto"] = (row["Activa"] != DBNull.Value && Convert.ToBoolean(row["Activa"]))
							? "Activa" : "Inactiva";
				}

				dgvCuentas.DataSource = dt;
				ConfigurarColumnas();
				lblTotal.Text = $"{dt.Rows.Count} cuenta(s) encontrada(s)";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar cuentas: " + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ConfigurarColumnas()
		{
			if (!dgvCuentas.Columns.Contains("IdCuenta")) return;

			foreach (string col in new[] { "IdCuenta", "IdCliente", "IdTipo", "Activa",
				"TasaInteres", "LimiteSobregiro", "IdMercado", "CantidadActivos",
				"Codigo", "Nombres", "Apellidos", "Email", "Telefono",
				"PerfilRiesgo", "FechaRegistro", "Perfil", "Estado", "CodigoTipo" })
				if (dgvCuentas.Columns.Contains(col))
					dgvCuentas.Columns[col].Visible = false;

			if (dgvCuentas.Columns.Contains("NumeroCuenta")) dgvCuentas.Columns["NumeroCuenta"].HeaderText = "N° Cuenta";
			if (dgvCuentas.Columns.Contains("Cliente")) dgvCuentas.Columns["Cliente"].HeaderText = "Cliente";
			if (dgvCuentas.Columns.Contains("TipoCuenta")) dgvCuentas.Columns["TipoCuenta"].HeaderText = "Tipo";
			if (dgvCuentas.Columns.Contains("Saldo"))
			{
				dgvCuentas.Columns["Saldo"].HeaderText = "Saldo";
				dgvCuentas.Columns["Saldo"].DefaultCellStyle.Format = "C0";
			}
			if (dgvCuentas.Columns.Contains("FechaApertura"))
			{
				dgvCuentas.Columns["FechaApertura"].HeaderText = "Apertura";
				dgvCuentas.Columns["FechaApertura"].DefaultCellStyle.Format = "dd/MM/yyyy";
			}
			if (dgvCuentas.Columns.Contains("EstadoTexto"))
				dgvCuentas.Columns["EstadoTexto"].HeaderText = "Estado";

			if (!dgvCuentas.Columns.Contains("Movimientos"))
			{
				dgvCuentas.Columns.Add(new DataGridViewButtonColumn
				{
					Name = "Movimientos",
					HeaderText = "",
					Text = "$ Movimientos",
					UseColumnTextForButtonValue = true
				});
				dgvCuentas.Columns.Add(new DataGridViewButtonColumn
				{
					Name = "Editar",
					HeaderText = "",
					Text = "✏ Editar",
					UseColumnTextForButtonValue = true
				});
			}

			dgvCuentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			if (dgvCuentas.Columns.Contains("NumeroCuenta")) dgvCuentas.Columns["NumeroCuenta"].FillWeight = 14;
			if (dgvCuentas.Columns.Contains("Cliente")) dgvCuentas.Columns["Cliente"].FillWeight = 20;
			if (dgvCuentas.Columns.Contains("TipoCuenta")) dgvCuentas.Columns["TipoCuenta"].FillWeight = 12;
			if (dgvCuentas.Columns.Contains("Saldo")) dgvCuentas.Columns["Saldo"].FillWeight = 14;
			if (dgvCuentas.Columns.Contains("FechaApertura")) dgvCuentas.Columns["FechaApertura"].FillWeight = 12;
			if (dgvCuentas.Columns.Contains("EstadoTexto")) dgvCuentas.Columns["EstadoTexto"].FillWeight = 8;
			if (dgvCuentas.Columns.Contains("Movimientos")) dgvCuentas.Columns["Movimientos"].FillWeight = 15;
			if (dgvCuentas.Columns.Contains("Editar")) dgvCuentas.Columns["Editar"].FillWeight = 8;
		}

		private void btnBuscar_Click(object sender, EventArgs e) => CargarCuentas();

		private void btnNuevaCuenta_Click(object sender, EventArgs e)
		{
			using var frm = new FrmCuentaDetalle();
			if (frm.ShowDialog() == DialogResult.OK)
			{
				if (UsuarioSesion.EsAdmin()) cmbCliente.SelectedIndex = 0;
				cmbTipoCuenta.SelectedIndex = 0;
				cmbEstado.SelectedIndex = 0;
				CargarCuentas();
			}
		}

		private void dgvCuentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			string colName = dgvCuentas.Columns[e.ColumnIndex].Name;
			if (colName != "Movimientos" && colName != "Editar") return;

			int idCuenta = Convert.ToInt32(dgvCuentas.Rows[e.RowIndex].Cells["IdCuenta"].Value);
			string numCuenta = dgvCuentas.Rows[e.RowIndex].Cells["NumeroCuenta"].Value?.ToString() ?? "";

			// detectar si la cuenta es de Inversión
			string codigoTipo = dgvCuentas.Rows[e.RowIndex].Cells["CodigoTipo"].Value?.ToString() ?? "";
			bool esInversion = codigoTipo.ToUpper() == "INV";

			if (colName == "Movimientos")
			{
				// cuentas INV no permiten movimientos manuales
				if (esInversion)
				{
					MessageBox.Show(
						"Las cuentas de Inversión no permiten retiros, depósitos ni transferencias manuales.\n\n" +
						"Use el módulo 'Inversiones' para comprar o vender activos.",
						"Cuenta de inversión", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}

				using var frm = new FrmNuevoMovimiento(idCuenta, numCuenta);
				if (frm.ShowDialog() == DialogResult.OK)
					CargarCuentas();
			}
			else if (colName == "Editar")
			{
				using var frm = new FrmCuentaDetalle(idCuenta);
				if (frm.ShowDialog() == DialogResult.OK)
					CargarCuentas();
			}
		}
	}
}
