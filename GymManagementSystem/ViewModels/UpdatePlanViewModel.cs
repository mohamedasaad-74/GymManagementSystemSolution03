using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Description is required ")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description Must be between 5 and 200 chars ")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "DurationDays is required ")]
        [Range(1, 365, ErrorMessage = "DurationDays Must be between 1 and 365 Days")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }
        [Display(Name = "Price (EGP)")]
        [Required(ErrorMessage = "Price is required ")]
        [Range(0.01, 10000, ErrorMessage = "Pric Must be Greater than 0")]
        public decimal Price { get; set; }

    }
}
