using AnonForum.Data.DataClass;
using Microsoft.EntityFrameworkCore;

namespace AnonForum.Data.Context
{
    public class ThreadContext : DbContext
    {
        public DbSet<ThreadMessages> ThreadsMessages { get; set; }
        public ThreadContext(DbContextOptions<ThreadContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ThreadMessages;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ThreadMessages>().HasData(
                    new ThreadMessages { Id = 1, BoardOnId = 1, CreatedOn = new DateTime(2026, 3, 22), Description = "Завжди було цікаво дізнатися у випадкових аноніммних пересічних як вони проводили свій день і що взагалі у них було цікавого", Name = "Що було цікавого сьогодні?"},
                    new ThreadMessages { Id = 2, BoardOnId = 2, CreatedOn = new DateTime(2026, 3, 21), Description = "Тред, для оптимізаторів всіх процесів, вітаються поради про програмну оптимізацію, а не стандартна порада: \"іди купи собі ссд лол\"", Name = "Як оптимізувати швидкість запуску ПК?" },
                    new ThreadMessages { Id = 3, BoardOnId = 3, CreatedOn = new DateTime(2026, 12, 24), Description = "Розкажіть випадковим людям, який ваш улюблений та незвичайний фільм можна було подивитися.", Name = "Який фільм подивитися?" },
                    new ThreadMessages { Id = 4, BoardOnId = 1, CreatedOn = new DateTime(2026, 12, 23), Description = "Розкажіть де б ви хотіли відпочити і чому рекомендували б туди поїхати на відпустку чи просто на вихідні", Name = "Де відпочити?" }
                );
        }
    }
}
