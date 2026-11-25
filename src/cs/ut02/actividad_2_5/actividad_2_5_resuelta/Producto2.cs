namespace actividad_2_5;

public class Producto2
{
    private string _nombre; // Descripción del producto
    private string _codigoBarras; //Código de barras del producto.
    private int _existencias; // Número de unidades disponibles.
    private double _precioCoste; // Precio de coste por unidad.
    private double _precioVenta; //Precio de venta por unidad.

    private string _fabricante;

    private string _añofabricacion;
    public string Nombre
    {
        get
        {
            return _nombre;
        }
        set
        {
            _nombre = value ;
        }
    }

      public string CodigoBarras
    {
        get
        {
            return _codigoBarras;
        }
        set
        {
            _codigoBarras = value ;
        }
    }

  public int Existencias
    {
        get
        {
            return _existencias;
        }
        set
        {
            _existencias = value ;
        }
    }

      public double PrecioCoste
    {
        get
        {
            return _precioCoste;
        }
        set
        {
            _precioCoste = value ;
        }
    }
      public double PrecioVenta
    {
        get
        {
            return _precioVenta;
        }
        set
        {
            _precioVenta = value ;
        }
    }
    public string Fabricante
    {
        get
        {
            return _fabricante;

        }
        set
        {
            
            _fabricante = value;
        }

    }

    public string añofabricacion
    {
        get
        {
            return _añofabricacion;

        }
        set
        {
            _añofabricacion = value;
        }
    }
    public void Comprar(int cantidad, double precio) // Incrementa Existencias en la cantidad indicada y establece PrecioCoste con el valor recibido en precio.
    {
        PrecioCoste = precio;
        Existencias += cantidad;
    }
    public double Vender(int cantidad) // Descuenta la cantidad indicada de Existencias y devuelve el importe total de la venta, calculado como cantidad * PrecioVenta.
    {
        Existencias -= cantidad;        
        return cantidad*PrecioVenta;
    }
    public void EstablecerMargen(double porcentaje) // Calcula y actualiza PrecioVenta aplicando el incremento porcentual indicado sobre el valor actual de PrecioCoste.
    {
        PrecioVenta = PrecioCoste * (1 + (porcentaje / 100));
    }
    
}