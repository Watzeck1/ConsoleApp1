Console.WriteLine("Exercicio 1");

Console.WriteLine("Digite 3 notas: (0 a 10) ");

double N1 = double.Parse(Console.ReadLine());
double N2 = double.Parse(Console.ReadLine());
double N3 = double.Parse(Console.ReadLine());

double Media = (N1 + N2 + N3) / 3;

if ( Media >= 7)
{
    Console.WriteLine("Aprovado");
}

else
{
    Console.WriteLine("Reprovado");
}

Console.WriteLine("Exercicio 2");

Console.WriteLine("Digite um numero");

double N =  double.Parse(Console.ReadLine());

if ( N % 2 == 0)
{
    Console.WriteLine(N + " é um numero par ");
}

else
{
    Console.WriteLine(N + "é um numero impar");
}

Console.WriteLine("Exercicio 3");

Console.WriteLine("Digite o primeiro numero: ");
double N4 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo numero: ");
double N5 = double.Parse(Console.ReadLine());

if( N4 > N5)
{
    Console.WriteLine(N4 + " é o maior numero ");
}
else if ( N5 > N4)
{
    Console.WriteLine(N5 + " é o maior numero ");
}

else
{
    Console.WriteLine("Os numeros são iguais");
}

Console.WriteLine("Exercicio 4");

Console.WriteLine("Cálculo de IMC (Índice de Massa Corporal)");
Console.WriteLine("Digite o peso em (kg): ");
double Peso =  double.Parse(Console.ReadLine());
Console.WriteLine("Digite a altura em (M)");
double Altura  = double.Parse(Console.ReadLine());

double IMC = Peso / (Altura * Altura);

if (IMC < 18.5)
{
    Console.WriteLine("Abaixo do peso");
}
else if(IMC < 25)
{
    Console.WriteLine("Peso normal");
}
else if(IMC < 30)
{
    Console.WriteLine("Sobrepeso");
}
else
{
    Console.WriteLine("Obesidade");
}

Console.WriteLine("Exercicio 5");

Console.WriteLine("Digite um numero: ");
int N7 = int.Parse(Console.ReadLine());
Console.WriteLine("Digite outro numero: ");
int N8 = int.Parse(Console.ReadLine());

if((N7 % N8 == 0) || (N8 % N7 == 0))
{
    Console.WriteLine("Os numeros são multiplos");
}
else
{
    Console.WriteLine("Os numeros não são multiplos");
}

Console.WriteLine("Exercicio 6");

Console.WriteLine("Digite o valor de um produto: ");
double Produto = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a forma de pagamento: 1- À vista / 2- Parcelado");
int FormaP =  int.Parse(Console.ReadLine());

if(FormaP == 1)
{
    Produto *= 0.9;
    Console.WriteLine("Valor final do produto: " + Produto);
}
else
{
    Console.WriteLine("Valor final do produto: " + Produto);

}

Console.WriteLine("Exercicio 7");

Console.WriteLine("Digite tres lados de um triângulo: ");
 int LadoA =  int.Parse(Console.ReadLine());
int LadoB = int.Parse(Console.ReadLine());
int LadoC = int.Parse(Console.ReadLine());

if(LadoA == LadoB &&  LadoB == LadoC && LadoA == LadoC)
{
    Console.WriteLine("Triangulo Equilatero");
}
else if(LadoA == LadoB ||  LadoA == LadoC ||  LadoB == LadoC )
{
    Console.WriteLine("Triangulo Isosceles");
}
else if( LadoA > (LadoB + LadoC ) || LadoB > (LadoC + LadoA) ||  LadoC > (LadoA + LadoB))
{
    Console.WriteLine("Não é um Triangulo!");
}
else
{
    Console.WriteLine("Triangulo Escaleno ");
}

Console.WriteLine("Exercicio 8");

Console.WriteLine("Digite três notas: ");
double Nota1 =  double.Parse(Console.ReadLine());
double Nota2 =  double.Parse(Console.ReadLine());
double Nota3 =  double.Parse(Console.ReadLine());

Console.WriteLine("Digite três pesos: ");
double Peso1 = double.Parse(Console.ReadLine());
double Peso2 =  double.Parse(Console.ReadLine());
double Peso3  = double.Parse(Console.ReadLine());

double Media1 = ((Nota1 * Peso1) + (Nota2 * Peso2) + (Nota3 * Peso3)) / (Peso1 +  Peso2 + Peso3);

if(Media1 >= 9)
{
    Console.WriteLine("A");
}
else if (Media1 >= 7)
{
    Console.WriteLine("B");
}
else if (Media1 >= 5)
{
    Console.WriteLine("C");
}
else
{
    Console.WriteLine("D");
}