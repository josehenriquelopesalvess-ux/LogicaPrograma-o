using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaProgramacao.classe
{
    public class Calculo
    {
        public double Aumento(double salario, double porcentagem)
        {
            double calculos;
            calculos = salario + (salario * porcentagem) / 100;
            return calculos;
        }
        public double Desconto(double salario, double porcentagem)
        {
            double calculos;
            calculos = salario - (salario * porcentagem) / 100;

            return calculos;
        }
        public double Area(double largura,double altura)
        {
            double calculo;
            calculo = largura * altura;
            return calculo;
        }
        public double perimetro(double largura, double altura)
        {
            double calculo;
            calculo = 2 * (largura + altura);
            return calculo;
        }
        public double ValorDesconto(double preco, double percentual)
        {
            double calculo;
            calculo = preco = (preco * percentual) / 100;
            return calculo;
        }
        public double PrecoFinal(double preco, double percentual)
        {
            double calculo;
            calculo = preco - (preco * percentual) / 100;
            return calculo;
        }
        public double CalcularSalarioBruto(double valorHora,double horasTrabalhadas)
        {
            double calculo;
            calculo = (valorHora * horasTrabalhadas);
            return calculo;
        }
        public double CalcularSalarioLiquido(double salarioBruto,double percentualDesconto)
        {
            double calculo;
            calculo = salarioBruto - (salarioBruto * percentualDesconto) / 100;
            return calculo;
        }
    }
}
