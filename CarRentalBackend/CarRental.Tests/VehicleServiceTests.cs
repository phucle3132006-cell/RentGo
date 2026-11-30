using Xunit;
using Moq;
using CarRental.BLL.Services;
using CarRental.DAL.Interfaces;
using CarRental.Models.DTOs.Vehicles;
using CarRental.Models.Enums;

namespace CarRental.Tests;

public class VehicleServiceTests
{
    private static CreateVehicleRequest ValidRequest() => new()
    {
        VehicleModelId = 1, LicensePlate = "51A-12345",
        Color = "White", Condition = "Good", Status = VehicleStatus.AVAILABLE
    };

    [Fact(DisplayName = "UT-06 - Reject invalid model ID")]
    public async Task UT_06()
    {
        var repository = new Mock<IVehicleRepository>(MockBehavior.Strict);
        var service = new VehicleService(repository.Object);
        var request = ValidRequest();
        request.VehicleModelId = 0;

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("VehicleModelId khong hop le.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-07 - Reject empty license plate")]
    public async Task UT_07()
    {
        var repository = new Mock<IVehicleRepository>(MockBehavior.Strict);
        var service = new VehicleService(repository.Object);
        var request = ValidRequest();
        request.LicensePlate = "";

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Bien so xe khong duoc de trong.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-08 - Reject license plate longer than 20 characters")]
    public async Task UT_08()
    {
        var repository = new Mock<IVehicleRepository>(MockBehavior.Strict);
        var service = new VehicleService(repository.Object);
        var request = ValidRequest();
        request.LicensePlate = new string('A', 21);

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Bien so xe toi da 20 ky tu.", error.Message);
        repository.VerifyNoOtherCalls();
    }

}
