using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Teste_Calculadora
{
    public class Test1
    {

        private readonly Calcular calc = new Calcular();
        [Fact]
        public void est_Imposto(){

        
        Console.WriteLine("Digite a quantidade para calcular a quantidade de imposto total a ser pago:");
        double qtd = double.Parse(Console.ReadLine());
        double imposto = qtd *0.10;

        }
    }
}