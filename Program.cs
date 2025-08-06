Console.WriteLine("Digite um número:");
double numero = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite o segundo número: ");
double segundoNumero = Convert.ToDouble(Console.ReadLine());

double soma = numero + segundoNumero;
double subtracao = numero - segundoNumero;
double multiplicacao = numero * segundoNumero;
double divisao = numero / segundoNumero;

Console.WriteLine($"A soma de " + numero + " e " + segundoNumero + " é igual a " + soma);
Console.WriteLine($"A subtração de " + numero + " e " + segundoNumero + " é igual a " + subtracao);
Console.WriteLine($"A multiplicação de {numero} e {segundoNumero} é igual a {multiplicacao}");
Console.WriteLine($"A divisão de {numero} e {segundoNumero} é igual a {divisao}");  