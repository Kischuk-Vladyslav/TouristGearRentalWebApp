using System.ComponentModel.DataAnnotations;

namespace TouristGearRentalWebApp.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть ПІБ клієнта.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "ПІБ має містити від 3 до 120 символів.")]
    [Display(Name = "ПІБ клієнта")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Вкажіть email клієнта.")]
    [EmailAddress(ErrorMessage = "Введіть коректну адресу email.")]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Вкажіть номер телефону клієнта.")]
    [Phone(ErrorMessage = "Введіть коректний номер телефону.")]
    [Display(Name = "Номер телефону")]
    public string PhoneNumber { get; set; }

    [Range(0, 1000, ErrorMessage = "Кількість завершених оренд не може бути від'ємною.")]
    [Display(Name = "Кількість оренд")]
    public int RentalCount { get; set; }

    [Display(Name = "Заблокований")]
    public bool IsBlocked { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
