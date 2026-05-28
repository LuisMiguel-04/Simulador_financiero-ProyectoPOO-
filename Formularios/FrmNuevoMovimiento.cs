using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmNuevoMovimiento : Form
	{
		private readonly int _idCuenta;
		private readonly string _numCuenta;

		public FrmNuevoMovimiento(int idCuenta, string numCuenta)
		{
			InitializeComponent();
			_idCuenta = idCuenta;
			_numCuenta = numCuenta;
		}

		private void FrmNuevoMovimiento_Load(object sender, EventArgs e)
		{
			lblCuenta.Text = $"Cuenta: {_numCuenta}";
			CargarComboTipos();
		}

		private void CargarComboTipos()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					"SELECT IdTipoTx, Nombre, Signo FROM TiposTransaccion ORDER BY Nombre", conn);
				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				cmbTipo.DataSource = dt;
				cmbTipo.DisplayMember = "Nombre";
				cmbTipo.ValueMember = "IdTipoTx";
				if (cmbTipo.Items.Count > 0) cmbTipo.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar tipos de movimiento:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnGuardar_Click(object sender, EventArgs e)
		{
			// Validar monto
			if (!decimal.TryParse(
					txtMonto.Text.Replace(",", "").Replace("$", "").Trim(),
					System.Globalization.NumberStyles.Any,
					System.Globalization.CultureInfo.InvariantCulture,
					out decimal monto) || monto <= 0)
			{
				MessageBox.Show("Ingrese un monto válido mayor a cero.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtMonto.Focus();
				return;
			}

			if (cmbTipo.SelectedValue == null)
			{
				MessageBox.Show("Seleccione un tipo de movimiento.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int idTipoTx = Convert.ToInt32(cmbTipo.SelectedValue);
			string nombre = cmbTipo.Text;

			string signo = "+";
			if (cmbTipo.DataSource is DataTable dtTipos)
			{
				DataRow[] rows = dtTipos.Select($"IdTipoTx = {idTipoTx}");
				if (rows.Length > 0)
					signo = rows[0]["Signo"].ToString();
			}

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Leer saldo actual
				decimal saldoActual;
				using (var cmdS = new SqlCommand(
					"SELECT Saldo FROM Cuentas WHERE IdCuenta = @Id", conn))
				{
					cmdS.Parameters.AddWithValue("@Id", _idCuenta);
					var res = cmdS.ExecuteScalar();
					if (res == null || res == DBNull.Value)
					{
						MessageBox.Show("No se encontró la cuenta.", "Error",
							MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
					saldoActual = Convert.ToDecimal(res);
				}

				// Calcular nuevo saldo usando el Signo de la tabla
				decimal saldoDespues = signo == "+"
					? saldoActual + monto
					: saldoActual - monto;

				// Validar saldo suficiente para movimientos con signo '-'
				if (signo == "-" && saldoDespues < 0)
				{
					MessageBox.Show(
						$"Saldo insuficiente para este movimiento.\nDisponible: {saldoActual:C0}",
						"Saldo insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				using var tx = conn.BeginTransaction();
				try
				{
					using var cmdTx = new SqlCommand(
						@"INSERT INTO Transacciones
                            (IdCuenta, IdTipoTx, Monto, SaldoAntes, SaldoDespues, Concepto, Fecha)
                          VALUES
                            (@Cuenta, @IdTipoTx, @Monto, @SaldoAntes, @SaldoDespues, @Concepto, GETDATE())",
						conn, tx);

					cmdTx.Parameters.AddWithValue("@Cuenta", _idCuenta);
					cmdTx.Parameters.AddWithValue("@IdTipoTx", idTipoTx);
					cmdTx.Parameters.AddWithValue("@Monto", monto);
					cmdTx.Parameters.AddWithValue("@SaldoAntes", saldoActual);
					cmdTx.Parameters.AddWithValue("@SaldoDespues", saldoDespues);
					cmdTx.Parameters.AddWithValue("@Concepto",
						string.IsNullOrWhiteSpace(txtDescripcion.Text)
							? (object)DBNull.Value
							: txtDescripcion.Text.Trim());
					cmdTx.ExecuteNonQuery();

					// Actualizar saldo en Cuentas
					using var cmdUpd = new SqlCommand(
						"UPDATE Cuentas SET Saldo = @Saldo WHERE IdCuenta = @Id",
						conn, tx);
					cmdUpd.Parameters.AddWithValue("@Saldo", saldoDespues);
					cmdUpd.Parameters.AddWithValue("@Id", _idCuenta);
					cmdUpd.ExecuteNonQuery();

					tx.Commit();

					string signoTexto = signo == "+" ? "+" : "-";
					MessageBox.Show(
						$"Movimiento registrado correctamente.\n" +
						$"Tipo: {nombre}  ({signoTexto}{monto:N0})\n" +
						$"Nuevo saldo: {saldoDespues:C0}",
						"Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

					DialogResult = DialogResult.OK;
					Close();
				}
				catch
				{
					tx.Rollback();
					throw;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al registrar el movimiento:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}
	}
}