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

        public Cliente(string nome, int idade)
            : base(nome, idade)
        {
            CodigoCliente = "SEM-CODIGO";
        }

        public void ExibirDadosCliente()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Código: " + CodigoCliente);
        }

        public override void Apresentar()
        {
            Console.WriteLine("Cliente: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Código: " + CodigoCliente);
        }
    }
}
