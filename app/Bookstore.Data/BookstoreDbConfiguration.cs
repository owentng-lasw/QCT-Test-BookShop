using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace Bookstore.Data
{
    /// <summary>
    /// EF6 DbConfiguration subclass that replaces App.config provider registration.
    /// Required when running EF6 on .NET Core / .NET 8.0, which does not process App.config.
    /// </summary>
    public class BookstoreDbConfiguration : DbConfiguration
    {
        public BookstoreDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
        }
    }
}
