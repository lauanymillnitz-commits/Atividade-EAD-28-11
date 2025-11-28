using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace AULA_28._11_EAD
{
    public class ContaBancaria
    {
       public int NumConta;
          public double saldo { get; set; }

          public void Depositar(double valor)
        {
            saldo += valor;
            Console.WriteLine("Depósito realizado");
        }
        public void Sacar(double valor)
        {
            if(valor <= saldo)
            {
                saldo -= valor;
                Console.WriteLine("saque realizado");
            }
            else
            {
                Console.WriteLine("saldo insuficiente");
            }
        }
            public void ExibirSaldo()
        {
              Console.WriteLine($"Saldo: {saldo}");
        }
        }
    }
