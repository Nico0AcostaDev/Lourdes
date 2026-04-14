using Lourdes.Models;
using System.Data;
using System.Globalization;
using System.Text;

namespace Lourdes
{
    public partial class DeudasForm : Form
    {
        private readonly LourdesContext _dbcontext;
        private DataTable dtDeuda = new DataTable();
        private DataTable dtDeudaDetalle = new DataTable();
        private DataTable dtPagos = new DataTable();
        private List<sp_obtener_deudaResult> deudas;
        private int idDeuda;
        Color lightGreen = Color.FromArgb(144, 238, 144);
        public DeudasForm(LourdesContext dbcontext)
        {
            InitializeComponent();
            _dbcontext = dbcontext;

            dtDeuda.Columns.Add("Id_Deuda", typeof(int));
            dtDeuda.Columns.Add("Fecha", typeof(string));
            dtDeuda.Columns.Add("Nombre", typeof(string));
            dtDeuda.Columns.Add("Apellido", typeof(string));
            dtDeuda.Columns.Add("Total", typeof(decimal));
            dtDeuda.Columns.Add("Estado deuda", typeof(string));

            dtDeudaDetalle.Columns.Add("IdDetalle", typeof(int));
            dtDeudaDetalle.Columns.Add("Nombre Producto", typeof(string));
            dtDeudaDetalle.Columns.Add("Cantidad", typeof(int));
            dtDeudaDetalle.Columns.Add("Kilos", typeof(decimal));
            dtDeudaDetalle.Columns.Add("Precio Unitario", typeof(decimal));
            dtDeudaDetalle.Columns.Add("Fecha", typeof(string));

            dtPagos.Columns.Add("Id Pagos", typeof(int));
            dtPagos.Columns.Add("Fecha Pago", typeof(DateTime));
            dtPagos.Columns.Add("Monto Pagado", typeof(decimal));
            dtPagos.Columns.Add("Observaciones", typeof(string));

            dgvPagos.DataSource = dtPagos;
            dgvDeuda.DataSource = dtDeuda;
            dgvDetalle.DataSource = dtDeudaDetalle;
            AgregarBotonEliminarPago();
            AgregarBotonDevolucion();
            ajustesFormatoDiseñoDgv();
            button4.Enabled = false;
            txtObservaciones.Enabled = false;
            textBoxPago.Enabled = false;
        }

