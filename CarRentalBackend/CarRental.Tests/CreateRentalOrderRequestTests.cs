using Xunit;
using System.ComponentModel.DataAnnotations;
using CarRental.Models.DTOs.RentalOrders;

namespace CarRental.Tests;

public class CreateRentalOrderRequestTests
{
    [Fact(DisplayName = "UT-12 - Accept valid rental request DTO")]
    public void UT_12()
    {
        var start = DateTimeOffset.UtcNow.AddDays(2);
        var request = new CreateRentalOrderRequest
        {
            VehicleIds = new() { 1, 2 },
            StartDatetime = start,
            EndDatetime = start.AddDays(1)
        };
        var errors = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), errors, true);
        Assert.True(valid);
        Assert.Empty(errors);
    }
}
