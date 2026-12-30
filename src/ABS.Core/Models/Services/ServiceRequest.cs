using System.ComponentModel.DataAnnotations;

namespace ABS.Core.Models.Services
{
    public class ServiceRequest
    {
        public required Guid Id { get; set; }

        [Required, StringLength(100, MinimumLength = 1)]
        public required string Name { get; set; }

        [Required, StringLength(50, MinimumLength = 1)]
        public required string Category { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal MonthlyFee { get; set; }

        [Required, StringLength(3, MinimumLength = 3)]
        public required string Currency { get; set; }

        public bool IsActive { get; set; }
    }
}
