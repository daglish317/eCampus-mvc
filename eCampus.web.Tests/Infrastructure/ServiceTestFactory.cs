using eCampus.web.Common;
using eCampus.web.Data;
using eCampus.web.Models.EAcademie;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace eCampus.web.Tests.Infrastructure;

// Fournit une base SQLite en mémoire et les services Identity, pour tester la logique métier
public sealed class ServiceTestFactory : IDisposable
{
    private readonly SqliteConnection _connexion;
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;

    public ServiceTestFactory()
    {
        // La connexion doit rester ouverte : fermée, la base en mémoire disparaît
        _connexion = new SqliteConnection("DataSource=:memory:");
        _connexion.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(_connexion));

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        _provider = services.BuildServiceProvider();

        // Une seule portée pour tout le test : UserManager et le service partagent le même DbContext
        _scope = _provider.CreateScope();
        Context.Database.EnsureCreated();
    }

    public ApplicationDbContext Context => _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    public UserManager<ApplicationUser> UserManager => _scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    public RoleManager<IdentityRole> RoleManager => _scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Crée les 4 rôles, comme le fait le seeder au démarrage de l'application
    public async Task InitialiserRolesAsync()
    {
        string[] roles =
        [
            Roles.AdministrateurSysteme,
            Roles.ResponsablePedagogique,
            Roles.Enseignant,
            Roles.Etudiant
        ];

        foreach (var role in roles)
        {
            await RoleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Contexte indépendant, pour vérifier l'état réel de la base sans interférer avec le cache du premier
    public ApplicationDbContext NouveauContexte()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connexion)
            .Options;

        return new ApplicationDbContext(options);
    }

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
        _connexion.Dispose();
    }
}