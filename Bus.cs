using System.ComponentModel.DataAnnotations;

namespace CityTransport.Models;

public class Bus
{
    public int Id { get; set; }

    [Display(Name = "Бортовий номер")]
    [Required(ErrorMessage = "Вкажіть бортовий номер")]
    [StringLength(6)]
    [RegularExpression(@"^[A-ZА-ЯІЇЄ]{2}-\d{3}$", ErrorMessage = "Формат: дві великі літери, дефіс, три цифри (КР-123)")]
    public string BoardNumber { get; set; } = "";

    [Display(Name = "Модель")]
    [Required(ErrorMessage = "Вкажіть модель")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Модель від 2 до 50 символів")]
    public string ModelName { get; set; } = "";

    [Display(Name = "Рік випуску")]
    [Range(1990, 2026, ErrorMessage = "Рік випуску від 1990 до 2026")]
    public int Year { get; set; }

    [Display(Name = "Кількість місць")]
    [Range(10, 200, ErrorMessage = "Кількість місць від 10 до 200")]
    public int Seats { get; set; }

    [Display(Name = "Вартість")]
    [Range(0, 50000000, ErrorMessage = "Вартість від 0 до 50 000 000 грн")]
    [DisplayFormat(DataFormatString = "{0:N0} грн")]
    public int Price { get; set; }

    [Display(Name = "Дата техогляду")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
    public DateTime LastInspection { get; set; } = DateTime.Today;

    [Display(Name = "Маршрут")]
    [Required(ErrorMessage = "Оберіть маршрут")]
    public int RouteId { get; set; }

    [Display(Name = "Маршрут")]
    public BusRoute? Route { get; set; }
}
