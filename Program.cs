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
/* ejercicio 1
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
*/
Console.WriteLine("Bienvenido a la calculadora!");
bool menu = true;
string inputMenu;
string entrada;
int input;
int num1, num2;
int resultado;
while (menu)
{
    Console.WriteLine("Que operación desea realizar: ");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Salir");
    Console.WriteLine("Ingrese un número para elegir la operación:");
    inputMenu = Console.ReadLine();
    int.TryParse(inputMenu, out input);
    switch (input)
    {
        case 1:
            Console.WriteLine("Ingrese el primer numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada,out num1);
            Console.WriteLine("Ingrese el segundo numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada, out num2);
            resultado = num1 + num2;
            Console.WriteLine("El resultado de la operación es:"+resultado);
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            int.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            } else
            {
                menu = false;
            }
        break;
        case 2:
            Console.WriteLine("Ingrese el primer numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada,out num1);
            Console.WriteLine("Ingrese el segundo numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada, out num2);
            resultado = num1 - num2;
            Console.WriteLine("El resultado de la operación es:"+resultado);
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            int.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            } else
            {
                menu = false;
            }
        break;
        case 3:
            Console.WriteLine("Ingrese el primer numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada,out num1);
            Console.WriteLine("Ingrese el segundo numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada, out num2);
            resultado = num1 * num2;
            Console.WriteLine("El resultado de la operación es:"+resultado);
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            int.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            } else
            {
                menu = false;
            }
        break;
        case 4:
            Console.WriteLine("Ingrese el primer numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada,out num1);
            Console.WriteLine("Ingrese el segundo numero:");
            entrada = Console.ReadLine();
            int.TryParse(entrada, out num2);
            resultado = num1 / num2;
            Console.WriteLine("El resultado de la operación es:"+resultado);
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            int.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            } else
            {
                menu = false;
            }
        break;
        case 5:
            menu = false;
        break;
        default:
            Console.WriteLine("No has ingresado una operación valida."); 
        break;
    }
}