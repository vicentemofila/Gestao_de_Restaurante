namespace Gestao_de_Restaurante.Forms
{
    partial class FormMesas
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
            dgvMesas = new DataGridView();
            txtNumero = new TextBox();
            txtCapacidade = new TextBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnNovo = new Button();
            cbEstado = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).BeginInit();
            SuspendLayout();
            // 
            // dgvMesas
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgvMesas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMesas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMesas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMesas.BackgroundColor = SystemColors.Window;
            dgvMesas.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Cyan;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvMesas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvMesas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesas.Location = new Point(326, 103);
            dgvMesas.Name = "dgvMesas";
            dgvMesas.RowHeadersVisible = false;
            dgvMesas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMesas.Size = new Size(435, 199);
            dgvMesas.TabIndex = 0;
            dgvMesas.CellContentClick += dgvMesas_CellContentClick;
            // 
            // txtNumero
            // 
            txtNumero.BorderStyle = BorderStyle.FixedSingle;
            txtNumero.Font = new Font("Segoe UI", 9.75F);
            txtNumero.Location = new Point(91, 103);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(200, 25);
            txtNumero.TabIndex = 1;
            // 
            // txtCapacidade
            // 
            txtCapacidade.BorderStyle = BorderStyle.FixedSingle;
            txtCapacidade.Font = new Font("Segoe UI", 9.75F);
            txtCapacidade.Location = new Point(91, 149);
            txtCapacidade.Name = "txtCapacidade";
            txtCapacidade.Size = new Size(200, 25);
            txtCapacidade.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnGuardar.BackColor = Color.FromArgb(0, 192, 0);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGuardar.ForeColor = SystemColors.Window;
            btnGuardar.Location = new Point(24, 327);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 29);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnEliminar.BackColor = Color.Red;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEliminar.ForeColor = SystemColors.Window;
            btnEliminar.Location = new Point(336, 327);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 29);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnActualizar.BackColor = Color.FromArgb(255, 128, 0);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnActualizar.ForeColor = SystemColors.Window;
            btnActualizar.Location = new Point(234, 327);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 29);
            btnActualizar.TabIndex = 5;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNovo.BackColor = Color.Gray;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNovo.ForeColor = SystemColors.Window;
            btnNovo.Location = new Point(443, 327);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(75, 29);
            btnNovo.TabIndex = 6;
            btnNovo.Text = "Sair";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // cbEstado
            // 
            cbEstado.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Livre", "Ocupada", "Reservada" });
            cbEstado.Location = new Point(91, 195);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(200, 25);
            cbEstado.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(14, 106);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 8;
            label1.Text = "Numero";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(12, 152);
            label2.Name = "label2";
            label2.Size = new Size(78, 17);
            label2.TabIndex = 9;
            label2.Text = "Capacidade";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(14, 199);
            label3.Name = "label3";
            label3.Size = new Size(49, 17);
            label3.TabIndex = 10;
            label3.Text = "Estado";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.Blue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(122, 327);
            button1.Name = "button1";
            button1.Size = new Size(81, 29);
            button1.TabIndex = 11;
            button1.Text = "Visualizar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(800, 37);
            label4.TabIndex = 12;
            label4.Text = "GESTÃO DE MESAS";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(508, 79);
            label5.Name = "label5";
            label5.Size = new Size(119, 21);
            label5.TabIndex = 13;
            label5.Text = "Lista de Mesas";
            // 
            // FormMesas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbEstado);
            Controls.Add(btnNovo);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(txtCapacidade);
            Controls.Add(txtNumero);
            Controls.Add(dgvMesas);
            Name = "FormMesas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GESTÃO DE MESAS";
            ((System.ComponentModel.ISupportInitialize)dgvMesas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMesas;
        private TextBox txtNumero;
        private TextBox txtCapacidade;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnNovo;
        private ComboBox cbEstado;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Label label4;
        private Label label5;
    }
}