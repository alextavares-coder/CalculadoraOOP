using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraOOP
{
    public class Calculadora
    {
        // ENCAPSULAMENTO: Variáveis 'private' não podem ser acessadas de fora da classe.
        // Elas guardam o estado interno da calculadora.
        private decimal _valorAnterior;
        private string _operacaoAtual;
        // Método para armazenar o primeiro número e a operação (+, -, *, /)
        public void ArmazenarOperacao(decimal valor, string operacao)
        {
            _valorAnterior = valor;
            _operacaoAtual = operacao;
        }
        // Método que realiza o cálculo baseado na operação armazenada
        public decimal Calcular(decimal valorAtual)
        {
            switch (_operacaoAtual)
            {
                case "+":
                    return _valorAnterior + valorAtual;
                case "-":
                    return _valorAnterior - valorAtual;
                case "*":
                    return _valorAnterior * valorAtual;
                case "/":
                    // TRATAMENTO DE ERRO: Divisão por zero
                    if (valorAtual == 0)
                    {

                        throw new DivideByZeroException("Impossível dividir por zero!");
                    }
                    return _valorAnterior / valorAtual;
                default:
                    // Se não houver operação, apenas retorna o próprio valor
                    return valorAtual;
            }
        }
        // Método para resetar o estado da calculadora
        public void Limpar()
        {
            _valorAnterior = 0;
            _operacaoAtual = "";
        }
    }
}
