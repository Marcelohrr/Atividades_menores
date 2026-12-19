using System;
using System.IO;

// Classe criada em sala, conforme orientações do professor
public class Peca
{
    private int[,] matriz;
    private int orientacao;

    // Construtor que define a próxima peça, sendo o tipo um número aleatório de 1 a 7
    public Peca(int tipo)
    {
        switch (tipo)
        {
            case 1:
                matriz = new int[3, 3]
                {
                    { 0, 1, 0 },
                    { 0, 1, 0 },
                    { 0, 1, 0 }
                };
                break;
            case 2:
                matriz = new int[3, 3]
                {
                    { 1, 0, 0 },
                    { 1, 0, 0 },
                    { 1, 1, 0 }
                };
                break;
            case 3:
                matriz = new int[3, 3]
                {
                    { 0, 0, 1 },
                    { 0, 0, 1 },
                    { 0, 1, 1 }
                };
                break;
            case 4:
                matriz = new int[3, 3]
                {
                    { 1, 1, 1 },
                    { 0, 1, 0 },
                    { 0, 0, 0 }
                };
                break;
            case 5:
                matriz = new int[3, 3]
                {
                    { 1, 1, 0 },
                    { 0, 1, 1 },
                    { 0, 0, 0 }
                };
                break;
            case 6:
                matriz = new int[3, 3]
                {
                    { 0, 1, 1 },
                    { 1, 1, 0 },
                    { 0, 0, 0 }
                };
                break;
            case 7:
                matriz = new int[3, 3]
                {
                    { 1, 1, 0 },
                    { 1, 1, 0 },
                    { 0, 0, 0 }
                };
                break;
        }

        orientacao = 0;
    }

    public void RotacionarHorario()
    {
        int n = matriz.GetLength(0);
        int[,] nova = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                nova[j, n - 1 - i] = matriz[i, j];
        }

        matriz = nova;
        orientacao = (orientacao + 90) % 360;
    }

    public void RotacionarAntihorario()
    {
        int n = matriz.GetLength(0);
        int[,] nova = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                nova[n - 1 - j, i] = matriz[i, j];
        }

        matriz = nova;
        orientacao = (orientacao + 270) % 360;
    }

    public int[,] Matriz
    {
        get { return matriz; }
    }
}

public class Tabuleiro
{
    private int[,] matriz;
    private Peca peca;
    private int linha;
    private int coluna;
    private int pontuacao;
    private string nome;
    private bool fimDeJogo;
    private Random rnd;

    public Tabuleiro()
    {
        matriz = new int[20, 10];
        rnd = new Random();
        pontuacao = 0;
        fimDeJogo = false;

        Console.Write("Digite seu nome: ");
        nome = Console.ReadLine();

        if (nome == "")
            nome = "Jogador";

        nome = nome.Replace(';', ','); // Substitui o caractere ';', que é usado para registro de pontuação

        CriarPeca();
    }

    private void CriarPeca()
    {
        peca = new Peca(rnd.Next(1, 8)); // Define o tipo da peça 

        // Definição da posição inicial das peças
        linha = 0;
        coluna = 4;

         // Derrota do jogador
        if (VerificarColisao(linha, coluna))
            fimDeJogo = true;
    }

    private bool VerificarColisao(int novaLinha, int novaColuna)
    {
        int[,] forma = peca.Matriz; // Acessa a propriedade Matriz da peça

        // Percorre a matriz da peça
        for (int i = 0; i < forma.GetLength(0); i++)
        {
            for (int j = 0; j < forma.GetLength(1); j++)
            {
                if (forma[i, j] == 1)
                {
                    // Define a posição da peça no tabuleiro a partir da linha e da coluna iniciais
                    int l = novaLinha + i;
                    int c = novaColuna + j;

                    if (l < 0 || l >= 20 || c < 0 || c >= 10) // Verifica limites do tabuleiro
                        return true;

                    if (matriz[l, c] == 1) // Verifica se a posição que a peça deve assumir já está preenchida
                        return true;
                }
            }
        }

        return false;
    }

    // Move a peça horizontalmente
    private void Mover(int direcao)
    {
        if (!VerificarColisao(linha, coluna + direcao)) // Verifica colisão começando com uma coluna à esquerda ou à direita. Se houver colisão, nada acontece
            coluna += direcao;
    }

    // Desce a peça uma posição
    private void Descer()
    {
        if (!VerificarColisao(linha + 1, coluna)) // Verifica colisão começando com uma linha abaixo
            linha++;
        else // Se houver colisão: fixa peça, verifica se alguma linha foi completa e cria nova peça
        {
            FixarPeca();
            VerificarLinhas();
            CriarPeca();
        }
    }

    // Rotaciona a peça no sentido horário
    private void GirarHorario()
    {
        peca.RotacionarHorario();

        if (VerificarColisao(linha, coluna)) // Se houver colisão, desfaz a rotação
            peca.RotacionarAntihorario();
    }

    // Rotaciona a peça no sentido anti-horário
    private void GirarAntihorario()
    {
        peca.RotacionarAntihorario();

        if (VerificarColisao(linha, coluna)) // Se houver colisão, desfaz a rotação
            peca.RotacionarHorario();
    }

    // Fixa a peça no tabuleiro
    private void FixarPeca()
    {
        int[,] forma = peca.Matriz;

        for (int i = 0; i < forma.GetLength(0); i++)
        {
            for (int j = 0; j < forma.GetLength(1); j++)
            {
                if (forma[i, j] == 1)
                    matriz[linha + i, coluna + j] = 1;
            }
        }
    }

