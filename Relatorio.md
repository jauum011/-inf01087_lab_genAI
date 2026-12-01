# Gemini
# 01/12/2026
# Hydrogen nível de racícinio alto - pago


# PT1
# Prompt: "Estou em uma sala de aula ouvindo o professor dar aula de introdução a computação e ele falou sobre o teste de Tuting, me explique o que é, de forma objetiva, sabendo que sou aluno de ciencia da computação."
# Com os dois prompts diferentes, o Gemini explicou basicamente a mesma coisa, mas no segundo, tendo contexto e sabendo que sou aluno de CIC, foi mais formal e explicou melhor os temos usados.

# PT2
# Prompt: Gere um pequeno programa que: dada uma idade, verifica se a pessoa pode ou não andar nos brinquedos do parque de diversões, acompanhada dos pais ou não
# Código: 
def verificar_acesso(idade: int, acompanhado: bool) -> str:
    if idade < 4:
        return "Acesso negado: idade mínima para os brinquedos é 4 anos."
    elif 4 <= idade < 12:
        if acompanhado:
            return "Acesso liberado: permitido com acompanhamento dos responsáveis."
        else:
            return "Acesso negado: menores de 12 anos precisam de acompanhante."
    else:
        return "Acesso liberado: entrada individual permitida."


if __name__ == "__main__":
    try:
        idade = int(input("Digite a idade do visitante: "))
        resposta = input("Está acompanhado dos pais/responsáveis? (s/n): ").strip().lower()
        acompanhado = resposta == "s"

        status = verificar_acesso(idade, acompanhado)
        print(f"\nResultado: {status}")
    except ValueError:
        print("Erro: Digite um número inteiro válido para a idade.")
# A primeira função do código faz testes baseados na idade (mais de 4 anos mesmo com pais e mais de 12 sem pais) para saber se a criança pode ou não ir nos brinquedos. A main pede que escaneie do teclado a idade e se está acompanhado, verifica na função e gera um resultado. Caso dê erro, diz para digitar um número válido.
# O código foi razoavelmente bom e o Gemini usou parâmetros que não pedi, ele que escolheu. De qualquer forma, usou função, cuidou de um possível erro e da forma que a resposta seria dada pelo operador do teclado.

# Segundo prompt:
Gere um pequeno programa em C# que: dada uma idade, verifica se a pessoa pode ou não andar nos brinquedos do parque de diversões, acompanhada dos pais ou não. Você é um programador experiente, faça comentários no código onde achar necessário, dê exemplos de entrada e saída, faça tratamento de erros e verifique se há possíveis vulnerabilidades de segurança (se houver, trate-as).
# Segundo código: 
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

Exemplos de Entrada e SaídaExemplo 1: Idade dentro da faixa acompanhada (Sem acompanhante)Plaintext=== Sistema de Validação de Acesso ===
Digite a idade do visitante: 8
Está acompanhado dos pais ou responsáveis? (s/n): n

[Resultado]: Acesso negado: Menores de 12 anos precisam estar acompanhados.
Exemplo 2: Idade dentro da faixa acompanhada (Com acompanhante)Plaintext=== Sistema de Validação de Acesso ===
Digite a idade do visitante: 8
Está acompanhado dos pais ou responsáveis? (s/n): s

[Resultado]: Acesso liberado: Permitido apenas com acompanhamento.
Exemplo 3: Tratamento de erros de digitação e limitesPlaintext=== Sistema de Validação de Acesso ===
Digite a idade do visitante: vinte
[Erro]: Entrada inválida. Forneça um número inteiro entre 0 e 120.
Digite a idade do visitante: -5
[Erro]: Entrada inválida. Forneça um número inteiro entre 0 e 120.
Digite a idade do visitante: 15
[Resultado]: Acesso liberado: Entrada individual permitida.

Análise de Segurança e Tratamento de ErrosDenial of Service (DoS) por Exceção Não Tratada:Vulnerabilidade: Usar Convert.ToInt32() ou int.Parse() diretamente em entradas do usuário expõe o programa a crash de aplicação caso seja inserido texto alfanumérico ou valores maiores que int.MaxValue ($2^{31}-1$).Mitigação: O código usa int.TryParse(), que retorna false sem lançar exceções em falhas de parsing ou estouro de intervalo.Sanitização de Input (Null e Trim):Vulnerabilidade: Entradas nulas (null) originadas por interrupções da STDIN ou espaços desnecessários podem quebrar comparações de string.Mitigação: É utilizado Console.ReadLine()?.Trim().ToLower() para tolerar espaços em branco e padronizar caracteres em caixa baixa com prevenção contra ponteiro nulo.Validação de Limites de Domínio (Boundary Checking):Vulnerabilidade: Números negativos (ex: -10) ou idades biologicamente impossíveis (ex: 99999) podem causar comportamento inconsistente nas regras do sistema.Mitigação: Definida a constante IdadeMaximaHumana = 120 e verificação de piso idade < 0.

# 1: A segunda resposta foi muito mais certeira, o código ficou mais complexo e eficiente e tratou diversos erros. Também houve os exemplos, como pedido. 2: Foi fiel, sim. Tratou do problema da forma que pedi, fez comentários e tratou erros, muito mais próximo de um programador experiente. 3: Apesar do aumento no nível de complexidade do código, consegui sim. 4: Verifiquei manualmente pelo teste e, também, pela prática olhando o código.

