using System.Data;
using Examen.Domain.Entities;
using Examen.Domain.Interfaces;
using Examen.Domain.Models;
using Microsoft.Data.SqlClient;

namespace Examen.SP.Repositories;

public class ExamenSPRepository : IExamenRepository
{
    private readonly string _connectionString;

    public ExamenSPRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<ExamenEntity>> ConsultarExamen()
    {
        var examenes = new List<ExamenEntity>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand("spConsultar", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            examenes.Add(new ExamenEntity
            {
                IdExamen = reader.GetInt32(reader.GetOrdinal("idExamen")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion"))
            });
        }

        return examenes;
    }

    public async Task<OperationResponse> AgregarExamen(ExamenEntity examen)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var command = new SqlCommand("spAgregar", connection, (SqlTransaction)transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Nombre", examen.Nombre);
            command.Parameters.AddWithValue("@Descripcion", examen.Descripcion);

            var response = await ExecuteOperationResponseAsync(command);
            await transaction.CommitAsync();
            return response;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OperationResponse> ActualizarExamen(ExamenEntity examen)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var command = new SqlCommand("spActualizar", connection, (SqlTransaction)transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@idExamen", examen.IdExamen);
            command.Parameters.AddWithValue("@Nombre", examen.Nombre);
            command.Parameters.AddWithValue("@Descripcion", examen.Descripcion);

            var response = await ExecuteOperationResponseAsync(command);
            await transaction.CommitAsync();
            return response;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OperationResponse> EliminarExamen(int idExamen)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var command = new SqlCommand("spEliminar", connection, (SqlTransaction)transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@idExamen", idExamen);

            var response = await ExecuteOperationResponseAsync(command);
            await transaction.CommitAsync();
            return response;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static async Task<OperationResponse> ExecuteOperationResponseAsync(SqlCommand command)
    {
        await using var reader = await command.ExecuteReaderAsync();
        var response = new OperationResponse();

        if (await reader.ReadAsync())
        {
            response.CodigoRetorno = reader.GetInt32(reader.GetOrdinal("CodigoRetorno"));
            response.DescripcionRetorno = reader.GetString(reader.GetOrdinal("DescripcionRetorno"));
        }

        return response;
    }
}
