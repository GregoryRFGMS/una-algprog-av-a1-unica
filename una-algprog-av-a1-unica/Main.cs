using System;

class MainClass
{
    static void Main()
    {
        Console.Write("Digite o nome do profissional: ");
        string nome = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Digite o cargo (Cientista, Engenheiro, Zelador, Administrativo): ");
        string cargo = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Digite o nível de acesso (1-10): ");
        bool acessoValido = int.TryParse(Console.ReadLine(), out int nivelAcesso);

        Console.Write("Digite o nível de sigilo da área (1-10): ");
        bool sigiloValido = int.TryParse(Console.ReadLine(), out int nivelSigilo);

        Console.WriteLine();

        if (!acessoValido || nivelAcesso < 1 || nivelAcesso > 10)
        {
            Console.WriteLine("Erro: Nível de acesso inválido.");
            return;
        }

        bool acessoPermitido = nivelAcesso >= nivelSigilo;
        bool alertaSeguranca = nivelAcesso < 3 && nivelSigilo > 7;

        if (acessoPermitido)
        {
            Console.WriteLine($"{nome} ({cargo}) - ACESSO PERMITIDO.");
            Console.WriteLine($"Saldo de autoridade: {nivelAcesso - nivelSigilo}.");
        }
        else
        {
            Console.WriteLine($"{nome} ({cargo}) - ACESSO NEGADO.");
        }

        if (alertaSeguranca)
        {
            Console.WriteLine("ALERTA: Tentativa de acesso indevida detectada!");
        }
    }
}