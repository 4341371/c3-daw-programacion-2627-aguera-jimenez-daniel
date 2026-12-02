namespace actividad_4_3;

public class Jugador3
{
    public string Nombre { get; set; }
    public string Apodo { get; set; }
    public Equipo3? EquipoJuega { get; private set; }
    public int Dorsal { get; set; }

    public void FicharPor(Equipo3 equipo)
    {
        EquipoJuega = equipo;
    }

    public string NombreCorto
    {
        get
        {
            if (Apodo != "")
            {
                return Apodo;
            }
            return Nombre;
        }
    }

    public string NombreEquipo
    {
        get
        {
            if (EquipoJuega != null)
            {
                return EquipoJuega.Nombre;
            }
            return "<<sin equipo>>";
        }
    }
}
