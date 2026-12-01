using Microsoft.EntityFrameworkCore;
using Pagination.Models;

namespace Pagination.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
}
