using FluentAssertions;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Validators.Identity;
using Xunit;

namespace Mycroft.Server.UnitTests.Application.Identity;

public sealed class IdentityRequestValidatorTests
{
    [Fact]
    public void LoginRequestValidator_ShouldAcceptValidCredentials()
    {
        LoginRequestValidator validator = new();

        FluentValidation.Results.ValidationResult result = validator.Validate(
            new LoginRequest("person@example.com", "correct horse battery staple"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "password")]
    [InlineData("not-an-email", "password")]
    [InlineData("person@example.com", "")]
    public void LoginRequestValidator_ShouldRejectInvalidCredentials(string email, string password)
    {
        LoginRequestValidator validator = new();

        FluentValidation.Results.ValidationResult result = validator.Validate(new LoginRequest(email, password));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RegisterRequestValidator_ShouldAcceptFullNameAtMaximumLength()
    {
        RegisterRequestValidator validator = new();
        RegisterRequest request = new(new string('A', 88), "person@example.com", "ValidPass1!");

        FluentValidation.Results.ValidationResult result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void RegisterRequestValidator_ShouldRejectFullNameAboveMaximumLength()
    {
        RegisterRequestValidator validator = new();
        RegisterRequest request = new(new string('A', 89), "person@example.com", "ValidPass1!");

        FluentValidation.Results.ValidationResult result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(failure => failure.PropertyName == nameof(RegisterRequest.FullName));
    }

    [Theory]
    [InlineData("not-an-email", "ValidPass1!")]
    [InlineData("person@example.com", "lowercase1!")]
    [InlineData("person@example.com", "UPPERCASE1!")]
    [InlineData("person@example.com", "ValidPass!")]
    [InlineData("person@example.com", "ValidPass1")]
    [InlineData("person@example.com", "Short1!")]
    public void RegisterRequestValidator_ShouldRejectInvalidEmailOrPassword(string email, string password)
    {
        RegisterRequestValidator validator = new();
        RegisterRequest request = new("Example Person", email, password);

        FluentValidation.Results.ValidationResult result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
    }
}