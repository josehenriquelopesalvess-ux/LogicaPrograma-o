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

    }
}
