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
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					@"SELECT c.IdCuenta,
                             c.NumeroCuenta + ' — ' + cl.Nombres + ' ' + cl.Apellidos AS Descripcion
                      FROM   Cuentas c
                      INNER JOIN Clientes cl ON c.IdCliente = cl.IdCliente
                      WHERE  c.Activa = 1
                      ORDER BY c.NumeroCuenta", conn);

				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				var top = new DataTable();
				top.Columns.Add("IdCuenta", typeof(int));
				top.Columns.Add("Descripcion", typeof(string));
				top.Rows.Add(0, "Todas las cuentas");
				foreach (DataRow r in dt.Rows) top.ImportRow(r);

				cmbCuenta.DataSource = top;
				cmbCuenta.DisplayMember = "Descripcion";
				cmbCuenta.ValueMember = "IdCuenta";
				cmbCuenta.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar cuentas:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CargarTransacciones()
		{
			int idCuenta = cmbCuenta.SelectedValue is int vc ? vc : 0;
			int idTipoFiltro = cmbTipo.SelectedValue is int vt ? vt : -1;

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
	}
}