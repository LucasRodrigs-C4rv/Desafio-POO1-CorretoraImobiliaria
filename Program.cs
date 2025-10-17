using System;
using System.Collections.Generic;
using CorretoraImobiliaria;

namespace CorretoraImobiliaria
{
    class Program
    {
        static void Main()
        {
            List<Imovel> imoveis = new List<Imovel>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== SISTEMA DE ALUGUEL - CORRETORA IMOBILIÁRIA =====");
                Console.WriteLine("1. Cadastrar Casa");
                Console.WriteLine("2. Cadastrar Apartamento");
                Console.WriteLine("3. Listar Imóveis");
                Console.WriteLine("4. Alugar Imóvel");
                Console.WriteLine("5. Disponibilizar Imóvel");
                Console.WriteLine("6. Calcular Aluguel");
                Console.WriteLine("7. Deletar Imóvel");
                Console.WriteLine("0. Sair");
                Console.Write("\nEscolha uma opção: ");

                string opcao = Console.ReadLine()!;
                if (opcao == "0") break;

                
            }
        }
    }
}
