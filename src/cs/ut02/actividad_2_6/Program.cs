namespace actividad_2_6;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("indique el titulo del primer libro");
        string titulo1 = Console.ReadLine() ?? "";
        Console.WriteLine("Indique el autor del primer libro:");
        string autor1 = Console.ReadLine() ?? "";
        Console.WriteLine("indique el titulo del segundo libro");
        string titulo2 = Console.ReadLine() ?? "";
        Console.WriteLine("Indique el autor del segundo libro:");
        string autor2 = Console.ReadLine() ?? "";

        Libro l1 = new Libro();
        l1.Titulo = titulo1;
        l1.Autor = autor1;
        l1.Comprar();
        Console.WriteLine(l1.DescribeEstado());

        Libro l2 = new Libro();
        l2.Titulo = titulo2;
        l2.Autor = autor2;
        l2.Comprar();
        Console.WriteLine(l2.DescribeEstado());

        l1.Retirar();
        Console.WriteLine(l1.DescribeEstado());

        Console.WriteLine("Indique el identificador del cliente");
        int idcliente = int.Parse(Console.ReadLine() ?? "0");

        l2.Prestar(idcliente);
        Console.WriteLine(l2.DescribeEstado());

        l2.Devolver();
        Console.WriteLine(l2.DescribeEstado());
    }
}
