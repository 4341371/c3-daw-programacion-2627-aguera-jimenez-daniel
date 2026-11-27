namespace actividad_4_2;

public class Jugador2
{
    private string _nombre;
    private string _apodo;
    private Equipo2 _equipoJuega; // referencia al objeto "Equipo" en el que juega
    private int _dorsal; //número de dorsal en el equipo


public string Nombre
    {
        get
        {
            return _nombre;
        }
        set
        {
            _nombre = value;
        }
    }
    public string Apodo
    {
        get
        {
            return _apodo;
        }
        set
        {
            _apodo = value;
        }
    }
    public Equipo2 EquipoJuega
    {
        get
        {
            return _equipoJuega;
        }
        set
        {
            _equipoJuega = value;
        }
    }
    public int Dorsal
    {
        get
        {
            return _dorsal;
        }
        set
        {
            _dorsal = value;
        }
    }
    public string GetNombreCorto()
    {
        string nombre_corto;
        if (_apodo!="")
        {
            nombre_corto = _apodo;
        }
        else
        {
            nombre_corto = _nombre;
        }
        return nombre_corto;
    }

    public string GetNombreEquipo()
    {
        if (_equipoJuega!=null)
        {
            return _equipoJuega.Nombre;
        }
        else
        {
            return "<<sin equipo>>";
        }
    }
    
}