// Calculadora simples em C#
using System;

class Program
{
	static void Main()
	{
		Console.WriteLine("Bem-vindo à calculadora simples!");
		Console.Write("Digite o primeiro número: ");
		double num1 = Convert.ToDouble(Console.ReadLine());
		Console.Write("Digite o segundo número: ");
		double num2 = Convert.ToDouble(Console.ReadLine());
		Console.WriteLine("Escolha a operação:");
		Console.WriteLine("1 - Adição");
		Console.WriteLine("2 - Subtração");
		Console.WriteLine("3 - Multiplicação");
		Console.WriteLine("4 - Divisão");
		int escolha = Convert.ToInt32(Console.ReadLine());
		double resultado = 0;
		switch (escolha)
		{
			case 1:
				resultado = num1 + num2;
				break;
			case 2:
				resultado = num1 - num2;
				break;
			case 3:
				resultado = num1 * num2;
				break;
			case 4:
				if (num2 != 0)
				{
					resultado = num1 / num2;
				}
				else
				{
					Console.WriteLine("Erro: Divisão por zero não é permitida.");
					return;
				}
				break;
			default:
				Console.WriteLine("Opção inválida.");
				return;
		}
		Console.WriteLine($"O resultado é: {resultado}");
	}
}
