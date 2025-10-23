int exercício;

Console.Clear();

do
{
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("    Bem Vindo, Usuário    ");
    Console.WriteLine("--------------------------");

    Console.WriteLine("");
    Console.WriteLine("Escolha um exercício no menu abaixo:");
    Console.WriteLine("   1) Exercício 1");
    Console.WriteLine("   2) Exercício 2");
    Console.WriteLine("   3) Exercício 3");
    Console.WriteLine("   4) Exercício 4");
    Console.WriteLine("   5) Exercício 5");
    Console.WriteLine("   6) Exercício 6");

    Console.Write("Digite sua opção: ");
    exercício = int.Parse(Console.ReadLine());

    switch (exercício)
    {
        case 1:
            exercício1();
            break;
        case 2:
            exercício2();
            break;
        case 3:
            exercício3();
            break;
        case 4:
            exercício4();
            break;
        case 5:
            exercício5();
            break;
        case 6:
            exercício6();
            break;
        default:
            opcaoInvalida();
            break;
    }


} while (exercício != 0);

void exercício1()
{
    double salario = 0, gasto = 0;
    int continuar;

    Console.WriteLine("-------------------------");
    Console.WriteLine("|   Bem vindo Usuario   |");
    Console.WriteLine("-------------------------");

    Console.WriteLine("Informe o seu salário");
    salario = double.Parse(Console.ReadLine());

    Console.WriteLine("Informe o total gasto");
    gasto = double.Parse(Console.ReadLine());

    if (salario > gasto)
        Console.WriteLine("Gastos dentro do orçamento");
    else
        Console.WriteLine("Orçamento estourado");

    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Deseja continuar no sistema?");
    Console.WriteLine("1-Sim");
    Console.WriteLine("2-Não");
    continuar = int.Parse(Console.ReadLine());
}

void exercício2()
{
    int time1, time2, continuar;

    Console.WriteLine("-------------------------");
    Console.WriteLine("|   Bem vindo Usuario   |");
    Console.WriteLine("-------------------------");

    Console.WriteLine("Gols do primeiro time: ");
    time1 = int.Parse(Console.ReadLine());
    Console.WriteLine("Gols do segundo time: ");
    time2 = int.Parse(Console.ReadLine());

    if (time1 > time2)
        Console.WriteLine("O primeiro time venceu");
    else if (time1 < time2)
        Console.WriteLine("O segundo time venceu");
    else
        Console.WriteLine("Empataram");

    Console.WriteLine("Deseja continuar no sistema?");
    Console.WriteLine("1-Sim");
    Console.WriteLine("2-Não");
    continuar = int.Parse(Console.ReadLine());
}

void exercício3()
{
    double L1, L2, L3;
    int continuar;

    Console.WriteLine("-------------------------");
    Console.WriteLine("|   Bem vindo Usuario   |");
    Console.WriteLine("-------------------------");

    Console.WriteLine("Informe a medida do primeiro lado:");
    L1 = double.Parse(Console.ReadLine());

    Console.WriteLine("Informe a medida do segundo lado:");
    L2 = double.Parse(Console.ReadLine());

    Console.WriteLine("Informe a medida do Terceiro lado:");
    L3 = double.Parse(Console.ReadLine());

    if (L1 == L2 && L3 == L1)
        Console.WriteLine("O Triângulo é Equilatero");
    else if ((L1 == L2 && L1 != L3) || (L1 == L3 && L1 != L2) || (L2 == L3 && L2 != L1))
        Console.WriteLine("O Triângulo é Isóceles");
    else
        Console.WriteLine("O Triângulo é Escaleno");

    Console.WriteLine("Deseja continuar no sistema?");
    Console.WriteLine("1-Sim");
    Console.WriteLine("2-Não");
    continuar = int.Parse(Console.ReadLine());
}

void exercício4()
{
    int senha;

    Console.WriteLine("-------------------------");
    Console.WriteLine("|   Bem vindo Usuario   |");
    Console.WriteLine("-------------------------");

    Console.Write("Digite a senha:");
    senha = int.Parse(Console.ReadLine());

    if (senha == 1234)
        Console.WriteLine("ACESSO PERMITIDO");
    else
        Console.WriteLine("ACESSO NEGADO");

}

void exercício5()
{
    double preco;

    Console.WriteLine("-------------------------");
    Console.WriteLine("|   Bem vindo Usuario   |");
    Console.WriteLine("-------------------------");

    Console.Write("Digite o número de maçãs compradas: ");
    int quantidade = int.Parse(Console.ReadLine());

    if (quantidade >= 12)
        preco = 0.25;
    else
        preco = 0.30;

    double total = quantidade * preco;

    Console.WriteLine($"O valor total da compra é: R$ {total}");
}

void exercício6()
{
    float n1, n2, n3, media, frequencia, continuar;
    string nome = "";

    Console.WriteLine("-------------------------");
    Console.WriteLine("|   Bem vindo Usuario   |");
    Console.WriteLine("-------------------------");

    Console.WriteLine("Qual o nome do aluno");
    nome = Console.ReadLine();

    Console.WriteLine("Digite a nota de Matemática:");
    n1 = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite a nota de Português:");
    n2 = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite a nota de História:");
    n3 = float.Parse(Console.ReadLine());


    Console.WriteLine("Digite a frequência (sem %):");
    frequencia = float.Parse(Console.ReadLine());

    media = (n1 + n2 + n3) / 4;

    if (frequencia < 75)
        Console.WriteLine($"O aluno(a) {nome} foi Reprovado(a)");
    else
    if (media >= 7)
        Console.WriteLine("O(A) " + (nome) + " foi Aprovado");
    else if (media < 3)
        Console.WriteLine("O(A) " + (nome) + " foi Reprovado");
    else
        Console.WriteLine("O(A )" + (nome) + " esta de Recuperação");

    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Deseja continuar no sistema?");
    Console.WriteLine("1-Sim");
    Console.WriteLine("2-Não");
    continuar = int.Parse(Console.ReadLine());

}

void opcaoInvalida()
{
    Console.WriteLine("Opção inválida!");
}
