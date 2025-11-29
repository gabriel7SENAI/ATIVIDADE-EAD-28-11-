using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE_EAD__28_11_
{
    public class Calculadora
    {
        public int Somar(int a, int b)
        {
            return a + b;
        }
        public int Subtrair(int a, int b)
        {
            return a - b;
        }
        public int Multiplicar(int a, int b)
        {
            return a * b;
        }
        public int Dividir(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("não é possível dividir por zero");
                return 00000;
            }
            return a / b;
        }
    }
}