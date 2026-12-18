using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;

using Configuration;
using Configuration.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.CodeAnalysis.Options;

namespace DbContext.Extensions;

public static class DbContextExtensions
{
    public static IServiceCollection AddUserBasedDbContext(this IServiceCollection serviceCollection)
  {
    serviceCollection.AddHttpContextAccessor();
    serviceCollection.AddDbContext<MainDbContext>((serviceProvider, options) =>
    {
      var config = serviceProvider.GetRequiredService<IConfiguration>();
      var dbConnections = serviceProvider.GetRequiredService<DatabaseConnections>();

      var userRole = config["DatabaseConnections:DefaultDataUser"];

      var jwtEncryptions = serviceProvider.GetService<JwtEncryptions>();
      var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();

      var httpContext = httpContextAccessor.HttpContext;
      if(httpContext != null && jwtEncryptions != null)
      {
        var token = httpContext.GetTokenAsync("access_token").Result;
        if(token != null)
        {
          var claims = jwtEncryptions.GetClaimsFromToken(token);
          userRole = claims["UserRole"];
        }
      }

      var conn = dbConnections.GetDataconnectionDetails(userRole);
      options.UseSqlServer(conn.DbConnectionString, options => options.EnableRetryOnFailure());
    });
    return serviceCollection;
  }
}