using System.ComponentModel.DataAnnotations;

namespace CurePaymentCalculator.Models
{
    public class CureCase
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Classification { get; set; } = string.Empty;

        [Range(0.01, 500)]
        [DataType(DataType.Currency)]
        [Display(Name = "Required Rate")]
        public decimal RequiredRate { get; set; }

        [Range(0.01, 500)]
        [DataType(DataType.Currency)]
        [Display(Name = "Paid Rate")]
        public decimal PaidRate { get; set; }

        [Range(0.25, 5000)]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        //Interest starts on payday
        [DataType(DataType.Date)]
        [Display(Name = "Payday")]
        public DateTime Payday { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Cure Payment Date")]
        public DateTime CurePaymentDate { get; set; } = DateTime.Today;

        //File name of the uploaded pay stub image
        public string? ImageFileName { get; set; }

        //Calculated values (no setter, so EF Core does not save them)
        [DataType(DataType.Currency)]
        public decimal Underpayment =>
            Math.Round(Math.Max(0, RequiredRate - PaidRate) * HoursWorked, 2);

        [Display(Name = "Days Late")]
        public int DaysLate =>
            Math.Max(0, (CurePaymentDate.Date - Payday.Date).Days);
    }
}