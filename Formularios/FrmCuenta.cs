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
			CargarComboClientes();
			CargarComboTipoCuenta();

			// Estado siempre se recarga limpio (el Designer tenía valores incorrectos antes)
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

				// Agregar fila "Todos" al inicio
				var top = new DataTable();
				top.Columns.Add("IdCliente", typeof(int));
				top.Columns.Add("NombreCompleto", typeof(string));
				top.Rows.Add(0, "Todos los clientes");
				foreach (DataRow row in dt.Rows)
					top.ImportRow(row);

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
				foreach (DataRow row in dt.Rows)
					top.ImportRow(row);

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
			int idCliente = cmbCliente.SelectedValue is int id ? id : 0;
			int idTipo = cmbTipoCuenta.SelectedValue is int t ? t : 0;
			string estado = cmbEstado.SelectedItem?.ToString() ?? "Todas";

			// BUG CORREGIDO 1: tenía comilla simple extra → c.Activa' FROM
			// BUG CORREGIDO 2: parámetro @IdTipoCuenta no existía en SQL (era @IdTipo)
			string sql = @"SELECT 
				c.IdCuenta, 
				c.NumeroCuenta, 
				cl.Nombres + ' ' + cl.Apellidos AS Cliente, 
				tc.Nombre AS TipoCuenta, 
				c.Saldo, 
				c.FechaApertura, 
				c.Activa
			FROM Cuentas c
			INNER JOIN Clientes cl ON c.IdCliente = cl.IdCliente
			INNER JOIN TiposCuenta tc ON c.IdTipo = tc.IdTipo
			WHERE (@IdCliente = 0 OR c.IdCliente = @IdCliente)
			  AND (@IdTipo = 0 OR c.IdTipo = @IdTipo)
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
				cmd.Parameters.AddWithValue("@IdTipo", idTipo);    // BUG CORREGIDO: era @IdTipoCuenta
				cmd.Parameters.AddWithValue("@Estado", estado);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);

				// Agregar columna de texto para estado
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

			dgvCuentas.Columns["IdCuenta"].Visible = false;
			dgvCuentas.Columns["Activa"].Visible = false;

			dgvCuentas.Columns["NumeroCuenta"].HeaderText = "N° Cuenta";
			dgvCuentas.Columns["Cliente"].HeaderText = "Cliente";
			dgvCuentas.Columns["TipoCuenta"].HeaderText = "Tipo";
			dgvCuentas.Columns["Saldo"].HeaderText = "Saldo";
			dgvCuentas.Columns["Saldo"].DefaultCellStyle.Format = "C0";
			dgvCuentas.Columns["FechaApertura"].HeaderText = "Fecha Apertura";
			dgvCuentas.Columns["FechaApertura"].DefaultCellStyle.Format = "dd/MM/yyyy";
			dgvCuentas.Columns["EstadoTexto"].HeaderText = "Estado";

			if (!dgvCuentas.Columns.Contains("Movimientos"))
			{
				var btnMov = new DataGridViewButtonColumn
				{
					Name = "Movimientos",
					HeaderText = "",
					Text = "$ Movimientos",
					UseColumnTextForButtonValue = true,
					Width = 110
				};
				dgvCuentas.Columns.Add(btnMov);

				// BUG CORREGIDO: se creaba el botón pero nunca se agregaba a la grilla
				var btnEditar = new DataGridViewButtonColumn
				{
					Name = "Editar",
					HeaderText = "",
					Text = "✏ Editar",
					UseColumnTextForButtonValue = true,
					Width = 70
				};
				dgvCuentas.Columns.Add(btnEditar); // ← esta línea faltaba
			}
		}

		private void btnBuscar_Click(object sender, EventArgs e) => CargarCuentas();

		private void btnNuevaCuenta_Click(object sender, EventArgs e)
		{
			using var frm = new FrmCuentaDetalle();
			if (frm.ShowDialog() == DialogResult.OK)
			{
				// Resetear filtros para que la cuenta nueva aparezca siempre
				cmbCliente.SelectedIndex    = 0;
				cmbTipoCuenta.SelectedIndex = 0;
				cmbEstado.SelectedIndex     = 0;
				CargarCuentas();
			}
		}

		private void dgvCuentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			int idCuenta = Convert.ToInt32(dgvCuentas.Rows[e.RowIndex].Cells["IdCuenta"].Value);
			string numCuenta = dgvCuentas.Rows[e.RowIndex].Cells["NumeroCuenta"].Value?.ToString() ?? "";

			if (dgvCuentas.Columns[e.ColumnIndex].Name == "Movimientos")
			{
				using var frm = new FrmMovimientos(idCuenta, numCuenta);
				frm.ShowDialog();
				CargarCuentas(); // refrescar saldo
			}
			else if (dgvCuentas.Columns[e.ColumnIndex].Name == "Editar")
			{
				using var frm = new FrmCuentaDetalle(idCuenta);
				if (frm.ShowDialog() == DialogResult.OK)
					CargarCuentas();
			}
		}
	}
}