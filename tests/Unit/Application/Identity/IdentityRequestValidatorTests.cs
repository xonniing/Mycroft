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

    [Theory]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("12A456")]
    [InlineData("１２３４５６")]
    public void VerifyOtpRequestValidator_ShouldRejectNonSixDigitAsciiCodes(string code)
    {
        VerifyOtpRequestValidator validator = new();

        FluentValidation.Results.ValidationResult result = validator.Validate(
            new VerifyOtpRequest(Guid.NewGuid(), code));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void VerifyOtpRequestValidator_ShouldRejectEmptyChallengeId()
    {
        VerifyOtpRequestValidator validator = new();

        FluentValidation.Results.ValidationResult result = validator.Validate(new VerifyOtpRequest(Guid.Empty, "123456"));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(error => error.PropertyName == nameof(VerifyOtpRequest.ChallengeId));
    }

    [Fact]
    public void ResendOtpRequestValidator_ShouldRejectEmptyChallengeId()
    {
        ResendOtpRequestValidator validator = new();

        FluentValidation.Results.ValidationResult result = validator.Validate(new ResendOtpRequest(Guid.Empty));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(error => error.PropertyName == nameof(ResendOtpRequest.ChallengeId));
    }
}