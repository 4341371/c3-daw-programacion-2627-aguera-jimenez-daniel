namespace actividad_4_4;

public class CuentaBancaria4
{
    public string Titular { get; set; }
    public double Saldo { get; private set; }

    public CuentaBancaria4(string titular)
    {
        Titular = titular;
        Saldo = 0;
    }

    public void MostrarSaldo()
    {
        Console.WriteLine($"{Titular}, tienes {Saldo} €");
    }

    public void Ingresar(double cantidad)
    {
        Saldo += cantidad;
    }

    public double Retirar(double cantidad)
    {
        Saldo -= cantidad;
        return Saldo;
    }
}
