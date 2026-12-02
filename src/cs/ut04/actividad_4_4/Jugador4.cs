namespace actividad_4_4;

public class Jugador4
{
    public string Nombre { get; set; }
    public string Apodo { get; set; }
    public Equipo4? EquipoJuega { get; private set; }
    public int Dorsal { get; set; }

    public Jugador4(string nombre)
    {
        Nombre = nombre;
        Apodo = nombre;
        EquipoJuega = null;
        Dorsal = 0;
    }

    public Jugador4(string nombre, string apodo)
    {
        Nombre = nombre;
        Apodo = apodo;
        EquipoJuega = null;
        Dorsal = 0;
    }

    public Jugador4(string nombre, string apodo, Equipo4 equipo)
    {
        Nombre = nombre;
        Apodo = apodo;
        EquipoJuega = null;
        Dorsal = 0;
        equipo.Fichar(this);
    }

    public Jugador4(string nombre, string apodo, Equipo4 equipo, int dorsal)
    {
        Nombre = nombre;
        Apodo = apodo;
        EquipoJuega = null;
        Dorsal = dorsal;
        equipo.Fichar(this);
    }

    public void FicharPor(Equipo4 equipo)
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
