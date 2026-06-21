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
    public partial class FormEmenta : Form
    {
        private readonly ItemEmentaRepositorio repositorio =
            new ItemEmentaRepositorio();

        private int itemId = 0;
        public FormEmenta()
        {
            InitializeComponent();
        }

        private void FormEmenta_Load(object sender, EventArgs e)
        {
            CarregarEmenta();
        }

        private void CarregarEmenta()
        {
            dgvEmenta.DataSource =
                repositorio.ListarTodos();
        }

        private void LimparCampos()
        {
            itemId = 0;

            txtNome.Clear();

            txtPreco.Clear();

            txtIVA.Clear();

            txtIngredientes.Clear();

            chkDisponivel.Checked = false;

            cbCategoria.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var item = new ItemEmenta
                {
                    Nome = txtNome.Text,

                    Categoria = cbCategoria.Text,

                    Preco =
                        decimal.Parse(txtPreco.Text),

                    TaxaIVA =
                        decimal.Parse(txtIVA.Text),

                    Disponivel =
                        chkDisponivel.Checked,

                    Ingredientes =
                        txtIngredientes.Text
                };

                repositorio.Inserir(item);

                MessageBox.Show(
                    "Item registado!");

                CarregarEmenta();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                var item = new ItemEmenta
                {
                    Id = itemId,

                    Nome = txtNome.Text,

                    Categoria = cbCategoria.Text,

                    Preco =
                        decimal.Parse(txtPreco.Text),

                    TaxaIVA =
                        decimal.Parse(txtIVA.Text),

                    Disponivel =
                        chkDisponivel.Checked,

                    Ingredientes =
                        txtIngredientes.Text
                };

                repositorio.Actualizar(item);

                MessageBox.Show(
                    "Item actualizado!");

                CarregarEmenta();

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
                repositorio.Eliminar(itemId);

                MessageBox.Show(
                    "Item Eliminado!");

                CarregarEmenta();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvEmenta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var linha =
                    dgvEmenta.Rows[e.RowIndex];

                itemId = Convert.ToInt32(linha.Cells["Id"].Value);

                txtNome.Text = linha.Cells["Nome"].Value.ToString();

                cbCategoria.Text = linha.Cells["Categoria"].Value.ToString();

                txtPreco.Text = linha.Cells["Preco"].Value.ToString();

                txtIVA.Text = linha.Cells["TaxaIVA"].Value.ToString();

                chkDisponivel.Checked = Convert.ToBoolean(linha.Cells["Disponivel"].Value);

                txtIngredientes.Text = linha.Cells["Ingredientes"].Value.ToString();
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
