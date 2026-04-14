using Lourdes.Dto;
using Lourdes.Models;
using System.Linq;

namespace Lourdes.Forms
{
    public partial class PosForm : Form
    {
        private readonly LourdesContext  _dbcontext;

        private List<sp_obtener_productos_codigosResult> productList = new();
        private List<Carrito> carrito = new();
        private List<LogEvent> logEventos = new();

        private bool modoEliminar = false;
        private bool modoConsulta = false;
        private bool modoIngresoManual = false;
        private bool modoConfirmarPago = false;

        private string buffer = "";
        private string codigoManual = "";

        public PosForm(LourdesContext  dbcontext)
        {
            InitializeComponent();
            _dbcontext = dbcontext; 

            this.KeyPreview = true;
            this.KeyPress += PosForm_KeyPress;
            this.KeyDown += PosForm_KeyDown;
        }

        private async void PosForm_Load(object sender, EventArgs e)
        {
            dgv_carrito.Font = new Font("Segoe UI", 15, FontStyle.Regular);
            dgv_detalle.Font = new Font("Segoe UI", 15, FontStyle.Regular); 
            dgv_carrito.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv_carrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_carrito.DefaultCellStyle.Padding = new Padding(3);
             
            dgv_detalle.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv_detalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_detalle.DefaultCellStyle.Padding = new Padding(3);


           // dgv_carrito.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgv_detalle.Columns["Hora"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgv_detalle.Columns["Mensaje"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; 

            await CargarDatos();
        }

        // 🔹 CARGA DATOS
        private async Task CargarDatos()
        {
            var clientes = await _dbcontext.Procedures.sp_obtener_clientesAsync();
            var productos = await _dbcontext.Procedures.sp_obtener_productos_codigosAsync();

            productList = productos.ToList();
             
        }

        // 🔹 TECLAS
        private void PosForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.C)
            {
                modoConsulta = true;
                modoEliminar = false;
                modoIngresoManual = false;
                buffer = "";
                AgregarLog("Modo consulta activado");
            }
            else if (e.KeyCode == Keys.Delete)
            {
                modoEliminar = true;
                modoConsulta = false;
                modoIngresoManual = false;
                buffer = "";
                AgregarLog("Modo eliminar activado");
            }
            else if (e.KeyCode == Keys.I)
            {
                modoIngresoManual = true;
                modoConsulta = false;
                modoEliminar = false;
                buffer = "";
                codigoManual = "";
                AgregarLog("Modo manual: ingresar código y ENTER");
            }
            else if (e.KeyCode == Keys.F1)
            {
                if (modoIngresoManual) return;

                if (modoConfirmarPago)
                {
                    decimal total = carrito.Sum(x => x.Total);

                    AgregarLog($"✅ PAGO CONFIRMADO - Total: ${total}");

                    carrito.Clear();
                    RefrescarGrid();

                    modoConfirmarPago = false;
                }
                else
                {
                    if (carrito.Count == 0)
                    {
                        AgregarLog("No hay productos para cobrar");
                        return;
                    }

                    decimal total = carrito.Sum(x => x.Total);

                    modoConfirmarPago = true;

                    AgregarLog($"💰 Total: ${total} (ENTER confirmar / ESC cancelar)");
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (modoConfirmarPago)
                {
                    modoConfirmarPago = false;
                    AgregarLog("❌ Pago cancelado");
                    return;
                }

                CancelarModos();
                AgregarLog("Modo cancelado");
            }
        }

