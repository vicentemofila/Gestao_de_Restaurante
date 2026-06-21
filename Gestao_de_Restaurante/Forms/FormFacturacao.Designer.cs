namespace Gestao_de_Restaurante.Forms
{
    partial class FormFacturacao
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
            cbPedido = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            dgvItens = new DataGridView();
            lblSubtotal = new Label();
            lblIVA = new Label();
            lblTotal = new Label();
            label1 = new Label();
            label2 = new Label();
            btnNovo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            SuspendLayout();
            // 
            // cbPedido
            // 
            cbPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPedido.FormattingEnabled = true;
            cbPedido.Location = new Point(316, 60);
            cbPedido.Name = "cbPedido";
            cbPedido.Size = new Size(121, 25);
            cbPedido.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(238, 382);
            button1.Name = "button1";
            button1.Size = new Size(75, 27);
            button1.TabIndex = 1;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Blue;
            button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(362, 382);
            button2.Name = "button2";
            button2.Size = new Size(75, 27);
            button2.TabIndex = 2;
            button2.Text = "Emitir";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dgvItens
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgvItens.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvItens.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvItens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItens.BackgroundColor = SystemColors.Window;
            dgvItens.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Cyan;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvItens.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Location = new Point(78, 95);
            dgvItens.Name = "dgvItens";
            dgvItens.RowHeadersVisible = false;
            dgvItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItens.Size = new Size(620, 150);
            dgvItens.TabIndex = 3;
            dgvItens.CellContentClick += dgvItens_CellContentClick;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSubtotal.Location = new Point(166, 270);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(60, 17);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "Subtotal";
            // 
            // lblIVA
            // 
            lblIVA.AutoSize = true;
            lblIVA.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblIVA.Location = new Point(166, 305);
            lblIVA.Name = "lblIVA";
            lblIVA.Size = new Size(29, 17);
            lblIVA.TabIndex = 5;
            lblIVA.Text = "IVA";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTotal.Location = new Point(166, 339);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(39, 17);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(252, 60);
            label1.Name = "label1";
            label1.Size = new Size(51, 17);
            label1.TabIndex = 7;
            label1.Text = "Pedido";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(800, 37);
            label2.TabIndex = 8;
            label2.Text = "FACTURAÇÃO";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNovo.BackColor = Color.Gray;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNovo.ForeColor = SystemColors.Window;
            btnNovo.Location = new Point(465, 382);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(87, 27);
            btnNovo.TabIndex = 20;
            btnNovo.Text = "Sair";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // FormFacturacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNovo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTotal);
            Controls.Add(lblIVA);
            Controls.Add(lblSubtotal);
            Controls.Add(dgvItens);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(cbPedido);
            Name = "FormFacturacao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FACTURAÇÃO";
            Load += FormFacturacao_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbPedido;
        private Button button1;
        private Button button2;
        private DataGridView dgvItens;
        private Label lblSubtotal;
        private Label lblIVA;
        private Label lblTotal;
        private Label label1;
        private Label label2;
        private Button btnNovo;
    }
}