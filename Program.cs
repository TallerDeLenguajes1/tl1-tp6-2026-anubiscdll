// See https://aka.ms/new-console-template for more information
using System.Globalization;
using System.Runtime.InteropServices.Marshalling;

//Console.WriteLine("Hello, World!");
//int a;
//int b;
//a = 10; 
//b = a;
//Console.WriteLine("valor de a:"+a);
//Console.WriteLine("valor de b:"+b);
//
// Ejercicio 1
//

string input; 
Console.WriteLine("Ingrese un número");
input = Console.ReadLine();
int numero;
bool resultado = int.TryParse(input, out numero);
while (numero < 0 && resultado)
{
    Console.WriteLine("El valor ingresado es menor o igual a 0 o no es un número, ingrese nuevamente");
    numero = Console.Read();
}
if (numero < 10)
{
    Console.WriteLine("El inverso del número ingresado es: "+numero);
}else // caso simple
{
    int aux = 0;
    while (numero > 0)
    {
        aux = aux * 10 + numero % 10;
        numero = numero / 10;
    }
    Console.WriteLine("El inverso del número ingresado es: "+aux);
}

//
//  Ejercicio 3 calculadoraV2
// 

// se necesita valor absoluta, cuadrado, raiz, sin , cos, entero de un float
float num;
