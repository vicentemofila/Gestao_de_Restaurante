namespace Gestao_de_Restaurante.Forms
{
    partial class FormMesasVisual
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
            flpMesas = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flpMesas
            // 
            flpMesas.AutoScroll = true;
            flpMesas.Dock = DockStyle.Fill;
            flpMesas.Location = new Point(0, 0);
            flpMesas.Name = "flpMesas";
            flpMesas.Size = new Size(800, 450);
            flpMesas.TabIndex = 0;
            // 
            // FormMesasVisual
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flpMesas);
            Name = "FormMesasVisual";
            Text = "FormMesasVisual";
            Load += FormMesasVisual_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpMesas;
    }
}