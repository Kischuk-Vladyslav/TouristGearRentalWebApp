using System.ComponentModel.DataAnnotations;
using TouristGearRentalWebApp.Enums;

namespace TouristGearRentalWebApp.Models;

public class GearItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву спорядження.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Назва має містити від 3 до 150 символів.")]
    [Display(Name = "Назва спорядження")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Оберіть категорію.")]
    [Display(Name = "Категорія")]
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    [Required(ErrorMessage = "Вкажіть добовий тариф.")]
    [Range(1, 50000, ErrorMessage = "Добовий тариф має бути в межах від 1 до 50 000 грн.")]
    [Display(Name = "Тариф (грн на добу)")]
    public decimal DailyRentalPrice { get; set; }

    [Required(ErrorMessage = "Вкажіть ринкову вартість.")]
    [Range(10, 500000, ErrorMessage = "Ринкова вартість має бути більшою за 10 грн.")]
    [Display(Name = "Ринкова вартість (грн)")]
    public decimal MarketPrice { get; set; }

    [Range(0, 10000, ErrorMessage = "Кількість оренд не може бути від'ємною.")]
    [Display(Name = "Всього оренд")]
    public int RentalCount { get; set; }

    [Display(Name = "Статус")]
    public GearItemStatus Status { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
