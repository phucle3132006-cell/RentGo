using Xunit;
using Moq;
using CarRental.BLL.Services;
using CarRental.DAL.Interfaces;
using CarRental.Models.DTOs.VehicleModels;
using CarRental.Models.Enums;

namespace CarRental.Tests;

public class VehicleModelServiceTests
{
    private static CreateVehicleModelRequest ValidRequest() => new()
    {
        Category = VehicleCategory.OTO, Brand = "Toyota", Model = "Vios",
        Year = 2024, Seats = 5, PricePerDay = 500000m
    };

    [Fact(DisplayName = "UT-01 - Reject empty brand")]
    public async Task UT_01()
    {
        var repository = new Mock<IVehicleModelRepository>(MockBehavior.Strict);
        var service = new VehicleModelService(repository.Object);
        var request = ValidRequest();
        request.Brand = "";

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Hãng xe không được để trống.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-02 - Reject empty model name")]
    public async Task UT_02()
    {
        var repository = new Mock<IVehicleModelRepository>(MockBehavior.Strict);
        var service = new VehicleModelService(repository.Object);
        var request = ValidRequest();
        request.Model = "";

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Tên mẫu xe không được để trống.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-03 - Reject manufacturing year below 1900")]
    public async Task UT_03()
    {
        var repository = new Mock<IVehicleModelRepository>(MockBehavior.Strict);
        var service = new VehicleModelService(repository.Object);
        var request = ValidRequest();
        request.Year = 1899;

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Năm sản xuất không hợp lệ.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-04 - Reject zero seats")]
    public async Task UT_04()
    {
        var repository = new Mock<IVehicleModelRepository>(MockBehavior.Strict);
        var service = new VehicleModelService(repository.Object);
        var request = ValidRequest();
        request.Seats = 0;

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Số chỗ ngồi không hợp lệ.", error.Message);
        repository.VerifyNoOtherCalls();
    }

    [Fact(DisplayName = "UT-05 - Reject zero daily rate")]
    public async Task UT_05()
    {
        var repository = new Mock<IVehicleModelRepository>(MockBehavior.Strict);
        var service = new VehicleModelService(repository.Object);
        var request = ValidRequest();
        request.PricePerDay = 0;

        var error = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request));
        Assert.Equal("Giá thuê mỗi ngày phải lớn hơn 0.", error.Message);
        repository.VerifyNoOtherCalls();
    }

}
