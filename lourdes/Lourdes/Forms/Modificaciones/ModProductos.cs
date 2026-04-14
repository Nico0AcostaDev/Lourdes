using Lourdes.Forms;
using Lourdes.Models;
using System.Data;
using System.Text;

namespace Lourdes
{
    public partial class ModProductos : Form
    {
        private readonly LourdesContext  _dbcontext;
        private DataTable dtvProductos = new DataTable();

        public ModProductos(LourdesContext  dbcontext)
        {
            InitializeComponent();
            _dbcontext = dbcontext;

            disabledTextbox();

            dtvProductos.Columns.Add("ID Producto", typeof(int));
            dtvProductos.Columns.Add("Nombre Producto", typeof(string));
            dtvProductos.Columns.Add("Cantidad", typeof(decimal));
            dtvProductos.Columns.Add("Precio Unitario", typeof(decimal));
            dtvProductos.Columns.Add("Fecha Actualización", typeof(DateTime));
            dtvProductos.Columns.Add("Estado", typeof(string));

            dgvProductos.DataSource = dtvProductos;
            ajustesFormatoDiseñoDgv();
        }

        private void disabledTextbox()
        {
            descripcionTxt.Enabled = false;
            cantidadTxt.Enabled = false;
            precioTxt.Enabled = false;
            estadoTxt.Enabled = false;
        }

        private void ajustesFormatoDiseñoDgv()
        {
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.MultiSelect = false;
            dgvProductos.Columns[0].Visible = false;
            dgvProductos.AllowUserToResizeColumns = true;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToOrderColumns = false;
            dgvProductos.AllowUserToResizeRows = false;
        }

        private async void CargarGridAndCombo()
        {
            var stockProductos = await _dbcontext.Procedures.sp_obtener_stock_con_precioAsync();

            foreach (var sp in stockProductos)
            {
                dtvProductos.Rows.Add(sp.id_producto, sp.nombre_producto, sp.cantidad, sp.precio, sp.fecha_actualizacion, sp.cod_estado);
            }
        }

        private void ModificacionesForm_Load(object sender, EventArgs e)
        {
            CargarGridAndCombo();
        }

        private void btnDescripcionHide_Click(object sender, EventArgs e)
        {
            descripcionTxt.Enabled = !descripcionTxt.Enabled;
        }

        private void btnCantidadHide_Click(object sender, EventArgs e)
        {
            cantidadTxt.Enabled = !cantidadTxt.Enabled;
        }

        private void btnEstadoHide_Click(object sender, EventArgs e)
        {
            estadoTxt.Enabled = !estadoTxt.Enabled;
        }

        private void btnPrecioHide_Click(object sender, EventArgs e)
        {
            precioTxt.Enabled = !precioTxt.Enabled;
        }

        private async void AceptarBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(descripcionTxt.Text))
            {
                MessageBox.Show("Debe ingresar una descripción.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(cantidadTxt.Text))
            {
                MessageBox.Show("Debe ingresar una cantidad.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(precioTxt.Text))
            {
                MessageBox.Show("Debe ingresar un precio.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(estadoTxt.Text))
            {
                MessageBox.Show("Debe ingresar un estado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(cantidadTxt.Text, out decimal cantidad))
            {
                MessageBox.Show("Cantidad debe ser un valor numérico.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string estado = estadoTxt.Text.ToUpper();
            if (estado != "A" && estado != "B")
            {
                MessageBox.Show("Estado solo puede ser 'A' o 'B'.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un producto para editar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow filaSeleccionada = dgvProductos.SelectedRows[0];
            int id_producto = Convert.ToInt32(filaSeleccionada.Cells["ID Producto"].Value);

            string descripcionOriginal = filaSeleccionada.Cells["Nombre Producto"].Value?.ToString();
            decimal cantidadOriginal = Convert.ToDecimal(filaSeleccionada.Cells["Cantidad"].Value);
            decimal precioOriginal = Convert.ToDecimal(filaSeleccionada.Cells["Precio Unitario"].Value);
            string estadoOriginal = filaSeleccionada.Cells["Estado"].Value?.ToString();

            string descripcionParam = descripcionTxt.Text != descripcionOriginal ? descripcionTxt.Text : null;
            decimal? cantidadParam = cantidad != cantidadOriginal ? cantidad : (decimal?)null;
            decimal? precioParam = Convert.ToDecimal(precioTxt.Text) != precioOriginal ? Convert.ToDecimal(precioTxt.Text) : (decimal?)null;
            string estadoParam = estado != estadoOriginal ? estado : null;

            try
            {
                await _dbcontext.Procedures.sp_editar_productoAsync(
                    id_producto,
                    descripcionParam,
                    cantidadParam,
                    precioParam,
                    estadoParam
                );

                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dtvProductos.Clear();
                CargarGridAndCombo();
                disabledTextbox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al actualizar el producto:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProductos.Rows[e.RowIndex];

            descripcionTxt.Text = row.Cells["Nombre Producto"].Value?.ToString();
            cantidadTxt.Text = row.Cells["Cantidad"].Value?.ToString();

            precioTxt.Text = Convert.ToDecimal(
                row.Cells["Precio Unitario"].Value
            ).ToString("0.00");

            lblUltActualizacion.Text = Convert.ToDateTime(
                row.Cells["Fecha Actualización"].Value
            ).ToString("dd/MM/yyyy HH:mm");

            estadoTxt.Text = row.Cells["Estado"].Value?.ToString();
        }

        private void txtboxBuscarProducto_TextChanged_1(object sender, EventArgs e)
        {
            string texto = txtboxBuscarProducto.Text.Trim().Replace("'", "''");

            DataView dv = dtvProductos.DefaultView;

            if (string.IsNullOrEmpty(texto))
            {
                dv.RowFilter = "";
            }
            else
            {
                dv.RowFilter = $"[Nombre Producto] LIKE '%{texto}%'";
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var stockProductos = await _dbcontext.Procedures.sp_obtener_stock_con_precioAsync();

            if (stockProductos == null || stockProductos.Count == 0)
                return;

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("```");
            sb.AppendLine("Producto                             Stock   Estado");
            sb.AppendLine("---------------------------------------------------");

            foreach (var item in stockProductos.Where(x => x.tipo == "P"))
            {
                int cant = item.cantidad ?? 0;
                string stock = cant.ToString().PadLeft(5);

                string estado;
                if (cant == 0)
                {
                    stock = "❌ Sin stock";
                }
                if (item.cod_estado == "B")
                    estado = "Inactivo";
                else
                    estado = "Activo";

                sb.AppendLine(
           $"{item.nombre_producto.PadRight(35)} " +
           $"{stock}   " +
           $"{estado}"
       );
            }

            sb.AppendLine("```");

            Clipboard.SetText(sb.ToString());
            MessageBox.Show(
            "El stock se copió correctamente al portapapeles",
            "Copiado",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }
    }
}
