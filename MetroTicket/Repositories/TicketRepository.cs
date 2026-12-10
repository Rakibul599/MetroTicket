

using MetroTicket.Data;
using MetroTicket.Models;
using Microsoft.Data.SqlClient;

namespace MetroTicket.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public TicketRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> AddAsync(BookTicket ticket)
    {
        const string sql = @"
            INSERT INTO dbo.BookTickets
                (TicketCode, OriginStationId, DestinationStationId, FareAmount, PaymentMethod, CreationTime, ModificationTime)
            VALUES
                (@TicketCode, @OriginStationId, @DestinationStationId, @FareAmount, @PaymentMethod, @CreationTime, @ModificationTime);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@TicketCode", ticket.TicketCode);
        command.Parameters.AddWithValue("@OriginStationId", ticket.OriginStationId);
        command.Parameters.AddWithValue("@DestinationStationId", ticket.DestinationStationId);
        command.Parameters.AddWithValue("@FareAmount", ticket.FareAmount);
        command.Parameters.AddWithValue("@PaymentMethod", ticket.PaymentMethod);
        command.Parameters.AddWithValue("@CreationTime", ticket.CreationTime);
        command.Parameters.AddWithValue("@ModificationTime", ticket.ModificationTime);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }
}