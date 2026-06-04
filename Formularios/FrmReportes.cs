using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoMetaCapital.Formularios
{
    public partial class FrmReportes : Form
    {
        private Label lblKpi1Titulo, lblKpi1Valor;
        private Label lblKpi2Titulo, lblKpi2Valor;
        private Label lblKpi3Titulo, lblKpi3Valor;
        private Label lblKpi4Titulo, lblKpi4Valor;
        private DataGridView dgvDatos;
        public FrmReportes()
        {
            InitializeComponent();
            this.Text = "Reportes";
            this.BackColor = Color.FromArgb(19, 34, 56);
            this.Dock = DockStyle.Fill;

            ConstruirUI();

            bool esAdmin = UsuarioSesion.Rol?.ToUpper() == "ADMIN" ||
                           UsuarioSesion.Rol?.ToUpper() == "ADMINISTRADOR";

            if (esAdmin)
                CargarAdmin();
            else
                CargarCliente();
        }

        //CONSTRUIR INTERFAZ 
        private void ConstruirUI()
        {
            var pnlMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = Color.FromArgb(19, 34, 56),
                Padding = new Padding(10)
            };
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(pnlMain);

            // Panel KPIs
            var pnlKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.FromArgb(19, 34, 56)
            };
            for (int i = 0; i < 4; i++)
                pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            pnlMain.Controls.Add(pnlKpis, 0, 0);

            (lblKpi1Titulo, lblKpi1Valor) = CrearKpi(pnlKpis, 0);
            (lblKpi2Titulo, lblKpi2Valor) = CrearKpi(pnlKpis, 1);
            (lblKpi3Titulo, lblKpi3Valor) = CrearKpi(pnlKpis, 2);
            (lblKpi4Titulo, lblKpi4Valor) = CrearKpi(pnlKpis, 3);

            // DataGridView
            dgvDatos = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(13, 27, 46),
                GridColor = Color.FromArgb(40, 60, 90),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 35,
            };
            dgvDatos.DefaultCellStyle.BackColor = Color.FromArgb(13, 27, 46);
            dgvDatos.DefaultCellStyle.ForeColor = Color.White;
            dgvDatos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvDatos.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            dgvDatos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 84, 166);
            dgvDatos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvDatos.RowTemplate.Height = 28;

            pnlMain.Controls.Add(dgvDatos, 0, 1);
        }

        private (Label titulo, Label valor) CrearKpi(TableLayoutPanel panel, int col)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(13, 27, 46),
                Margin = new Padding(5)
            };

            var lblTitulo = new Label
            {
                Text = "",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 9f),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(0, 8, 0, 0)
            };

            var lblValor = new Label
            {
                Text = "0",
                ForeColor = Color.FromArgb(77, 214, 160),
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            card.Controls.Add(lblValor);
            card.Controls.Add(lblTitulo);
            panel.Controls.Add(card, col, 0);

            return (lblTitulo, lblValor);
        }

        // REPORTE ADMIN 
        private void CargarAdmin()
        {
            try
            {
                using SqlConnection conn = ConexionDB.ObtenerConexion();
                conn.Open();

                lblKpi1Titulo.Text = "Clientes activos";
                lblKpi2Titulo.Text = "Total cuentas";
                lblKpi3Titulo.Text = "Saldo total";
                lblKpi4Titulo.Text = "Transacciones";

                lblKpi1Valor.Text = Scalar(conn,
                    "SELECT COUNT(*) FROM Clientes WHERE Activo = 1");

                lblKpi2Valor.Text = Scalar(conn,
                    "SELECT COUNT(*) FROM Cuentas WHERE Activa = 1");

                object s = ScalarObj(conn,
                    "SELECT ISNULL(SUM(Saldo), 0) FROM Cuentas WHERE Activa = 1");
                lblKpi3Valor.Text = "$" + Convert.ToDecimal(s).ToString("N0");

                lblKpi4Valor.Text = Scalar(conn,
                    "SELECT COUNT(*) FROM Transacciones");

                string sql = @"
                    SELECT TOP 50
                        c.NumeroCuenta                     AS Cuenta,
                        cl.Nombres + ' ' + cl.Apellidos    AS Titular,
                        tt.Nombre                          AS Tipo,
                        t.Monto,
                        t.Fecha
                    FROM Transacciones t
                    INNER JOIN Cuentas          c  ON t.IdCuenta  = c.IdCuenta
                    INNER JOIN Clientes         cl ON c.IdCliente = cl.IdCliente
                    INNER JOIN TiposTransaccion tt ON t.IdTipoTx  = tt.IdTipoTx
                    ORDER BY t.Fecha DESC";

                dgvDatos.DataSource = Consulta(conn, sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reporte Admin:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCliente()
        {
            try
            {
                using SqlConnection conn = ConexionDB.ObtenerConexion();
                conn.Open();

                object idObj = ScalarObj(conn,
                    "SELECT IdCliente FROM Clientes WHERE Email = @e",
                    new SqlParameter("@e", UsuarioSesion.Email));

                if (idObj == null || idObj == DBNull.Value)
                {
                    MessageBox.Show(
                        "No se encontró perfil de cliente para este usuario.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(idObj);
                var p = new SqlParameter("@id", id);

                lblKpi1Titulo.Text = "Mis cuentas";
                lblKpi2Titulo.Text = "Mi saldo total";
                lblKpi3Titulo.Text = "Movimientos";
                lblKpi4Titulo.Text = "Inversiones";

                lblKpi1Valor.Text = Scalar(conn,
                    "SELECT COUNT(*) FROM Cuentas WHERE IdCliente = @id AND Activa = 1", p);

                object s = ScalarObj(conn,
                    "SELECT ISNULL(SUM(Saldo), 0) FROM Cuentas WHERE IdCliente = @id AND Activa = 1", p);
                lblKpi2Valor.Text = "$" + Convert.ToDecimal(s).ToString("N0");

                lblKpi3Valor.Text = Scalar(conn, @"
                    SELECT COUNT(*) FROM Transacciones t
                    INNER JOIN Cuentas c ON t.IdCuenta = c.IdCuenta
                    WHERE c.IdCliente = @id", p);

                lblKpi4Valor.Text = Scalar(conn, @"
                    SELECT COUNT(*) FROM Metas
                    WHERE IdCuenta IN (SELECT IdCuenta FROM Cuentas WHERE IdCliente = @id)
                      AND EstadoMeta = 'PENDIENTE'", p);

                string sql = @"
                    SELECT TOP 50
                        c.NumeroCuenta   AS Cuenta,
                        tt.Nombre        AS Tipo,
                        t.Monto,
                        t.Fecha
                    FROM Transacciones t
                    INNER JOIN Cuentas          c  ON t.IdCuenta = c.IdCuenta
                    INNER JOIN TiposTransaccion tt ON t.IdTipoTx  = tt.IdTipoTx
                    WHERE c.IdCliente = @id
                    ORDER BY t.Fecha DESC";

                dgvDatos.DataSource = Consulta(conn, sql, p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reporte Cliente:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //HELPERS
        //HELPERS
        private string Scalar(SqlConnection conn, string sql, params SqlParameter[] p)
        {
            using SqlCommand cmd = new SqlCommand(sql, conn);
            foreach (var param in p)
                cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
            object r = cmd.ExecuteScalar();
            return (r == null || r == DBNull.Value) ? "0" : r.ToString();
        }

        private object ScalarObj(SqlConnection conn, string sql, params SqlParameter[] p)
        {
            using SqlCommand cmd = new SqlCommand(sql, conn);
            foreach (var param in p)
                cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
            return cmd.ExecuteScalar();
        }

        private DataTable Consulta(SqlConnection conn, string sql, params SqlParameter[] p)
        {
            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataAdapter adapt = new SqlDataAdapter(cmd);
            foreach (var param in p)
                cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
            var dt = new DataTable();
            adapt.Fill(dt);
            return dt;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {

        }
    }
}
