namespace ut04_test_herencia1;

class Program
{
    static void Main(string[] args)
    {
        Producto p1 = new Producto("Producto generico");
        p1.Comprar(100, 10);
        // Console.WriteLine($"El codigo de barras de {p1.Nombre} es {p1.CodigoBarras}");
        //error porque Producto no tiene CodigoBarras
        Material m1 = new Material("mi primer material", "123456789");
        m1.Comprar(50, 5);
        m1.EstablecerMargen(20);
        Console.WriteLine($"el codigo de barras de {m1.Nombre} es {m1.CodigoBarras}");
        Console.WriteLine($"al vender 2 unidades el importe de la venta es de {m1.Vender(2)}");

        Servicio s1 = new Servicio("mi primer servicio", 100);
        s1.Comprar(10, 30);
        Console.WriteLine($"la duracion de {s1.Nombre} es {s1.DuracionMinutos} minutos");
        s1.EstablecerMargen(25);

        Console.WriteLine($"al vender 2 unidades el importe de la venta es de {s1.Vender(2)}");
    }
}
