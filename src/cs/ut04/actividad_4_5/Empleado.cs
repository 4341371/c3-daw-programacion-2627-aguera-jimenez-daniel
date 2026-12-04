namespace actividad_4_5;

public class Empleado : Contacto
{
    public string Departamento { get; set; } = string.Empty;
    public double Sueldo { get; set; }

    public void ActualizarSueldo(double incremento)
    {
        Sueldo *= 1 + incremento / 100;
    }

    public override string ObtenerInfo()
    {
        return $"{base.ObtenerInfo()}, Departamento: {Departamento}";
    }
}
