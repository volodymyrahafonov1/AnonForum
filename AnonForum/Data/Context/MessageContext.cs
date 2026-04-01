using AnonForum.Data.DataClass;
using Microsoft.EntityFrameworkCore;

namespace AnonForum.Data.Context
{
    public class MessageContext : DbContext {
        public DbSet<Message> Messages { get; set; }

        public MessageContext(DbContextOptions<MessageContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Messages;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Message>().HasData(
                    new Message { Id=1, MessageText="Повідомлення", createdOn= new DateTime(2026, 12, 25, 12, 20, 00), ThreadOnId= 1 },
                    new Message { Id = 2, MessageText = "Повідомлення", createdOn = new DateTime(2026, 12, 25, 12, 22, 00), ThreadOnId = 2 },
                    new Message { Id = 3, MessageText = "Повідомлення", createdOn = new DateTime(2026, 12, 25, 12, 22, 30), ThreadOnId = 3 },
                    new Message { Id = 4, MessageText = "Повідомлення", createdOn = new DateTime(2026, 12, 25, 12, 23, 00), ThreadOnId = 4 }
                );
        }
    }
}
