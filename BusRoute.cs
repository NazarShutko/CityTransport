using System.ComponentModel.DataAnnotations;

namespace CityTransport.Models;

public class BusRoute
{
    public int Id { get; set; }

    [Display(Name = "Номер маршруту")]
    [Required(ErrorMessage = "Вкажіть номер маршруту")]
    [StringLength(10, ErrorMessage = "Не більше 10 символів")]
    public string Number { get; set; } = "";

    [Display(Name = "Початкова зупинка")]
    [Required(ErrorMessage = "Вкажіть початкову зупинку")]
    [StringLength(50)]
    public string StartStop { get; set; } = "";

    [Display(Name = "Кінцева зупинка")]
    [Required(ErrorMessage = "Вкажіть кінцеву зупинку")]
    [StringLength(50)]
    public string EndStop { get; set; } = "";

    public ICollection<Bus> Buses { get; set; } = new List<Bus>();
}
