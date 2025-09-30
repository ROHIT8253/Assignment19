
using Microsoft.EntityFrameworkCore;

namespace ClientCRUD.Data
{
            public class ApplicationDbContext : DbContext   
            {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
        {
             
        }

        public DbSet<ClientCRUD.Models.ClientModel> Clients { get; set; }
    }
}
