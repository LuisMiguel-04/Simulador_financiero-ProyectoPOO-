using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
    public partial class FrmDashboard : Form
    {
        private Form activeForm = null;

        public FrmDashboard()
        {
            InitializeComponent();
            label2.Text = UsuarioSesion.NombreUsuario + "\n" + UsuarioSesion.Rol;
        }

        private int _topCuentas, _topInversiones, _topReportes;
        private int _topUsuarios, _topTransacciones, _topMovimientos;

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            ActivarBoton(btnDash);
            CargarDashboard();
            pnlCliente.Visible = false;
            pnlCuenta.Visible = false;
            AjustarMenu();
        }

        

        private void btnDash_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnDash);
            CerrarFormActivo();
            MostrarPanelesDashboard(true);
            CargarDashboard();
        }

        private void CargarDashboard()
        {
            dvgTransacciones.Visible = true;

            // Filtrar paneles según rol
            bool esAdmin = UsuarioSesion.Rol?.ToUpper() == "ADMIN" ||
                           UsuarioSesion.Rol?.ToUpper() == "ADMINISTRADOR";
            panel1.Visible = esAdmin;  // Clientes (solo admin)
            panel2.Visible = esAdmin;  // Cuentas globales (solo admin)
            panel3.Visible = true;
            panel4.Visible = true;

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                if (esAdmin)
                {
                    lblValorPanel1.Text = EjecutarScalar(conn, "SELECT COUNT(*) FROM Clientes").ToString();
                    lblValorPanel2.Text = EjecutarScalar(conn, "SELECT COUNT(*) FROM Cuentas").ToString();
                }

                lblValorPanel3.Text = EjecutarScalar(conn, "SELECT COUNT(*) FROM Transacciones").ToString();
                decimal saldo = EjecutarScalarDecimal(conn, "SELECT ISNULL(SUM(Saldo), 0) FROM Cuentas");
                lblValorPanel4.Text = "$" + saldo.ToString("N0");

                // Grid: alias exactos que coinciden con columnas del Designer (Cuenta, Titular, Tipo, Monto)
                string sqlTx = @"SELECT TOP 20
                                    c.NumeroCuenta                     AS Cuenta,
                                    cl.Nombres + ' ' + cl.Apellidos    AS Titular,
                                    tt.Nombre                          AS Tipo,
                                    t.Monto
                                 FROM Transacciones t
                                 INNER JOIN Cuentas c           ON t.IdCuenta  = c.IdCuenta
                                 INNER JOIN Clientes cl         ON c.IdCliente = cl.IdCliente
                                 INNER JOIN TiposTransaccion tt ON t.IdTipoTx  = tt.IdTipoTx
                                 ORDER BY t.Fecha DESC";

                dvgTransacciones.AutoGenerateColumns = false;
                using var da = new SqlDataAdapter(sqlTx, conn);
                var dt = new DataTable();
                da.Fill(dt);
                dvgTransacciones.DataSource = dt;

                // Enlazar columnas estáticas del Designer al DataTable
                foreach (DataGridViewColumn col in dvgTransacciones.Columns)
                    col.DataPropertyName = col.Name;

                if (dvgTransacciones.Columns.Contains("Monto"))
                    dvgTransacciones.Columns["Monto"].DefaultCellStyle.Format = "C0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnClientes);
            pnlCliente.Visible = !pnlCliente.Visible;
            AjustarMenu();
        }
       

        private void btnCuentas_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnCuentas);
            pnlCuenta.Visible = !pnlCuenta.Visible;
            AjustarMenu();
        }

        private void btnInversiones_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnInversiones);
            AbrirEnPanel(new FrmInversiones());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnReportes);
            AbrirEnPanel(new FrmReportes());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnUsuarios);
            AbrirEnPanel(new FrmUsuario());
        }

        private void btnIngresoClientes_Click(object sender, EventArgs e)
            => AbrirEnPanel(new FrmClienteDetalles());

        private void btnInformeClientes_Click(object sender, EventArgs e)
            => AbrirEnPanel(new FrmCliente());

        private void AbrirEnPanel(Form frmHijo)
        {
            CerrarFormActivo();
            MostrarPanelesDashboard(false);
            activeForm = frmHijo;
            frmHijo.TopLevel = false;
            frmHijo.FormBorderStyle = FormBorderStyle.None;
            frmHijo.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(frmHijo);
            frmHijo.BringToFront();
            frmHijo.Show();
        }

        private void CerrarFormActivo()
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }
        }

        private void MostrarPanelesDashboard(bool visible)
        {
            bool esAdmin = UsuarioSesion.Rol?.ToUpper() == "ADMIN" ||
                           UsuarioSesion.Rol?.ToUpper() == "ADMINISTRADOR";
            panel1.Visible           = visible && esAdmin;
            panel2.Visible           = visible && esAdmin;
            panel3.Visible           = visible;
            panel4.Visible           = visible;
            dvgTransacciones.Visible = visible;
            label3.Visible           = visible;
            label4.Visible           = visible;
        }

        private void MostrarMensajeModulo(string titulo, string mensaje = "")
        {
            CerrarFormActivo();
            MostrarPanelesDashboard(false);
            label3.Text = titulo;
            label3.Visible = true;
            label4.Text = mensaje;
            label4.Visible = true;
        }

        private void ActivarBoton(Button activo)
        {
            foreach (Control c in pnlSlider.Controls)
            {
                if (c is Button b)
                {
                    b.ForeColor = Color.LightSteelBlue;
                    b.BackColor = Color.Transparent;
                }
            }
            activo.ForeColor = Color.FromArgb(122, 184, 245);
            activo.BackColor = Color.FromArgb(27, 58, 107);
        }


        private int EjecutarScalar(SqlConnection conn, string sql)
        {
            using var cmd = new SqlCommand(sql, conn);
            object result = cmd.ExecuteScalar();
            return result is int i ? i
                : (result != DBNull.Value && result != null ? Convert.ToInt32(result) : 0);
        }

        private decimal EjecutarScalarDecimal(SqlConnection conn, string sql)
        {
            using var cmd = new SqlCommand(sql, conn);
            object result = cmd.ExecuteScalar();
            return result is decimal d ? d
                : (result != DBNull.Value && result != null ? Convert.ToDecimal(result) : 0m);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dvgTransacciones_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pnlContenido_Paint(object sender, PaintEventArgs e) { }

        private void btnTransacciones_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnTransacciones);
            AbrirEnPanel(new FrmTransacciones());
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnMovimientos);
            AbrirEnPanel(new FrmMovimientos());
        }

        private void btnUsuarios_Click_1(object sender, EventArgs e)
        {
            ActivarBoton(btnUsuarios);
            AbrirEnPanel(new FrmListadoUsuarios());
        }

        private void pnlSlider_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInformeCuenta_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnCuentas);
            AbrirEnPanel(new FrmCuenta());
        }

        private void btnIngresoCuenta_Click(object sender, EventArgs e)
        {
            ActivarBoton(btnCuentas);
            AbrirEnPanel(new FrmCuentaDetalle());
        }

        private void pnlCuenta_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar la sesión?", "Cerrar Sesión",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UsuarioSesion.CerrarSesion();
                var login = new FrmLogin();
                login.Show();
                this.Close();
            }
        }

        private void AjustarMenu()
        {

            int margen = 2; 
            pnlCliente.Top = btnClientes.Top + btnClientes.Height + margen;

            btnCuentas.Top = pnlCliente.Visible
                ? pnlCliente.Top + pnlCliente.Height + margen
                : btnClientes.Top + btnClientes.Height + margen;


            pnlCuenta.Top = btnCuentas.Top + btnCuentas.Height + margen;

            int siguienteTop = pnlCuenta.Visible
                ? pnlCuenta.Top + pnlCuenta.Height + margen
                : btnCuentas.Top + btnCuentas.Height + margen;

            btnTransacciones.Top = siguienteTop;
            btnMovimientos.Top = btnTransacciones.Top + btnTransacciones.Height + margen;
            btnInversiones.Top = btnMovimientos.Top + btnMovimientos.Height + margen;
            btnReportes.Top = btnInversiones.Top + btnInversiones.Height + margen;
            btnUsuarios.Top = btnReportes.Top + btnReportes.Height + margen;
        }
    }
    
}