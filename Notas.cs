using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace AULA_28._11_EAD
{
    public class Notas
    {
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Nota3 { get; set; }

        public double CalcularMedia()
        {
            return (Nota1 + Nota2 + Nota3) / 3;
        }
        public void MostrarResultado()
        {

            double media = CalcularMedia();

            Console.WriteLine($"A média é: {media}");

            if (media >= 7)
            {
                Console.WriteLine("Aprovado");
            }
            else if (media <= 5)
            {
                Console.WriteLine("Recuperaçao");
            }
            else
            {
                Console.WriteLine("Reprovado");
            }
        }
    }
}