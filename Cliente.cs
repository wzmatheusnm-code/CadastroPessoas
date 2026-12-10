using System;

namespace CadastroPessoas
{
    public class Cliente : Pessoa
    {
        public string CodigoCliente { get; set; }

        public Cliente(string nome, int idade, string codigoCliente)
            : base(nome, idade)
        {
            CodigoCliente = codigoCliente;
        }

        public void ExibirDadosCliente()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + GetIdade());
            Console.WriteLine("Código: " + CodigoCliente);
        }
    }
}
