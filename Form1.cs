using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            rdbSomar.Checked = true;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void rdbSomar_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtTotal.Clear();
            txtX.Clear();
            txtY.Clear();
            txtX.Focus();
            rdbSomar.Checked = true;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //Declaração de variáveis
            double x, y, total;

            // Entrada de dados
            // Validação de dados
            // Verifica se o valor digitado em txtX é um numero. Tambem faz validação se o txtX esta vazio.
            if (double.TryParse(txtX.Text, out x) == false)
            {
				// Adiciona o botão OK e o icone de informação no messagebox
				MessageBox.Show("Informe um valor valido", "Calculadora",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtX.Clear();
                txtX.Focus();
                return; // Sai da sua sub-rotina, nao executa o codigo que esta abaixo.
            }
			// Verifica se o valor digitado em txtY é um numero. Tambem faz validação se o txtY esta vazio.
			if (double.TryParse(txtY.Text, out y) == false)
            {
                MessageBox.Show("Informe um valor valido", "Calculadora",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtY.Clear();
                txtY.Focus();
                return; //  Sai da sua sub-rotina, nao executa o codigo que esta abaixo.
			}
			// Processamento
			// Testa na estrutura condicional qual radio button esta selecionado.
			if (rdbSomar.Checked)
            {
                total = x + y;
            }
            else if (rdbSubtrair.Checked) // Pode ser omitido o == True.
            {
                total = x - y;
            }
            else if (rdbMultiplicar.Checked)
            {
                total = x * y;
            }
            else
            {
                // Verifica se esta sendo realizada divisão por zero.
                if (y == 0)
                {
                    txtTotal.Text = "Divisão por zero";
                    return; // Sai da sua sub-rotina, nao executa o codigo que esta abaixo.
				}
                total = x / y;
            }
			// Apresenta a saida de dados convertendo para string.
			txtTotal.Text = total.ToString();
        }
    }
}