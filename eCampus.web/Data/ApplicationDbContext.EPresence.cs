using eCampus.web.Models.EPresence;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Data;

// Partie e-Présence du DbContext : les DbSet du cahier d'appel
public partial class ApplicationDbContext
{
    public DbSet<AppelSeance> AppelsSeance => Set<AppelSeance>();
    public DbSet<Presence> Presences => Set<Presence>();
}
