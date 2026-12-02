namespace actividad_4_4;

public class Producto4
{
    public string Nombre { get; set; }

    private string _codigoBarras;
    public string CodigoBarras
    {
        get
        {
            return _codigoBarras;
        }
        set
        {
            if (value.Length > 20)
            {
                throw new Exception("El código de barras no puede superar los 20 caracteres de longitud.");
            }
            _codigoBarras = value;
        }
    }

    private int _existencias;
    public int Existencias
    {
        get
        {
            return _existencias;
        }
        set
        {
            if (value < 0)
            {
                throw new Exception("Las existencias no pueden ser negativas.");
            }
            _existencias = value;
        }
    }

    public double PrecioCoste { get; private set; }
    public double PrecioVenta { get; private set; }

    public Producto4(string nombre)
    {
        Nombre = nombre;
        CodigoBarras = "";
        Existencias = 0;
        PrecioCoste = 0;
        PrecioVenta = 0;
    }

    public Producto4(string nombre, string codigoBarras)
    {
        Nombre = nombre;
        CodigoBarras = codigoBarras;
        Existencias = 0;
        PrecioCoste = 0;
        PrecioVenta = 0;
    }

    public Producto4(string nombre, string codigoBarras, int stockInicial, double precioCoste)
    {
        Nombre = nombre;
        CodigoBarras = codigoBarras;
        Existencias = stockInicial;
        PrecioCoste = precioCoste;
        PrecioVenta = 0;
    }

    public void Comprar(int cantidad, double precio)
    {
        PrecioCoste = precio;
        Existencias += cantidad;
    }

    public double Vender(int cantidad)
    {
        Existencias -= cantidad;
        return cantidad * PrecioVenta;
    }

    public void EstablecerMargen(double porcentaje)
    {
        PrecioVenta = PrecioCoste * (1 + porcentaje / 100);
    }
}
