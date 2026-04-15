using System.ComponentModel.DataAnnotations;

namespace Activity_2.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 200 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0.")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Transaction type is required.")]
        public string Type { get; set; } = "Credit"; // "Credit" or "Debit"

        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.Now;

        public string CreatedBy { get; set; } = string.Empty;
    }
}