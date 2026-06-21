using Gestao_de_Restaurante.Repositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormMesasVisual : Form
    {
        public FormMesasVisual()
        {
            InitializeComponent();
        }
        private readonly MesaRepositorio mesaRepositorio = new MesaRepositorio();
        private void CarregarMesas()
        {
            flpMesas.Controls.Clear();

            var mesas =
                mesaRepositorio.ListarTodos();

            foreach (var mesa in mesas)
            {
                Button btn = new Button();

                btn.Width = 140;
                btn.Height = 100;

                btn.Font =
                    new Font("Segoe UI", 10,
                        FontStyle.Bold);

                btn.Text =
                    $"Mesa {mesa.Numero}\n{mesa.Estado}";

                if (mesa.Estado == "Livre")
                {
                    btn.BackColor =
                        Color.LightGreen;
                }
                else if (mesa.Estado == "Ocupada")
                {
                    btn.BackColor =
                        Color.LightCoral;
                }
                else if (mesa.Estado == "Reservada")
                {
                    btn.BackColor =
                        Color.Khaki;
                }

                flpMesas.Controls.Add(btn);
            }
        }

        private void FormMesasVisual_Load(object sender, EventArgs e)
        {
            CarregarMesas();
        }

    }
}
