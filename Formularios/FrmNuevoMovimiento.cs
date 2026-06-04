using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmNuevoMovimiento : Form
	{
		private readonly int _idCuenta;
		private readonly string _numCuenta;

		// Clase interna para manejar cada tipo de movimiento
		private class TipoMovimiento
		{
			public int Id { get; set; }
			public string Nombre { get; set; }
			public string Signo { get; set; }   // "+" o "-"
			public override string ToString() => Nombre;
		}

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
			// Lista base siempre disponible (no depende de la BD)
			var tipos = new List<TipoMovimiento>
			{
				new TipoMovimiento { Id = -1, Nombre = "Depósito",      Signo = "+" },
				new TipoMovimiento { Id = -2, Nombre = "Retiro",        Signo = "-" },
				new TipoMovimiento { Id = -3, Nombre = "Transferencia", Signo = "-" }
			};

			// Intentar reemplazar con datos reales de la BD
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Garantizar que los tipos base existan en la BD
				string sqlEnsure = @"
                    IF NOT EXISTS (SELECT 1 FROM TiposTransaccion WHERE Nombre = 'Depósito')
                        INSERT INTO TiposTransaccion (Nombre, Signo) VALUES ('Depósito', '+');
                    IF NOT EXISTS (SELECT 1 FROM TiposTransaccion WHERE Nombre = 'Retiro')
                        INSERT INTO TiposTransaccion (Nombre, Signo) VALUES ('Retiro', '-');
                    IF NOT EXISTS (SELECT 1 FROM TiposTransaccion WHERE Nombre = 'Transferencia')
                        INSERT INTO TiposTransaccion (Nombre, Signo) VALUES ('Transferencia', '-');";

				using (var cmdIns = new SqlCommand(sqlEnsure, conn))
					cmdIns.ExecuteNonQuery();

				// Leer tipos reales de la BD
				using var cmd = new SqlCommand(
					"SELECT IdTipoTx, Nombre, Signo FROM TiposTransaccion ORDER BY Nombre", conn);
				using var reader = cmd.ExecuteReader();

				var tiposBD = new List<TipoMovimiento>();
				while (reader.Read())
				{
					tiposBD.Add(new TipoMovimiento
					{
						Id = reader.GetInt32(0),
						Nombre = reader.GetString(1),
						Signo = reader.GetString(2).Trim()
					});
				}

				if (tiposBD.Count > 0)
					tipos = tiposBD;   // usar los datos reales
			}
			catch
			{
				
			}

			// Poblar el combo con Items.Add (más confiable que DataSource)
			cmbTipo.Items.Clear();
			foreach (var t in tipos)
				cmbTipo.Items.Add(t);

			if (cmbTipo.Items.Count > 0)
				cmbTipo.SelectedIndex = 0;
		}

		// Devuelve el TipoMovimiento seleccionado o null
		private TipoMovimiento TipoSeleccionado()
			=> cmbTipo.SelectedItem as TipoMovimiento;

		//  GUARDAR  –  lógica de cada tipo de movimiento
		private void btnGuardar_Click(object sender, EventArgs e)
		{
			//Validar monto 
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

			//Validar selección 
			var tipo = TipoSeleccionado();
			if (tipo == null)
			{
				MessageBox.Show("Seleccione un tipo de movimiento.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			//Lógica por tipo de movimiento 
			string signo = tipo.Signo;   // "+" o "-"
			string nombre = tipo.Nombre;

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Si el Id es negativo, obtener o crear el registro real en BD
				int idTipoTx = tipo.Id;
				if (idTipoTx < 0)
				{
					using var cmdId = new SqlCommand(
						"SELECT IdTipoTx FROM TiposTransaccion WHERE Nombre = @Nombre", conn);
					cmdId.Parameters.AddWithValue("@Nombre", nombre);
					var resId = cmdId.ExecuteScalar();

					if (resId != null && resId != DBNull.Value)
					{
						idTipoTx = Convert.ToInt32(resId);
					}
					else
					{
						using var cmdNew = new SqlCommand(
							@"INSERT INTO TiposTransaccion (Nombre, Signo)
                              OUTPUT INSERTED.IdTipoTx
                              VALUES (@Nombre, @Signo)", conn);
						cmdNew.Parameters.AddWithValue("@Nombre", nombre);
						cmdNew.Parameters.AddWithValue("@Signo", signo);
						idTipoTx = Convert.ToInt32(cmdNew.ExecuteScalar());
					}
				}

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

				// Calcular saldo resultante según tipo 
				decimal saldoDespues = signo == "+"
					? saldoActual + monto   // Depósito: suma
					: saldoActual - monto;  // Retiro / Transferencia: resta

				// Validar fondos para retiro y transferencia 
				if (signo == "-" && saldoDespues < 0)
				{
					MessageBox.Show(
						$"Fondos insuficientes para {nombre}.\n" +
						$"Saldo disponible: {saldoActual:C0}\n" +
						$"Monto solicitado: {monto:C0}",
						"Saldo insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				//Transacción atómica: registrar + actualizar saldo
				using var tx = conn.BeginTransaction();
				try
				{
					// Insertar en Transacciones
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

					// Mensaje de confirmación según tipo 
					string icono = signo == "+" ? "📥" : "📤";
					string accion = signo == "+" ? "acreditado" : "debitado";
					MessageBox.Show(
						$"{icono} Movimiento registrado correctamente.\n\n" +
						$"Tipo:    {nombre}\n" +
						$"Monto {accion}: {monto:C0}\n" +
						$"Saldo anterior: {saldoActual:C0}\n" +
						$"Saldo actual:   {saldoDespues:C0}",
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