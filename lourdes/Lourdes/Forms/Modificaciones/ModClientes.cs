using Lourdes.Models;
using System.Data;

namespace Lourdes.Forms.Modificaciones
{
    public partial class ModClientes : Form
    {
        private readonly LourdesContext _dbcontext;
        private DataTable dtvClientes = new DataTable();
        public ModClientes(LourdesContext dbcontext)
        {
            InitializeComponent();
            _dbcontext = dbcontext;
            disabledTextbox();
            dtvClientes.Columns.Add("ID Cliente", typeof(int));
            dtvClientes.Columns.Add("Nombre", typeof(string));
            dtvClientes.Columns.Add("Apellido", typeof(string));
            dtvClientes.Columns.Add("Teléfono", typeof(string));
            dtvClientes.Columns.Add("Dirección", typeof(string));
            dtvClientes.Columns.Add("Email", typeof(string));
            dtvClientes.Columns.Add("Info Relevante", typeof(string));
            dtvClientes.Columns.Add("Fecha Registro", typeof(DateTime));
            dtvClientes.Columns.Add("Cod Estado", typeof(string));

            dgvClientes.DataSource = dtvClientes;
            ajustesFormatoDiseñoDgv();
        }
        private void ajustesFormatoDiseñoDgv()
        {
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.MultiSelect = false;
            dgvClientes.Columns[0].Visible = false;
            dgvClientes.Columns["Email"].Visible = false;
            dgvClientes.Columns["Cod Estado"].Visible = false;
            dgvClientes.Columns["Fecha Registro"].Visible = false;
            dgvClientes.AllowUserToResizeColumns = true;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToOrderColumns = false;
            dgvClientes.AllowUserToResizeRows = false;
        }
        private void ToggleTextBox(TextBox txt)
        {
            txt.Enabled = !txt.Enabled;
        }

        private void disabledTextbox()
        {
            txtNombre.Enabled = false;
            txtApellido.Enabled = false;
            txtDireccion.Enabled = false;
            txtInfoRelevante.Enabled = false;
            txtMail.Enabled = false;
            txtEstado.Enabled = false;
            txtTelefono.Enabled = false;
        }
        private async void CargarGrid()
        {
            var clientes = await _dbcontext.Procedures.sp_obtener_clientesAsync();

            foreach (var cl in clientes)
            {
                dtvClientes.Rows.Add(
                    cl.id_cliente,
                    cl.nombre,
                    cl.apellido,
                    cl.telefono,
                    cl.direccion,
                    cl.email,
                    cl.info_relevante,
                    cl.fecha_registro,
                    cl.cod_estado
                );
            }
        }

        private void ModClientes_Load(object sender, EventArgs e)
        {
            CargarGrid();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvClientes.Rows[e.RowIndex];

            txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
            txtApellido.Text = row.Cells["Apellido"].Value?.ToString();
            txtTelefono.Text = row.Cells["Teléfono"].Value?.ToString();
            txtInfoRelevante.Text = row.Cells["Info Relevante"].Value?.ToString();
            txtDireccion.Text = row.Cells["Dirección"].Value?.ToString();

            txtMail.Text = row.Cells["Email"].Value?.ToString();
            txtEstado.Text = row.Cells["Cod Estado"].Value?.ToString();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Debe ingresar un apellido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEstado.Text))
            {
                MessageBox.Show("Debe ingresar un estado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string estado = txtEstado.Text.ToUpper();
            if (estado != "A" && estado != "B")
            {
                MessageBox.Show("El estado solo puede ser 'A' (Activo) o 'B' (Baja).",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // -----------------------------
            // Validar selección
            // -----------------------------
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un cliente para editar.",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvClientes.SelectedRows[0];
            int id_cliente = Convert.ToInt32(fila.Cells["ID Cliente"].Value);

            // -----------------------------
            // Valores originales
            // -----------------------------
            string nombreOriginal = fila.Cells["Nombre"].Value?.ToString();
            string apellidoOriginal = fila.Cells["Apellido"].Value?.ToString();
            string telefonoOriginal = fila.Cells["Teléfono"].Value?.ToString();
            string direccionOriginal = fila.Cells["Dirección"].Value?.ToString();
            string emailOriginal = fila.Cells["Email"].Value?.ToString();
            string infoOriginal = fila.Cells["Info Relevante"].Value?.ToString();
            string estadoOriginal = fila.Cells["Cod Estado"].Value?.ToString();

            // -----------------------------
            // Parámetros (solo si cambió)
            // -----------------------------
            string nombreParam = txtNombre.Text != nombreOriginal ? txtNombre.Text : null;
            string apellidoParam = txtApellido.Text != apellidoOriginal ? txtApellido.Text : null;
            string telefonoParam = txtTelefono.Text != telefonoOriginal ? txtTelefono.Text : null;
            string direccionParam = txtDireccion.Text != direccionOriginal ? txtDireccion.Text : null;
            string emailParam = txtMail.Text != emailOriginal ? txtMail.Text : null;
            string infoParam = txtInfoRelevante.Text != infoOriginal ? txtInfoRelevante.Text : null;
            string estadoParam = estado != estadoOriginal ? estado : null;

            try
            {
                await _dbcontext.Procedures.sp_editar_clienteAsync(
                    id_cliente,
                    nombreParam,
                    apellidoParam,
                    telefonoParam,
                    direccionParam,
                    emailParam,
                    infoParam,
                    estadoParam
                );

                MessageBox.Show("Cliente actualizado correctamente.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refrescar grilla
                dtvClientes.Clear();
                CargarGrid();
                disabledTextbox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al actualizar el cliente:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNombreHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtNombre);
        }

        private void btnApellidoHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtApellido);
        }

        private void btnTelefonoHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtTelefono);
        }

        private void btnInfoHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtInfoRelevante);
        }

        private void btnEmailHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtMail);
        }

        private void btnDireccionHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtDireccion);
        }

        private void btnEstadoHide_Click(object sender, EventArgs e)
        {
            ToggleTextBox(txtEstado);
        }

        private void txtboxBuscarCliente_TextChanged(object sender, EventArgs e)
        {
            string texto = txtboxBuscarCliente.Text.Trim().Replace("'", "''");

            DataView dv = dtvClientes.DefaultView;

            if (string.IsNullOrEmpty(texto))
            {
                dv.RowFilter = "";
            }
            else
            {
                dv.RowFilter = $"[Nombre] LIKE '%{texto}%'";
            }
        }
    }
}
