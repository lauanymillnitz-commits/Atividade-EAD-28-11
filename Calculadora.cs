using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_28._11_EAD
{
    public class Calculadora
    {
        public int A;
        public int B;

        public int Somar()
        {
            return A + B;
        }

        public int Subtrair()
        {
            return A - B;
        }

        public int Multiplicar()
        {
            return A * B;
        }

        public double Dividir()
        {
            if (B == 0)
            {
                Console.WriteLine("Erro: divisão por zero!");
                return 0;
            }

            return (double)A / B;
        }
        public void Resuldado()
        {
             Console.WriteLine("");
        }
    }
}
