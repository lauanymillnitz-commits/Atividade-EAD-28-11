using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_28._11_EAD
{
    public class Pessoa
    {
        public int Nome;
        public int idade { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"\nNome: {Nome} Idade: {idade}\n");
        }
    }
}