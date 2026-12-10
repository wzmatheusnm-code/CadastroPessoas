using System;

namespace CadastroPessoas
{
    public abstract class Pessoa
    {
        private string nome;

        public string GetNome()
        {
            return nome;
        }

        public void SetNome(string novoNome)
        {
            nome = novoNome;
        }

        private int idade;

        public int Idade
        {
            get
            {
                return idade;
            }
            set
            {
                if (value >= 0)
                {
                    idade = value;
                }
            }
        }

        public Pessoa(string nome, int idade)
        {
            SetNome(nome);
            Idade = idade;
        }

        public virtual void Apresentar()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
        }

        public void Apresentar(bool mostrarTipo)
        {
            Apresentar();

            if (mostrarTipo)
            {
                Console.WriteLine("Tipo: Pessoa");
            }
        }
    }
}
