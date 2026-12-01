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