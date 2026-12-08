using eCampus.web.Models.EBabillard;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Data;

// Partie e-Babillard du DbContext : les publications
public partial class ApplicationDbContext
{
    public DbSet<Publication> Publications => Set<Publication>();
}
