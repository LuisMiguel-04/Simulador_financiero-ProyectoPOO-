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

        public FrmUsuario()            { InitializeComponent(); _idUsuario = 0;        ConectarEventos(); }
        public FrmUsuario(int idUser)  { InitializeComponent(); _idUsuario = idUser;   ConectarEventos(); }

        private void ConectarEventos()
        {
            Load             += FrmUsuario_Load;
            btnGuardar.Click  += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnListado.Click  += btnListado_Click;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            // Ocultar campos que no existen en la BD (Rol)
            cmbRol.Visible  = false;
            label8.Visible  = false;

            CargarComboClientes();

            if (_idUsuario > 0)
            {
                lblMovimientos.Text = "MetaCapital - Editar Usuario";
                label1.Text         = "Editar los datos del usuario";
                CargarDatos();
            }
            else
            {
                lblMovimientos.Text             = "MetaCapital - Nuevo Usuario";
                label1.Text                     = "Complete los datos de acceso";
                chkActivo.Checked               = true;
                txtContra.PasswordChar          = '●';
                txtConfirmarContra.PasswordChar = '●';
            }
        }

        // ── Cargar clientes en el ComboBox ─────────────────────────────────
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

                // Fila "Sin vínculo"
                var top = new DataTable();
                top.Columns.Add("IdCliente",      typeof(int));
                top.Columns.Add("NombreCompleto", typeof(string));
                top.Rows.Add(0, "— Sin cliente vinculado —");
                foreach (DataRow r in dt.Rows) top.ImportRow(r);

                cmbCliente.DataSource    = top;
                cmbCliente.DisplayMember = "NombreCompleto";
                cmbCliente.ValueMember   = "IdCliente";
                cmbCliente.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

		// ── Al seleccionar cliente, mostrar info ───────────────────────────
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

                // Datos básicos del cliente
                using var cmdC = new SqlCommand(
                    "SELECT Email, PerfilRiesgo FROM Clientes WHERE IdCliente=@Id", conn);
                cmdC.Parameters.AddWithValue("@Id", idCliente);
                using var rd = cmdC.ExecuteReader();
                if (rd.Read())
                    lblInfoCliente.Text =
                        $"Email: {rd["Email"]}   |   Perfil: {rd["PerfilRiesgo"]}";
                rd.Close();

                // Resumen de cuentas — las columnas del Designer son:
                // EmailCliente, CuentasActivas, SaldoTotal
                // El SELECT debe devolver exactamente esos nombres (DataPropertyName)
                using var cmdK = new SqlCommand(
                    @"SELECT
                         (SELECT Email FROM Clientes WHERE IdCliente=@Id2) AS EmailCliente,
                         COUNT(*)              AS CuentasActivas,
                         ISNULL(SUM(Saldo),0) AS SaldoTotal
                      FROM Cuentas
                      WHERE IdCliente=@Id3 AND Activa=1", conn);
                cmdK.Parameters.AddWithValue("@Id2", idCliente);
                cmdK.Parameters.AddWithValue("@Id3", idCliente);

                var dt = new DataTable();
                new SqlDataAdapter(cmdK).Fill(dt);

                // Usar columnas estáticas del Designer (AutoGenerateColumns debe ser false)
                dgvInfoCliente.AutoGenerateColumns = false;
                dgvInfoCliente.DataSource = dt;

                // Asignar DataPropertyName a cada columna del Designer
                dgvInfoCliente.Columns["EmailCliente"].DataPropertyName  = "EmailCliente";
                dgvInfoCliente.Columns["CuentasActivas"].DataPropertyName = "CuentasActivas";
                dgvInfoCliente.Columns["SaldoTotal"].DataPropertyName    = "SaldoTotal";

                // Formato moneda al saldo
                dgvInfoCliente.Columns["SaldoTotal"].DefaultCellStyle.Format = "C0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar info del cliente:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cargar datos del usuario existente ─────────────────────────────
        private void CargarDatos()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT NombreUsuario, Email, Activo FROM Usuarios WHERE IdUsuario=@Id",
                    conn);
                cmd.Parameters.AddWithValue("@Id", _idUsuario);
                using var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txtNombreUsuario.Text   = rd["NombreUsuario"].ToString();
                    txtCorreo.Text          = rd["Email"].ToString();
                    chkActivo.Checked       = Convert.ToBoolean(rd["Activo"]);
                    txtContra.Text          = "";
                    txtConfirmarContra.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuario:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Validación ─────────────────────────────────────────────────────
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
            if (!string.IsNullOrWhiteSpace(txtContra.Text) &&
                txtContra.Text.Length < 6)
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

        // ── Guardar ────────────────────────────────────────────────────────
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                if (_idUsuario == 0)
                {
                    // ── Verificar email duplicado antes de insertar ──
                    using var cmdCheck = new SqlCommand(
                        "SELECT COUNT(*) FROM Usuarios WHERE Email = @Email", conn);
                    cmdCheck.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim());
                    int existe = (int)cmdCheck.ExecuteScalar();

                    if (existe > 0)
                    {
                        MessageBox.Show(
                            $"El correo '{txtCorreo.Text.Trim()}' ya está registrado en el sistema.\n\n" +
                            "Use un correo diferente o edite el usuario existente.",
                            "Email duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCorreo.Focus();
                        txtCorreo.SelectAll();
                        return;
                    }

                    using var cmd = new SqlCommand(
                        @"INSERT INTO Usuarios
                            (NombreUsuario, Email, Contraseña, Activo, FechaCreacion)
                          VALUES
                            (@Nombre, @Email, @Contra, @Activo, GETDATE())", conn);

                    cmd.Parameters.AddWithValue("@Nombre", txtNombreUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email",  txtCorreo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Contra", txtContra.Text);
                    cmd.Parameters.AddWithValue("@Activo", chkActivo.Checked ? 1 : 0);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✔ Usuario creado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // ── Verificar email duplicado en otros usuarios ──
                    using var cmdCheck = new SqlCommand(
                        "SELECT COUNT(*) FROM Usuarios WHERE Email = @Email AND IdUsuario <> @Id", conn);
                    cmdCheck.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim());
                    cmdCheck.Parameters.AddWithValue("@Id",    _idUsuario);
                    int existe = (int)cmdCheck.ExecuteScalar();

                    if (existe > 0)
                    {
                        MessageBox.Show(
                            $"El correo '{txtCorreo.Text.Trim()}' ya está en uso por otro usuario.\n\n" +
                            "Use un correo diferente.",
                            "Email duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCorreo.Focus();
                        txtCorreo.SelectAll();
                        return;
                    }

                    string sqlUpd = string.IsNullOrWhiteSpace(txtContra.Text)
                        ? "UPDATE Usuarios SET NombreUsuario=@N, Email=@E, Activo=@A WHERE IdUsuario=@Id"
                        : "UPDATE Usuarios SET NombreUsuario=@N, Email=@E, Contraseña=@C, Activo=@A WHERE IdUsuario=@Id";

                    using var cmd = new SqlCommand(sqlUpd, conn);
                    cmd.Parameters.AddWithValue("@N",  txtNombreUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@E",  txtCorreo.Text.Trim());
                    if (!string.IsNullOrWhiteSpace(txtContra.Text))
                        cmd.Parameters.AddWithValue("@C", txtContra.Text);
                    cmd.Parameters.AddWithValue("@A",  chkActivo.Checked ? 1 : 0);
                    cmd.Parameters.AddWithValue("@Id", _idUsuario);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✔ Usuario actualizado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
