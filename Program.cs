namespace CadastroAlunos
{
    internal class Program
    {
        
        
            static List<Aluno> alunos = new List<Aluno>();

            static void Main(string[] args)
            {
                int opcao;

                do
                {
                    Console.Clear();

                    Console.WriteLine("========= CADASTRO DE ALUNOS =========");
                    Console.WriteLine("1 - Cadastrar aluno");
                    Console.WriteLine("2 - Remover aluno");
                    Console.WriteLine("3 - Listar alunos");
                    Console.WriteLine("4 - Listar por nome");
                    Console.WriteLine("5 - Listar por idade");
                    Console.WriteLine("6 - Buscar pela primeira letra");
                    Console.WriteLine("7 - Buscar aluno por CPF");
                    Console.WriteLine("0 - Sair");
                    Console.Write("Escolha: ");

                    opcao = int.Parse(Console.ReadLine());

                    switch (opcao)
                    {
                        case 1:
                            Cadastrar();
                            break;

                        case 2:
                            Remover();
                            break;

                        case 3:
                            Listar();
                            break;

                        case 4:
                            ListarPorNome();
                            break;

                        case 5:
                            ListarPorIdade();
                            break;

                        case 6:
                            BuscarPrimeiraLetra();
                            break;

                        case 7:
                            BuscarCPF();
                            break;
                    }

                } while (opcao != 0);
            }

            static void Cadastrar()
            {
                Console.Clear();

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("CPF: ");
                string cpf = Console.ReadLine();

                if (alunos.Any(x => x.CPF == cpf))
                {
                    Console.WriteLine("CPF já cadastrado.");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Data de nascimento (dd/mm/aaaa): ");

                DateTime data = DateTime.Parse(Console.ReadLine());

                alunos.Add(new Aluno
                {
                    Nome = nome,
                    CPF = cpf,
                    DataNascimento = data
                });

                Console.WriteLine("Aluno cadastrado com sucesso.");
                Console.ReadKey();
            }

            static void Remover()
            {
                Console.Clear();

                Console.Write("CPF: ");

                string cpf = Console.ReadLine();

                var aluno = alunos.FirstOrDefault(x => x.CPF == cpf);

                if (aluno == null)
                {
                    Console.WriteLine("Aluno não encontrado.");
                }
                else
                {
                    alunos.Remove(aluno);
                    Console.WriteLine("Aluno removido.");
                }

                Console.ReadKey();
            }

            static void Listar()
            {
                Console.Clear();

                foreach (var aluno in alunos)
                {
                    Console.WriteLine("--------------------------------");
                    Console.WriteLine("Nome : " + aluno.Nome);
                    Console.WriteLine("Idade: " + aluno.Idade);
                    Console.WriteLine("CPF  : " + aluno.CPF);
                }

                Console.ReadKey();
            }

            static void ListarPorNome()
            {
                Console.Clear();

                var lista = alunos.OrderBy(x => x.Nome);

                foreach (var aluno in lista)
                {
                    Console.WriteLine(aluno.Nome + " - " + aluno.Idade);
                }

                Console.ReadKey();
            }

            static void ListarPorIdade()
            {
                Console.Clear();

                var lista = alunos.OrderBy(x => x.Idade);

                foreach (var aluno in lista)
                {
                    Console.WriteLine(aluno.Nome + " - " + aluno.Idade);
                }

                Console.ReadKey();
            }

            static void BuscarPrimeiraLetra()
            {
                Console.Clear();

                Console.Write("Digite uma letra: ");

                string letra = Console.ReadLine();

                var lista = alunos.Where(x => x.Nome.StartsWith(letra,
                    StringComparison.OrdinalIgnoreCase));

                foreach (var aluno in lista)
                {
                    Console.WriteLine(aluno.Nome + " - " + aluno.Idade);
                }

                Console.ReadKey();
            }

            static void BuscarCPF()
            {
                Console.Clear();

                Console.Write("CPF: ");

                string cpf = Console.ReadLine();

                var aluno = alunos.FirstOrDefault(x => x.CPF == cpf);

                if (aluno == null)
                {
                    Console.WriteLine("Aluno não encontrado.");
                }
                else
                {
                    Console.WriteLine("Nome: " + aluno.Nome);
                    Console.WriteLine("Idade: " + aluno.Idade);
                    Console.WriteLine("CPF: " + aluno.CPF);
                    Console.WriteLine("Matrícula: " + aluno.Matricula);
                }

                Console.ReadKey();
            }
    }
}
