using System;

namespace CadastroPessoas
{
    public class Gerente : Funcionario
    {
        public string Departamento;

        public Gerente(string nome, int idade, decimal salario, string departamento)
            : base(nome, idade, salario)
        {
            Departamento = departamento;
        }

        public void ExibirDadosGerente()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Salário: " + Salario);
            Console.WriteLine("Departamento: " + Departamento);
        }

        public override void Apresentar()
        {
            Console.WriteLine("Gerente: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Salário: " + Salario);
            Console.WriteLine("Departamento: " + Departamento);
        }
    }
}