    // Verifica e remove linhas completas
    private void VerificarLinhas()
    {
        int linhasRemovidas = 0; // Contador de linhas removidas durante uma única execução do método

        for (int i = 19; i >= 0; i--) // Percorre as linhas de baixo para cima
        {
            bool completa = true;

            for (int j = 0; j < 10; j++)
            {
                if (matriz[i, j] == 0)
                {
                    completa = false;
                    break;
                }
            }

            if (completa)
            {
                linhasRemovidas++;

                // Move as linhas superiores para baixo
                for (int l = i; l > 0; l--) // `int l = i`: começa na linha que acabou de ser identificada como completa; `l > 0`: continua enquanto não chegar à linha 1
                {
                    for (int c = 0; c < 10; c++)
                        matriz[l, c] = matriz[l - 1, c]; // A linha atual é preenchida com a linha superior
                }

                // A linha 0 é preenchida com zeros
                for (int c = 0; c < 10; c++)
                    matriz[0, c] = 0;

                // Verifica novamente a mesma posição, cujo conteúdo foi excluído e substituído pelo de uma nova linha
                i++;
            }
        }

        // Calcula a pontuação, com incremento por linhas removidas em uma única jogada
        switch (linhasRemovidas)
        {
            case 1:
                pontuacao += 100;
                break;
            case 2:
                pontuacao += 300; // 200 pontos de acréscimo por linha adicional
                break;
            case 3: // Máximo de 3, já que as peças ocupam uma matriz 3x3
                pontuacao += 500;
                break;
        }
    }

    // Exibe o tabuleiro e a peça atual
    public void Exibir()
    {
        Console.Clear();

        Console.WriteLine("====================");
        Console.WriteLine("       TETRIS");
        Console.WriteLine("====================");
        Console.WriteLine("Jogador: " + nome); // Exibe nome do jogador atual
        Console.WriteLine("Pontuacao: " + pontuacao); // Exibe pontuação do jogador atual
        Console.WriteLine();

        Console.WriteLine("← - Esquerda");
        Console.WriteLine("→ - Direita");
        Console.WriteLine("X - Girar horario");
        Console.WriteLine("Z - Girar anti-horario");
        Console.WriteLine("↓ - Descer");
        Console.WriteLine("Esc - Sair");
        Console.WriteLine();

        int[,] forma = peca.Matriz;

        for (int i = 0; i < 20; i++)
        {
            Console.Write("|"); // Limite de começo de linha do tabuleiro

            for (int j = 0; j < 10; j++)
            {
                bool ocupado = matriz[i, j] == 1; // `true` se já houver um bloco fixo no tabuleiro

                if (!ocupado)
                {
                    // Verifica se a peça atual ocupa esta posição
                    for (int l = 0; l < forma.GetLength(0); l++)
                    {
                        for (int c = 0; c < forma.GetLength(1); c++)
                        {
                            if (forma[l, c] == 1 && linha + l == i && coluna + c == j) // Se há um bloco na matriz da peça e se esse bloco coincide com a posição atual do tabuleiro
                                ocupado = true;
                        }
                    }
                }

                if (ocupado)
                    Console.Write("[]");
                else
                    Console.Write("  ");
            }

            Console.WriteLine("|"); // Limite de fim de linha do tabuleiro
        }

        Console.WriteLine("----------------------"); // Base do tabuleiro
    }

    // Controla a execução do jogo
    public void Executar()
    {
        ConsoleKey tecla;

        while (!fimDeJogo) // Loop interrompido pela saída ou derrota do jogador
        {
            Exibir();

            tecla = Console.ReadKey(true).Key;

            switch (tecla)
            {
                case ConsoleKey.LeftArrow:
                    Mover(-1);
                    break;

                case ConsoleKey.RightArrow:
                    Mover(1);
                    break;

                case ConsoleKey.X:
                    GirarHorario();
                    break;

                case ConsoleKey.Z:
                    GirarAntihorario();
                    break;

                case ConsoleKey.DownArrow:
                    Descer();
                    break;

                case ConsoleKey.Escape:
                    fimDeJogo = true;
                    break;
            }
        }

        Console.Clear();

        Console.WriteLine("====================");
        Console.WriteLine("    FIM DE JOGO!");
        Console.WriteLine("====================");
        Console.WriteLine("Jogador: " + nome);
        Console.WriteLine("Pontuacao final: " + pontuacao);

        SalvarPontuacao();
        ExibirPontuacoes();
    }

    // Registra o nome e a pontuação no arquivo
    private void SalvarPontuacao()
    {
        using (StreamWriter escritor = new StreamWriter("scores.txt", true))
        {
            escritor.WriteLine(nome + ";" + pontuacao);
        }

        Console.WriteLine();
        Console.WriteLine("Pontuacao registrada em scores.txt");
    }

    // Lê e exibe os registros anteriores
    private void ExibirPontuacoes()
    {
        Console.WriteLine();
        Console.WriteLine("~*~*~ PONTUAÇÕES ~*~*~");

        if (File.Exists("scores.txt"))
        {
            using (StreamReader leitor = new StreamReader("scores.txt"))
            {
                string registro;

                while ((registro = leitor.ReadLine()) != null)
                {
                    string[] dados = registro.Split(';');
                    string nome = dados[0];
                    string pontuacao = dados[1];

                    Console.WriteLine($"{nome}: {pontuacao} pontos");
                }
            }
        }

        Console.WriteLine("~*~*~*~*~*~*~*~*~*~*~*~");
    }
}

class Program
{
    static void Main()
    {
        Tabuleiro tabuleiro = new Tabuleiro(); // Instancia um tabuleiro
        tabuleiro.Executar(); // Executa o jogo
    }
}