using Microsoft.Data.SqlClient;
using ProyectoMetaCapital.Clases;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoMetaCapital.Formularios
{
    public partial class FrmInversiones : Form
    {
        private DataTable _dtMercado    = new DataTable();
        private DataTable _dtPortafolio = new DataTable();
        private int       _idCuenta     = 0;

        public FrmInversiones()
        {
            InitializeComponent();
        }

        // ═══════════════════════════════════════════════════════════
        //  CARGA INICIAL
        // ═══════════════════════════════════════════════════════════
        private void FrmInversiones_Load(object sender, EventArgs e)
        {
            ConfigurarGrillas();
            CargarCuentas();
            CargarMercado();
            CargarPortafolio();
        }

        // ═══════════════════════════════════════════════════════════
        //  CONFIGURACIÓN VISUAL DE GRILLAS
        // ═══════════════════════════════════════════════════════════
        private void ConfigurarGrillas()
        {
            // ── Mercado ────────────────────────────────────────────
            _dtMercado.Columns.Add("IdMercado",    typeof(int));
            _dtMercado.Columns.Add("Activo",       typeof(string));
            _dtMercado.Columns.Add("PrecioActual", typeof(decimal));
            _dtMercado.Columns.Add("Variacion",    typeof(string));

            dgvMercado.DataSource = _dtMercado;
            dgvMercado.Columns["IdMercado"].Visible    = false;
            dgvMercado.Columns["Activo"].HeaderText    = "Activo";
            dgvMercado.Columns["PrecioActual"].HeaderText = "Precio actual";
            dgvMercado.Columns["PrecioActual"].DefaultCellStyle.Format = "C2";
            dgvMercado.Columns["Variacion"].HeaderText = "Variación";
            dgvMercado.Columns["Activo"].FillWeight      = 35;
            dgvMercado.Columns["PrecioActual"].FillWeight = 30;
            dgvMercado.Columns["Variacion"].FillWeight   = 20;

            var colComprar = new DataGridViewButtonColumn
            {
                Name = "Comprar", HeaderText = "",
                Text = "Comprar", UseColumnTextForButtonValue = true,
                FillWeight = 15, FlatStyle = FlatStyle.Flat
            };
            colComprar.DefaultCellStyle.BackColor = Color.FromArgb(0, 140, 80);
            colComprar.DefaultCellStyle.ForeColor = Color.White;
            dgvMercado.Columns.Add(colComprar);
            EstiloGrilla(dgvMercado);

            // ── Portafolio ─────────────────────────────────────────
            _dtPortafolio.Columns.Add("IdCuenta",    typeof(int));
            _dtPortafolio.Columns.Add("Activo",      typeof(string));
            _dtPortafolio.Columns.Add("Cantidad",    typeof(int));
            _dtPortafolio.Columns.Add("PCompra",     typeof(decimal));
            _dtPortafolio.Columns.Add("PActual",     typeof(decimal));
            _dtPortafolio.Columns.Add("Rendimiento", typeof(string));

            dgvPortafolio.DataSource = _dtPortafolio;
            dgvPortafolio.Columns["IdCuenta"].Visible     = false;
            dgvPortafolio.Columns["Activo"].HeaderText    = "Activo";
            dgvPortafolio.Columns["Cantidad"].HeaderText  = "Cant.";
            dgvPortafolio.Columns["PCompra"].HeaderText   = "P. Compra";
            dgvPortafolio.Columns["PActual"].HeaderText   = "P. Actual";
            dgvPortafolio.Columns["Rendimiento"].HeaderText = "Rendimiento";
            dgvPortafolio.Columns["PCompra"].DefaultCellStyle.Format = "C2";
            dgvPortafolio.Columns["PActual"].DefaultCellStyle.Format = "C2";
            dgvPortafolio.Columns["Activo"].FillWeight      = 30;
            dgvPortafolio.Columns["Cantidad"].FillWeight    = 10;
            dgvPortafolio.Columns["PCompra"].FillWeight     = 20;
            dgvPortafolio.Columns["PActual"].FillWeight     = 20;
            dgvPortafolio.Columns["Rendimiento"].FillWeight = 20;

            var colVender = new DataGridViewButtonColumn
            {
                Name = "Vender", HeaderText = "",
                Text = "Vender", UseColumnTextForButtonValue = true,
                FillWeight = 15, FlatStyle = FlatStyle.Flat
            };
            colVender.DefaultCellStyle.BackColor = Color.FromArgb(160, 40, 40);
            colVender.DefaultCellStyle.ForeColor = Color.White;
            dgvPortafolio.Columns.Add(colVender);
            EstiloGrilla(dgvPortafolio);
        }

        private void EstiloGrilla(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 40, 70);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(180, 210, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(13, 27, 46);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(27, 58, 107);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(16, 32, 52);
            dgv.GridColor    = Color.FromArgb(30, 50, 80);
            dgv.RowTemplate.Height = 32;
        }

        // ═══════════════════════════════════════════════════════════
        //  CARGAR CUENTAS DE INVERSIÓN DEL USUARIO LOGUEADO
        // ═══════════════════════════════════════════════════════════
        private void CargarCuentas()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                // Buscar cuentas de tipo Inversión (IdTipo cuyo Codigo = 'INV')
                // vinculadas al cliente cuyo Email coincide con el usuario logueado
                var cmd = new SqlCommand(
                    @"SELECT c.IdCuenta,
                             c.NumeroCuenta + ' — ' + cl.Nombres + ' ' + cl.Apellidos AS Descripcion,
                             c.Saldo
                      FROM   Cuentas c
                      INNER JOIN Clientes cl ON c.IdCliente = cl.IdCliente
                      INNER JOIN TiposCuenta tc ON c.IdTipo = tc.IdTipo
                      WHERE  tc.Codigo = 'INV'
                        AND  c.Activa  = 1
                      ORDER BY c.NumeroCuenta", conn);

                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                cmbCuenta.DisplayMember = "Descripcion";
                cmbCuenta.ValueMember   = "IdCuenta";
                cmbCuenta.DataSource    = dt;

                if (dt.Rows.Count > 0)
                {
                    _idCuenta     = Convert.ToInt32(dt.Rows[0]["IdCuenta"]);
                    lblSaldo.Text = "$" + Convert.ToDecimal(dt.Rows[0]["Saldo"]).ToString("N2");
                }
                else
                {
                    lblSaldo.Text = "$0.00";
                    lblEstado.Text = "⚠ No hay cuentas de inversión disponibles.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuentas:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  CARGAR MERCADO (tabla Mercados de la BD)
        // ═══════════════════════════════════════════════════════════
        private void CargarMercado()
        {
            _dtMercado.Rows.Clear();
            lblEstado.Text = "⟳ Cargando mercado...";

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var cmd = new SqlCommand(
                    @"SELECT m.IdMercado,
                             m.NombreActivo,
                             m.PrecioActual,
                             ISNULL(h.TasaVariacion, 0) AS Variacion
                      FROM   Mercados m
                      LEFT JOIN (
                          SELECT IdMercado, TasaVariacion
                          FROM   HistorialMercado
                          WHERE  IdHistorial IN (
                              SELECT MAX(IdHistorial) FROM HistorialMercado GROUP BY IdMercado)
                      ) h ON m.IdMercado = h.IdMercado
                      WHERE  m.Activo = 1
                      ORDER  BY m.NombreActivo", conn);

                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    decimal var_ = Convert.ToDecimal(rd["Variacion"]);
                    string varTxt = var_ >= 0
                        ? $"▲ +{var_:F2}%"
                        : $"▼ {var_:F2}%";

                    _dtMercado.Rows.Add(
                        rd["IdMercado"],
                        rd["NombreActivo"].ToString(),
                        Convert.ToDecimal(rd["PrecioActual"]),
                        varTxt);

                    int fila = _dtMercado.Rows.Count - 1;
                    dgvMercado.Rows[fila].Cells["Variacion"].Style.ForeColor =
                        var_ >= 0 ? Color.FromArgb(0, 200, 100) : Color.FromArgb(220, 60, 60);
                }

                lblEstado.Text = $"✔ Actualizado {DateTime.Now:HH:mm:ss}";

                if (_dtMercado.Rows.Count == 0)
                    lblEstado.Text = "⚠ No hay activos en el mercado. Agrega registros en la tabla Mercados.";
            }
            catch (Exception ex)
            {
                lblEstado.Text = "✖ Error al cargar mercado";
                MessageBox.Show("Error al cargar mercado:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  CARGAR PORTAFOLIO (cuenta seleccionada → CantidadActivos
        //  + precio promedio desde Transacciones de compra)
        // ═══════════════════════════════════════════════════════════
        private void CargarPortafolio()
        {
            _dtPortafolio.Rows.Clear();
            if (_idCuenta == 0) return;

            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();

                // Leer la cuenta de inversión: mercado vinculado, cantidad, saldo
                using var cmdC = new SqlCommand(
                    @"SELECT c.Saldo, c.CantidadActivos, c.IdMercado,
                             m.NombreActivo, m.PrecioActual, m.PrecioInicial
                      FROM   Cuentas c
                      LEFT JOIN Mercados m ON c.IdMercado = m.IdMercado
                      WHERE  c.IdCuenta = @Id", conn);
                cmdC.Parameters.AddWithValue("@Id", _idCuenta);

                using var rd = cmdC.ExecuteReader();
                if (rd.Read())
                {
                    decimal saldo    = Convert.ToDecimal(rd["Saldo"]);
                    int     cantidad = rd["CantidadActivos"] == DBNull.Value
                                       ? 0 : Convert.ToInt32(rd["CantidadActivos"]);
                    lblSaldo.Text = "$" + saldo.ToString("N2");

                    if (rd["IdMercado"] != DBNull.Value && cantidad > 0)
                    {
                        string  activo   = rd["NombreActivo"].ToString();
                        decimal pActual  = Convert.ToDecimal(rd["PrecioActual"]);
                        decimal pInicial = Convert.ToDecimal(rd["PrecioInicial"]);
                        decimal rend     = (pActual - pInicial) * cantidad;
                        string  rendTxt  = rend >= 0
                            ? $"▲ +${rend:N2}"
                            : $"▼ -${Math.Abs(rend):N2}";

                        _dtPortafolio.Rows.Add(_idCuenta, activo, cantidad, pInicial, pActual, rendTxt);

                        int fila = _dtPortafolio.Rows.Count - 1;
                        dgvPortafolio.Rows[fila].Cells["Rendimiento"].Style.ForeColor =
                            rend >= 0 ? Color.FromArgb(0, 200, 100) : Color.FromArgb(220, 60, 60);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar portafolio:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  COMPRAR
        // ═══════════════════════════════════════════════════════════
        private void dgvMercado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMercado.Columns[e.ColumnIndex].Name != "Comprar") return;

            if (_idCuenta == 0)
            {
                MessageBox.Show("Seleccione una cuenta de inversión antes de comprar.",
                    "Sin cuenta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int     idMercado = Convert.ToInt32(_dtMercado.Rows[e.RowIndex]["IdMercado"]);
            string  activo    = _dtMercado.Rows[e.RowIndex]["Activo"].ToString();
            decimal precio    = Convert.ToDecimal(_dtMercado.Rows[e.RowIndex]["PrecioActual"]);

            if (precio <= 0)
            {
                MessageBox.Show("El precio de este activo no está disponible.",
                    "Precio no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Activo: {activo}\nPrecio unitario: ${precio:N2}\n\n¿Cuántas unidades desea comprar?",
                "Comprar activo", "1");

            if (!int.TryParse(input, out int cantidad) || cantidad <= 0) return;

            decimal total  = precio * cantidad;
            decimal saldo  = ObtenerSaldo();

            if (total > saldo)
            {
                MessageBox.Show($"Saldo insuficiente.\n\nDisponible: ${saldo:N2}\nCosto total: ${total:N2}",
                    "Saldo insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"Comprar {cantidad} unidades de {activo}\n" +
                $"Precio unitario: ${precio:N2}\n" +
                $"Total a descontar: ${total:N2}\n\n¿Confirmar?",
                "Confirmar compra", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            EjecutarCompra(idMercado, activo, cantidad, precio, total);
        }

        // ═══════════════════════════════════════════════════════════
        //  VENDER
        // ═══════════════════════════════════════════════════════════
        private void dgvPortafolio_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvPortafolio.Columns[e.ColumnIndex].Name != "Vender") return;

            string  activo   = _dtPortafolio.Rows[e.RowIndex]["Activo"].ToString();
            int     cantidad = Convert.ToInt32(_dtPortafolio.Rows[e.RowIndex]["Cantidad"]);
            decimal pActual  = Convert.ToDecimal(_dtPortafolio.Rows[e.RowIndex]["PActual"]);
            decimal total    = pActual * cantidad;

            if (MessageBox.Show(
                $"Vender {cantidad} unidades de {activo}\n" +
                $"Precio actual: ${pActual:N2}\n" +
                $"Total a recibir: ${total:N2}\n\n¿Confirmar?",
                "Confirmar venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            EjecutarVenta(activo, cantidad, pActual, total);
        }

        // ═══════════════════════════════════════════════════════════
        //  LÓGICA COMPRA: descuenta saldo, aumenta CantidadActivos,
        //  vincula IdMercado, registra transacción
        // ═══════════════════════════════════════════════════════════
        private void EjecutarCompra(int idMercado, string activo, int cantidad, decimal precio, decimal total)
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var tx = conn.BeginTransaction();

                decimal saldoAntes = ObtenerSaldo(conn, tx);

                // Descontar saldo
                Sql(conn, tx,
                    "UPDATE Cuentas SET Saldo=Saldo-@T, IdMercado=@IM, CantidadActivos=ISNULL(CantidadActivos,0)+@C WHERE IdCuenta=@Id",
                    ("@T", total), ("@IM", idMercado), ("@C", cantidad), ("@Id", _idCuenta));

                decimal saldoDespues = saldoAntes - total;

                // Buscar IdTipoTx de compra de activos (Signo '-')
                int idTipoTx = ObtenerIdTipoTx(conn, tx, "-");

                // Registrar transacción
                Sql(conn, tx,
                    @"INSERT INTO Transacciones(IdCuenta,IdTipoTx,Monto,SaldoAntes,SaldoDespues,Concepto,Fecha)
                      VALUES(@Id,@T,@M,@SA,@SD,@C,GETDATE())",
                    ("@Id", _idCuenta), ("@T", idTipoTx), ("@M", total),
                    ("@SA", saldoAntes), ("@SD", saldoDespues),
                    ("@C", $"Compra {cantidad} und. {activo} @ ${precio:N2}"));

                tx.Commit();

                MessageBox.Show($"✔ Compra de {cantidad} und. de {activo} registrada.\n" +
                                $"Total descontado: ${total:N2}\n" +
                                $"Saldo disponible: ${saldoDespues:N2}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCuentas();
                CargarPortafolio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar compra:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  LÓGICA VENTA: acredita saldo, resetea CantidadActivos
        // ═══════════════════════════════════════════════════════════
        private void EjecutarVenta(string activo, int cantidad, decimal precio, decimal total)
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var tx = conn.BeginTransaction();

                decimal saldoAntes = ObtenerSaldo(conn, tx);

                Sql(conn, tx,
                    @"UPDATE Cuentas
                      SET Saldo = Saldo + @T,
                          CantidadActivos = CASE WHEN ISNULL(CantidadActivos,0)-@C <= 0
                                                 THEN 0 ELSE CantidadActivos-@C END,
                          IdMercado = CASE WHEN ISNULL(CantidadActivos,0)-@C <= 0
                                          THEN NULL ELSE IdMercado END
                      WHERE IdCuenta=@Id",
                    ("@T", total), ("@C", cantidad), ("@Id", _idCuenta));

                decimal saldoDespues = saldoAntes + total;
                int idTipoTx = ObtenerIdTipoTx(conn, tx, "+");

                Sql(conn, tx,
                    @"INSERT INTO Transacciones(IdCuenta,IdTipoTx,Monto,SaldoAntes,SaldoDespues,Concepto,Fecha)
                      VALUES(@Id,@T,@M,@SA,@SD,@C,GETDATE())",
                    ("@Id", _idCuenta), ("@T", idTipoTx), ("@M", total),
                    ("@SA", saldoAntes), ("@SD", saldoDespues),
                    ("@C", $"Venta {cantidad} und. {activo} @ ${precio:N2}"));

                tx.Commit();

                MessageBox.Show($"✔ Venta de {cantidad} und. de {activo} registrada.\n" +
                                $"Total acreditado: ${total:N2}\n" +
                                $"Nuevo saldo: ${saldoDespues:N2}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCuentas();
                CargarPortafolio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar venta:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ────────────────────────────────────────────────
        private decimal ObtenerSaldo()
        {
            try
            {
                using var conn = ConexionDB.ObtenerConexion();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT Saldo FROM Cuentas WHERE IdCuenta=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", _idCuenta);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch { return 0; }
        }

        private decimal ObtenerSaldo(SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(
                "SELECT Saldo FROM Cuentas WHERE IdCuenta=@Id", conn, tx);
            cmd.Parameters.AddWithValue("@Id", _idCuenta);
            var r = cmd.ExecuteScalar();
            return r == null || r == DBNull.Value ? 0 : Convert.ToDecimal(r);
        }

        // Obtiene el primer IdTipoTx con el signo indicado ('+' o '-')
        private int ObtenerIdTipoTx(SqlConnection conn, SqlTransaction tx, string signo)
        {
            using var cmd = new SqlCommand(
                "SELECT TOP 1 IdTipoTx FROM TiposTransaccion WHERE Signo=@S", conn, tx);
            cmd.Parameters.AddWithValue("@S", signo);
            var r = cmd.ExecuteScalar();
            return r == null || r == DBNull.Value ? 1 : Convert.ToInt32(r);
        }

        private static void Sql(SqlConnection conn, SqlTransaction tx,
            string sql, params (string, object)[] pars)
        {
            using var cmd = new SqlCommand(sql, conn, tx);
            foreach (var (n, v) in pars) cmd.Parameters.AddWithValue(n, v);
            cmd.ExecuteNonQuery();
        }

        // ── Eventos de controles ───────────────────────────────────
        private void cmbCuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCuenta.SelectedValue == null) return;
            _idCuenta = Convert.ToInt32(cmbCuenta.SelectedValue);

            // Actualizar saldo
            if (cmbCuenta.DataSource is DataTable dt && cmbCuenta.SelectedIndex >= 0)
            {
                var row = ((DataRowView)cmbCuenta.SelectedItem)?.Row;
                if (row != null)
                    lblSaldo.Text = "$" + Convert.ToDecimal(row["Saldo"]).ToString("N2");
            }
            CargarPortafolio();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarMercado();
            CargarPortafolio();
        }

        private void pnlCuenta_Paint(object sender, PaintEventArgs e) { }
        private void pnlTitulo_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
