using System;

namespace CadastroPessoas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente(
                "Ana Souza",
                28,
                "CLI-001");

            Funcionario funcionario = new Funcionario(
                "Carlos Lima",
                35,
                4500.00m);

            Gerente gerente = new Gerente(
                "Marina Alves",
                42,
                7000.00m,
                "Tecnologia");

            Console.WriteLine("=== CLIENTE ===");
            cliente.ExibirDadosCliente();

            Console.WriteLine("=== FUNCIONARIO ===");
            funcionario.ExibirDadosFuncionario();

            Console.WriteLine("=== GERENTE ===");
            gerente.ExibirDadosGerente();

            // Propriedade automática
            Console.WriteLine();
            cliente.CodigoCliente = "CLI-002";
            Console.WriteLine("Código do cliente: " + cliente.CodigoCliente);

            // Propriedade completa: atribuir e ler idade
            cliente.Idade = 29;
            Console.WriteLine("Idade do cliente: " + cliente.Idade);

            // Validação: idade negativa é ignorada
            cliente.Idade = -2;
            Console.WriteLine("Idade após tentar -2: " + cliente.Idade);

            // Sobrecarga: mesmo método, argumentos diferentes
            Console.WriteLine();
            cliente.Apresentar();
            cliente.Apresentar(true);

            // Sobrecarga de construtor: duas formas de criar Cliente
            Console.WriteLine();
            Cliente clienteSemCodigo = new Cliente("Bruno Lima", 31);
            clienteSemCodigo.Apresentar();

            // Sobrescrita: referências do tipo Pessoa
            Pessoa pessoaCliente = cliente;
            Pessoa pessoaFuncionario = funcionario;
            Pessoa pessoaGerente = gerente;

            Console.WriteLine();
            pessoaCliente.Apresentar();
            Console.WriteLine();
            pessoaFuncionario.Apresentar();
            Console.WriteLine();
            pessoaGerente.Apresentar();

            Console.ReadKey();
        }
    }
}
