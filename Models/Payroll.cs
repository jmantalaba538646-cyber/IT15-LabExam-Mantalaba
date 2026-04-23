using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcApp.Models
{
    public class Payroll
    {
        [Key]
        public int PayrollId { get; set; }

        [Required]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Days Worked is required.")]
        [Display(Name = "Days Worked")]
        [Range(0, 31, ErrorMessage = "Days Worked must be between 0 and 31.")]
        public decimal DaysWorked { get; set; }

        [Display(Name = "Gross Pay")]
        [DataType(DataType.Currency)]
        public decimal GrossPay { get; set; }

        [Required]
        [Display(Name = "Deduction")]
        [Range(0, double.MaxValue, ErrorMessage = "Deduction cannot be negative.")]
        [DataType(DataType.Currency)]
        public decimal Deduction { get; set; }

        [Display(Name = "Net Pay")]
        [DataType(DataType.Currency)]
        public decimal NetPay { get; set; }

        // Navigation property
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
