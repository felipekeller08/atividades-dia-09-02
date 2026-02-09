// 1.1 - Peça ao usuário dois números e mostre a soma, subtração, multiplicação e divisão entre eles.
// Console.WriteLine("Digite o primeiro número:");
// double num1 = Double.Parse(Console.ReadLine());
// Console.WriteLine("Digite o segundo número:");
// double num2 = Double.Parse(Console.ReadLine());
// double soma = num1 + num2;
// double subtracao = num1 - num2;
// double multiplicacao = num1 * num2;
// double divisao = num1 / num2;
// Console.WriteLine($"Soma: {soma}");
// Console.WriteLine($"Subtração: {subtracao}");
// Console.WriteLine($"Multiplicação: {multiplicacao}");
// Console.WriteLine($"Divisão: {divisao}");


//1.2 Leia um número e mostre o seu dobro e o seu triplo.

// Console.WriteLine("Digite um número:");
// double num = Double.Parse(Console.ReadLine());
// double dobro = num * 2;
// double triplo = num * 3;
// Console.WriteLine($"Dobro: {dobro}");
// Console.WriteLine($"Triplo: {triplo}");


//1.3 Leia o nome de uma pessoa e exiba uma mensagem de boas-vindas personalizada.
// Console.WriteLine("Digite o seu nome:");
// string nome = Console.ReadLine();
// Console.WriteLine($"Bem-vindo {nome}!");


// 1.4 Leia a idade de uma pessoa e informe quantos anos ela terá daqui a 10 anos.
// Console.WriteLine("Digite a sua idade:");
// int idade = int.Parse(Console.ReadLine());
// int futuro = idade + 10;
// Console.WriteLine($"Daqui a 10 anos você terá {futuro} anos.");


// 2 - Leia um número e informe se ele é par ou ímpar.
// Console.WriteLine("Digite um número:");
// int numero = int.Parse(Console.ReadLine());
// if (numero % 2 == 0)
// {
//     Console.WriteLine("O número é par.");
// }
// else
// {
//     Console.WriteLine("O número é ímpar.");
// }


// 2.1 - Leia dois números e mostre qual é o maior ou informe se são iguais.
// Console.WriteLine("Digite o primeiro número:");
// double numero1 = Double.Parse(Console.ReadLine());
// Console.WriteLine("Digite o segundo número:");
// double numero2 = Double.Parse(Console.ReadLine());

// if (numero1 > numero2)
// {
//     Console.WriteLine($"O maior número é {numero1}.");
// }
// else if (numero1 < numero2)
// {
//     Console.WriteLine($"O maior número é {numero2}.");
// }
// else
// {
//     Console.WriteLine("Os números são iguais.");
// }


// 2.2 - Leia a nota de um aluno e informe se ele está aprovado, em recuperação ou reprovado.
// Console.WriteLine("Digite a nota do aluno:");
// double nota = Double.Parse(Console.ReadLine());

// if (nota >= 7)
// {
//     Console.WriteLine("Aprovado");
// }
// else if (nota >= 5)
// {
//     Console.WriteLine("Em recuperação");
// }
// else
// {
//     Console.WriteLine("Reprovado");
// }



// 2.3 - Leia a idade de uma pessoa e informe se ela é menor de idade, adulta ou idosa.
// Console.WriteLine("Digite a sua idade:");
// int idade = int.Parse(Console.ReadLine());
// if (idade < 18)
// {
//     Console.WriteLine("Menor de idade");
// }
// else if (idade < 60)
// {
//     Console.WriteLine("Adulto");
// }
// else
// {
//     Console.WriteLine("Idoso");
// }


// 2.4 - Leia um número e informe se ele é positivo, negativo ou zero.
// Console.WriteLine("Digite um número:");
// double numero = Double.Parse(Console.ReadLine());

// if (numero > 0)
// {
//     Console.WriteLine("O número é positivo.");
// }
// else if (numero < 0)
// {
//     Console.WriteLine("O número é negativo.");
// }
// else
// {
//     Console.WriteLine("O número é zero.");
// }



//3 - Mostre os números de 1 a 10 usando um laço.
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }


// 3.1 - Mostre os números pares de 1 a 50.
// for (int i = 1; i <= 50; i++)
// {
//     if (i % 2 == 0)
//     {
//         Console.WriteLine(i);
//     }
// }


//3.3 - Leia um número e mostre a tabuada dele.
// Console.WriteLine("Digite um número para ver a tabuada:");
// int numero = int.Parse(Console.ReadLine());
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine($"{numero} x {i} = {numero * i}");
// }


// 3.4 - Leia vários números até que o usuário digite 0 e mostre a soma de todos.
// int soma = 0;
// while (true)
// {
//     Console.WriteLine("Digite um númer:");
//     int numero = int.Parse(Console.ReadLine());
//     if (numero == 0)
//     {
//         break;
//     }
//     soma += numero;
// }
// Console.WriteLine($"A soma dos números é: {soma}");
