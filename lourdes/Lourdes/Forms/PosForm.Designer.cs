namespace Lourdes.Forms
{
    partial class PosForm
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
            dgv_carrito = new DataGridView();
            lbl_total = new Label();
            dgv_detalle = new DataGridView();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            panel4 = new Panel();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_carrito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_detalle).BeginInit();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_carrito
            // 
            dgv_carrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_carrito.Location = new Point(12, 196);
            dgv_carrito.Name = "dgv_carrito";
            dgv_carrito.Size = new Size(463, 523);
            dgv_carrito.TabIndex = 2;
            // 
            // lbl_total
            // 
            lbl_total.AutoSize = true;
            lbl_total.Location = new Point(1207, 651);
            lbl_total.Name = "lbl_total";
            lbl_total.Size = new Size(43, 15);
            lbl_total.TabIndex = 5;
            lbl_total.Text = "monto";
            // 
            // dgv_detalle
            // 
            dgv_detalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_detalle.Location = new Point(817, 156);
            dgv_detalle.Name = "dgv_detalle";
            dgv_detalle.Size = new Size(597, 351);
            dgv_detalle.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1419, 60);
            panel1.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(12, 140);
            panel2.Name = "panel2";
            panel2.Size = new Size(463, 50);
            panel2.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(172, 46);
            label1.TabIndex = 14;
            label1.Text = "Productos";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveCaption;
            panel4.Controls.Add(label2);
            panel4.Location = new Point(817, 100);
            panel4.Name = "panel4";
            panel4.Size = new Size(597, 50);
            panel4.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 25F);
            label2.Location = new Point(3, 4);
            label2.Name = "label2";
            label2.Size = new Size(365, 46);
            label2.TabIndex = 14;
            label2.Text = "Registro de actividades";
            // 
            // PosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1426, 731);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dgv_detalle);
            Controls.Add(lbl_total);
            Controls.Add(dgv_carrito);
            Name = "PosForm";
            Text = "PosForm";
            Load += PosForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_carrito).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_detalle).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgv_carrito;
        private Label lbl_total;
        private DataGridView dgv_detalle;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel panel4;
        private Label label2;
    }
}