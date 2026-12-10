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

            Console.ReadKey();
        }
    }
}
