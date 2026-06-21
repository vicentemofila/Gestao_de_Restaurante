namespace Gestao_de_Restaurante.Forms
{
    partial class FormReservas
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
            txtNomeCliente = new TextBox();
            label2 = new Label();
            txtTelefone = new TextBox();
            label3 = new Label();
            nudPessoas = new NumericUpDown();
            label4 = new Label();
            dtpReserva = new DateTimePicker();
            label5 = new Label();
            button1 = new Button();
            dgvReservas = new DataGridView();
            button2 = new Button();
            label6 = new Label();
            label7 = new Label();
            btnNovo = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPessoas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // cbMesa
            // 
            cbMesa.FormattingEnabled = true;
            cbMesa.Location = new Point(268, 147);
            cbMesa.Name = "cbMesa";
            cbMesa.Size = new Size(55, 23);
            cbMesa.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(227, 150);
            label1.Name = "label1";
            label1.Size = new Size(40, 17);
            label1.TabIndex = 1;
            label1.Text = "Mesa";
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(121, 75);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(202, 23);
            txtNomeCliente.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(4, 76);
            label2.Name = "label2";
            label2.Size = new Size(111, 17);
            label2.TabIndex = 3;
            label2.Text = "Nome de Cliente";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(121, 106);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(202, 23);
            txtTelefone.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(4, 107);
            label3.Name = "label3";
            label3.Size = new Size(61, 17);
            label3.TabIndex = 5;
            label3.Text = "Telefone";
            // 
            // nudPessoas
            // 
            nudPessoas.Location = new Point(123, 148);
            nudPessoas.Name = "nudPessoas";
            nudPessoas.Size = new Size(62, 23);
            nudPessoas.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(7, 148);
            label4.Name = "label4";
            label4.Size = new Size(95, 17);
            label4.TabIndex = 7;
            label4.Text = "Nº de Pessoas";
            // 
            // dtpReserva
            // 
            dtpReserva.Location = new Point(123, 179);
            dtpReserva.Name = "dtpReserva";
            dtpReserva.Size = new Size(200, 23);
            dtpReserva.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(7, 185);
            label5.Name = "label5";
            label5.Size = new Size(108, 17);
            label5.TabIndex = 9;
            label5.Text = "Data da Reserva";
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button1.Location = new Point(291, 272);
            button1.Name = "button1";
            button1.Size = new Size(75, 30);
            button1.TabIndex = 10;
            button1.Text = "Reservar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dgvReservas
            // 
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgvReservas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = SystemColors.Window;
            dgvReservas.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Cyan;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvReservas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(345, 75);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(443, 150);
            dgvReservas.TabIndex = 11;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(401, 272);
            button2.Name = "button2";
            button2.Size = new Size(75, 30);
            button2.TabIndex = 12;
            button2.Text = "Eliminar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Blue;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(800, 37);
            label6.TabIndex = 13;
            label6.Text = "GESTÃO DE RESERVAS";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(465, 57);
            label7.Name = "label7";
            label7.Size = new Size(132, 17);
            label7.TabIndex = 14;
            label7.Text = "Reservas Registadas";
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnNovo.BackColor = Color.Gray;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNovo.ForeColor = SystemColors.Window;
            btnNovo.Location = new Point(510, 272);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(87, 27);
            btnNovo.TabIndex = 20;
            btnNovo.Text = "Sair";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // FormReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNovo);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(dgvReservas);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(dtpReserva);
            Controls.Add(label4);
            Controls.Add(nudPessoas);
            Controls.Add(label3);
            Controls.Add(txtTelefone);
            Controls.Add(label2);
            Controls.Add(txtNomeCliente);
            Controls.Add(label1);
            Controls.Add(cbMesa);
            Name = "FormReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GESTÃO DE RESERVAS";
            Load += FormReservas_Load;
            ((System.ComponentModel.ISupportInitialize)nudPessoas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbMesa;
        private Label label1;
        private TextBox txtNomeCliente;
        private Label label2;
        private TextBox txtTelefone;
        private Label label3;
        private NumericUpDown nudPessoas;
        private Label label4;
        private DateTimePicker dtpReserva;
        private Label label5;
        private Button button1;
        private DataGridView dgvReservas;
        private Button button2;
        private Label label6;
        private Label label7;
        private Button btnNovo;
    }
}