namespace Gestao_de_Restaurante
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mesasToolStripMenuItem = new ToolStripMenuItem();
            mesasToolStripMenuItem1 = new ToolStripMenuItem();
            ementaToolStripMenuItem1 = new ToolStripMenuItem();
            ementaToolStripMenuItem = new ToolStripMenuItem();
            pedidosToolStripMenuItem = new ToolStripMenuItem();
            reservasToolStripMenuItem = new ToolStripMenuItem();
            reservasToolStripMenuItem1 = new ToolStripMenuItem();
            pedidoToolStripMenuItem = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            visualizaçãoToolStripMenuItem = new ToolStripMenuItem();
            plantaDasMesasToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.HotTrack;
            menuStrip1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mesasToolStripMenuItem, ementaToolStripMenuItem, pedidoToolStripMenuItem, visualizaçãoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mesasToolStripMenuItem
            // 
            mesasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mesasToolStripMenuItem1, ementaToolStripMenuItem1 });
            mesasToolStripMenuItem.ForeColor = Color.Red;
            mesasToolStripMenuItem.Name = "mesasToolStripMenuItem";
            mesasToolStripMenuItem.Size = new Size(111, 29);
            mesasToolStripMenuItem.Text = "Cadastros";
            // 
            // mesasToolStripMenuItem1
            // 
            mesasToolStripMenuItem1.Name = "mesasToolStripMenuItem1";
            mesasToolStripMenuItem1.Size = new Size(180, 30);
            mesasToolStripMenuItem1.Text = "Mesas";
            mesasToolStripMenuItem1.Click += mesasToolStripMenuItem1_Click;
            // 
            // ementaToolStripMenuItem1
            // 
            ementaToolStripMenuItem1.Name = "ementaToolStripMenuItem1";
            ementaToolStripMenuItem1.Size = new Size(180, 30);
            ementaToolStripMenuItem1.Text = "Ementa";
            ementaToolStripMenuItem1.Click += ementaToolStripMenuItem1_Click;
            // 
            // ementaToolStripMenuItem
            // 
            ementaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pedidosToolStripMenuItem, reservasToolStripMenuItem, reservasToolStripMenuItem1 });
            ementaToolStripMenuItem.ForeColor = Color.Red;
            ementaToolStripMenuItem.Name = "ementaToolStripMenuItem";
            ementaToolStripMenuItem.Size = new Size(117, 29);
            ementaToolStripMenuItem.Text = "Operações";
            // 
            // pedidosToolStripMenuItem
            // 
            pedidosToolStripMenuItem.Name = "pedidosToolStripMenuItem";
            pedidosToolStripMenuItem.Size = new Size(180, 30);
            pedidosToolStripMenuItem.Text = "Pedidos";
            pedidosToolStripMenuItem.Click += pedidosToolStripMenuItem_Click;
            // 
            // reservasToolStripMenuItem
            // 
            reservasToolStripMenuItem.Name = "reservasToolStripMenuItem";
            reservasToolStripMenuItem.Size = new Size(180, 30);
            reservasToolStripMenuItem.Text = "Reservas";
            reservasToolStripMenuItem.Click += reservasToolStripMenuItem_Click;
            // 
            // reservasToolStripMenuItem1
            // 
            reservasToolStripMenuItem1.Name = "reservasToolStripMenuItem1";
            reservasToolStripMenuItem1.Size = new Size(180, 30);
            reservasToolStripMenuItem1.Text = "Facturação";
            reservasToolStripMenuItem1.Click += reservasToolStripMenuItem1_Click;
            // 
            // pedidoToolStripMenuItem
            // 
            pedidoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { vendasToolStripMenuItem });
            pedidoToolStripMenuItem.ForeColor = Color.Red;
            pedidoToolStripMenuItem.Name = "pedidoToolStripMenuItem";
            pedidoToolStripMenuItem.Size = new Size(113, 29);
            pedidoToolStripMenuItem.Text = "Relatórios";
            // 
            // vendasToolStripMenuItem
            // 
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(180, 30);
            vendasToolStripMenuItem.Text = "Vendas";
            vendasToolStripMenuItem.Click += vendasToolStripMenuItem_Click;
            // 
            // visualizaçãoToolStripMenuItem
            // 
            visualizaçãoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { plantaDasMesasToolStripMenuItem });
            visualizaçãoToolStripMenuItem.ForeColor = Color.Red;
            visualizaçãoToolStripMenuItem.Name = "visualizaçãoToolStripMenuItem";
            visualizaçãoToolStripMenuItem.Size = new Size(132, 29);
            visualizaçãoToolStripMenuItem.Text = "Visualização";
            // 
            // plantaDasMesasToolStripMenuItem
            // 
            plantaDasMesasToolStripMenuItem.Name = "plantaDasMesasToolStripMenuItem";
            plantaDasMesasToolStripMenuItem.Size = new Size(234, 30);
            plantaDasMesasToolStripMenuItem.Text = "Planta das Mesas";
            plantaDasMesasToolStripMenuItem.Click += plantaDasMesasToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(0, 33);
            label1.Name = "label1";
            label1.Size = new Size(800, 417);
            label1.TabIndex = 2;
            label1.Text = "SISTEMA DE GESTÃO DE RESTAURANTE";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SISTEMA DE GESTÃO DE RESTAURANTE";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mesasToolStripMenuItem;
        private ToolStripMenuItem ementaToolStripMenuItem;
        private ToolStripMenuItem pedidoToolStripMenuItem;
        private ToolStripMenuItem mesasToolStripMenuItem1;
        private ToolStripMenuItem ementaToolStripMenuItem1;
        private ToolStripMenuItem pedidosToolStripMenuItem;
        private ToolStripMenuItem reservasToolStripMenuItem;
        private ToolStripMenuItem reservasToolStripMenuItem1;
        private ToolStripMenuItem vendasToolStripMenuItem;
        private ToolStripMenuItem visualizaçãoToolStripMenuItem;
        private ToolStripMenuItem plantaDasMesasToolStripMenuItem;
        private Label label1;
    }
}
