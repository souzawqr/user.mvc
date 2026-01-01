using Microsoft.EntityFrameworkCore;
using metadata.Api.model;

namespace metadata.Api.infrastructure;

public class dbcontext: DbContext
{
    public dbcontext(DbContextOptions<dbcontext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    
    
    
    
}