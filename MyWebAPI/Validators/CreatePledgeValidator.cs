using FluentValidation;
using MyWebAPI.DTOs;

namespace MyWebAPI.Validators;

public class CreatePledgeValidator : AbstractValidator<CreatePledgeDto>
{
    public CreatePledgeValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Сума внеску повинна бути більшою за 0 грн.");

        // Регулярний вираз для перевірки Email
        RuleFor(x => x.BackerEmail)
            .Matches(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$")
            .WithMessage("Некоректний формат адреси електронної пошти.");

        // Регулярний вираз для українського номера телефону (+380XXXXXXXXX)
        RuleFor(x => x.BackerPhone)
            .Matches(@"^\+380\d{9}$")
            .WithMessage("Номер телефону повинен відповідати формату +380XXXXXXXXX.");
    }
}