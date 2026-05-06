using RpgGame;

public class Program
{
    private static List<Personagem> personagens = new List<Personagem>();
    
    static void Main()
    {
        bool executando = true;

        while (executando)
        {
            Console.Clear();
            ExibirMenu();

            Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();

            Console.Clear();

            switch (opcao)
            {
                case "1":
                    VisualizarPersonagens();
                    Pausar();
                    break;

                case "2":
                    CriarPersonagem();
                    Pausar();
                    break;

                case "3":
                    RealizarAtaque();
                    Pausar();
                    break;
                
                case "4":
                    CurarPersonagem();
                    Pausar();
                    break;
                
                case "5":
                    MoverPersonagem();
                    Pausar();
                    break;
                
                case "6":
                    MoverPersonagemAteOutro();
                    Pausar();
                    break;
                
                case "7":
                    executando = false;
                    Console.WriteLine("Saindo do jogo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    Pausar();
                    break;
            }
        }
    }
    
    static void ExibirMenu()
    {
        Console.WriteLine("=== MENU RPG ===");
        Console.WriteLine("1 - Visualizar personagens");
        Console.WriteLine("2 - Criar personagem");
        Console.WriteLine("3 - Realizar ataque");
        Console.WriteLine("4 - Curar personagem");
        Console.WriteLine("5 - Mover personagem");
        Console.WriteLine("6 - Mover personagem até outro");
        Console.WriteLine("7 - Sair");
        Console.WriteLine();
    }

    static void VisualizarPersonagens()
    {
        Console.WriteLine("=== PERSONAGENS ===");

        for (int i = 0; i < personagens.Count; i++)
        {
            var p = personagens[i];
            // Console.WriteLine($"{i + 1}. {p.Nome} - Vida: {p.Vida} - Ataque: {p.Ataque}");
        }
    }

    static void CriarPersonagem()
    {
        Console.WriteLine("=== CRIAR PERSONAGEM ===");
        
        Console.WriteLine("Digite o nome do personagem: ");
        var nome = Console.ReadLine();
        
        Console.WriteLine("Digite o tipo do personagem: ");
        var tipo = Console.ReadLine();
        
        Console.WriteLine("Digite o poder de ataque do personagem: ");
        var ataque = Console.ReadLine();
        
        // to-do...
        
        Console.WriteLine($"Personagem '{nome}' criado com sucesso!");
    }

    static void RealizarAtaque()
    {
        Console.WriteLine("=== ATAQUE ===");
        
        Console.WriteLine("Digite o nome do atacante: ");
        var atacante = Console.ReadLine();
        
        Console.WriteLine("Digite o nome do alvo: ");
        var alvo = Console.ReadLine();

        Console.WriteLine($"{atacante} irá atacar {alvo}...");
        
        // to-do...
    }
    
    static void CurarPersonagem()
    {
        Console.WriteLine("=== CURA ===");
        
        Console.WriteLine("Digite o nome do curandeiro: ");
        var curandeiro = Console.ReadLine();
        
        Console.WriteLine("Digite o nome do alvo: ");
        var alvo = Console.ReadLine();

        Console.WriteLine($"{curandeiro} irá curar {alvo}...");
        
        // to-do...
    }
    
    static void MoverPersonagem()
    {
        Console.WriteLine("=== MOVER POSICAO ===");
        
        Console.WriteLine("Digite o nome do personagem: ");
        var personagem = Console.ReadLine();
        
        Console.WriteLine("Digite a posicao X: ");
        var x = Console.ReadLine();
        
        Console.WriteLine("Digite a posicao Y: ");
        var y = Console.ReadLine();

        Console.WriteLine($"{personagem} irá mover para {x}, {y}...");
        
        // to-do...
    }
    
    static void MoverPersonagemAteOutro()
    {
        Console.WriteLine("=== JUNTAR PERSONAGENS ===");
        
        Console.WriteLine("Digite o nome do personagem: ");
        var personagem = Console.ReadLine();
        
        Console.WriteLine("Digite o nome do personagem ALVO: ");
        var alvo = Console.ReadLine();

        Console.WriteLine($"{personagem} irá mover para posicao do {alvo}...");
        
        // to-do...
    }

    static void Pausar()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }
}
