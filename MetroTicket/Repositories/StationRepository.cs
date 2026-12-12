using System.Data;
using MetroTicket.Data;
using MetroTicket.Models;
using Microsoft.Data.SqlClient;
namespace MetroTicket.Repositories
{
    public interface IStationRepository
    {
        Task<List<Station>> GetAllStation();
        Task<Station?> GetStationByIdAsync(int id);
        Task<bool> ExistsByDistanceKmAsync(decimal distanceKm);
        Task<Station> CreateAsync(Station station);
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

        public async Task<bool> ExistsByDistanceKmAsync(decimal distanceKm)
        {
            const string sql = @"SELECT COUNT(1) FROM dbo.Stations WHERE distanceKm = @DistanceKm;";
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);

            var distParam = command.Parameters.Add("@DistanceKm", SqlDbType.Decimal);
            distParam.Precision = 6;
            distParam.Scale = 2;
            distParam.Value = distanceKm;

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }

        public async Task<Station> CreateAsync(Station station)
        {
            const string sql = @"
                INSERT INTO dbo.Stations
                    (nameEn, nameBn, distanceKm, status, version, creationTime, modificationTime)
                OUTPUT
                    INSERTED.id,
                    INSERTED.nameEn,
                    INSERTED.nameBn,
                    INSERTED.distanceKm,
                    INSERTED.status,
                    INSERTED.version,
                    INSERTED.creationTime,
                    INSERTED.modificationTime
                VALUES
                    (@NameEn, @NameBn, @DistanceKm, @Status, 1, GETDATE(), GETDATE());";

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@NameEn", SqlDbType.NVarChar, 150).Value = station.NameEn;
            command.Parameters.Add("@NameBn", SqlDbType.NVarChar, 150).Value = station.NameBn;
            var distParam = command.Parameters.Add("@DistanceKm", SqlDbType.Decimal);
            distParam.Precision = 6;
            distParam.Scale = 2;
            distParam.Value = station.DistanceKm;
            command.Parameters.Add("@Status", SqlDbType.Int).Value = station.Status;

            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("Failed to insert station record.");
            }

            return MapStation(reader);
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
