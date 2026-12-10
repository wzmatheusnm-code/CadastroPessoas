using System;

namespace CadastroPessoas
{
    public class Funcionario : Pessoa
    {
        public decimal Salario;

        public Funcionario(string nome, int idade, decimal salario)
            : base(nome, idade)
        {
            Salario = salario;
        }

        public void ExibirDadosFuncionario()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Salário: " + Salario);
        }

        public override void Apresentar()
        {
            Console.WriteLine("Funcionário: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Salário: " + Salario);
        }
    }
}
