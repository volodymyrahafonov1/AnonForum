using AnonForum.Data.DataClass;
using Microsoft.EntityFrameworkCore;

namespace AnonForum.Data.Context
{
    public class BoardContext : DbContext
    {
        public DbSet<Board> Boards { get; set; }

        public BoardContext(DbContextOptions<BoardContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Boards;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Board>().HasData(
                    new Board { Id = 1, BoardName = "Social", BoardDescription="Борд для простих повсякденних розмов", BoardSymbols="soc"},
                    new Board { Id = 2, BoardName = "Technical", BoardDescription = "Борд про технічні теми, все від заліза до штучного інтелекту", BoardSymbols = "tech" },
                    new Board { Id = 3, BoardName = "Artist", BoardDescription = "Борд про творчість, культуру та все пов'язане з ними", BoardSymbols = "art" }
                );
        }
    }
}
