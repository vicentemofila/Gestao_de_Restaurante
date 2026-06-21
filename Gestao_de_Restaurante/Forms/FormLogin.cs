using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Repositorios;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var repo =
        new UtilizadorRepositorio();

            bool valido =
                repo.ValidarLogin(
                    txtUtilizador.Text,
                    txtSenha.Text);

            if (valido)
            {
                Hide();

                Form1 frm =
                    new Form1();

                frm.ShowDialog();

                Close();
            }
            else
            {
                MessageBox.Show(
                    "Utilizador ou senha inválidos.");
            }
        }
    }
}
