using FluentValidation;
using MediatR;
using Mora.Application.Common.Behaviors;
using Mora.Application.Common.CQRS;

namespace Mora.Tests;

public sealed class ValidationBehaviorTests
{
    private sealed record SampleCommand(string Name) : ICommand<string>;

    private sealed class SampleCommandValidator : AbstractValidator<SampleCommand>
    {
        public SampleCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }
    }

    [Fact]
    public async Task Handle_Should_Throw_ValidationException_And_Skip_Next_When_Invalid()
    {
        var behavior = new ValidationBehavior<SampleCommand, string>([new SampleCommandValidator()]);
        var nextCalled = false;

        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(new SampleCommand(string.Empty), next, CancellationToken.None));

        Assert.False(nextCalled);
        Assert.Contains(exception.Errors, e => e.PropertyName == nameof(SampleCommand.Name));
    }

    [Fact]
    public async Task Handle_Should_Invoke_Next_When_Valid()
    {
        var behavior = new ValidationBehavior<SampleCommand, string>([new SampleCommandValidator()]);

        RequestHandlerDelegate<string> next = _ => Task.FromResult("ok");

        var result = await behavior.Handle(new SampleCommand("MORA"), next, CancellationToken.None);

        Assert.Equal("ok", result);
    }
}
