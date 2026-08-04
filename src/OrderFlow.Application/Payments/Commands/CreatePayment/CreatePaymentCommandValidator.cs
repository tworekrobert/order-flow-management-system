using FluentValidation;

namespace OrderFlow.Application.Payments.Commands.CreatePayment;

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.ProviderReference)
            .MaximumLength(128)
            .When(x => !string.IsNullOrWhiteSpace(x.ProviderReference));
    }
}
