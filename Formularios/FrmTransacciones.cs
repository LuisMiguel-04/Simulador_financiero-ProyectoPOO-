using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmTransacciones : Form
	{
		public FrmTransacciones()
		{
			InitializeComponent();
		}

		private void FrmTransacciones_Load(object sender, EventArgs e)
		{
			CargarComboTipos();
			dtpDesde.Value = DateTime.Today.AddMonths(-1);
			dtpHasta.Value = DateTime.Today;
			CargarComboCuentas();
			CargarTransacciones();
		}

		private void CargarComboTipos()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					"SELECT IdTipoTx, Nombre FROM TiposTransaccion ORDER BY Nombre", conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				var top = new DataTable();
				top.Columns.Add("IdTipoTx", typeof(int));
				top.Columns.Add("Nombre", typeof(string));
				top.Rows.Add(-1, "Todos");
				foreach (DataRow r in dt.Rows) top.ImportRow(r);

				cmbTipo.DataSource = top;
				cmbTipo.DisplayMember = "Nombre";
				cmbTipo.ValueMember = "IdTipoTx";
				cmbTipo.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar tipos:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CargarComboCuentas()
		{
			bool esAdmin = UsuarioSesion.EsAdmin();
			int idCliente = UsuarioSesion.IdCliente;

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				//si no es admin, solo muestra las cuentas del cliente logueado
				string sqlCuentas = esAdmin
					? @"SELECT c.IdCuenta,
                               c.NumeroCuenta + ' — ' + cl.Nombres + ' ' + cl.Apellidos AS Descripcion
                        FROM   Cuentas c
                        INNER JOIN Clientes cl ON c.IdCliente = cl.IdCliente
                        WHERE  c.Activa = 1
                        ORDER BY c.NumeroCuenta"
					: @"SELECT c.IdCuenta,
                               c.NumeroCuenta + ' — ' + cl.Nombres + ' ' + cl.Apellidos AS Descripcion
                        FROM   Cuentas c
                        INNER JOIN Clientes cl ON c.IdCliente = cl.IdCliente
                        WHERE  c.Activa = 1 AND c.IdCliente = @IdCliente
                        ORDER BY c.NumeroCuenta";

				using var cmd = new SqlCommand(sqlCuentas, conn);
				if (!esAdmin) cmd.Parameters.AddWithValue("@IdCliente", idCliente);

				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				// Combo filtro superior
				var top = new DataTable();
				top.Columns.Add("IdCuenta", typeof(int));
				top.Columns.Add("Descripcion", typeof(string));
				if (esAdmin) top.Rows.Add(0, "Todas las cuentas");
				foreach (DataRow r in dt.Rows) top.ImportRow(r);

				cmbCuenta.DataSource = top;
				cmbCuenta.DisplayMember = "Descripcion";
				cmbCuenta.ValueMember = "IdCuenta";
				cmbCuenta.SelectedIndex = 0;

				// Combo para nuevo movimiento
				var top2 = new DataTable();
				top2.Columns.Add("IdCuenta", typeof(int));
				top2.Columns.Add("Descripcion", typeof(string));
				foreach (DataRow r in dt.Rows) top2.ImportRow(r);

				cmbCuentaMovimiento.DataSource = top2;
				cmbCuentaMovimiento.DisplayMember = "Descripcion";
				cmbCuentaMovimiento.ValueMember = "IdCuenta";
				if (cmbCuentaMovimiento.Items.Count > 0)
					cmbCuentaMovimiento.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar cuentas:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CargarTransacciones()
		{
			bool esAdmin = UsuarioSesion.EsAdmin();
			int idCliente = UsuarioSesion.IdCliente;
			int idCuenta = cmbCuenta.SelectedValue is int vc ? vc : 0;
			int idTipoFiltro = cmbTipo.SelectedValue is int vt ? vt : -1;

			//agregar filtro por IdCliente cuando no es admin
			string sql = @"
                SELECT t.IdTransaccion                    AS ID,
                       c.NumeroCuenta                     AS Cuenta,
                       cl.Nombres + ' ' + cl.Apellidos   AS Cliente,
                       tt.Nombre                          AS Tipo,
                       tt.Signo,
                       t.Monto,
                       t.SaldoAntes     AS [Saldo Ant.],
                       t.SaldoDespues   AS [Saldo Nuevo],
                       t.Concepto       AS Descripcion,
                       t.Fecha
                FROM   Transacciones        t
                INNER JOIN Cuentas          c  ON t.IdCuenta  = c.IdCuenta
                INNER JOIN Clientes         cl ON c.IdCliente = cl.IdCliente
                INNER JOIN TiposTransaccion tt ON t.IdTipoTx  = tt.IdTipoTx
                WHERE  (@IdCuenta = 0  OR t.IdCuenta = @IdCuenta)
                  AND  (@IdTipo   = -1 OR t.IdTipoTx = @IdTipo)
                  AND  t.Fecha BETWEEN @Desde AND @Hasta
                  AND  (@EsAdmin = 1   OR c.IdCliente = @IdCliente)
                ORDER BY t.Fecha DESC";

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);
				cmd.Parameters.AddWithValue("@IdTipo", idTipoFiltro);
				cmd.Parameters.AddWithValue("@Desde", dtpDesde.Value.Date);
				cmd.Parameters.AddWithValue("@Hasta", dtpHasta.Value.Date.AddDays(1).AddSeconds(-1));
				cmd.Parameters.AddWithValue("@EsAdmin", esAdmin ? 1 : 0);
				cmd.Parameters.AddWithValue("@IdCliente", idCliente);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);

				dgvClientes.AutoGenerateColumns = true;
				dgvClientes.DataSource = dt;

				if (dgvClientes.Columns.Contains("Signo"))
					dgvClientes.Columns["Signo"].Visible = false;

				FormatCol("Monto", "C0");
				FormatCol("Saldo Ant.", "C0");
				FormatCol("Saldo Nuevo", "C0");
				FormatCol("Fecha", "dd/MM/yyyy HH:mm");

				dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
				ActualizarResumen(dt);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar transacciones:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ActualizarResumen(DataTable dt)
		{
			decimal total = 0, entradas = 0, salidas = 0;
			bool haySigno = dt.Columns.Contains("Signo");

			foreach (DataRow row in dt.Rows)
			{
				decimal m = row["Monto"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Monto"]);
				total += m;
				if (haySigno)
				{
					string signo = row["Signo"]?.ToString() ?? "";
					if (signo == "+") entradas += m;
					else if (signo == "-") salidas += m;
				}
			}

			txtRegistros.Text = dt.Rows.Count.ToString();
			txtMontoTotal.Text = total.ToString("C0");
			txtDepositos.Text = entradas.ToString("C0");
			txtRetiros.Text = salidas.ToString("C0");
			txtTransferencias.Text = (entradas - salidas).ToString("C0");
		}

		private void FormatCol(string col, string fmt)
		{
			if (dgvClientes.Columns.Contains(col))
				dgvClientes.Columns[col].DefaultCellStyle.Format = fmt;
		}

		private void btnBuscar_Click(object sender, EventArgs e) => CargarTransacciones();

		private void btnLimpiar_Click(object sender, EventArgs e)
		{
			cmbCuenta.SelectedIndex = 0;
			cmbTipo.SelectedIndex = 0;
			dtpDesde.Value = DateTime.Today.AddMonths(-1);
			dtpHasta.Value = DateTime.Today;
			CargarTransacciones();
		}

		private void btnNuevoMovimiento_Click(object sender, EventArgs e)
		{
			if (cmbCuentaMovimiento.SelectedValue is not int idCuenta || idCuenta <= 0)
			{
				MessageBox.Show(
					"Seleccione una cuenta en el combo 'Cuenta para movimiento' antes de continuar.",
					"Seleccione cuenta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cmbCuentaMovimiento.Focus();
				return;
			}

			//verificar si la cuenta seleccionada es de inversión
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					@"SELECT tc.Codigo FROM Cuentas c
                      INNER JOIN TiposCuenta tc ON c.IdTipo = tc.IdTipo
                      WHERE c.IdCuenta = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", idCuenta);
				string codigo = cmd.ExecuteScalar()?.ToString() ?? "";

				if (codigo.ToUpper() == "INV")
				{
					MessageBox.Show(
						"Las cuentas de Inversión no permiten retiros, depósitos ni transferencias manuales.\n\n" +
						"Use el módulo 'Inversiones' para operar con activos.",
						"Cuenta de inversión", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
			}
			catch { }

			string numCuenta = cmbCuentaMovimiento.Text;
			using var dlg = new FrmNuevoMovimiento(idCuenta, numCuenta);
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				CargarComboCuentas();
				CargarTransacciones();
			}
		}
	}
}
