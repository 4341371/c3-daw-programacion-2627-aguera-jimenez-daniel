namespace actividad_4_5;

public class Contacto
{
    public string Nombre { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;

    public virtual string ObtenerInfo()
    {
        return $"Nombre: {Nombre}, Teléfono: {Telefono}";
    }
}