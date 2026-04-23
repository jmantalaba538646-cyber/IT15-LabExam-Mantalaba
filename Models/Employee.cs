using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last Name is required.")]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required.")]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Daily Rate is required.")]
        [Display(Name = "Daily Rate")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Daily Rate must be greater than 0.")]
        [DataType(DataType.Currency)]
        public decimal DailyRate { get; set; }

        // Navigation property
        public ICollection<Payroll>? Payrolls { get; set; }

        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";
    }
}
