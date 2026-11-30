using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SecureAPI_JWT.Models;

namespace SecureAPI_JWT.Data
{
    /// <summary>
    /// Utilisé uniquement par les outils EF Core (dotnet ef / console du gestionnaire de packages)
    /// pour créer les migrations sans démarrer l'application complète.
    /// </summary>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestApiJWT;Integrated Security=True;TrustServerCertificate=True")
                .Options;

            return new ApplicationDbContext(options);
        }
    }
}
