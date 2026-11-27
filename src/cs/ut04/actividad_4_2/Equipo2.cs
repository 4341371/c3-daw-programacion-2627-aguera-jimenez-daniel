namespace actividad_4_2;

public class Equipo2
{
    private string _nombre;
    private int _jugadores;
    public void Fichar(Jugador2 jugador)
    {
        jugador.EquipoJuega = this;
        _jugadores++;
    }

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

    public int Jugadores
    {
        get
        {
            return _jugadores;
        }
        set
        {
            
            _jugadores = value;
        }
    }
}