namespace Gestao_de_Restaurante.Forms
{
    partial class FormPedidos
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
            cbMesa = new ComboBox();
            label1 = new Label();
            cbEstado = new ComboBox();
            label2 = new Label();
            btnAbrirPedido = new Button();
            dgvPedidos = new DataGridView();
            dgvItens = new DataGridView();
            cbItem = new ComboBox();
            label3 = new Label();
            nudQuantidade = new NumericUpDown();
            label4 = new Label();
            txtObservacoes = new TextBox();
            label5 = new Label();
            btnAdicionarItem = new Button();
            btnEmitirFactura = new Button();
            button1 = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnNovo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // cbMesa
            // 
            cbMesa.Font = new Font("Segoe UI", 9.75F);
            cbMesa.FormattingEnabled = true;
            cbMesa.Location = new Point(77, 96);
            cbMesa.Name = "cbMesa";
            cbMesa.Size = new Size(193, 25);
            cbMesa.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(25, 99);
            label1.Name = "label1";
            label1.Size = new Size(40, 17);
            label1.TabIndex = 1;
            label1.Text = "Mesa";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbEstado
            // 
            cbEstado.Font = new Font("Segoe UI", 9.75F);
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Pendente", "Em Preparo", "Servido", "Facturado" });
            cbEstado.Location = new Point(77, 135);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(193, 25);
            cbEstado.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(22, 139);
            label2.Name = "label2";
            label2.Size = new Size(49, 17);
            label2.TabIndex = 3;
            label2.Text = "Estado";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnAbrirPedido
            // 
            btnAbrirPedido.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAbrirPedido.BackColor = Color.Lime;
            btnAbrirPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAbrirPedido.ForeColor = SystemColors.Window;
            btnAbrirPedido.Location = new Point(148, 456);
            btnAbrirPedido.Name = "btnAbrirPedido";
            btnAbrirPedido.Size = new Size(96, 33);
            btnAbrirPedido.TabIndex = 4;
            btnAbrirPedido.Text = "Abrir Pedido";
            btnAbrirPedido.UseVisualStyleBackColor = false;
            btnAbrirPedido.Click += btnAbrirPedido_Click;
            // 
            // dgvPedidos
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgvPedidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPedidos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidos.BackgroundColor = SystemColors.Window;
            dgvPedidos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Cyan;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPedidos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Location = new Point(307, 98);
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.RowHeadersVisible = false;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(557, 150);
            dgvPedidos.TabIndex = 5;
            dgvPedidos.CellContentClick += dgvPedidos_CellContentClick;
            // 
            // dgvItens
            // 
            dgvItens.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvItens.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvItens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItens.BackgroundColor = SystemColors.Window;
            dgvItens.BorderStyle = BorderStyle.None;
            dgvItens.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Location = new Point(307, 279);
            dgvItens.Name = "dgvItens";
            dgvItens.RowHeadersVisible = false;
            dgvItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItens.Size = new Size(557, 150);
            dgvItens.TabIndex = 6;
            // 
            // cbItem
            // 
            cbItem.Font = new Font("Segoe UI", 9.75F);
            cbItem.FormattingEnabled = true;
            cbItem.Location = new Point(77, 179);
            cbItem.Name = "cbItem";
            cbItem.Size = new Size(193, 25);
            cbItem.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(25, 183);
            label3.Name = "label3";
            label3.Size = new Size(36, 17);
            label3.TabIndex = 8;
            label3.Text = "Item";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nudQuantidade
            // 
            nudQuantidade.Font = new Font("Segoe UI", 9.75F);
            nudQuantidade.Location = new Point(120, 223);
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(150, 25);
            nudQuantidade.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(25, 226);
            label4.Name = "label4";
            label4.Size = new Size(80, 17);
            label4.TabIndex = 10;
            label4.Text = "Quantidade";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtObservacoes
            // 
            txtObservacoes.Font = new Font("Segoe UI", 9.75F);
            txtObservacoes.Location = new Point(25, 297);
            txtObservacoes.Multiline = true;
            txtObservacoes.Name = "txtObservacoes";
            txtObservacoes.Size = new Size(245, 100);
            txtObservacoes.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(25, 277);
            label5.Name = "label5";
            label5.Size = new Size(86, 17);
            label5.TabIndex = 12;
            label5.Text = "Observacoes";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnAdicionarItem
            // 
            btnAdicionarItem.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdicionarItem.BackColor = Color.Blue;
            btnAdicionarItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAdicionarItem.ForeColor = SystemColors.Window;
            btnAdicionarItem.Location = new Point(269, 456);
            btnAdicionarItem.Name = "btnAdicionarItem";
            btnAdicionarItem.Size = new Size(121, 33);
            btnAdicionarItem.TabIndex = 13;
            btnAdicionarItem.Text = "Adicionar Item";
            btnAdicionarItem.UseVisualStyleBackColor = false;
            btnAdicionarItem.Click += btnAdicionarItem_Click;
            // 
            // btnEmitirFactura
            // 
            btnEmitirFactura.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnEmitirFactura.BackColor = Color.Red;
            btnEmitirFactura.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEmitirFactura.ForeColor = SystemColors.Window;
            btnEmitirFactura.Location = new Point(526, 455);
            btnEmitirFactura.Name = "btnEmitirFactura";
            btnEmitirFactura.Size = new Size(108, 33);
            btnEmitirFactura.TabIndex = 14;
            btnEmitirFactura.Text = "Emitir Factura";
            btnEmitirFactura.UseVisualStyleBackColor = false;
            btnEmitirFactura.Click += btnEmitirFactura_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(255, 128, 0);
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(396, 455);
            button1.Name = "button1";
            button1.Size = new Size(124, 34);
            button1.TabIndex = 15;
            button1.Text = "Actualizar Estado";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Blue;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(876, 39);
            label6.TabIndex = 16;
            label6.Text = "GESTÃO DE PEDIDOS";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(528, 72);
            label7.Name = "label7";
            label7.Size = new Size(128, 17);
            label7.TabIndex = 17;
            label7.Text = "Pedidos Registados";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label8.Location = new Point(524, 256);
            label8.Name = "label8";
            label8.Size = new Size(189, 17);
            label8.TabIndex = 18;
            label8.Text = "Itens do Pedido Seleccionado";
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNovo.BackColor = Color.Gray;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNovo.ForeColor = SystemColors.Window;
            btnNovo.Location = new Point(649, 459);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(87, 27);
            btnNovo.TabIndex = 19;
            btnNovo.Text = "Sair";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // FormPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(876, 524);
            Controls.Add(btnNovo);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(btnEmitirFactura);
            Controls.Add(btnAdicionarItem);
            Controls.Add(label5);
            Controls.Add(txtObservacoes);
            Controls.Add(label4);
            Controls.Add(nudQuantidade);
            Controls.Add(label3);
            Controls.Add(cbItem);
            Controls.Add(dgvItens);
            Controls.Add(dgvPedidos);
            Controls.Add(btnAbrirPedido);
            Controls.Add(label2);
            Controls.Add(cbEstado);
            Controls.Add(label1);
            Controls.Add(cbMesa);
            Name = "FormPedidos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GESTÃO DE PEDIDOS";
            Load += FormPedidos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbMesa;
        private Label label1;
        private ComboBox cbEstado;
        private Label label2;
        private Button btnAbrirPedido;
        private DataGridView dgvPedidos;
        private DataGridView dgvItens;
        private ComboBox cbItem;
        private Label label3;
        private NumericUpDown nudQuantidade;
        private Label label4;
        private TextBox txtObservacoes;
        private Label label5;
        private Button btnAdicionarItem;
        private Button btnEmitirFactura;
        private Button button1;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnNovo;
    }
}