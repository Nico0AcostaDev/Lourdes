namespace Lourdes
{
    partial class DeudasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeudasForm));
            dgvDeuda = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            dgvDetalle = new DataGridView();
            button1 = new Button();
            dgvPagos = new DataGridView();
            label3 = new Label();
            button3 = new Button();
            label8 = new Label();
            panel1 = new Panel();
            txtObservaciones = new TextBox();
            label12 = new Label();
            lblLiquidar = new Label();
            label11 = new Label();
            lblFaltante = new Label();
            label10 = new Label();
            label7 = new Label();
            label9 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxPago = new TextBox();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDeuda).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDeuda
            // 
            dgvDeuda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeuda.Location = new Point(12, 41);
            dgvDeuda.Name = "dgvDeuda";
            dgvDeuda.Size = new Size(636, 348);
            dgvDeuda.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(102, 19);
            label1.TabIndex = 1;
            label1.Text = "Deudas Activas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(746, 9);
            label2.Name = "label2";
            label2.Size = new Size(95, 19);
            label2.TabIndex = 2;
            label2.Text = "Detalle Deuda";
            // 
            // dgvDetalle
            // 
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(746, 41);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.Size = new Size(498, 348);
            dgvDetalle.TabIndex = 3;
            dgvDetalle.CellContentClick += dgvDetalle_CellContentClick;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10F);
            button1.Location = new Point(654, 41);
            button1.Name = "button1";
            button1.Size = new Size(86, 69);
            button1.TabIndex = 4;
            button1.Text = "Visualizar detalle y pagos";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dgvPagos
            // 
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(12, 433);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.Size = new Size(636, 339);
            dgvPagos.TabIndex = 6;
            dgvPagos.CellContentClick += dgvPagos_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(12, 406);
            label3.Name = "label3";
            label3.Size = new Size(92, 19);
            label3.TabIndex = 7;
            label3.Text = "Detalle Pagos";
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 12F);
            button3.Location = new Point(308, 223);
            button3.Name = "button3";
            button3.Size = new Size(116, 36);
            button3.TabIndex = 24;
            button3.Text = "Abonar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(13, 47);
            label8.Name = "label8";
            label8.Size = new Size(91, 19);
            label8.TabIndex = 16;
            label8.Text = "Monto Total :";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtObservaciones);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(lblLiquidar);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(lblFaltante);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(textBoxPago);
            panel1.Controls.Add(label8);
            panel1.Font = new Font("Segoe UI", 10F);
            panel1.Location = new Point(757, 433);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 262);
            panel1.TabIndex = 26;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(120, 175);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(256, 25);
            txtObservaciones.TabIndex = 36;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(14, 176);
            label12.Name = "label12";
            label12.Size = new Size(105, 19);
            label12.TabIndex = 35;
            label12.Text = "Observaciones :";
            // 
            // lblLiquidar
            // 
            lblLiquidar.AutoSize = true;
            lblLiquidar.Location = new Point(199, 111);
            lblLiquidar.Name = "lblLiquidar";
            lblLiquidar.Size = new Size(0, 19);
            lblLiquidar.TabIndex = 34;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(13, 111);
            label11.Name = "label11";
            label11.Size = new Size(180, 19);
            label11.TabIndex = 33;
            label11.Text = "Monto para cancelar deuda:";
            // 
            // lblFaltante
            // 
            lblFaltante.AutoSize = true;
            lblFaltante.Location = new Point(120, 81);
            lblFaltante.Name = "lblFaltante";
            lblFaltante.Size = new Size(0, 19);
            lblFaltante.TabIndex = 32;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(13, 81);
            label10.Name = "label10";
            label10.Size = new Size(101, 19);
            label10.TabIndex = 31;
            label10.Text = "Total Abonado:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(72, 144);
            label7.Name = "label7";
            label7.Size = new Size(0, 19);
            label7.TabIndex = 30;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(13, 144);
            label9.Name = "label9";
            label9.Size = new Size(58, 19);
            label9.TabIndex = 29;
            label9.Text = "Cliente :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(110, 47);
            label4.Name = "label4";
            label4.Size = new Size(0, 19);
            label4.TabIndex = 28;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 9);
            label5.Name = "label5";
            label5.Size = new Size(94, 19);
            label5.TabIndex = 27;
            label5.Text = "Ingresar Pago";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 209);
            label6.Name = "label6";
            label6.Size = new Size(47, 19);
            label6.TabIndex = 22;
            label6.Text = "Pago :";
            // 
            // textBoxPago
            // 
            textBoxPago.Location = new Point(72, 206);
            textBoxPago.Name = "textBoxPago";
            textBoxPago.Size = new Size(136, 25);
            textBoxPago.TabIndex = 21;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 10F);
            button4.Location = new Point(654, 130);
            button4.Name = "button4";
            button4.Size = new Size(86, 69);
            button4.TabIndex = 28;
            button4.Text = "Obtener reporte de esta deuda";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // DeudasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1256, 782);
            Controls.Add(button4);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(dgvPagos);
            Controls.Add(button1);
            Controls.Add(dgvDetalle);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvDeuda);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "DeudasForm";
            Text = "Deudas ";
            Load += DeudasParcialesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDeuda).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDeuda;
        private Label label1;
        private Label label2;
        private DataGridView dgvDetalle;
        private Button button1;
        private DataGridView dgvPagos;
        private Label label3;
        private Button button3;
        private Label label8;
        private Panel panel1;
        private Label label4;
        private Label label5;
        private Label label6; 
        private TextBox textBoxPago;
        private Label label7;
        private Label lblFaltante;
        private Label label10;
        private Label lblLiquidar;
        private Label label11;
        private Button button4;
        private Label label12;
        private Label label9;
        private TextBox txtObservaciones;
    }
}