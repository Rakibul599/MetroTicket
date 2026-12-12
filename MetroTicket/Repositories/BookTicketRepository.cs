using System.Data;
using MetroTicket.Data;
using MetroTicket.Models;
using Microsoft.Data.SqlClient;

namespace MetroTicket.Repositories
{
    public interface IBookTicketRepository
    {
        Task<BookTicket> CreateAsync(BookTicket ticket);
    }
    public class BookTicketRepository : IBookTicketRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public BookTicketRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<BookTicket> CreateAsync(BookTicket ticket)
        {
            const string sql = @"
                INSERT INTO dbo.Booktickets
                    (ticketCode, originStationId, destinationStationId, fareAmount, paymentMethod, creationTime, modificationTime)
                OUTPUT
                    INSERTED.id,
                    INSERTED.ticketCode,
                    INSERTED.originStationId,
                    INSERTED.destinationStationId,
                    INSERTED.fareAmount,
                    INSERTED.paymentMethod,
                    INSERTED.creationTime,
                    INSERTED.modificationTime
                VALUES
                    (@TicketCode, @OriginStationId, @DestinationStationId, @FareAmount, @PaymentMethod, GETDATE(), GETDATE());";

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@TicketCode", SqlDbType.VarChar, 20).Value = ticket.TicketCode;
            command.Parameters.Add("@OriginStationId", SqlDbType.Int).Value = ticket.OriginStationId;
            command.Parameters.Add("@DestinationStationId", SqlDbType.Int).Value = ticket.DestinationStationId;
            command.Parameters.Add("@FareAmount", SqlDbType.Int).Value = ticket.FareAmount;
            command.Parameters.Add("@PaymentMethod", SqlDbType.Int).Value = ticket.PaymentMethod;

            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("Failed to insert booked ticket record.");
            }

            return new BookTicket
            {
                Id = Convert.ToInt64(reader.GetValue(reader.GetOrdinal("id"))),
                TicketCode = reader.GetString(reader.GetOrdinal("ticketCode")),
                OriginStationId = reader.GetInt32(reader.GetOrdinal("originStationId")),
                DestinationStationId = reader.GetInt32(reader.GetOrdinal("destinationStationId")),
                FareAmount = reader.GetInt32(reader.GetOrdinal("fareAmount")),
                PaymentMethod = reader.GetInt32(reader.GetOrdinal("paymentMethod")),
                CreationTime = reader.GetDateTime(reader.GetOrdinal("creationTime")),
                ModificationTime = reader.GetDateTime(reader.GetOrdinal("modificationTime"))
            };
        }
    }
}
