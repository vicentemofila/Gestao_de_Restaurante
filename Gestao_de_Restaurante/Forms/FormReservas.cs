using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Repositorios;
using Gestao_de_Restaurante.Modelos;
using Gestao_de_Restaurante.Excepções;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormReservas : Form
    {
        public FormReservas()
        {
            InitializeComponent();
        }
        private void CarregarMesas()
        {
            var repo =
                new MesaRepositorio();

            cbMesa.DataSource =
                repo.ListarTodos();

            cbMesa.DisplayMember =
                "Numero";

            cbMesa.ValueMember =
                "Id";
        }


        private void FormReservas_Load(object sender, EventArgs e)
        {
            CarregarMesas();
            CarregarReservas();
        }

        private readonly ReservaRepositorio reservaRepositorio = new ReservaRepositorio();
        private void CarregarReservas()
        {
            dgvReservas.DataSource =
                reservaRepositorio
                    .ListarTodos();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var reserva = new Reserva
                {
                    MesaId =
                        Convert.ToInt32(
                            cbMesa.SelectedValue),

                    NomeCliente =
                        txtNomeCliente.Text,

                    Telefone =
                        txtTelefone.Text,

                    NumeroPessoas =
                        Convert.ToInt32(
                            nudPessoas.Value),

                    DataReserva =
                        dtpReserva.Value
                };
                if (string.IsNullOrWhiteSpace(txtNomeCliente.Text))
                {
                    MessageBox.Show(
                        "Introduza o nome do cliente.");

                    txtNomeCliente.Focus();
                    return;
                }
                int mesaId = Convert.ToInt32(cbMesa.SelectedValue);

                if (reservaRepositorio
                    .ExisteReserva(
                        mesaId,
                        dtpReserva.Value))
                {
                    MessageBox.Show(
                        "Já existe uma reserva para esta mesa nesta data.");

                    return;
                }

                reservaRepositorio.Inserir(reserva);
                var mesaRepositorio = new MesaRepositorio();
                var mesa =
                    mesaRepositorio
                        .ListarTodos()
                        .FirstOrDefault(
                            m => m.Id == mesaId);

                if (mesa != null &&
                    mesa.Estado == "Ocupada")
                {
                    throw new MesaOcupadaExc(
                        "Esta mesa está ocupada.");
                }

                mesaRepositorio.ActualizarEstado(
                    reserva.MesaId,
                    EstadoMesa.Reservada);

                MessageBox.Show(
                    "Reserva criada.");

                CarregarReservas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null)
            {
                MessageBox.Show(
                    "Seleccione uma reserva.");

                return;
            }

            int id =
                Convert.ToInt32(
                    dgvReservas.CurrentRow.Cells["Id"].Value);

            reservaRepositorio
                .Eliminar(id);

            MessageBox.Show(
                "Reserva eliminada.");

            CarregarReservas();

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
