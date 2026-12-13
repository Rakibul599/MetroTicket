using MetroTicket.Data;
using MetroTicket.Models;
using Microsoft.Data.SqlClient;
namespace MetroTicket.Repositories
{
    public interface IStationRepository
    {
        Task<List<Station>> GetAllStation();
        Task<Station?> GetStationByIdAsync(int id);
    }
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
                stations.Add(MapStation(reader));
            }

            return stations;
        }

        public async Task<Station?> GetStationByIdAsync(int id)
        {
            const string sql = @"select id, nameEn, nameBn, distanceKm, status, version, creationTime, modificationTime from dbo.Stations where id = @Id and status = 1";
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapStation(reader);
            }

            return null;
        }

        private static Station MapStation(SqlDataReader reader)
        {
            return new Station
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                NameEn = reader.GetString(reader.GetOrdinal("nameEn")),
                NameBn = reader.GetString(reader.GetOrdinal("nameBn")),
                DistanceKm = reader.GetDecimal(reader.GetOrdinal("distanceKm")),
                Status = Convert.ToBoolean(reader.GetValue(reader.GetOrdinal("status"))),
                Version = reader.GetInt32(reader.GetOrdinal("version")),
                CreationTime = reader.GetDateTime(reader.GetOrdinal("creationTime")),
                ModificationTime = reader.GetDateTime(reader.GetOrdinal("modificationTime"))
            };
        }
    }
}
