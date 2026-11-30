using Xunit;
using Moq;
using CarRental.BLL.Services;
using CarRental.DAL.Interfaces;
using CarRental.DAL.Context;
using CarRental.Models.DTOs.RentalOrders;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Tests;

public class RentalOrderServiceTests
{
    private static CreateRentalOrderRequest ValidRequest()
    {
        var start = DateTimeOffset.UtcNow.AddDays(2);
        return new() { VehicleIds = new() { 1, 2 }, StartDatetime = start, EndDatetime = start.AddDays(1) };
    }

    [Fact(DisplayName = "UT-09 - Reject empty vehicle list")]
    public async Task UT_09()
    {
        var repository = new Mock<IRentalOrderRepository>(MockBehavior.Strict);
        // No database provider: validation must reject the request before any database access.
        using var context = new CarRentalDbContext(new DbContextOptionsBuilder<CarRentalDbContext>().Options);
        var service = new RentalOrderService(repository.Object, context);
        var request = ValidRequest();
        request.VehicleIds.Clear();

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(1, request));
        Assert.Equal("request", error.ParamName);
        Assert.StartsWith("Vehicle IDs must be positive and distinct, and at least one is required.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-10 - Reject duplicate vehicle IDs")]
    public async Task UT_10()
    {
        var repository = new Mock<IRentalOrderRepository>(MockBehavior.Strict);
        // No database provider: validation must reject the request before any database access.
        using var context = new CarRentalDbContext(new DbContextOptionsBuilder<CarRentalDbContext>().Options);
        var service = new RentalOrderService(repository.Object, context);
        var request = ValidRequest();
        request.VehicleIds = new() { 1, 1 };

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(1, request));
        Assert.Equal("request", error.ParamName);
        Assert.StartsWith("Vehicle IDs must be positive and distinct, and at least one is required.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-11 - Reject return time before pickup")]
    public async Task UT_11()
    {
        var repository = new Mock<IRentalOrderRepository>(MockBehavior.Strict);
        // No database provider: validation must reject the request before any database access.
        using var context = new CarRentalDbContext(new DbContextOptionsBuilder<CarRentalDbContext>().Options);
        var service = new RentalOrderService(repository.Object, context);
        var request = ValidRequest();
        request.EndDatetime = request.StartDatetime!.Value.AddMinutes(-1);

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(1, request));
        Assert.Equal("request", error.ParamName);
        Assert.StartsWith("Both rental times are required and the end must be after the start.", error.Message);
        repository.VerifyNoOtherCalls();
    }

}
