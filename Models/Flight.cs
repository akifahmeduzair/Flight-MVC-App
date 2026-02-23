using System;
using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class FlightItem
    {
        public int FlightItemId { get; set; }

        [Required]
        public string FlightNumber { get; set; } = string.Empty;

        [Required]
        public string From { get; set; } = string.Empty;

        [Required]
        public string To { get; set; } = string.Empty;

        [Required]
        public DateTime? Date { get; set; }

        [Required]
        [Range(1, 10000)]
        public decimal? Price { get; set; }

        public string Slug =>
            FlightNumber.Replace(" ", "-").ToLower();
    }
}