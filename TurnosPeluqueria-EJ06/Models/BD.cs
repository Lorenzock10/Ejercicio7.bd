namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
    private string _connectionString =
        @"";

    public List<Turno> ObtenerTurnos()
    {
        // TODO

    }

    public int AgregarTurno(Turno t)
    {
        // TODO
    }


    /*
    public int CambiarEstado(int id, string nuevoEstado)
    {
        // TODO

        throw new NotImplementedException();
    }
    */
}