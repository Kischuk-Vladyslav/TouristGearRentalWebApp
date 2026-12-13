using System.ComponentModel.DataAnnotations;

namespace TouristGearRentalWebApp.Models;

public class Category
{
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage ="Ім'я категорії є обов'язковим")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має містити від 2 до 100 символів.")]
    [Display(Name = "Назва категорії")]
    public string Name { get; set; }
    [StringLength(300, ErrorMessage = "Опис не може перевищувати 300 символів.")]
    [Display(Name = "Опис")]
    public string Description { get; set; }
    public ICollection<GearItem> GearItems { get; set; } = new List<GearItem>();
}
