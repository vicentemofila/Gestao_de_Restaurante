namespace Gestao_de_Restaurante.Forms
{
    partial class FormEmenta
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
            dgvEmenta = new DataGridView();
            label1 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            cbCategoria = new ComboBox();
            label3 = new Label();
            txtPreco = new TextBox();
            txtIVA = new TextBox();
            label4 = new Label();
            chkDisponivel = new CheckBox();
            txtIngredientes = new TextBox();
            label5 = new Label();
            btnGuardar = new Button();
            btnNovo = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmenta).BeginInit();
            SuspendLayout();
            // 
            // dgvEmenta
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(224, 224, 224);
            dgvEmenta.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEmenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmenta.BackgroundColor = SystemColors.ControlLightLight;
            dgvEmenta.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvEmenta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEmenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmenta.GridColor = Color.Silver;
            dgvEmenta.Location = new Point(405, 109);
            dgvEmenta.Name = "dgvEmenta";
            dgvEmenta.RowHeadersVisible = false;
            dgvEmenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmenta.Size = new Size(669, 181);
            dgvEmenta.TabIndex = 0;
            dgvEmenta.CellContentClick += dgvEmenta_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(91, 109);
            label1.Name = "label1";
            label1.Size = new Size(45, 17);
            label1.TabIndex = 1;
            label1.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Font = new Font("Segoe UI", 9.75F);
            txtNome.Location = new Point(182, 103);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(206, 25);
            txtNome.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(91, 144);
            label2.Name = "label2";
            label2.Size = new Size(67, 17);
            label2.TabIndex = 3;
            label2.Text = "Categoria";
            // 
            // cbCategoria
            // 
            cbCategoria.Font = new Font("Segoe UI", 9.75F);
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Items.AddRange(new object[] { "Prato", "Bebida", "Sobremesa" });
            cbCategoria.Location = new Point(182, 143);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(206, 25);
            cbCategoria.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(93, 187);
            label3.Name = "label3";
            label3.Size = new Size(42, 17);
            label3.TabIndex = 5;
            label3.Text = "Preço";
            // 
            // txtPreco
            // 
            txtPreco.BorderStyle = BorderStyle.FixedSingle;
            txtPreco.Font = new Font("Segoe UI", 9.75F);
            txtPreco.Location = new Point(182, 181);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(206, 25);
            txtPreco.TabIndex = 6;
            // 
            // txtIVA
            // 
            txtIVA.BorderStyle = BorderStyle.FixedSingle;
            txtIVA.Font = new Font("Segoe UI", 9.75F);
            txtIVA.Location = new Point(182, 221);
            txtIVA.Name = "txtIVA";
            txtIVA.Size = new Size(206, 25);
            txtIVA.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(93, 227);
            label4.Name = "label4";
            label4.Size = new Size(29, 17);
            label4.TabIndex = 8;
            label4.Text = "IVA";
            // 
            // chkDisponivel
            // 
            chkDisponivel.AutoSize = true;
            chkDisponivel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            chkDisponivel.ForeColor = Color.Black;
            chkDisponivel.Location = new Point(93, 306);
            chkDisponivel.Name = "chkDisponivel";
            chkDisponivel.Size = new Size(93, 21);
            chkDisponivel.TabIndex = 9;
            chkDisponivel.Text = "Disponivel";
            chkDisponivel.UseVisualStyleBackColor = true;
            // 
            // txtIngredientes
            // 
            txtIngredientes.BorderStyle = BorderStyle.FixedSingle;
            txtIngredientes.Font = new Font("Segoe UI", 9.75F);
            txtIngredientes.Location = new Point(182, 265);
            txtIngredientes.Name = "txtIngredientes";
            txtIngredientes.Size = new Size(206, 25);
            txtIngredientes.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(91, 268);
            label5.Name = "label5";
            label5.Size = new Size(85, 17);
            label5.TabIndex = 11;
            label5.Text = "Ingredientes";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Lime;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGuardar.ForeColor = SystemColors.ControlLightLight;
            btnGuardar.Location = new Point(288, 364);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 31);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNovo
            // 
            btnNovo.BackColor = Color.FromArgb(255, 128, 0);
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNovo.ForeColor = SystemColors.ButtonHighlight;
            btnNovo.Location = new Point(635, 364);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(75, 31);
            btnNovo.TabIndex = 13;
            btnNovo.Text = "Sair";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEliminar.ForeColor = SystemColors.ButtonHighlight;
            btnEliminar.Location = new Point(513, 364);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 31);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(0, 0, 192);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.Location = new Point(404, 364);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 31);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.MenuHighlight;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(1184, 37);
            label6.TabIndex = 16;
            label6.Text = "GESTÃO DA EMENTA";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(441, 37);
            label7.Name = "label7";
            label7.Size = new Size(302, 17);
            label7.TabIndex = 17;
            label7.Text = "Cadastro de pratos, bebidas, preços e disponibilidade";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(668, 85);
            label8.Name = "label8";
            label8.Size = new Size(132, 21);
            label8.TabIndex = 18;
            label8.Text = "Itens da Ementa";
            // 
            // FormEmenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 661);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnNovo);
            Controls.Add(btnGuardar);
            Controls.Add(label5);
            Controls.Add(txtIngredientes);
            Controls.Add(chkDisponivel);
            Controls.Add(label4);
            Controls.Add(txtIVA);
            Controls.Add(txtPreco);
            Controls.Add(label3);
            Controls.Add(cbCategoria);
            Controls.Add(label2);
            Controls.Add(txtNome);
            Controls.Add(label1);
            Controls.Add(dgvEmenta);
            Name = "FormEmenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GESTÃO DA EMENTA";
            Load += FormEmenta_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEmenta;
        private Label label1;
        private TextBox txtNome;
        private Label label2;
        private ComboBox cbCategoria;
        private Label label3;
        private TextBox txtPreco;
        private TextBox txtIVA;
        private Label label4;
        private CheckBox chkDisponivel;
        private TextBox txtIngredientes;
        private Label label5;
        private Button btnGuardar;
        private Button btnNovo;
        private Button btnEliminar;
        private Button btnActualizar;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}