        // 🔹 SCANNER / INPUT
        private void PosForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (modoIngresoManual)
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    if (!string.IsNullOrEmpty(codigoManual))
                    {
                        ProcesarIngresoManual(codigoManual);
                        codigoManual = "";
                        modoIngresoManual = false;
                    }
                }
                else if (char.IsDigit(e.KeyChar))
                {
                    codigoManual += e.KeyChar;
                }
                return;
            }

            if (e.KeyChar == (char)Keys.Enter)
            {
                if (modoConfirmarPago)
                    return;

                if (!string.IsNullOrEmpty(buffer))
                {
                    ProcesarCodigo(buffer);
                    buffer = "";
                }
            }
            else
            {
                if (char.IsDigit(e.KeyChar))
                    buffer += e.KeyChar;
            }
        }

        private void CancelarModos()
        {
            modoConsulta = false;
            modoEliminar = false;
            modoIngresoManual = false;
            buffer = "";
        }

        // 🔹 PROCESAR SCAN
        private void ProcesarCodigo(string codigo)
        {
            var producto = productList.FirstOrDefault(p => p.codigo == codigo);

            if (producto == null)
            {
                AgregarLog("Producto no encontrado");
                return;
            }

            if (modoConsulta)
            {
                AgregarLog($"Precio: {producto.nombre_producto} - ${producto.precio}");
                modoConsulta = false;
                return;
            }

            var item = carrito.FirstOrDefault(x => x.IdProducto == producto.id_producto);

            if (modoEliminar)
            {
                if (item != null)
                {
                    item.Cantidad--;
                    if (item.Cantidad <= 0)
                        carrito.Remove(item);

                    AgregarLog($"Se quitó 1 de {producto.nombre_producto}");
                }
                else
                {
                    AgregarLog("No está en carrito");
                }

                modoEliminar = false;
            }
            else
            {
                if (item != null)
                    item.Cantidad++;
                else
                    carrito.Add(new Carrito()
                    {
                        IdProducto = producto.id_producto,
                        Nombre = producto.nombre_producto,
                        Precio = producto.precio ?? 0,
                        Cantidad = 1
                    });

                AgregarLog($"Agregado: {producto.nombre_producto}");
            }

            RefrescarGrid();
        }

        // 🔹 MANUAL
        private void ProcesarIngresoManual(string codigo)
        {
            var producto = productList.FirstOrDefault(p => p.codigo == codigo);

            if (producto == null)
            {
                AgregarLog("Producto no encontrado (manual)");
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Cantidad para {producto.nombre_producto}",
                "Cantidad",
                "1");

            if (!int.TryParse(input, out int cantidad) || cantidad <= 0)
            {
                AgregarLog("Cantidad inválida");
                return;
            }

            var item = carrito.FirstOrDefault(x => x.IdProducto == producto.id_producto);

            if (item != null)
                item.Cantidad += cantidad;
            else
                carrito.Add(new Carrito()
                {
                    IdProducto = producto.id_producto,
                    Nombre = producto.nombre_producto,
                    Precio = producto.precio ?? 0,
                    Cantidad = cantidad
                });

            AgregarLog($"Manual: {producto.nombre_producto} x{cantidad}");

            RefrescarGrid();
        }

        // 🔹 UI
        private void RefrescarGrid()
        {
            dgv_carrito.DataSource = null;

            dgv_carrito.DataSource = carrito.Select(x => new
            {
                Producto = x.Nombre,
                Cantidad = x.Cantidad,
                PrecioUnitario = x.Precio,
                Total = x.Total
            }).ToList();

            lbl_total.Text = carrito.Sum(x => x.Total).ToString("C");
        } 

        private void AgregarLog(string mensaje)
        {
            Color color = Color.Black; // default
            FontStyle estilo = FontStyle.Bold;

            if (mensaje.StartsWith("Agregado"))
                color = Color.Green;
            else if (mensaje.StartsWith("Se quitó"))
                color = Color.Red;
            else if (mensaje.StartsWith("Manual"))
                color = Color.Blue;
            else if (mensaje.StartsWith("Precio"))
                color = Color.Orange;

            

            logEventos.Insert(0, new LogEvent()
            {
                Hora = DateTime.Now,
                Mensaje = mensaje,
                Color = color,      // agregamos la info de color al log
                Estilo = estilo     // agregamos la info de fuente
            });

            dgv_detalle.DataSource = null;

            dgv_detalle.DataSource = logEventos
                .Select(x => new
                {
                    Hora = x.Hora.ToString("HH:mm:ss").Substring(0, 8), // hora:minutos:segundos
                    Mensaje = x.Mensaje,
                    Color = x.Color,
                    Estilo = x.Estilo
                })
                .ToList();  

            // Aplicamos colores y estilo
            foreach (DataGridViewRow row in dgv_detalle.Rows)
            {
                var logColor = (Color)row.Cells["Color"].Value;
                var logFontStyle = (FontStyle)row.Cells["Estilo"].Value;

                row.Cells["Mensaje"].Style.ForeColor = logColor;
                row.Cells["Mensaje"].Style.Font = new Font(dgv_detalle.Font, logFontStyle);
                row.Cells["Hora"].Style.Font = new Font(dgv_detalle.Font, logFontStyle);
            }

            // Opcional: ocultar las columnas auxiliares
            if (dgv_detalle.Columns.Contains("Color")) dgv_detalle.Columns["Color"].Visible = false;
            if (dgv_detalle.Columns.Contains("Estilo")) dgv_detalle.Columns["Estilo"].Visible = false;
        }
    }
}