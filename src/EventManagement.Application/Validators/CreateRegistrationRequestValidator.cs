namespace EventManagement.Application.Validators;

using FluentValidation;
using EventManagement.Application.DTOs.Registrations;

public class CreateRegistrationRequestValidator : AbstractValidator<CreateRegistrationRequestDto>
{
    public CreateRegistrationRequestValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("Event is required.");
    }
}
