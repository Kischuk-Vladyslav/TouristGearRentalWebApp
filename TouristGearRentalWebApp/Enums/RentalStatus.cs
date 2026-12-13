using System.ComponentModel.DataAnnotations;

namespace TouristGearRentalWebApp.Enums;

public enum RentalStatus
{
    [Display(Name = "Активна")]
    Active,
    [Display(Name = "Повернена")]
    Returned,
    [Display(Name = "Скасована")]
    Canceled
}
