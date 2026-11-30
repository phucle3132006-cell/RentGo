# RentGo — Chapter 7.5 Unit Tests

Copy the entire `CarRental.Tests` folder into `CarRentalBackend`, beside CarRental.BLL, DAL and Models. Do not replace application code.

From PowerShell in CarRentalBackend:

```powershell
dotnet --version
dotnet sln .\CarRentalBackend.slnx add .\CarRental.Tests\CarRental.Tests.csproj
dotnet test .\CarRental.Tests\CarRental.Tests.csproj --logger "console;verbosity=normal" --logger "trx;LogFileName=RentGo_UnitTests.trx"
```

Requires .NET 10 SDK and access to NuGet for initial restore. No running API, frontend, SQL Server or JWT secret is needed. If the project is already in the solution, skip the sln add command.

UT-01–05: VehicleModelService validation; UT-06–08: VehicleService validation; UT-09–11: RentalOrderService early validation; UT-12: DTO validation. Strict repository mocks ensure no repository calls for rejected input. The rental service uses a context without a provider because all three test cases must reject before database access. UT-12 does not verify actual order persistence. UT-03 exercises the lower invalid year boundary (1899), not every out-of-range value.

Expected discovery: 12 tests. Record actual results and retain `CarRental.Tests/TestResults/RentGo_UnitTests.trx`. Do not report all passed until the test run confirms it. These are targeted validation unit tests, not full business logic or code coverage.

The files were checked against the supplied RentGo source archive but not compiled or executed in the authoring environment (no .NET SDK).
