using System;
using System.Windows.Forms;

namespace CalculadoraOOP
{
    public partial class Form1 : Form
    {
        // Instancia a nossa classe Calculadora
        private Calculadora _calculadora;
        private bool _digitandoNovoNumero;

        public Form1()
        {
            InitializeComponent();
            _calculadora = new Calculadora();
            _digitandoNovoNumero = true;
        }

        // Evento que atende TODOS os botões de 0 a 9
        private void BotoesNumeros_Click(object sender, EventArgs e)
        {
            // Descobre qual botão exatamente foi clicado
            Button botaoClicado = (Button)sender;
            if (_digitandoNovoNumero)
            {
                txtVisor.Text = botaoClicado.Text;
                _digitandoNovoNumero = false;
            }
            else
            {
                txtVisor.Text += botaoClicado.Text;
            }
        }

        // Evento que atende TODOS os botões de operação (+, -, *, /)
        private void BotoesOperacao_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;
            string operacao = botaoClicado.Text;

            // Converte o texto do visor para Decimal
            if (decimal.TryParse(txtVisor.Text, out decimal valorAtual))
            {
                _calculadora.ArmazenarOperacao(valorAtual, operacao);
                _digitandoNovoNumero = true; // Prepara o visor para o próximo número
            }
        }

        // Evento do botão "="
        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtVisor.Text, out decimal valorAtual))
            {
                try
                {
                    // Usa o encapsulamento da classe para calcular
                    decimal resultado = _calculadora.Calcular(valorAtual);
                    txtVisor.Text = resultado.ToString();
                    _digitandoNovoNumero = true;
                }
                catch (DivideByZeroException ex)
                {
                    // Captura o erro gerado na classe e mostra pro usuário
                    MessageBox.Show(ex.Message, "Erro Matemático", MessageBoxButtons.OK,

                    MessageBoxIcon.Error);
                    txtVisor.Text = "0";
                    _digitandoNovoNumero = true;
                }
            }
        }

        // Evento do botão "C"
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            _calculadora.Limpar();
            txtVisor.Text = "0";
            _digitandoNovoNumero = true;
        }
    }
}
