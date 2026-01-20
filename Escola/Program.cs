using Escola.Data;
using Escola.Models;

class Program
{
    static void Main()
    {
        var repo = new AlunoRepository();

        while (true)
        {
            Console.WriteLine("\n1 - Inserir");
            Console.WriteLine("2 - Listar");
            Console.WriteLine("3 - Atualizar");
            Console.WriteLine("4 - Deletar");
            Console.WriteLine("0 - Sair");

            string op = Console.ReadLine();

            try
            {
                switch (op)
                {
                    case "1":
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();

                        Console.Write("Idade: ");
                        int idade = int.Parse(Console.ReadLine());

                        repo.Inserir(new Alunos { Nome = nome, Idade = idade });
                        Console.WriteLine("Aluno inserido com sucesso!");
                        break;

                    case "2":
                        var alunos = repo.Listar();
                        foreach (var a in alunos)
                            Console.WriteLine($"{a.Id} - {a.Nome} ({a.Idade})");
                        break;

                    case "3":
                        Console.Write("ID: ");
                        int idUp = int.Parse(Console.ReadLine());

                        Console.Write("Novo nome: ");
                        string novoNome = Console.ReadLine();

                        Console.Write("Nova idade: ");
                        int novaIdade = int.Parse(Console.ReadLine());

                        repo.Atualizar(new Alunos
                        {
                            Id = idUp,
                            Nome = novoNome,
                            Idade = novaIdade
                        });

                        Console.WriteLine("Aluno atualizado!");
                        break;

                    case "4":
                        Console.Write("ID: ");
                        int idDel = int.Parse(Console.ReadLine());

                        repo.Deletar(idDel);
                        Console.WriteLine("Aluno removido!");
                        break;

                    case "0":
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
        }
    }
}