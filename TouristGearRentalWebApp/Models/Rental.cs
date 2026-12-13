using System.ComponentModel.DataAnnotations;
using TouristGearRentalWebApp.Enums;

namespace TouristGearRentalWebApp.Models;

public class Rental
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Оберіть клієнта.")]
    [Display(Name = "Клієнт")]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required(ErrorMessage = "Оберіть спорядження.")]
    [Display(Name = "Спорядження")]
    public int GearItemId { get; set; }
    public GearItem? GearItem { get; set; }

    [Required(ErrorMessage = "Вкажіть дату початку оренди.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата початку")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Вкажіть планову дату повернення.")]
    [DataType(DataType.Date)]
    [Display(Name = "Планова дата повернення")]
    public DateTime PlannedEndDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Фактична дата повернення")]
    public DateTime? ActualReturnDate { get; set; }

    [Display(Name = "Базова вартість (грн)")]
    public decimal BasePrice { get; set; }

    [Display(Name = "Знижка (грн)")]
    public decimal DiscountAmount { get; set; }

    [Display(Name = "Застава (грн)")]
    public decimal DepositAmount { get; set; }

    [Display(Name = "Пеня за прострочення (грн)")]
    public decimal LateFee { get; set; }

    [Display(Name = "Підсумкова сума (грн)")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Статус оренди")]
    public RentalStatus Status { get; set; } = RentalStatus.Active;
}
