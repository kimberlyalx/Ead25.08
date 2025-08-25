// Utils/Database.cs
public static class Database
{
    public static string ConnectionString = @"Server=SEU_SERVIDOR_SQL;Database=CinemaDB;Trusted_Connection=True;";
}
// Program.cs
class Program
{
    static FilmeRepositorio filmeRepo = new FilmeRepositorio();
    static SessaoRepositorio sessaoRepo = new SessaoRepositorio();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU CINEMA ---");
            Console.WriteLine("1. Cadastrar Filme");
            Console.WriteLine("2. Listar Filmes");
            Console.WriteLine("3. Atualizar Filme");
            Console.WriteLine("4. Excluir Filme");
            Console.WriteLine("5. Cadastrar Sessão");
            Console.WriteLine("6. Listar Sessões de um Filme");
            Console.WriteLine("7. Atualizar Sessão");
            Console.WriteLine("8. Excluir Sessão");
            Console.WriteLine("9. Sair");

            Console.Write("Escolha: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarFilme(); break;
                case "2": ListarFilmes(); break;
                case "3": AtualizarFilme(); break;
                case "4": ExcluirFilme(); break;
                case "5": CadastrarSessao(); break;
                case "6": ListarSessoes(); break;
                case "7": AtualizarSessao(); break;
                case "8": ExcluirSessao(); break;
                case "9": return;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }

    static void CadastrarFilme()
    {
        Console.Write("Título: ");
        var titulo = Console.ReadLine();
        Console.Write("Gênero: ");
        var genero = Console.ReadLine();
        Console.Write("Ano: ");
        var ano = int.Parse(Console.ReadLine());

        filmeRepo.Cadastrar(new Filme { Titulo = titulo, Genero = genero, Ano = ano });
        Console.WriteLine("Filme cadastrado!");
    }

    static void ListarFilmes()
    {
        var filmes = filmeRepo.Listar();
        foreach (var f in filmes)
        {
            Console.WriteLine($"{f.IdFilme}: {f.Titulo} - {f.Genero} ({f.Ano})");
        }
    }

    static void AtualizarFilme()
    {
        ListarFilmes();
        Console.Write("ID do Filme: ");
        var id = int.Parse(Console.ReadLine());
        Console.Write("Novo Título: ");
        var titulo = Console.ReadLine();
        Console.Write("Novo Gênero: ");
        var genero = Console.ReadLine();
        Console.Write("Novo Ano: ");
        var ano = int.Parse(Console.ReadLine());

        filmeRepo.Atualizar(new Filme { IdFilme = id, Titulo = titulo, Genero = genero, Ano = ano });
        Console.WriteLine("Filme atualizado!");
    };