using MetroTicket.Data;
using MetroTicket.Models;
using Microsoft.Data.SqlClient;
namespace MetroTicket.Repositories
{
    public class StationRepository:IStationRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public StationRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Station>> GetAllStation()
        {
            var stations = new List<Station>();

            const string sql = @"select id, nameEn, nameBn, distanceKm, status, version, creationTime, modificationTime from dbo.Stations where status=1 order by distanceKm asc";
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            await using var reader=await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                stations.Add(new Station
                {
                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                    NameEn = reader.GetString(reader.GetOrdinal("nameEn")),
                    NameBn = reader.GetString(reader.GetOrdinal("nameBn")),
                    DistanceKm = reader.GetDecimal(reader.GetOrdinal("distanceKm")),
                    Status = reader.GetBoolean(reader.GetOrdinal("status")),
                    Version = reader.GetInt32(reader.GetOrdinal("version")),
                    CreationTime = reader.GetDateTime(reader.GetOrdinal("creationTime")),
                    ModificationTime = reader.GetDateTime(reader.GetOrdinal("modificationTime"))
                });
            }

            return stations;
        }
    }
}
