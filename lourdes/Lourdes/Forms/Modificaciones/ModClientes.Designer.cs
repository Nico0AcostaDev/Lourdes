namespace Lourdes.Forms.Modificaciones
{
    partial class ModClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModClientes));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            dgvClientes = new DataGridView();
            label6 = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtTelefono = new TextBox();
            txtInfoRelevante = new TextBox();
            btnNombreHide = new Button();
            btnEstadoHide = new Button();
            btnInfoHide = new Button();
            btnTelefonoHide = new Button();
            btnApellidoHide = new Button();
            txtEstado = new TextBox();
            btnEmailHide = new Button();
            txtMail = new TextBox();
            label7 = new Label();
            btnDireccionHide = new Button();
            txtDireccion = new TextBox();
            label8 = new Label();
            txtboxBuscarCliente = new TextBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(708, 77);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(708, 111);
            label2.Name = "label2";
            label2.Size = new Size(67, 21);
            label2.TabIndex = 1;
            label2.Text = "Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(707, 148);
            label3.Name = "label3";
            label3.Size = new Size(68, 21);
            label3.TabIndex = 2;
            label3.Text = "Telefono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(708, 187);
            label4.Name = "label4";
            label4.Size = new Size(109, 21);
            label4.TabIndex = 3;
            label4.Text = "Info Relevante";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(708, 299);
            label5.Name = "label5";
            label5.Size = new Size(56, 21);
            label5.TabIndex = 4;
            label5.Text = "Estado";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(1018, 445);
            button1.Name = "button1";
            button1.Size = new Size(90, 33);
            button1.TabIndex = 5;
            button1.Text = "Aceptar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(12, 77);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(690, 401);
            dgvClientes.TabIndex = 6;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(12, 9);
            label6.Name = "label6";
            label6.Size = new Size(65, 21);
            label6.TabIndex = 7;
            label6.Text = "Clientes";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(836, 79);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(206, 23);
            txtNombre.TabIndex = 8;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(836, 113);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(206, 23);
            txtApellido.TabIndex = 9;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(836, 148);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(206, 23);
            txtTelefono.TabIndex = 10;
            // 
            // txtInfoRelevante
            // 
            txtInfoRelevante.Location = new Point(836, 185);
            txtInfoRelevante.Name = "txtInfoRelevante";
            txtInfoRelevante.Size = new Size(206, 23);
            txtInfoRelevante.TabIndex = 11;
            // 
            // btnNombreHide
            // 
            btnNombreHide.Location = new Point(1048, 79);
            btnNombreHide.Name = "btnNombreHide";
            btnNombreHide.Size = new Size(60, 23);
            btnNombreHide.TabIndex = 13;
            btnNombreHide.Text = "Habilitar";
            btnNombreHide.UseVisualStyleBackColor = true;
            btnNombreHide.Click += btnNombreHide_Click;
            // 
            // btnEstadoHide
            // 
            btnEstadoHide.Location = new Point(1048, 300);
            btnEstadoHide.Name = "btnEstadoHide";
            btnEstadoHide.Size = new Size(60, 23);
            btnEstadoHide.TabIndex = 14;
            btnEstadoHide.Text = "Habilitar";
            btnEstadoHide.UseVisualStyleBackColor = true;
            btnEstadoHide.Click += btnEstadoHide_Click;
            // 
            // btnInfoHide
            // 
            btnInfoHide.Location = new Point(1048, 185);
            btnInfoHide.Name = "btnInfoHide";
            btnInfoHide.Size = new Size(60, 23);
            btnInfoHide.TabIndex = 15;
            btnInfoHide.Text = "Habilitar";
            btnInfoHide.UseVisualStyleBackColor = true;
            btnInfoHide.Click += btnInfoHide_Click;
            // 
            // btnTelefonoHide
            // 
            btnTelefonoHide.Location = new Point(1048, 146);
            btnTelefonoHide.Name = "btnTelefonoHide";
            btnTelefonoHide.Size = new Size(60, 23);
            btnTelefonoHide.TabIndex = 16;
            btnTelefonoHide.Text = "Habilitar";
            btnTelefonoHide.UseVisualStyleBackColor = true;
            btnTelefonoHide.Click += btnTelefonoHide_Click;
            // 
            // btnApellidoHide
            // 
            btnApellidoHide.Location = new Point(1048, 111);
            btnApellidoHide.Name = "btnApellidoHide";
            btnApellidoHide.Size = new Size(60, 23);
            btnApellidoHide.TabIndex = 17;
            btnApellidoHide.Text = "Habilitar";
            btnApellidoHide.UseVisualStyleBackColor = true;
            btnApellidoHide.Click += btnApellidoHide_Click;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(836, 301);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(206, 23);
            txtEstado.TabIndex = 18;
            // 
            // btnEmailHide
            // 
            btnEmailHide.Location = new Point(1048, 223);
            btnEmailHide.Name = "btnEmailHide";
            btnEmailHide.Size = new Size(60, 23);
            btnEmailHide.TabIndex = 21;
            btnEmailHide.Text = "Habilitar";
            btnEmailHide.UseVisualStyleBackColor = true;
            btnEmailHide.Click += btnEmailHide_Click;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(836, 223);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(206, 23);
            txtMail.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(708, 225);
            label7.Name = "label7";
            label7.Size = new Size(48, 21);
            label7.TabIndex = 19;
            label7.Text = "Email";
            // 
            // btnDireccionHide
            // 
            btnDireccionHide.Location = new Point(1048, 262);
            btnDireccionHide.Name = "btnDireccionHide";
            btnDireccionHide.Size = new Size(60, 23);
            btnDireccionHide.TabIndex = 24;
            btnDireccionHide.Text = "Habilitar";
            btnDireccionHide.UseVisualStyleBackColor = true;
            btnDireccionHide.Click += btnDireccionHide_Click;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(836, 262);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(206, 23);
            txtDireccion.TabIndex = 23;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(708, 264);
            label8.Name = "label8";
            label8.Size = new Size(75, 21);
            label8.TabIndex = 22;
            label8.Text = "Direccion";
            // 
            // txtboxBuscarCliente
            // 
            txtboxBuscarCliente.Location = new Point(133, 48);
            txtboxBuscarCliente.Name = "txtboxBuscarCliente";
            txtboxBuscarCliente.Size = new Size(175, 23);
            txtboxBuscarCliente.TabIndex = 33;
            txtboxBuscarCliente.TextChanged += txtboxBuscarCliente_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(13, 51);
            label9.Name = "label9";
            label9.Size = new Size(93, 15);
            label9.TabIndex = 32;
            label9.Text = "busca un cliente";
            // 
            // ModClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1120, 490);
            Controls.Add(txtboxBuscarCliente);
            Controls.Add(label9);
            Controls.Add(btnDireccionHide);
            Controls.Add(txtDireccion);
            Controls.Add(label8);
            Controls.Add(btnEmailHide);
            Controls.Add(txtMail);
            Controls.Add(label7);
            Controls.Add(txtEstado);
            Controls.Add(btnApellidoHide);
            Controls.Add(btnTelefonoHide);
            Controls.Add(btnInfoHide);
            Controls.Add(btnEstadoHide);
            Controls.Add(btnNombreHide);
            Controls.Add(txtInfoRelevante);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(label6);
            Controls.Add(dgvClientes);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ModClientes";
            Text = "Clientes";
            Load += ModClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private DataGridView dgvClientes;
        private Label label6;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtTelefono;
        private TextBox txtInfoRelevante;
        private Button btnNombreHide;
        private Button btnEstadoHide;
        private Button btnInfoHide;
        private Button btnTelefonoHide;
        private Button btnApellidoHide;
        private TextBox txtEstado;
        private Button btnEmailHide;
        private TextBox txtMail;
        private Label label7;
        private Button btnDireccionHide;
        private TextBox txtDireccion;
        private Label label8;
        private TextBox txtboxBuscarCliente;
        private Label label9;
    }
}