        private void AgregarBotonDevolucion()
        {
            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.Name = "EliminarProducto";
            btnEliminar.HeaderText = "Acción";
            btnEliminar.Text = "Devolver";
            btnEliminar.UseColumnTextForButtonValue = true;

            dgvDetalle.Columns.Add(btnEliminar);
        }
        private void AgregarBotonEliminarPago()
        {
            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.Name = "EliminarPago";
            btnEliminar.HeaderText = "Acción";
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseColumnTextForButtonValue = true;

            dgvPagos.Columns.Add(btnEliminar);
        }
        private void ajustesFormatoDiseñoDgv()
        {
            dgvDeuda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeuda.AllowUserToAddRows = false;
            dgvDeuda.MultiSelect = false;
            dgvDeuda.Columns[0].Visible = false;
            dgvPagos.Columns[0].Visible = false;
            dgvDetalle.Columns["IdDetalle"].Visible = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.MultiSelect = false;

            dgvDetalle.ReadOnly = true;
            dgvDeuda.ReadOnly = true;
            dgvDetalle.ReadOnly = true;

            dgvDetalle.AllowUserToResizeColumns = true;
            dgvDeuda.AllowUserToResizeColumns = true;
            dgvPagos.AllowUserToResizeColumns = true;

            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeuda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.MultiSelect = false;

            dgvDetalle.AllowUserToOrderColumns = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDeuda.AllowUserToOrderColumns = false;
            dgvDeuda.AllowUserToResizeRows = false;
            dgvPagos.AllowUserToOrderColumns = false;
            dgvPagos.AllowUserToResizeRows = false;
        }
        private void DeudasParcialesForm_Load(object sender, EventArgs e)
        {
            CargarGridAndCombo();
        }
        private async void CargarGridAndCombo()
        {
            deudas = await _dbcontext.Procedures.sp_obtener_deudaAsync();

            foreach (var de in deudas.OrderByDescending(x => x.fecha_deuda))
            {
                string estadoDeuda = de.saldada.Value ? "Cancelada" : "Activa";

                string mes = de.fecha_deuda.ToString("MMMM", new System.Globalization.CultureInfo("es-ES"));
                mes = char.ToUpper(mes[0]) + mes.Substring(1);
                dtDeuda.Rows.Add(de.id_deuda, mes, de.nombre, de.apellido, de.total, estadoDeuda);
            }

            foreach (DataGridViewRow row in dgvDeuda.Rows)
            {
                if (row.Cells["Estado deuda"].Value.ToString() == "Cancelada")
                {
                    row.DefaultCellStyle.BackColor = lightGreen;
                }
            }
        }
        private async void button1_Click(object sender, EventArgs e)
        { 
            foreach (DataGridViewRow row1 in dgvDeuda.Rows)
            {
                if (row1.Cells["Estado deuda"].Value.ToString() == "Cancelada")
                {
                    row1.DefaultCellStyle.BackColor = lightGreen;
                }
            }

            decimal montoAcumulado = 0m;
            dtDeudaDetalle.Clear();
            dtPagos.Clear();
            DataGridViewRow row = dgvDeuda.SelectedRows[0];

            int idDeuda = Convert.ToInt32(row.Cells["Id_Deuda"].Value);
            var detalle = await _dbcontext.Procedures.sp_obtener_detalle_deudaAsync(idDeuda);

            foreach (var item in detalle)
            {
                if (item.nombre_producto != null)
                {
                    dtDeudaDetalle.Rows.Add(
                        item.id_deuda_producto,
                        item.nombre_producto,
                        item.cantidad,
                        item.kilos,
                        item.monto_producto,
                        item.fecha_compra
                    );
                }

                if (item.id_parciales != null)
                {
                    dtPagos.Rows.Add(item.id_parciales, item.fecha_pago, item.monto_pagado, item.observaciones);
                    montoAcumulado += item.monto_pagado.Value;

                }
            }

            lblFaltante.Text = montoAcumulado.ToString();
            decimal total = Convert.ToDecimal(row.Cells["Total"].Value);
            decimal resultado = total - montoAcumulado;
            lblLiquidar.Text = resultado.ToString();
            label4.Text = row.Cells["Total"].Value.ToString();
            label7.Text = row.Cells["Nombre"].Value.ToString() + " " + row.Cells["Apellido"].Value.ToString();
            string deuda_estado = row.Cells["Estado deuda"].Value.ToString();

            if (deuda_estado == "Activa")
            {
                textBoxPago.Enabled = true;
                button3.Enabled = true;
                txtObservaciones.Enabled = true;
                dgvDetalle.Columns["EliminarProducto"].Visible = true;
            }
            else
            {
                dgvDetalle.Columns["EliminarProducto"].Visible = false;
                textBoxPago.Enabled = false;
                txtObservaciones.Enabled = false;
                button3.Enabled = false;
            }
            ActualizarEstadoBotonWhatsapp();
        }
        private async void button3_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvDeuda.SelectedRows[0];

            idDeuda = Convert.ToInt32(row.Cells["Id_Deuda"].Value);

            decimal pago = decimal.Parse(
                                            textBoxPago.Text,
                                            NumberStyles.Number,
                                            new CultureInfo("es-AR")
                                        );

