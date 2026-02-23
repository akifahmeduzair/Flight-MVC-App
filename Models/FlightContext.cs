using Microsoft.EntityFrameworkCore;

namespace Flight.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options)
            : base(options)
        {
        }

        public DbSet<FlightItem> Flights { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<FlightItem>().HasData(
        new FlightItem
        {
            FlightItemId = 1,
            FlightNumber = "UA3321",
            From = "Chicago",
            To = "New York",
            Date = new DateTime(2026, 2, 15),
            Price = 235
        },
        new FlightItem
        {
            FlightItemId = 2,
            FlightNumber = "QA1078",
            From = "Dubai",
            To = "London",
            Date = new DateTime(2026, 3, 1),
            Price = 590
        },
        new FlightItem
        {
            FlightItemId = 3,
            FlightNumber = "CA9087",
            From = "Hong Kong",
            To = "San Francisco",
            Date = new DateTime(2026, 6, 15),
            Price = 900
        }
    );
        }
    }
}