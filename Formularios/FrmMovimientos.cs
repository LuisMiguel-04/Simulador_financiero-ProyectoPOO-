using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmMovimientos : Form
	{
		private readonly int _idCuenta;
		private readonly string _NumCuenta;

		// Constructor sin argumentos (fallback — abre el form vacío)
		public FrmMovimientos() : this(0, "Sin cuenta") { }

		// Constructor principal
		public FrmMovimientos(int idCuenta, string numCuenta)
		{
			InitializeComponent();
			_idCuenta = idCuenta;
			_NumCuenta = numCuenta;
		}

		private void FrmMovimientos_Load(object sender, EventArgs e)
		{
			CargarComboTipos();
			dtpDesde.Value = DateTime.Today.AddMonths(-1);
			dtpHasta.Value = DateTime.Today;
			CargarInfoCuenta();
			CargarMovimientos();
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

				// Fila "Todos" al inicio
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

		private void CargarInfoCuenta()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					@"SELECT c.NumeroCuenta,
                             cl.Nombres + ' ' + cl.Apellidos AS Cliente,
                             tc.Nombre AS TipoCuenta,
                             c.Saldo
                      FROM   Cuentas c
                      INNER JOIN Clientes    cl ON c.IdCliente = cl.IdCliente
                      INNER JOIN TiposCuenta tc ON c.IdTipo    = tc.IdTipo
                      WHERE  c.IdCuenta = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", _idCuenta);
				using var rd = cmd.ExecuteReader();
				if (rd.Read())
				{
					lblInfo.Text = $"Cliente: {rd["Cliente"]}  |  Cuenta: {rd["NumeroCuenta"]}  |  Tipo: {rd["TipoCuenta"]}";
					lblSaldo.Text = $"Saldo Actual: {Convert.ToDecimal(rd["Saldo"]):N0}";
				}
			}
			catch { }
		}

		private void CargarMovimientos()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				int idTipoFiltro = cmbTipo.SelectedValue is int v ? v : -1;

				using var cmd = new SqlCommand(
					@"SELECT t.IdTransaccion          AS Id,
                             tt.Nombre                AS Tipo,
                             tt.Signo                 AS Signo,
                             t.Monto,
                             t.SaldoAntes             AS [Saldo Anterior],
                             t.SaldoDespues           AS [Saldo Nuevo],
                             t.Concepto               AS Descripcion,
                             t.Fecha
                      FROM   Transacciones    t
                      INNER JOIN TiposTransaccion tt ON t.IdTipoTx = tt.IdTipoTx
                      WHERE  t.IdCuenta = @IdCuenta
                        AND  t.Fecha BETWEEN @Desde AND @Hasta
                        AND  (@IdTipo = -1 OR t.IdTipoTx = @IdTipo)
                      ORDER BY t.Fecha DESC", conn);

				cmd.Parameters.AddWithValue("@IdCuenta", _idCuenta);
				cmd.Parameters.AddWithValue("@Desde", dtpDesde.Value.Date);
				cmd.Parameters.AddWithValue("@Hasta", dtpHasta.Value.Date.AddDays(1).AddSeconds(-1));
				cmd.Parameters.AddWithValue("@IdTipo", idTipoFiltro);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);

				dgvMovimientos.AutoGenerateColumns = true;
				dgvMovimientos.DataSource = dt;

				// Ocultar columna Signo (es interna)
				if (dgvMovimientos.Columns.Contains("Signo"))
					dgvMovimientos.Columns["Signo"].Visible = false;

				FormatCol("Monto", "C0");
				FormatCol("Saldo Anterior", "C0");
				FormatCol("Saldo Nuevo", "C0");
				FormatCol("Fecha", "dd/MM/yyyy  HH:mm");

				ColorearFilas();
				lblRegistro.Text = $"{dt.Rows.Count} registro(s)";
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error al cargar movimientos: {ex.Message}",
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ColorearFilas()
		{
			if (!dgvMovimientos.Columns.Contains("Signo")) return;
			foreach (DataGridViewRow row in dgvMovimientos.Rows)
			{
				string signo = row.Cells["Signo"]?.Value?.ToString() ?? "";
				row.DefaultCellStyle.ForeColor = signo == "+"
					? ColorTranslator.FromHtml("#4CAF50")   // verde  → entrada
					: signo == "-"
						? ColorTranslator.FromHtml("#F44336") // rojo   → salida
						: Color.White;
			}
		}

		private void FormatCol(string col, string fmt)
		{
			if (dgvMovimientos.Columns.Contains(col))
				dgvMovimientos.Columns[col].DefaultCellStyle.Format = fmt;
		}

		private void btnFiltrar_Click(object sender, EventArgs e)
		{
			CargarInfoCuenta();
			CargarMovimientos();
		}

		private void btnNuevoMovimiento_Click(object sender, EventArgs e)
		{
			using var dlg = new FrmNuevoMovimiento(_idCuenta, _NumCuenta);
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				CargarInfoCuenta();
				CargarMovimientos();
			}
		}

		private void label5_Click(object sender, EventArgs e) { }
	}
}