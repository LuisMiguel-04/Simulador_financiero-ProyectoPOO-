using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
	public partial class FrmUsuario : Form
	{
		private readonly int _idUsuario;

		public FrmUsuario() { InitializeComponent(); _idUsuario = 0; ConectarEventos(); }
		public FrmUsuario(int idUser) { InitializeComponent(); _idUsuario = idUser; ConectarEventos(); }

		private void ConectarEventos()
		{
			Load += FrmUsuario_Load;
			btnGuardar.Click += btnGuardar_Click;
			btnCancelar.Click += btnCancelar_Click;
			btnListado.Click += btnListado_Click;
			cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
		}

		private void FrmUsuario_Load(object sender, EventArgs e)
		{
			// El combo de rol no existe en la BD, lo ocultamos
			cmbRol.Visible = false;
			label8.Visible = false;

			CargarComboClientes();

			if (_idUsuario > 0)
			{
				lblMovimientos.Text = "MetaCapital - Editar Usuario";
				label1.Text = "Editar los datos del usuario";
				CargarDatos();
			}
			else
			{
				lblMovimientos.Text = "MetaCapital - Nuevo Usuario";
				label1.Text = "Complete los datos de acceso";
				chkActivo.Checked = true;
				txtContra.PasswordChar = '●';
				txtConfirmarContra.PasswordChar = '●';
			}
		}

		// Carga todos los clientes activos en el combo de vínculo
		private void CargarComboClientes()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var cmd = new SqlCommand(
					@"SELECT IdCliente,
                             Nombres + ' ' + Apellidos AS NombreCompleto
                      FROM   Clientes
                      WHERE  Activo = 1
                      ORDER  BY Nombres", conn);

				var dt = new DataTable();
				new SqlDataAdapter(cmd).Fill(dt);

				// Agregamos la opción "Sin vínculo" al inicio
				var top = new DataTable();
				top.Columns.Add("IdCliente", typeof(int));
				top.Columns.Add("NombreCompleto", typeof(string));
				top.Rows.Add(0, "— Sin cliente vinculado —");
				foreach (DataRow r in dt.Rows) top.ImportRow(r);

				cmbCliente.DataSource = top;
				cmbCliente.DisplayMember = "NombreCompleto";
				cmbCliente.ValueMember = "IdCliente";
				cmbCliente.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar clientes:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Cuando seleccionan un cliente en el combo, mostramos su info abajo
		private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
		{
			int idCliente = cmbCliente.SelectedValue is int v ? v : 0;

			if (idCliente == 0)
			{
				dgvInfoCliente.DataSource = null;
				lblInfoCliente.Text = "";
				return;
			}

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Mostramos email y perfil del cliente seleccionado
				using var cmdC = new SqlCommand(
					"SELECT Email, PerfilRiesgo FROM Clientes WHERE IdCliente=@Id", conn);
				cmdC.Parameters.AddWithValue("@Id", idCliente);
				using var rd = cmdC.ExecuteReader();
				if (rd.Read())
					lblInfoCliente.Text =
						$"Email: {rd["Email"]}   |   Perfil: {rd["PerfilRiesgo"]}";
				rd.Close();

				// Resumen de cuentas del cliente
				using var cmdK = new SqlCommand(
					@"SELECT
                        (SELECT Email FROM Clientes WHERE IdCliente = @Id2)  AS [Email Cliente],
                        COUNT(*)                                              AS [Cuentas Activas],
                        ISNULL(SUM(Saldo), 0)                                AS [Saldo Total]
                      FROM Cuentas
                      WHERE IdCliente = @Id3 AND Activa = 1", conn);
				cmdK.Parameters.AddWithValue("@Id2", idCliente);
				cmdK.Parameters.AddWithValue("@Id3", idCliente);

				var dt = new DataTable();
				new SqlDataAdapter(cmdK).Fill(dt);

				dgvInfoCliente.AutoGenerateColumns = true;
				dgvInfoCliente.DataSource = dt;
				dgvInfoCliente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

				if (dgvInfoCliente.Columns.Contains("Saldo Total"))
					dgvInfoCliente.Columns["Saldo Total"].DefaultCellStyle.Format = "C0";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar info del cliente:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Carga los datos del usuario cuando estamos editando uno existente
		private void CargarDatos()
		{
			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();

				// Usamos un try/catch para manejar si la columna existe o no
				string emailUsuario = "";
				int idClienteActual = 0;

				// Primero leemos los campos básicos que siempre existen
				using (var cmdBasic = new SqlCommand(
					"SELECT NombreUsuario, Email, Activo FROM Usuarios WHERE IdUsuario = @Id", conn))
				{
					cmdBasic.Parameters.AddWithValue("@Id", _idUsuario);
					using var rd = cmdBasic.ExecuteReader();
					if (rd.Read())
					{
						txtNombreUsuario.Text = rd["NombreUsuario"].ToString();
						txtCorreo.Text = rd["Email"].ToString();
						chkActivo.Checked = Convert.ToBoolean(rd["Activo"]);
						txtContra.Text = "";
						txtConfirmarContra.Text = "";
						emailUsuario = rd["Email"].ToString();
					}
				}

				// Intentamos leer IdCliente si la columna ya fue creada
				try
				{
					using var cmdId = new SqlCommand(
						"SELECT ISNULL(IdCliente, 0) FROM Usuarios WHERE IdUsuario = @Id", conn);
					cmdId.Parameters.AddWithValue("@Id", _idUsuario);
					var res = cmdId.ExecuteScalar();
					if (res != null && res != DBNull.Value)
						idClienteActual = Convert.ToInt32(res);
				}
				catch { /* columna IdCliente todavía no existe, no pasa nada */ }

				// Si aun no encontramos vínculo, buscamos por coincidencia de email
				if (idClienteActual == 0 && !string.IsNullOrEmpty(emailUsuario))
				{
					using var cmdEmail = new SqlCommand(
						"SELECT ISNULL(IdCliente, 0) FROM Clientes WHERE Email = @Email AND Activo = 1", conn);
					cmdEmail.Parameters.AddWithValue("@Email", emailUsuario);
					var res = cmdEmail.ExecuteScalar();
					if (res != null && res != DBNull.Value)
						idClienteActual = Convert.ToInt32(res);
				}

				// Seleccionamos en el combo el cliente encontrado
				if (idClienteActual > 0)
				{
					foreach (DataRowView item in cmbCliente.Items)
					{
						if (Convert.ToInt32(item["IdCliente"]) == idClienteActual)
						{
							cmbCliente.SelectedItem = item;
							break;
						}
					}
				}
				else
				{
					cmbCliente.SelectedIndex = 0; // Sin vínculo
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar usuario:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Validaciones antes de guardar
		private bool Validar()
		{
			if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
			{
				MessageBox.Show("El nombre de usuario es obligatorio.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNombreUsuario.Focus(); return false;
			}
			if (string.IsNullOrWhiteSpace(txtCorreo.Text) || !txtCorreo.Text.Contains("@"))
			{
				MessageBox.Show("Ingrese un correo electrónico válido.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtCorreo.Focus(); return false;
			}
			if (_idUsuario == 0 && string.IsNullOrWhiteSpace(txtContra.Text))
			{
				MessageBox.Show("La contraseña es obligatoria.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtContra.Focus(); return false;
			}
			if (!string.IsNullOrWhiteSpace(txtContra.Text) && txtContra.Text.Length < 6)
			{
				MessageBox.Show("La contraseña debe tener al menos 6 caracteres.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtContra.Focus(); return false;
			}
			if (!string.IsNullOrWhiteSpace(txtContra.Text) &&
				txtContra.Text != txtConfirmarContra.Text)
			{
				MessageBox.Show("Las contraseñas no coinciden.", "Validación",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtConfirmarContra.Focus(); return false;
			}
			return true;
		}

		// Guarda el usuario nuevo o actualiza el existente
		private void btnGuardar_Click(object sender, EventArgs e)
		{
			if (!Validar()) return;

			int idClienteSeleccionado = cmbCliente.SelectedValue is int v ? v : 0;

			try
			{
				using var conn = ConexionDB.ObtenerConexion();
				conn.Open();
				using var tx = conn.BeginTransaction();

				try
				{
					if (_idUsuario == 0)
					{
						// Verificamos que el email no esté ya registrado
						using var cmdCheck = new SqlCommand(
							"SELECT COUNT(*) FROM Usuarios WHERE Email = @Email", conn, tx);
						cmdCheck.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim());
						if ((int)cmdCheck.ExecuteScalar() > 0)
						{
							MessageBox.Show(
								$"El correo '{txtCorreo.Text.Trim()}' ya está registrado.\nUse un correo diferente.",
								"Email duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							txtCorreo.Focus(); txtCorreo.SelectAll();
							return;
						}

						// INSERT 
						string sqlIns = TieneColumnaIdCliente(conn, tx)
							? @"INSERT INTO Usuarios (NombreUsuario, Email, Contraseña, Activo, IdCliente, FechaCreacion)
                                VALUES (@Nombre, @Email, @Contra, @Activo, @IdCliente, GETDATE())"
							: @"INSERT INTO Usuarios (NombreUsuario, Email, Contraseña, Activo, FechaCreacion)
                                VALUES (@Nombre, @Email, @Contra, @Activo, GETDATE())";

						using var cmdIns = new SqlCommand(sqlIns, conn, tx);
						cmdIns.Parameters.AddWithValue("@Nombre", txtNombreUsuario.Text.Trim());
						cmdIns.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim());
						cmdIns.Parameters.AddWithValue("@Contra", txtContra.Text);
						cmdIns.Parameters.AddWithValue("@Activo", chkActivo.Checked ? 1 : 0);
						if (sqlIns.Contains("@IdCliente"))
							cmdIns.Parameters.AddWithValue("@IdCliente",
								idClienteSeleccionado > 0 ? (object)idClienteSeleccionado : DBNull.Value);
						cmdIns.ExecuteNonQuery();
					}
					else
					{
						// Email duplicado en otro usuario
						using var cmdCheck = new SqlCommand(
							"SELECT COUNT(*) FROM Usuarios WHERE Email = @Email AND IdUsuario <> @Id",
							conn, tx);
						cmdCheck.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim());
						cmdCheck.Parameters.AddWithValue("@Id", _idUsuario);
						if ((int)cmdCheck.ExecuteScalar() > 0)
						{
							MessageBox.Show(
								$"El correo '{txtCorreo.Text.Trim()}' ya está en uso por otro usuario.",
								"Email duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							txtCorreo.Focus(); txtCorreo.SelectAll();
							return;
						}

						// UPDATE 
						bool tieneCol = TieneColumnaIdCliente(conn, tx);
						bool cambiaClave = !string.IsNullOrWhiteSpace(txtContra.Text);

						string sqlUpd = tieneCol
							? (cambiaClave
								? "UPDATE Usuarios SET NombreUsuario=@N, Email=@E, Contraseña=@C, Activo=@A, IdCliente=@IC WHERE IdUsuario=@Id"
								: "UPDATE Usuarios SET NombreUsuario=@N, Email=@E, Activo=@A, IdCliente=@IC WHERE IdUsuario=@Id")
							: (cambiaClave
								? "UPDATE Usuarios SET NombreUsuario=@N, Email=@E, Contraseña=@C, Activo=@A WHERE IdUsuario=@Id"
								: "UPDATE Usuarios SET NombreUsuario=@N, Email=@E, Activo=@A WHERE IdUsuario=@Id");

						using var cmdUpd = new SqlCommand(sqlUpd, conn, tx);
						cmdUpd.Parameters.AddWithValue("@N", txtNombreUsuario.Text.Trim());
						cmdUpd.Parameters.AddWithValue("@E", txtCorreo.Text.Trim());
						if (cambiaClave)
							cmdUpd.Parameters.AddWithValue("@C", txtContra.Text);
						cmdUpd.Parameters.AddWithValue("@A", chkActivo.Checked ? 1 : 0);
						if (tieneCol)
							cmdUpd.Parameters.AddWithValue("@IC",
								idClienteSeleccionado > 0 ? (object)idClienteSeleccionado : DBNull.Value);
						cmdUpd.Parameters.AddWithValue("@Id", _idUsuario);
						cmdUpd.ExecuteNonQuery();
					}

					// Sincronizamos el email del cliente para que el login por email siga funcionando
					if (idClienteSeleccionado > 0)
					{
						using var cmdSync = new SqlCommand(
							"UPDATE Clientes SET Email = @Email WHERE IdCliente = @IdCliente", conn, tx);
						cmdSync.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim());
						cmdSync.Parameters.AddWithValue("@IdCliente", idClienteSeleccionado);
						cmdSync.ExecuteNonQuery();
					}

					tx.Commit();
					MessageBox.Show(
						_idUsuario == 0 ? "✔ Usuario creado correctamente." : "✔ Usuario actualizado correctamente.",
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
				MessageBox.Show("Error al guardar:\n" + ex.Message,
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Verifica si ya existe la columna IdCliente en Usuarios, y si no la crea
		private bool TieneColumnaIdCliente(SqlConnection conn, SqlTransaction tx)
		{
			using var cmd = new SqlCommand(
				@"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                  WHERE TABLE_NAME = 'Usuarios' AND COLUMN_NAME = 'IdCliente'",
				conn, tx);
			int existe = (int)cmd.ExecuteScalar();

			if (existe == 0)
			{
				// La agregamos automáticamente la primera vez que se guarda
				using var alter = new SqlCommand(
					"ALTER TABLE Usuarios ADD IdCliente INT NULL REFERENCES Clientes(IdCliente)",
					conn, tx);
				try { alter.ExecuteNonQuery(); } catch { return false; }
			}
			return true;
		}

		private void btnListado_Click(object sender, EventArgs e)
		{
			using var frm = new FrmListadoUsuarios();
			frm.ShowDialog();
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}
	}
}