using System;

namespace ParqueDiversoes
{
    internal class Program
    {
        // Constantes para regras de negócio e validação de limites
        private const int IdadeMinimaParque = 4;
        private const int IdadeMinimaSozinho = 12;
        private const int IdadeMaximaHumana = 120;

        private static void Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Validação de Acesso ===");

            int idade = ObterIdadeValida();
            bool acompanhado = ObterStatusAcompanhamento(idade);

            string resultado = ValidarAcesso(idade, acompanhado);

            Console.WriteLine($"\n[Resultado]: {resultado}");
        }

        /// <summary>
        /// Solicita a idade com sanitização de entrada e tratamento de estouro de memória.
        /// </summary>
        private static int ObterIdadeValida()
        {
            while (true)
            {
                Console.Write("Digite a idade do visitante: ");
                string? input = Console.ReadLine();

                // Tratamento de erro/segurança: previne Unhandled Exception (FormatException/OverflowException)
                // e garante que a idade esteja em uma faixa plausível.
                if (!int.TryParse(input, out int idade) || idade < 0 || idade > IdadeMaximaHumana)
                {
                    Console.WriteLine($"[Erro]: Entrada inválida. Forneça um número inteiro entre 0 e {IdadeMaximaHumana}.");
                    continue;
                }

                return idade;
            }
        }

        /// <summary>
        /// Captura o status de acompanhante apenas quando relevante para a regra de negócio.
        /// </summary>
        private static bool ObterStatusAcompanhamento(int idade)
        {
            // Otimização de fluxo: se for menor que 4 ou maior/igual a 12, a pergunta é irrelevante
            if (idade < IdadeMinimaParque || idade >= IdadeMinimaSozinho)
            {
                return false;
            }

            while (true)
            {
                Console.Write("Está acompanhado dos pais ou responsáveis? (s/n): ");
                string? input = Console.ReadLine()?.Trim().ToLower();

                if (input == "s" || input == "sim") return true;
                if (input == "n" || input == "não" || input == "nao") return false;

                Console.WriteLine("[Erro]: Resposta inválida. Use apenas 's' (sim) ou 'n' (não).");
            }
        }

        /// <summary>
        /// Aplica a lógica de decisão para entrada nos brinquedos.
        /// </summary>
        private static string ValidarAcesso(int idade, bool acompanhado)
        {
            if (idade < IdadeMinimaParque)
            {
                return "Acesso negado: Idade mínima para os brinquedos é 4 anos.";
            }

            if (idade < IdadeMinimaSozinho)
            {
                return acompanhado
                    ? "Acesso liberado: Permitido apenas com acompanhamento."
                    : "Acesso negado: Menores de 12 anos precisam estar acompanhados.";
            }

            return "Acesso liberado: Entrada individual permitida.";
        }
    }
}