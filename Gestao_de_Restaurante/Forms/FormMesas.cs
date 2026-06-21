using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Modelos;
using Gestao_de_Restaurante.Repositorios;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormMesas : Form
    {
        private readonly MesaRepositorio repository =
            new MesaRepositorio();

        private int mesaId = 0;
        public FormMesas()
        {
            InitializeComponent();
        }
        private void FormMesas_Load(
           object sender,
           EventArgs e)
        {
            cbEstado.Items.Add("Livre");
            cbEstado.Items.Add("Ocupada");
            cbEstado.Items.Add("Reservada");

            CarregarMesas();
        }

        private void CarregarMesas()
        {
            dgvMesas.DataSource =
                repository.ListarTodos();
        }

        private void LimparCampos()
        {
            mesaId = 0;

            txtNumero.Clear();

            txtCapacidade.Clear();

            cbEstado.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var mesa = new Mesa
                {
                    Numero =
                        int.Parse(txtNumero.Text),

                    Capacidade =
                        int.Parse(txtCapacidade.Text),

                    Estado =
                        cbEstado.Text
                };

                repository.Inserir(mesa);

                MessageBox.Show(
                    "Mesa registada com sucesso!");

                CarregarMesas();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvMesas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var linha =
                    dgvMesas.Rows[e.RowIndex];

                mesaId =
                    Convert.ToInt32(
                        linha.Cells["Id"].Value);

                txtNumero.Text =
                    linha.Cells["Numero"]
                    .Value.ToString();

                txtCapacidade.Text =
                    linha.Cells["Capacidade"]
                    .Value.ToString();

                cbEstado.Text =
                    linha.Cells["Estado"]
                    .Value.ToString();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                var mesa = new Mesa
                {
                    Id = mesaId,

                    Numero =
                        int.Parse(txtNumero.Text),

                    Capacidade =
                        int.Parse(txtCapacidade.Text),

                    Estado =
                        cbEstado.Text
                };

                repository.Actualizar(mesa);

                MessageBox.Show(
                    "Mesa actualizada!");

                CarregarMesas();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (mesaId == 0)
                {
                    MessageBox.Show(
                        "Seleccione uma mesa.");

                    return;
                }

                repository.Eliminar(mesaId);

                MessageBox.Show(
                    "Mesa eliminada!");

                CarregarMesas();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CarregarMesas();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
