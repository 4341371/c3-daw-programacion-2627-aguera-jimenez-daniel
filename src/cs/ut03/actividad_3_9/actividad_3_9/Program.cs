namespace actividad_3_9;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduce una palabra");
        string palabra = Console.ReadLine() ?? "";
        Console.WriteLine("Introduce un número de repeticiones:");
        int repeticiones = int.Parse(Console.ReadLine());

        for (int i = 1; i <= repeticiones; i++)
        {
            if (i > 1)
            {
                Console.Write(",");
            }
            Console.Write(palabra);
        }

        Console.WriteLine();
    }
}
