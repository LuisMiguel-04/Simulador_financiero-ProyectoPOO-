using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;

namespace ProyectoMetaCapital.Formularios
{
    public partial class FrmListadoUsuarios : Form
    {
        public FrmListadoUsuarios()
        {
            InitializeComponent();
        }

        private void FrmListadoUsuarios_Load(object sender, EventArgs e)
        {
            // Ocultar controles que dependen de columnas inexistentes
            cmbRol.Visible  = false;
            label4.Visible  = false;

            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new[] { "TODOS", "ACTIVO", "INACTIVO" });
            cmbEstado.SelectedIndex = 0;

            // Eliminar columnas estáticas del Designer que no corresponden a la BD
            // (el DataGridView se llena dinámicamente)
            dgvClientes.AutoGenerateColumns = true;

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            string buscar = txtBuscar.Text.Trim();
            string estado = cmbEstado.SelectedItem?.ToString() ?? "TODOS";

            string sql = @"
                SELECT
                    IdUsuario,
                    NombreUsuario                                           AS Usuario,
                    Email,
                    FORMAT(FechaCreacion, 'dd/MM/yyyy')                    AS Creado,
                    CASE WHEN Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado,
                    Activo
                FROM Usuarios
                WHERE (@Buscar = ''
                       OR NombreUsuario LIKE '%' + @Buscar + '%'
                       OR Email         LIKE '%' + @Buscar + '%')
                  AND (@Estado = 'TODOS'
                       OR (@Estado = 'ACTIVO'   AND Activo = 1)
                       OR (@Estado = 'INACTIVO' AND Activo = 0))
                ORDER BY NombreUsuario";

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Buscar", buscar);
                cmd.Parameters.AddWithValue("@Estado", estado);

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                dgvClientes.DataSource = dt;
                ConfigurarColumnas();
                label3.Text = $"{dt.Rows.Count} usuario(s) encontrado(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            if (!dgvClientes.Columns.Contains("IdUsuario")) return;

            dgvClientes.Columns["IdUsuario"].Visible = false;
            dgvClientes.Columns["Activo"].Visible    = false;

            dgvClientes.Columns["Usuario"].HeaderText = "Usuario";
            dgvClientes.Columns["Usuario"].Width      = 160;
            dgvClientes.Columns["Email"].HeaderText   = "Email";
            dgvClientes.Columns["Email"].Width        = 220;
            dgvClientes.Columns["Creado"].HeaderText  = "Creado";
            dgvClientes.Columns["Creado"].Width       = 100;
            dgvClientes.Columns["Estado"].HeaderText  = "Estado";
            dgvClientes.Columns["Estado"].Width       = 80;

            // Añadir botones solo la primera vez
            if (!dgvClientes.Columns.Contains("Editar"))
            {
                dgvClientes.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "Editar", HeaderText = "",
                    Text = "✏ Editar",
                    UseColumnTextForButtonValue = true, Width = 90
                });
                dgvClientes.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "Activar", HeaderText = "",
                    Text = "⏻ Activar/Inactivar",
                    UseColumnTextForButtonValue = true, Width = 140
                });
            }

            // Colorear filas según estado
            foreach (DataGridViewRow row in dgvClientes.Rows)
            {
                string est = row.Cells["Estado"].Value?.ToString() ?? "";
                row.DefaultCellStyle.ForeColor = est == "Activo"
                    ? Color.FromArgb(0, 200, 100)
                    : Color.FromArgb(200, 80, 80);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e) => CargarUsuarios();

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["IdUsuario"].Value);
            string col = dgvClientes.Columns[e.ColumnIndex].Name;

            if (col == "Editar")
            {
                using var frm = new FrmUsuario(id);
                if (frm.ShowDialog() == DialogResult.OK) CargarUsuarios();
            }
            else if (col == "Activar")
            {
                bool activo = Convert.ToBoolean(dgvClientes.Rows[e.RowIndex].Cells["Activo"].Value);
                string accion = activo ? "inactivar" : "activar";
                if (MessageBox.Show($"¿Desea {accion} este usuario?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    CambiarEstado(id, !activo);
                    CargarUsuarios();
                }
            }
        }

        private void CambiarEstado(int id, bool activar)
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var cmd = new SqlCommand(
                    "UPDATE Usuarios SET Activo=@A WHERE IdUsuario=@Id", conn);
                cmd.Parameters.AddWithValue("@A",  activar ? 1 : 0);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoUsuario_Click(object sender, EventArgs e)
        {
            using var frm = new FrmUsuario();
            if (frm.ShowDialog() == DialogResult.OK) CargarUsuarios();
        }
    }
}
