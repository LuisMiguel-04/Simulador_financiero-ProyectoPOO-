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
			string rolMostrar = UsuarioSesion.EsAdmin() ? "Admin" : "Cliente";
			label2.Text = UsuarioSesion.NombreUsuario + "\n" + rolMostrar;
		}

		private void FrmDashboard_Load(object sender, EventArgs e)
		{
			ActivarBoton(btnDash);
			CargarDashboard();
			pnlCliente.Visible = false;
			pnlCuenta.Visible = false;
			AjustarMenu();
			AplicarVisibilidadPorRol();
		}

		private void AplicarVisibilidadPorRol()
		{
			bool esAdmin = UsuarioSesion.EsAdmin();
			btnClientes.Visible = esAdmin;
			pnlCliente.Visible = esAdmin && pnlCliente.Visible;
			btnUsuarios.Visible = esAdmin;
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

			bool esAdmin = UsuarioSesion.EsAdmin();
			int idCliente = UsuarioSesion.IdCliente;   

			panel1.Visible = esAdmin;
			panel2.Visible = esAdmin;
			panel5.Visible = esAdmin;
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
					lblValorPanel5.Text = EjecutarScalar(conn, "SELECT COUNT(*) FROM Usuarios").ToString();
				}

				//contar transacciones y saldo solo del cliente logueado (o todo si admin)
				if (esAdmin)
				{
					lblValorPanel3.Text = EjecutarScalar(conn, "SELECT COUNT(*) FROM Transacciones").ToString();
					decimal saldo = EjecutarScalarDecimal(conn, "SELECT ISNULL(SUM(Saldo), 0) FROM Cuentas");
					lblValorPanel4.Text = "$" + saldo.ToString("N0");
				}
				else
				{
					string sqlCount = @"SELECT COUNT(*) FROM Transacciones t
                                        INNER JOIN Cuentas c ON t.IdCuenta = c.IdCuenta
                                        WHERE c.IdCliente = @IdCliente";
					lblValorPanel3.Text = EjecutarScalarParam(conn, sqlCount, idCliente).ToString();

					string sqlSaldo = @"SELECT ISNULL(SUM(Saldo), 0) FROM Cuentas
                                        WHERE IdCliente = @IdCliente";
					decimal saldo = EjecutarScalarDecimalParam(conn, sqlSaldo, idCliente);
					lblValorPanel4.Text = "$" + saldo.ToString("N0");
				}

				// filtrar transacciones por cliente si no es admin
				string sqlTx = esAdmin
					? @"SELECT TOP 20
                            c.NumeroCuenta                     AS Cuenta,
                            cl.Nombres + ' ' + cl.Apellidos    AS Titular,
                            tt.Nombre                          AS Tipo,
                            t.Monto
                         FROM Transacciones t
                         INNER JOIN Cuentas c           ON t.IdCuenta  = c.IdCuenta
                         INNER JOIN Clientes cl         ON c.IdCliente = cl.IdCliente
                         INNER JOIN TiposTransaccion tt ON t.IdTipoTx  = tt.IdTipoTx
                         ORDER BY t.Fecha DESC"
					: @"SELECT TOP 20
                            c.NumeroCuenta                     AS Cuenta,
                            cl.Nombres + ' ' + cl.Apellidos    AS Titular,
                            tt.Nombre                          AS Tipo,
                            t.Monto
                         FROM Transacciones t
                         INNER JOIN Cuentas c           ON t.IdCuenta  = c.IdCuenta
                         INNER JOIN Clientes cl         ON c.IdCliente = cl.IdCliente
                         INNER JOIN TiposTransaccion tt ON t.IdTipoTx  = tt.IdTipoTx
                         WHERE c.IdCliente = @IdCliente
                         ORDER BY t.Fecha DESC";

				dvgTransacciones.AutoGenerateColumns = false;
				using var cmd = new SqlCommand(sqlTx, conn);
				if (!esAdmin) cmd.Parameters.AddWithValue("@IdCliente", idCliente);

				var da = new SqlDataAdapter(cmd);
				var dt = new DataTable();
				da.Fill(dt);
				dvgTransacciones.DataSource = dt;

				foreach (DataGridViewColumn col in dvgTransacciones.Columns)
					col.DataPropertyName = col.Name;

				if (dvgTransacciones.Columns.Contains("Monto"))
					dvgTransacciones.Columns["Monto"].DefaultCellStyle.Format = "C0";

				dvgTransacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error cargando datos:\n\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private int EjecutarScalarParam(SqlConnection conn, string sql, int idCliente)
		{
			using var cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@IdCliente", idCliente);
			var r = cmd.ExecuteScalar();
			return r == null || r == DBNull.Value ? 0 : Convert.ToInt32(r);
		}

		private decimal EjecutarScalarDecimalParam(SqlConnection conn, string sql, int idCliente)
		{
			using var cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@IdCliente", idCliente);
			var r = cmd.ExecuteScalar();
			return r == null || r == DBNull.Value ? 0m : Convert.ToDecimal(r);
		}

		private int EjecutarScalar(SqlConnection conn, string sql)
		{
			using var cmd = new SqlCommand(sql, conn);
			var result = cmd.ExecuteScalar();
			return result is int i ? i : (result != DBNull.Value && result != null ? Convert.ToInt32(result) : 0);
		}

		private decimal EjecutarScalarDecimal(SqlConnection conn, string sql)
		{
			using var cmd = new SqlCommand(sql, conn);
			var result = cmd.ExecuteScalar();
			return result is decimal d ? d : (result != DBNull.Value && result != null ? Convert.ToDecimal(result) : 0m);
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

		private void btnIngresoClientes_Click(object sender, EventArgs e) => AbrirEnPanel(new FrmClienteDetalles());
		private void btnInformeClientes_Click(object sender, EventArgs e) => AbrirEnPanel(new FrmCliente());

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
			if (activeForm != null) { activeForm.Close(); activeForm = null; }
		}

		private void MostrarPanelesDashboard(bool visible)
		{
			bool esAdmin = UsuarioSesion.EsAdmin();
			panel1.Visible = visible && esAdmin;
			panel2.Visible = visible && esAdmin;
			panel5.Visible = visible && esAdmin;
			panel3.Visible = visible;
			panel4.Visible = visible;
			dvgTransacciones.Visible = visible;
			label3.Visible = visible;
			label4.Visible = visible;
		}

		private void ActivarBoton(Button activo)
		{
			foreach (Control c in pnlSlider.Controls)
				if (c is Button b) { b.ForeColor = Color.LightSteelBlue; b.BackColor = Color.Transparent; }
			activo.ForeColor = Color.FromArgb(122, 184, 245);
			activo.BackColor = Color.FromArgb(27, 58, 107);
		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
		private void dvgTransacciones_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
		private void pnlContenido_Paint(object sender, PaintEventArgs e) { }

		private void btnTransacciones_Click(object sender, EventArgs e)
		{
			ActivarBoton(btnTransacciones);
			AbrirEnPanel(new FrmTransacciones());
		}

		private void btnUsuarios_Click_1(object sender, EventArgs e)
		{
			ActivarBoton(btnUsuarios);
			AbrirEnPanel(new FrmListadoUsuarios());
		}

		private void pnlSlider_Paint(object sender, PaintEventArgs e) { }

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

		private void pnlCuenta_Paint(object sender, PaintEventArgs e) { }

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
			bool esAdmin = UsuarioSesion.EsAdmin();

			if (esAdmin)
			{
				pnlCliente.Top = btnClientes.Top + btnClientes.Height + margen;
				btnCuentas.Top = pnlCliente.Visible
					? pnlCliente.Top + pnlCliente.Height + margen
					: btnClientes.Top + btnClientes.Height + margen;
			}
			else
			{
				btnCuentas.Top = btnDash.Top + btnDash.Height + margen;
			}

			pnlCuenta.Top = btnCuentas.Top + btnCuentas.Height + margen;

			int siguienteTop = pnlCuenta.Visible
				? pnlCuenta.Top + pnlCuenta.Height + margen
				: btnCuentas.Top + btnCuentas.Height + margen;

			btnTransacciones.Top = siguienteTop;
			btnInversiones.Top = btnTransacciones.Top + btnTransacciones.Height + margen;
			btnReportes.Top = btnInversiones.Top + btnInversiones.Height + margen;

			if (esAdmin)
				btnUsuarios.Top = btnReportes.Top + btnReportes.Height + margen;
		}
	}
}
