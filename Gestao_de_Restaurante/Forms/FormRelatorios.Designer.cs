namespace Gestao_de_Restaurante.Forms
{
    partial class FormRelatorios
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvRelatorio = new DataGridView();
            button1 = new Button();
            label1 = new Label();
            dgvPratosMaisVendidos = new DataGridView();
            label2 = new Label();
            lblPratos = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnNovo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPratosMaisVendidos).BeginInit();
            SuspendLayout();
            // 
            // dgvRelatorio
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgvRelatorio.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRelatorio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRelatorio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRelatorio.BackgroundColor = SystemColors.Window;
            dgvRelatorio.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Cyan;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRelatorio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorio.Location = new Point(122, 62);
            dgvRelatorio.Name = "dgvRelatorio";
            dgvRelatorio.RowHeadersVisible = false;
            dgvRelatorio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRelatorio.Size = new Size(488, 142);
            dgvRelatorio.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Location = new Point(285, 407);
            button1.Name = "button1";
            button1.Size = new Size(75, 28);
            button1.TabIndex = 1;
            button1.Text = "Carregar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(122, 44);
            label1.Name = "label1";
            label1.Size = new Size(173, 17);
            label1.TabIndex = 2;
            label1.Text = "Relatório Diário de Vendas";
            // 
            // dgvPratosMaisVendidos
            // 
            dgvPratosMaisVendidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPratosMaisVendidos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPratosMaisVendidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPratosMaisVendidos.BackgroundColor = SystemColors.Window;
            dgvPratosMaisVendidos.BorderStyle = BorderStyle.None;
            dgvPratosMaisVendidos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPratosMaisVendidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPratosMaisVendidos.Location = new Point(122, 234);
            dgvPratosMaisVendidos.Name = "dgvPratosMaisVendidos";
            dgvPratosMaisVendidos.RowHeadersVisible = false;
            dgvPratosMaisVendidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPratosMaisVendidos.Size = new Size(488, 142);
            dgvPratosMaisVendidos.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(122, 216);
            label2.Name = "label2";
            label2.Size = new Size(140, 17);
            label2.TabIndex = 4;
            label2.Text = "Pratos Mais vendidos";
            // 
            // lblPratos
            // 
            lblPratos.BackColor = Color.Transparent;
            lblPratos.Dock = DockStyle.Top;
            lblPratos.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPratos.ForeColor = Color.Blue;
            lblPratos.Location = new Point(0, 0);
            lblPratos.Name = "lblPratos";
            lblPratos.Size = new Size(800, 37);
            lblPratos.TabIndex = 5;
            lblPratos.Text = "RELATÓRIOS DE VENDAS";
            lblPratos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNovo.BackColor = Color.Gray;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNovo.ForeColor = SystemColors.Window;
            btnNovo.Location = new Point(429, 407);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(87, 28);
            btnNovo.TabIndex = 21;
            btnNovo.Text = "Sair";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // FormRelatorios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNovo);
            Controls.Add(lblPratos);
            Controls.Add(label2);
            Controls.Add(dgvPratosMaisVendidos);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(dgvRelatorio);
            Name = "FormRelatorios";
            Text = "RELATÓRIOS DE VENDAS";
            Load += FormRelatorios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPratosMaisVendidos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRelatorio;
        private Button button1;
        private Label label1;
        private DataGridView dgvPratosMaisVendidos;
        private Label label2;
        private Label lblPratos;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnNovo;
    }
}