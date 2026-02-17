using CamelRegistry.Models;
using CamelRegistry.Validation;

namespace CamelRegistry.Tests;

public class CamelValidatorTests
{
    private readonly CamelValidator _validator = new();

    [Fact]
    public void Validate_ShouldFail_WhenNameIsEmpty()
    {
        var camel = new Camel { Name = "", HumpCount = 2 };

        var result = _validator.Validate(camel);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_ShouldFail_WhenHumpCountIsInvalid()
    {
        var camel = new Camel { Name = "Béla", HumpCount = 3 };

        var result = _validator.Validate(camel);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "HumpCount");
    }

    [Fact]
    public void Validate_ShouldPass_WhenCamelIsValid()
    {
        var camel = new Camel { Name = "Szafari", HumpCount = 1 };

        var result = _validator.Validate(camel);

        Assert.True(result.IsValid);
    }
}