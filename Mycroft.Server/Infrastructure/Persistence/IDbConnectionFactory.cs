using System.Data.Common;

namespace Mycroft.Server.Infrastructure.Persistence;

internal interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}