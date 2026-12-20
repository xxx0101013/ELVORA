using System.ComponentModel.DataAnnotations;

namespace ELVORA.Models.ViewModels;

public class BookingViewModel
{
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Укажите ваше имя.")]
    [StringLength(100)]
    [Display(Name = "Ваше имя")]
    public string GuestName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите электронную почту.")]
    [EmailAddress(ErrorMessage = "Введите корректный адрес электронной почты.")]
    [Display(Name = "Электронная почта")]
    public string GuestEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите номер телефона.")]
    [Phone(ErrorMessage = "Введите корректный номер телефона.")]
    [Display(Name = "Телефон")]
    public string GuestPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите дату заезда.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата заезда")]
    public DateTime CheckIn { get; set; }

    [Required(ErrorMessage = "Укажите дату выезда.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата выезда")]
    public DateTime CheckOut { get; set; }

    [Range(1, 10, ErrorMessage = "Количество гостей должно быть от 1 до 10.")]
    [Display(Name = "Количество гостей")]
    public int GuestsCount { get; set; } = 1;
}
