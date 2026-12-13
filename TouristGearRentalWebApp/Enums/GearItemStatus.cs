using System.ComponentModel.DataAnnotations;

namespace TouristGearRentalWebApp.Enums;

public enum GearItemStatus
{
    [Display(Name = "Доступно")]
    Available,
    [Display(Name = "В оренді")]
    Rented,
    [Display(Name = "Потрібно обслуговування")]
    NeedsMaintenance
}
