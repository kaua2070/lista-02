public static class AtividadesCondicionais
{
    public static void Atividade1()
    {
        Console.Write("Escreva sua idade: ");
        int idade = int.Parse(Console.ReadLine()!);

        if (idade >= 16)
        {
            Console.WriteLine("Entrada liberada.");
        }
        else
        {
            Console.WriteLine("Entrada permitida somente com um responsável.");
        }
    }

    public static void Atividade2()
    {
        Console.Write("Informe a nota final: ");
        int nota = int.Parse(Console.ReadLine()!);

        if (nota >= 7)
        {
            Console.WriteLine("Estudante aprovado.");
        }
        else if (nota >= 5)
        {
            Console.WriteLine("Estudante em recuperação.");
        }
        else
        {
            Console.WriteLine("Estudante reprovado.");
        }
    }

    public static void Atividade3()
    {
        Console.Write("Informe a temperatura atual: ");
        int temperatura = int.Parse(Console.ReadLine()!);

        if (temperatura < 18)
        {
            Console.WriteLine("Ambiente frio.");
        }
        else if (temperatura <= 26)
        {
            Console.WriteLine("Ambiente confortável.");
        }
        else
        {
            Console.WriteLine("Ambiente quente.");
        }
    }

    public static void Atividade4()
    {
        Console.Write("Informe o valor total da compra: ");
        int valor = int.Parse(Console.ReadLine()!);

        double desconto = 0;

        if (valor >= 200)
        {
            desconto = valor * 0.10;
        }

        double valorFinal = valor - desconto;

        Console.WriteLine($"Valor original: R$ {valor}");
        Console.WriteLine($"Desconto aplicado: R$ {desconto}");
        Console.WriteLine($"Valor final: R$ {valorFinal}");
    }

    public static void Atividade5()
    {
        Console.Write("Informe a quantidade de tarefas concluídas: ");
        int tarefas = int.Parse(Console.ReadLine()!);

        if (tarefas >= 50)
        {
            Console.WriteLine("Meta atingida.");
            Console.WriteLine($"Tarefas concluídas: {tarefas}");
        }
        else
        {
            int faltaram = 50 - tarefas;

            Console.WriteLine("Meta não atingida.");
            Console.WriteLine($"Faltaram {faltaram} tarefas.");
        }
    }

    public static void Atividade6()
    {
        Console.Write("Informe a idade: ");
        int idade = int.Parse(Console.ReadLine()!);

        if (idade <= 11)
        {
            Console.WriteLine("Faixa etária: criança.");
        }
        else if (idade <= 17)
        {
            Console.WriteLine("Faixa etária: adolescente.");
        }
        else if (idade <= 59)
        {
            Console.WriteLine("Faixa etária: adulto.");
        }
        else
        {
            Console.WriteLine("Faixa etária: idoso.");
        }
    }

    public static void Atividade7()
    {
        Console.Write("Informe o primeiro número: ");
        int numero1 = int.Parse(Console.ReadLine()!);

        Console.Write("Informe o segundo número: ");
        int numero2 = int.Parse(Console.ReadLine()!);

        if (numero1 > numero2)
        {
            Console.WriteLine("O primeiro número é maior.");
        }
        else if (numero2 > numero1)
        {
            Console.WriteLine("O segundo número é maior.");
        }
        else
        {
            Console.WriteLine("Os números são iguais.");
        }
    }

    public static void Atividade8()
    {
        Console.Write("Informe a primeira pontuação: ");
        int nota1 = int.Parse(Console.ReadLine()!);

        Console.Write("Informe a segunda pontuação: ");
        int nota2 = int.Parse(Console.ReadLine()!);

        Console.Write("Informe a terceira pontuação: ");
        int nota3 = int.Parse(Console.ReadLine()!);

        if (nota1 == nota2 && nota2 == nota3)
        {
            Console.WriteLine("As três pontuações são iguais.");
        }
        else
        {
            int maior = nota1;

            if (nota2 > maior)
            {
                maior = nota2;
            }

            if (nota3 > maior)
            {
                maior = nota3;
            }

            Console.WriteLine($"Maior pontuação: {maior}");
        }
    }

    public static void Atividade9()
    {
        Console.Write("Informe um número inteiro: ");
        int numero = int.Parse(Console.ReadLine()!);

        if (numero % 2 == 0)
        {
            Console.WriteLine("O número informado é par.");
        }
        else
        {
            Console.WriteLine("O número informado é ímpar.");
        }
    }

    public static void Atividade10()
    {
        Console.Write("Informe a idade do passageiro: ");
        int idade = int.Parse(Console.ReadLine()!);

        Console.Write("Informe o valor normal da passagem: ");
        int valor = int.Parse(Console.ReadLine()!);

        double valorPagar;

        if (idade <= 5)
        {
            valorPagar = 0;
        }
        else if (idade >= 60)
        {
            valorPagar = valor / 2.0;
        }
        else
        {
            valorPagar = valor;
        }

        Console.WriteLine($"Valor normal da passagem: R$ {valor}");
        Console.WriteLine($"Valor a pagar: R$ {valorPagar}");
    }
}