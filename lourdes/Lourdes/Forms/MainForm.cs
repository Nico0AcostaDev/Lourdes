
using Lourdes.Forms;
using Lourdes.Forms.Altas;
using Lourdes.Forms.Modificaciones;
using Lourdes.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore; 
using System.Globalization;

namespace Lourdes
{
    public partial class MainForm : Form
    {
        private readonly LourdesContext  _dbcontext;
        public MainForm(LourdesContext  dbcontext)
        {
            InitializeComponent();
            _dbcontext = dbcontext;
        }

        private void generarVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VentaForm frmVenta = new VentaForm(_dbcontext);
            frmVenta.ShowDialog();
            this.Show();
        }

        private void deudasParcialesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DeudasForm deudasParciales = new DeudasForm(_dbcontext);
            deudasParciales.ShowDialog();
            this.Show();
        }
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ModProductos modifForm = new ModProductos(_dbcontext);
            modifForm.ShowDialog();
            this.Show();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AltProductos Productos = new AltProductos(_dbcontext);
            Productos.ShowDialog();
            this.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AltClientes clientesForm = new AltClientes(_dbcontext);
            clientesForm.ShowDialog();
            this.Show();
        }

        private void Backupbtn_Click(object sender, EventArgs e)
        {
            try
            {
                string backupFolder = @"C:\BackupsSQL";

                if (!Directory.Exists(backupFolder))
                    Directory.CreateDirectory(backupFolder);

                string backupFile = Path.Combine(
                    backupFolder,
                    $"Lourdes_{DateTime.Now:yyyyMMdd_HHmmss}.bak"
                );

                string connectionString = _dbcontext.Database.GetDbConnection().ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string databaseName = connection.Database;

                    string query = $@"
            BACKUP DATABASE [{databaseName}]
            TO DISK = '{backupFile}'
            WITH INIT
        ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    $"Backup creado exitosamente:\n\n{backupFile}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Backup Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }

        private void modificarProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ModProductos modifForm = new ModProductos(_dbcontext);
            modifForm.ShowDialog();
            this.Show();
        }

        private void clientesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ModClientes modifCli = new ModClientes(_dbcontext);
            modifCli.ShowDialog();
            this.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            timerFechaHora.Start();
        }

        private void timerFechaHora_Tick(object sender, EventArgs e)
        {
            lblFechaHora.Text = DateTime.Now
        .ToString("dddd d 'de' MMMM HH:mm:ss", new CultureInfo("es-ES"));
        }

        private void pOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PosForm posForm = new PosForm(_dbcontext);
            posForm.ShowDialog();
            this.Show();
        }
    }
}
