using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Teste_Calculadora
{
    public class Testar
    {
        private readonly Calcular calc = new Calcular();
        [Fact]
       
        public void Testar_Soma()
        {
         double resultado = calc.Somar(9, 8);
         Assert.Equal(17, resultado);
  
        }
        
        
        
    }
    
}