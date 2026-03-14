using Microsoft.EntityFrameworkCore;

namespace Mission10.Data
{
    public class BowlingLeagueContext : DbContext
    {
        public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
            : base(options)
        {
        }

        public DbSet<Bowler> Bowlers => Set<Bowler>();
        public DbSet<Team> Teams => Set<Team>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bowler>().ToTable("Bowlers");
            modelBuilder.Entity<Team>().ToTable("Teams");

            modelBuilder.Entity<Team>().HasData(
                new Team { TeamId = 1, TeamName = "Marlins" },
                new Team { TeamId = 2, TeamName = "Sharks" }
            );

            modelBuilder.Entity<Bowler>().HasData(
                new Bowler
                {
                    BowlerId = 1,
                    BowlerFirstName = "Barbara",
                    BowlerMiddleInit = "A",
                    BowlerLastName = "Fournier",
                    BowlerAddress = "123 Bowling Ln",
                    BowlerCity = "Provo",
                    BowlerState = "UT",
                    BowlerZip = "84604",
                    BowlerPhoneNumber = "801-555-1111",
                    TeamId = 1
                },
                new Bowler
                {
                    BowlerId = 2,
                    BowlerFirstName = "David",
                    BowlerMiddleInit = "B",
                    BowlerLastName = "Fournier",
                    BowlerAddress = "456 Strike St",
                    BowlerCity = "Orem",
                    BowlerState = "UT",
                    BowlerZip = "84057",
                    BowlerPhoneNumber = "801-555-2222",
                    TeamId = 2
                }
            );
        }
    }
}
