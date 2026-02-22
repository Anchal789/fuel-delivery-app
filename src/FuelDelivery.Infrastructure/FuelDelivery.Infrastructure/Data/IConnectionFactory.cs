using System.Data;

namespace FuelDelivery.Infrastructure.Data
{
    public interface IConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
