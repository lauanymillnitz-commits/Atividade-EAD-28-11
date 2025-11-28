using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_28._11_EAD
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public Produto (string nome, double preco, int quantidade)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }
        public double CalcularTotal()
        {
            return Preco * Quantidade;
        }
          public void MostrarTotal()
        {
            double total = CalcularTotal();
            Console.WriteLine($"\nProduto: {Nome}");
            Console.WriteLine($"Preço unitário: R$ {Preco}");
            Console.WriteLine($"Quantidade: {Quantidade}");
            Console.WriteLine($"Valor total: R$ {total}");
        }
    }
}