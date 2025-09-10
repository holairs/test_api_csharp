// Archivo: Data/ApiDbContext.cs

using Microsoft.EntityFrameworkCore;
using REST.Models.Domain;

namespace REST.Data;

public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions options) : base(options)
    {
    }


    public DbSet<Usuario> Usuarios { get; set; }
}