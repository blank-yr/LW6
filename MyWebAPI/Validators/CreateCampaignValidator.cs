using FluentValidation;
using MyWebAPI.DTOs;

namespace MyWebAPI.Validators;

public class CreateCampaignValidator : AbstractValidator<CreateCampaignDto>
{
    public CreateCampaignValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Заголовок є обов'язковим.")
            .Length(5, 150).WithMessage("Довжина заголовка повинна бути від 5 до 150 символів.");

        RuleFor(x => x.TargetAmount)
            .GreaterThanOrEqualTo(10000)
            .WithMessage("Фінансова мета повинна становити щонайменше 10 000 грн.");

        RuleFor(x => x.DurationDays)
            .InclusiveBetween(14, 60)
            .WithMessage("Тривалість збору повинна бути від 14 до 60 календарних днів.");

        RuleFor(x => x.RewardTiers)
            .Must(tiers => tiers != null && tiers.Count >= 2)
            .WithMessage("Автор повинен надати хоча б два рівні винагород.");

        // Регулярний вираз для валідації українського IBAN (UA + 26 цифр)
        RuleFor(x => x.AuthorIban)
            .Matches(@"^UA\d{26}$")
            .WithMessage("Некоректний формат IBAN (очікується UA та 26 цифр).");
    }
}