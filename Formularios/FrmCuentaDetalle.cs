using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmCuentaDetalle : Form
	{
		private readonly int _idCuenta;

		public FrmCuentaDetalle(int id = 0) // 0 = nueva cuenta
		{
			InitializeComponent();
			_idCuenta = id;
		}

		private void FrmCuentaDetalle_Load(object sender, EventArgs e)
		{
			CargarComboClientes();
			CargarComboTipoCuenta();
			CargarComboMercado();

			if (_idCuenta > 0)
			{
				Text = "Editar Cuenta";
				CargarDatos();
			}
			else
			{
				Text = "Nueva Cuenta";
				txtCuenta.ReadOnly = true;
				txtCuenta.BackColor = System.Drawing.SystemColors.Window;
				ActualizarNumeroCuenta();
				ActualizarCamposPorTipo();
			}
		}

		private void CargarComboClientes()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// BUG CORREGIDO: faltaba alias "NombreCompleto", DataSource no se asignaba a cmbCliente
				using var cmd = new SqlCommand(
					"SELECT IdCliente, Nombres + ' ' + Apellidos AS NombreCompleto " +
					"FROM Clientes WHERE Activo = 1 ORDER BY Nombres",
					conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				cmbCliente.DataSource = dt;                  // BUG CORREGIDO: faltaba esta línea
				cmbCliente.DisplayMember = "NombreCompleto";    // BUG CORREGIDO: era "Nombre" (sin s)
				cmbCliente.ValueMember = "IdCliente";         // BUG CORREGIDO: se asignaba a cmbTipoCuenta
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
					"SELECT IdTipo, Codigo, Nombre FROM TiposCuenta ORDER BY Nombre", conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				cmbTipoCuenta.DataSource = dt;
				cmbTipoCuenta.DisplayMember = "Nombre";
				cmbTipoCuenta.ValueMember = "Codigo"; // AHO / CTE / INV
				if (cmbTipoCuenta.Items.Count > 0) cmbTipoCuenta.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar tipos de cuenta: " + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CargarComboMercado()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// BUG CORREGIDO: "FORM" → "FROM"  y "Activos" → columna de estado (ajustar según BD)
				using var cmd = new SqlCommand(
					"SELECT IdMercado, NombreActivo FROM Mercados WHERE Activo = 1", conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				cmbMercado.DataSource = dt;
				cmbMercado.DisplayMember = "NombreActivo";
				cmbMercado.ValueMember = "IdMercado";
			}
			catch
			{
				// Si la tabla Mercados no existe aún, silenciar el error
			}
		}

		private void cmbTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
		{
			ActualizarNumeroCuenta();
			ActualizarCamposPorTipo();
		}

		private void ActualizarNumeroCuenta()
		{
			if (_idCuenta > 0) return; // No regenerar en modo edición

			string codigo = cmbTipoCuenta.SelectedValue?.ToString() ?? "AHO";

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// BUG CORREGIDO: faltaba coma en SUBSTRING(NumeroCuenta, 5, 10)
				// BUG CORREGIDO: "NumeroCuentas" → "NumeroCuenta"
				using var cmd = new SqlCommand(
					"SELECT ISNULL(MAX(CAST(SUBSTRING(NumeroCuenta, 5, 10) AS INT)), 0) + 1 " +
					"FROM Cuentas WHERE NumeroCuenta LIKE @Prefijo + '%'",
					conn);
				cmd.Parameters.AddWithValue("@Prefijo", codigo);
				int num = Convert.ToInt32(cmd.ExecuteScalar());
				txtCuenta.Text = $"{codigo}-{num:D4}";
			}
			catch
			{
				txtCuenta.Text = $"{codigo}-0001";
			}
		}

		private void ActualizarCamposPorTipo()
		{
			string tipo = cmbTipoCuenta.SelectedValue?.ToString() ?? "AHO";

			// Ocultar todo primero
			lblTasa.Visible = false; txtTasa.Visible = false;
			lblLimiteSobregiro.Visible = false; txtLimiteSobregiro.Visible = false;
			lblMercado.Visible = false; cmbMercado.Visible = false;
			lblActivos.Visible = false; txtActivos.Visible = false;

			switch (tipo)
			{
				case "AHO":
					lblTasa.Visible = true; txtTasa.Visible = true;
					break;
				case "CTE":
					lblLimiteSobregiro.Visible = true; txtLimiteSobregiro.Visible = true;
					break;
				case "INV":
					lblMercado.Visible = true; cmbMercado.Visible = true;
					lblActivos.Visible = true; txtActivos.Visible = true;
					break;
			}
		}

		private void CargarDatos()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					@"SELECT c.*, tc.Codigo AS CodigoTipo 
					  FROM Cuentas c 
					  INNER JOIN TiposCuenta tc ON tc.IdTipo = c.IdTipo 
					  WHERE c.IdCuenta = @Id",
					conn);
				cmd.Parameters.AddWithValue("@Id", _idCuenta);

				using var rd = cmd.ExecuteReader();
				if (rd.Read())
				{
					txtCuenta.Text = rd["NumeroCuenta"].ToString();
					txtCuenta.ReadOnly = true;
					txtSaldo.Text = rd["Saldo"].ToString();
					chkActiva.Checked = Convert.ToBoolean(rd["Activa"]);

					// Seleccionar cliente y tipo
					cmbCliente.SelectedValue = rd["IdCliente"];
					cmbTipoCuenta.SelectedValue = rd["CodigoTipo"].ToString();

					if (!rd.IsDBNull(rd.GetOrdinal("TasaInteres")))
						txtTasa.Text = (Convert.ToDecimal(rd["TasaInteres"]) * 100).ToString("F2");

					if (!rd.IsDBNull(rd.GetOrdinal("LimiteSobregiro")))
						txtLimiteSobregiro.Text = rd["LimiteSobregiro"].ToString();

					if (!rd.IsDBNull(rd.GetOrdinal("IdMercado")))
						cmbMercado.SelectedValue = rd["IdMercado"];

					if (!rd.IsDBNull(rd.GetOrdinal("CantidadActivos")))
						txtActivos.Text = rd["CantidadActivos"].ToString();

					ActualizarCamposPorTipo();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnGuardar_Click(object sender, EventArgs e)
		{
			if (cmbCliente.SelectedValue == null)
			{
				MessageBox.Show("Seleccione un cliente.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!decimal.TryParse(txtSaldo.Text, out decimal saldo))
			{
				MessageBox.Show("Saldo inválido.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string tipoCodigo = cmbTipoCuenta.SelectedValue?.ToString() ?? "AHO";
			decimal tasa = 0, limite = 0;
			int cantActivos = 0;
			int? idMercado = null;

			if (tipoCodigo == "AHO" && decimal.TryParse(txtTasa.Text, out tasa))
				tasa /= 100; // Convertir porcentaje a decimal

			if (tipoCodigo == "CTE")
				decimal.TryParse(txtLimiteSobregiro.Text, out limite);

			if (tipoCodigo == "INV")
			{
				idMercado = cmbMercado.SelectedValue is int m ? m : (int?)null;
				int.TryParse(txtActivos.Text, out cantActivos);
			}

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Obtener IdTipo numérico desde el código
				int idTipo;
				using (var cmdTipo = new SqlCommand(
					"SELECT IdTipo FROM TiposCuenta WHERE Codigo = @C", conn))
				{
					cmdTipo.Parameters.AddWithValue("@C", tipoCodigo);
					idTipo = Convert.ToInt32(cmdTipo.ExecuteScalar());
				}

				string sql;
				if (_idCuenta == 0)
				{
					sql = @"INSERT INTO Cuentas 
						(NumeroCuenta, IdCliente, IdTipo, Saldo, TasaInteres, LimiteSobregiro, IdMercado, CantidadActivos, Activa)
						VALUES (@Num, @IdCli, @IdTipo, @Saldo, @Tasa, @Limite, @IdMer, @CantA, 1)";
				}
				else
				{
					// BUG CORREGIDO: el UPDATE original usaba nombres de variables literales
					// (idTipo, saldo, etc.) en lugar de parámetros SQL (@IdTipo, @Saldo…)
					// y también tenía "CantidadActivo" sin 's'
					sql = @"UPDATE Cuentas SET 
						IdCliente        = @IdCli,
						IdTipo           = @IdTipo,
						Saldo            = @Saldo,
						TasaInteres      = @Tasa,
						LimiteSobregiro  = @Limite,
						IdMercado        = @IdMer,
						CantidadActivos  = @CantA,
						Activa           = @Activa
					WHERE IdCuenta = @Id";
				}

				using var cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@Num", txtCuenta.Text);
				cmd.Parameters.AddWithValue("@IdCli", cmbCliente.SelectedValue);
				cmd.Parameters.AddWithValue("@IdTipo", idTipo);
				cmd.Parameters.AddWithValue("@Saldo", saldo);
				cmd.Parameters.AddWithValue("@Tasa", tipoCodigo == "AHO" ? (object)tasa : DBNull.Value);
				cmd.Parameters.AddWithValue("@Limite", tipoCodigo == "CTE" ? (object)limite : DBNull.Value);
				cmd.Parameters.AddWithValue("@IdMer", idMercado.HasValue ? (object)idMercado.Value : DBNull.Value);
				cmd.Parameters.AddWithValue("@CantA", tipoCodigo == "INV" ? (object)cantActivos : DBNull.Value);

				if (_idCuenta > 0)
				{
					cmd.Parameters.AddWithValue("@Activa", chkActiva.Checked ? 1 : 0);
					cmd.Parameters.AddWithValue("@Id", _idCuenta);
				}

				cmd.ExecuteNonQuery();

				MessageBox.Show(
					_idCuenta == 0 ? "Cuenta creada correctamente." : "Cuenta actualizada correctamente.",
					"Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

				DialogResult = DialogResult.OK;
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al guardar: " + ex.Message, "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}

		private void groupBox1_Enter(object sender, EventArgs e) { }
		private void label9_Click(object sender, EventArgs e) { }
	}
}