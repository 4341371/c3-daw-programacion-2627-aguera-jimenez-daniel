namespace actividad_2_6;

public class Libro
{
    public string Titulo;
    public string Autor;
    public int IdCliente;
    public int VecesPrestado;
    public string Estado;

    public void Comprar() // Incrementa Existencias en la cantidad indicada y establece PrecioCoste con el valor recibido en precio.
    {
        Estado = "D";
        VecesPrestado = 0;
        IdCliente = 0;
    }
 

    public void Prestar(int cliente) // Incrementa Existencias en la cantidad indicada y establece PrecioCoste con el valor recibido en precio.
    {
        Estado = "P";
        IdCliente = cliente;
        VecesPrestado++;
    }

    public int Devolver() // Incrementa Existencias en la cantidad indicada y establece PrecioCoste con el valor recibido en precio.
    {
        Estado = "D";
        return IdCliente;
    }

public void Retirar()
    {
        if (Estado == "P")
        {
            throw new Exception("El libro está prestado y no puede marcarse como no disponible mientras no se devuelva");

        }
        Estado = "N";
    }

    public string DescribeEstado()
    {
        return $"El ejemplar titulado \"{Titulo}\" se encuentra en estado \"{Estado}\" y vinculado al cliente con id \"{IdCliente}\"";

    }
}