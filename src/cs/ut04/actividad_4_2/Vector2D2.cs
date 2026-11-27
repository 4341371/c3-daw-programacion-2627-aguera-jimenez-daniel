namespace actividad_4_2;

public class Vector2D2
{
  private double _x;
  private double _y;

  public double ObtenerModulo()
  {
    return Math.Sqrt(_x * _x + _y * _y);
  }

  public void Invertir()
  {
    _x = -_x;
    _y = -_y;
  }
  public double X
  {
    get
    {
      return _x;
    }
    set
    {
      _x = value;
    }
  }
   public double Y
  {
    get
    {
      return _y;
    }
    set
    {
      _y = value;
    }
  }
}