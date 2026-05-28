using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cmbTipoReporte.Items.Clear();
            cmbTipoReporte.Items.AddRange(new[]
            {
                "Resumen de clientes por estado",
                "Saldo total por tipo de cuenta",
                "Transacciones del período",
                "Clientes sin cuentas activas",
                "Top 10 cuentas con mayor saldo"
            });
            cmbTipoReporte.SelectedIndex = 0;

            MostrarVistaAdmin();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void btnAdmin_Click(object sender, EventArgs e)  => MostrarVistaAdmin();
        private void btnCliente_Click(object sender, EventArgs e) => MostrarVistaCliente();
        private void btnGenerar_Click(object sender, EventArgs e) => GenerarReporte();

        // ═══════════════════════════════════════════════════════════
        //  VISTA ADMIN
        // ═══════════════════════════════════════════════════════════
        private void MostrarVistaAdmin()
        {
            dgvMisCuentas.Visible        = false;
            dgvMiPortafolio.Visible      = false;
            dgvMisTransacciones.Visible  = false;
            dgvTransacciones.Visible     = true;
            dgvSaldoTipo.Visible         = true;
            dgvEstadoClientes.Visible    = true;
            lblVistaLabel.Text           = "Vista Administrador";

            CargarResumenClientes();
            CargarSaldoPorTipo();
            CargarUltimasTransacciones();
        }

        // ═══════════════════════════════════════════════════════════
        //  VISTA CLIENTE
        // ═══════════════════════════════════════════════════════════
        private void MostrarVistaCliente()
        {
            dgvTransacciones.Visible     = false;
            dgvSaldoTipo.Visible         = false;
            dgvEstadoClientes.Visible    = false;
            dgvMisCuentas.Visible        = true;
            dgvMisTransacciones.Visible  = true;
            lblVistaLabel.Text           = "Vista Cliente — " + UsuarioSesion.NombreUsuario;

            CargarMisCuentas();
            CargarMisTransacciones();
        }

        // ─── Admin: resumen de clientes ────────────────────────────
        private void CargarResumenClientes()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                var sql = @"
                    SELECT
                        CASE WHEN Activo=1 THEN 'Activo' ELSE 'Inactivo' END AS Estado,
                        COUNT(*)                                              AS Clientes,
                        SUM(CASE WHEN Activo=1 THEN 1 ELSE 0 END)
                            OVER ()                                           AS TotalActivos
                    FROM Clientes
                    GROUP BY Activo";
                var dt = new DataTable();
                new SqlDataAdapter(sql, conn).Fill(dt);
                dgvEstadoClientes.DataSource = dt;
                AplicarEstilo(dgvEstadoClientes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resumen clientes:\n" + ex.Message);
            }
        }

        // ─── Admin: saldo por tipo de cuenta ──────────────────────
        private void CargarSaldoPorTipo()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                var sql = @"
                    SELECT tc.Nombre      AS [Tipo de Cuenta],
                           COUNT(c.IdCuenta)        AS [Cuentas],
                           SUM(c.Saldo)             AS [Saldo Total],
                           AVG(c.Saldo)             AS [Saldo Promedio]
                    FROM TiposCuenta tc
                    LEFT JOIN Cuentas c ON tc.IdTipo = c.IdTipo AND c.Activa=1
                    GROUP BY tc.Nombre
                    ORDER BY tc.Nombre";
                var dt = new DataTable();
                new SqlDataAdapter(sql, conn).Fill(dt);
                dgvSaldoTipo.DataSource = dt;
                if (dgvSaldoTipo.Columns.Contains("Saldo Total"))
                    dgvSaldoTipo.Columns["Saldo Total"].DefaultCellStyle.Format = "C0";
                if (dgvSaldoTipo.Columns.Contains("Saldo Promedio"))
                    dgvSaldoTipo.Columns["Saldo Promedio"].DefaultCellStyle.Format = "C0";
                AplicarEstilo(dgvSaldoTipo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saldo por tipo:\n" + ex.Message);
            }
        }

        // ─── Admin: últimas 20 transacciones ──────────────────────
        private void CargarUltimasTransacciones()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                var sql = @"
                    SELECT TOP 20
                           c.NumeroCuenta                   AS Cuenta,
                           cl.Nombres+' '+cl.Apellidos      AS Cliente,
                           tt.Nombre                        AS Tipo,
                           t.Monto,
                           t.Concepto,
                           FORMAT(t.Fecha,'dd/MM/yyyy HH:mm') AS Fecha
                    FROM Transacciones t
                    INNER JOIN Cuentas c ON t.IdCuenta=c.IdCuenta
                    INNER JOIN Clientes cl ON c.IdCliente=cl.IdCliente
                    INNER JOIN TiposTransaccion tt ON t.IdTipoTx=tt.IdTipoTx
                    ORDER BY t.Fecha DESC";
                var dt = new DataTable();
                new SqlDataAdapter(sql, conn).Fill(dt);
                dgvTransacciones.DataSource = dt;
                if (dgvTransacciones.Columns.Contains("Monto"))
                    dgvTransacciones.Columns["Monto"].DefaultCellStyle.Format = "C0";
                AplicarEstilo(dgvTransacciones);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error últimas transacciones:\n" + ex.Message);
            }
        }

        // ─── Cliente: mis cuentas ─────────────────────────────────
        private void CargarMisCuentas()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                var sql = @"
                    SELECT c.NumeroCuenta AS [N° Cuenta],
                           tc.Nombre      AS [Tipo],
                           c.Saldo,
                           FORMAT(c.FechaApertura,'dd/MM/yyyy') AS [Apertura],
                           CASE WHEN c.Activa=1 THEN 'Activa' ELSE 'Inactiva' END AS Estado
                    FROM Cuentas c
                    INNER JOIN TiposCuenta tc ON c.IdTipo=tc.IdTipo
                    INNER JOIN Clientes cl ON c.IdCliente=cl.IdCliente
                    WHERE cl.Email = @Email
                    ORDER BY c.NumeroCuenta";
                var dt = new DataTable();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Email", UsuarioSesion.NombreUsuario);
                new SqlDataAdapter(cmd).Fill(dt);
                dgvMisCuentas.DataSource = dt;
                if (dgvMisCuentas.Columns.Contains("Saldo"))
                    dgvMisCuentas.Columns["Saldo"].DefaultCellStyle.Format = "C0";
                AplicarEstilo(dgvMisCuentas);
            }
            catch { }
        }

        // ─── Cliente: mis últimas transacciones ───────────────────
        private void CargarMisTransacciones()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                var sql = @"
                    SELECT TOP 30
                           c.NumeroCuenta AS Cuenta,
                           tt.Nombre      AS Tipo,
                           t.Monto,
                           t.Concepto,
                           FORMAT(t.Fecha,'dd/MM/yyyy HH:mm') AS Fecha
                    FROM Transacciones t
                    INNER JOIN Cuentas c ON t.IdCuenta=c.IdCuenta
                    INNER JOIN Clientes cl ON c.IdCliente=cl.IdCliente
                    INNER JOIN TiposTransaccion tt ON t.IdTipoTx=tt.IdTipoTx
                    WHERE cl.Email = @Email
                    ORDER BY t.Fecha DESC";
                var dt = new DataTable();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Email", UsuarioSesion.NombreUsuario);
                new SqlDataAdapter(cmd).Fill(dt);
                dgvMisTransacciones.DataSource = dt;
                if (dgvMisTransacciones.Columns.Contains("Monto"))
                    dgvMisTransacciones.Columns["Monto"].DefaultCellStyle.Format = "C0";
                AplicarEstilo(dgvMisTransacciones);
            }
            catch { }
        }

        // ─── Generar reporte por selección ────────────────────────
        private void GenerarReporte()
        {
            string sel = cmbTipoReporte.SelectedItem?.ToString() ?? "";
            string sql = sel switch
            {
                "Resumen de clientes por estado" =>
                    "SELECT CASE WHEN Activo=1 THEN 'Activo' ELSE 'Inactivo' END AS Estado, COUNT(*) AS Total FROM Clientes GROUP BY Activo",
                "Saldo total por tipo de cuenta" =>
                    "SELECT tc.Nombre AS Tipo, COUNT(*) AS Cuentas, ISNULL(SUM(c.Saldo),0) AS [Saldo Total] FROM TiposCuenta tc LEFT JOIN Cuentas c ON tc.IdTipo=c.IdTipo GROUP BY tc.Nombre",
                "Transacciones del período" =>
                    "SELECT TOP 50 t.IdTransaccion AS ID, c.NumeroCuenta AS Cuenta, tt.Nombre AS Tipo, t.Monto, t.Concepto, t.Fecha FROM Transacciones t INNER JOIN Cuentas c ON t.IdCuenta=c.IdCuenta INNER JOIN TiposTransaccion tt ON t.IdTipoTx=tt.IdTipoTx ORDER BY t.Fecha DESC",
                "Clientes sin cuentas activas" =>
                    "SELECT cl.Codigo, cl.Nombres+' '+cl.Apellidos AS Cliente, cl.Email FROM Clientes cl WHERE NOT EXISTS(SELECT 1 FROM Cuentas c WHERE c.IdCliente=cl.IdCliente AND c.Activa=1) AND cl.Activo=1",
                "Top 10 cuentas con mayor saldo" =>
                    "SELECT TOP 10 c.NumeroCuenta AS Cuenta, cl.Nombres+' '+cl.Apellidos AS Cliente, tc.Nombre AS Tipo, c.Saldo FROM Cuentas c INNER JOIN Clientes cl ON c.IdCliente=cl.IdCliente INNER JOIN TiposCuenta tc ON c.IdTipo=tc.IdTipo WHERE c.Activa=1 ORDER BY c.Saldo DESC",
                _ => ""
            };

            if (string.IsNullOrEmpty(sql)) return;

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                var dt = new DataTable();
                new SqlDataAdapter(sql, conn).Fill(dt);
                dgvTransacciones.DataSource = dt;
                // Formatear columnas de monto
                foreach (DataGridViewColumn col in dgvTransacciones.Columns)
                    if (col.ValueType == typeof(decimal))
                        col.DefaultCellStyle.Format = "C0";
                AplicarEstilo(dgvTransacciones);
                lblVistaLabel.Text = $"{sel} — {dt.Rows.Count} registros";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarEstilo(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 40, 70);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(180, 210, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(13, 27, 46);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(16, 32, 52);
            dgv.GridColor = Color.FromArgb(30, 50, 80);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
