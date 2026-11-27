namespace actividad_3_7;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduce números positivos. Para terminar, introduce el cero o un número negativo:");
        int numero = Convert.ToInt32(Console.ReadLine());
        int sumatorio = 0;
        int contador = 0;

        while (numero > 0)
        {
            sumatorio += numero;
            contador++;
            numero = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine($"El contador es {contador}");
        Console.WriteLine($"El sumatorio es {sumatorio}");

        if (contador > 0)
        {
            double media = (double)sumatorio / contador;
            media = Math.Round(media, 4);
            Console.WriteLine($"La media es {media}");
        }
        else
        {
            Console.WriteLine("La media es 0");
        }
    }
}
