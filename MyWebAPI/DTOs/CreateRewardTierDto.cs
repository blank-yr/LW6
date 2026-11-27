using System.ComponentModel.DataAnnotations;

namespace MyWebAPI.DTOs;

public class CreateRewardTierDto
{
    [Required(ErrorMessage = "Назва винагороди є обов'язковою.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва має бути від 3 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Опис винагороди є обов'язковим.")]
    [MaxLength(500, ErrorMessage = "Опис не може перевищувати 500 символів.")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 1000000, ErrorMessage = "Мінімальний внесок має бути не менше 1 грн.")]
    public decimal MinimumPledgeAmount { get; set; }

    public int? AvailableQuantity { get; set; }
}