            if (pago == 0m)
            {
                MessageBox.Show("Por favor, ingresar montos mayores a 0", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //agregar el campo de observaciones aca
            string observaciones = txtObservaciones.Text;

            OutputParameter<int?> pagoEjecutado = new OutputParameter<int?>();
            await _dbcontext.Procedures.sp_insertar_pagoAsync(idDeuda, pago, observaciones, pagoEjecutado);

            if (pagoEjecutado.Value == 1)
            {
                MessageBox.Show($"Se abono {pago} sobre la deuda correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (pagoEjecutado.Value == 0)
            {
                MessageBox.Show($"No se pudo efectuar el pago, posiblemente el monto a abonar sea mayor a la deuda", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LimpiarVista();
            await RecargarGrillaAsync(idDeuda);
        }
        private async Task RecargarGrillaAsync(int idDeuda)
        {
            dtDeuda.Clear();

            deudas = await _dbcontext.Procedures.sp_obtener_deudaAsync();

            foreach (var de in deudas.OrderByDescending(x => x.fecha_deuda))
            {
                string estado = de.saldada.Value ? "Cancelada" : "Activa";
                string mes = CultureInfo
                    .GetCultureInfo("es-ES")
                    .DateTimeFormat
                    .GetMonthName(de.fecha_deuda.Month);

                mes = char.ToUpper(mes[0]) + mes[1..];

                dtDeuda.Rows.Add(
                    de.id_deuda,
                    mes,
                    de.nombre,
                    de.apellido,
                    de.total,
                    estado
                );
            }

            foreach (DataGridViewRow row in dgvDeuda.Rows)
            {
                if (Convert.ToInt32(row.Cells["Id_Deuda"].Value) == idDeuda)
                    row.Selected = true;

                if (row.Cells["Estado deuda"].Value.ToString() == "Cancelada")
                    row.DefaultCellStyle.BackColor = lightGreen;
            }
        }
        private void LimpiarVista()
        {
            dtDeudaDetalle.Clear();
            dtPagos.Clear();

            lblFaltante.Text = "";
            lblLiquidar.Text = "";
            label4.Text = "";
            label7.Text = "";

            textBoxPago.Text = "";
            txtObservaciones.Text = "";
            textBoxPago.Enabled = false;
            txtObservaciones.Enabled = false;
            button3.Enabled = false;
        }

        private async void dgvPagos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPagos.Columns[e.ColumnIndex].Name != "EliminarPago")
                return;

            DataGridViewRow rowPago = dgvPagos.Rows[e.RowIndex];
            int idPago = Convert.ToInt32(rowPago.Cells["Id Pagos"].Value);

            DialogResult confirm = MessageBox.Show(
                "¿Seguro que desea eliminar este pago?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                OutputParameter<int?> resultado = new OutputParameter<int?>();
                await _dbcontext.Procedures.sp_revertir_pagoAsync(idPago, resultado);

                if (resultado.Value == 1)
                {
                    MessageBox.Show("Pago eliminado correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el pago", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                LimpiarVista();
                await RecargarGrillaAsync(idDeuda);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar pago:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ActualizarEstadoBotonWhatsapp()
        {
            button4.Enabled =
                dgvDeuda.SelectedRows.Count > 0 &&
                (dtDeudaDetalle.Rows.Count > 0 || dtPagos.Rows.Count > 0);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (dgvDeuda.SelectedRows.Count == 0)
                return;

            var row = dgvDeuda.SelectedRows[0];

            string cliente = $"{row.Cells["Nombre"].Value} {row.Cells["Apellido"].Value}";
            string estado = row.Cells["Estado deuda"].Value.ToString();
            decimal total = Convert.ToDecimal(row.Cells["Total"].Value);

            StringBuilder msg = new StringBuilder();

            msg.AppendLine($"🧾 *Detalle de deuda*");
            msg.AppendLine($"👤 Cliente: *{cliente}*");
            msg.AppendLine($"📌 Estado: *{estado}*");
            msg.AppendLine();
            msg.AppendLine($"📦 *Productos:*");

            foreach (DataRow prod in dtDeudaDetalle.Rows)
            {
                string nombre = prod["Nombre Producto"].ToString();
                int cantidad = Convert.ToInt32(prod["Cantidad"]);
                decimal kilos = Convert.ToDecimal(prod["Kilos"]);
                decimal precio = Convert.ToDecimal(prod["Precio Unitario"]);

                msg.AppendLine($"- {nombre} | Cant: {cantidad} | Kg: {kilos} | $ {precio:N2}");
            }

            msg.AppendLine();
            msg.AppendLine($"💰 *Total deuda:* $ {total:N2}");

            if (dtPagos.Rows.Count > 0)
            {
                msg.AppendLine();
                msg.AppendLine($"💳 *Pagos realizados:*");

                decimal acumulado = 0m;

                foreach (DataRow pago in dtPagos.Rows)
                {
                    DateTime fecha = Convert.ToDateTime(pago["Fecha Pago"]);
                    decimal monto = Convert.ToDecimal(pago["Monto Pagado"]);
                    acumulado += monto;

                    msg.AppendLine($"- {fecha:dd/MM/yyyy}: $ {monto:N2}");
                }

                msg.AppendLine();
                msg.AppendLine($"📉 *Total abonado:* $ {acumulado:N2}");
                msg.AppendLine($"📌 *Saldo restante:* $ {(total - acumulado):N2}");
            }

            Clipboard.SetText(msg.ToString());

            MessageBox.Show(
                "El detalle fue copiado al portapapeles.\nPegalo directamente en WhatsApp 📲",
                "WhatsApp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private async void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvDetalle.Columns[e.ColumnIndex].Name != "EliminarProducto")
                return;

            DialogResult confirm = MessageBox.Show(
                "¿Seguro que desea devolver este producto?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                DataGridViewRow row = dgvDetalle.Rows[e.RowIndex];
                int idDetalle = Convert.ToInt32(row.Cells["IdDetalle"].Value);

                await _dbcontext.Procedures.sp_devolver_item_deudaAsync(idDetalle);

                MessageBox.Show("Producto devuelto correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarVista();
                await RecargarGrillaAsync(idDeuda);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al devolver producto:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
