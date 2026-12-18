using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

using Configuration.Options;

namespace Configuration;

public class DatabaseConnections
{
   readonly IConfiguration _configuration;
   readonly DbConnectionSetsOptions _options;
   private readonly DbSetDetailOptions _activeDbSet;

   public DbSetDetailOptions GetActiveDbSet => _activeDbSet;
   public DbConnectionDetailOptions GetDataconnectionDetails(string user) => GetLoginDetails(user, _activeDbSet);

   DbConnectionDetailOptions GetLoginDetails(string user, DbSetDetailOptions dbSet)
  {
    if(string.IsNullOrEmpty(user) || string.IsNullOrWhiteSpace(user))
    {
      throw new ArgumentException("User cannot be null or empty", nameof(user));
    }
    var connection = dbSet.DbConnections.FirstOrDefault(m => m.DbUserLogin.Trim().ToLower() == user.Trim().ToLower());
    return new DbConnectionDetailOptions
    {
      DbUserLogin = connection.DbUserLogin,
      DbConnection = connection.DbConnection,
      DbConnectionString = _configuration.GetConnectionString(connection.DbConnection)
    };
  }

  public DatabaseConnections(IConfiguration configuration, IOptions<DbConnectionSetsOptions> dbSetOptions)
  {
    _configuration = configuration;
    _options = dbSetOptions.Value;

    _activeDbSet = _options.DataSets.FirstOrDefault(ds => ds.DbTag.Trim().ToLower() == configuration["DatabaseConnections:UseDataSetWithTag"].Trim().ToLower());
    if(_activeDbSet == null)
    {
      throw new ArgumentException($"No DbSet found with the tag '{configuration["DatabaseConnections:UseDataSetWithTag"]}'");
    }
  }
}