namespace actividad_4_5;

public class Contacto
{
    // Suponiendo que la clase Contacto tiene estas propiedades
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public virtual string ObtenerInfo()
    {
        return $"Nombre: {Nombre}, Email: {Email}";
    }
}

public class Cliente : Contacto
{
    public string FormaPago { get; set; } = string.Empty;
    public bool AplicaIVA { get; set; }

    public override string ObtenerInfo()
    {
        return $"{base.ObtenerInfo()}, Forma de pago: {FormaPago}";
    }
}