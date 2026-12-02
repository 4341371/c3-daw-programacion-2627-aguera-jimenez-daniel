namespace actividad_4_3;

public class Producto3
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
