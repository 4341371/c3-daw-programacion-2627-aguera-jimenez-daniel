namespace actividad_4_4;

public class Libro4
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int IdCliente { get; private set; }
    public int VecesPrestado { get; private set; }

    private string _estado;
    public string Estado
    {
        get
        {
            return _estado;
        }
        set
        {
            if (value != "D" && value != "N" && value != "P")
            {
                throw new Exception("Estado no válido, debe ser 'D', 'N' o 'P'");
            }
            _estado = value;
        }
    }

    public Libro4(string titulo, string autor)
    {
        Titulo = titulo;
        Autor = autor;
        Estado = "D";
        IdCliente = 0;
        VecesPrestado = 0;
    }

    public Libro4(string titulo, string autor, string estadoInicial)
    {
        if (estadoInicial != "D" && estadoInicial != "N")
        {
            throw new Exception("El valor de estado sólo puede ser 'D' o 'N'");
        }

        Titulo = titulo;
        Autor = autor;
        Estado = estadoInicial;
        IdCliente = 0;
        VecesPrestado = 0;
    }

    public void Comprar()
    {
        Estado = "D";
        VecesPrestado = 0;
        IdCliente = 0;
    }

    public void Prestar(int cliente)
    {
        Estado = "P";
        IdCliente = cliente;
        VecesPrestado++;
    }

    public int Devolver()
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
        return $"El ejemplar titulado {Titulo} se encuentra en estado {Estado} y vinculado al cliente con id {IdCliente}";
    }
}
