/*Escreva um programa que leia as medidas dos lados de um triângulo e escreva    
se ele é Equilátero,Isósceles ou Escaleno. Sendo que:     
   − Triângulo    Equilátero:    possui    os    3    lados    iguais.     
   − Triângulo    Isóscele:    possui    2    lados    iguais.     
   − Triângulo    Escaleno:    possui    3    lados    diferentes.*/

double L1, L2, L3;
int continuar;

Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");

do {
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

} while (continuar == 1);
