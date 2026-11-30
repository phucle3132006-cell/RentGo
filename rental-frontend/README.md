# RentGo — Car & Motorbike Rental System

RentGo là hệ thống thuê ô tô và xe máy với hai vai trò: **CUSTOMER** và **ADMIN**. Tài liệu này hướng dẫn cài đặt và chạy bản demo trên Windows và macOS từ mã nguồn hiện tại.

## 1. Công nghệ và cấu trúc

- Backend: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT.
- Frontend: HTML, CSS, JavaScript; Node.js làm máy chủ local và reverse proxy.
- Database: Microsoft SQL Server 2022 (compatibility level 160).
- Unit tests: dự án `CarRental.Tests`.

```text
RentGo-main/
├── CarRentalBackend/
│   ├── CarRental.API/
│   ├── CarRental.BLL/
│   ├── CarRental.DAL/
│   ├── CarRental.Models/
│   ├── CarRental.Tests/
│   └── CarRentalBackend.slnx
├── rental-frontend/
│   ├── admin/
│   ├── css/
│   ├── js/
│   ├── index.html
│   └── serve.mjs
├── RentGo_script_portable.sql
├── 01_seed_vehicles.sql
└── 02_seed_revenue_full.sql
```

## 2. Yêu cầu môi trường

| Thành phần | Yêu cầu |
|---|---|
| .NET SDK | 10.0 (SDK, không chỉ Runtime) |
| Node.js | 24.x (khuyến nghị theo môi trường kiểm thử frontend) |
| SQL Server | 2022 hoặc phiên bản tương thích level 160 |
| Git | Nếu tải mã nguồn bằng clone |
| Công cụ SQL | SSMS trên Windows; VS Code + MSSQL extension trên macOS |

Tải phần mềm: [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0), [Node.js](https://nodejs.org/en/download), [VS Code](https://code.visualstudio.com/), [MSSQL extension](https://marketplace.visualstudio.com/items?itemName=ms-mssql.mssql).

Clone repository bằng URL trên GitHub hoặc tải ZIP và giải nén. Các lệnh bên dưới giả định terminal đang ở thư mục gốc chứa `CarRentalBackend` và `rental-frontend`. Không cần Visual Studio để chạy bằng CLI. Cần Internet để restore NuGet lần đầu.

## 3. Thiết lập trên Windows

Các lệnh Windows sử dụng **CMD**.

### 3.1. Kiểm tra công cụ

```cmd
dotnet --version
node --version
```

### 3.2. Tạo cơ sở dữ liệu

1. Cài SQL Server 2022 Express/Developer và SSMS. Khởi động SQL Server.
2. Kết nối tới instance thực tế, ví dụ `.\SQLEXPRESS`, bằng Windows Authentication.
3. Mở `RentGo_script_portable.sql` trong SSMS, kết nối bằng tài khoản có quyền tạo database, chọn Execute toàn bộ script.
4. Refresh Databases và kiểm tra `CarMotorbikeRentalDB`.

Script đã chứa schema và dữ liệu mẫu. Chỉ chạy trên database mới, không chạy lại trên database đã có bảng. Hai script seed bổ sung không bắt buộc; xem mục 5.

### 3.3. Cấu hình backend

Nếu dùng SQL Express instance mặc định của dự án thì connection string trong `appsettings.json` đã phù hợp. Có thể cấu hình riêng qua User Secrets (đổi tên instance nếu cần):

```cmd
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=CarMotorbikeRentalDB;Trusted_Connection=True;TrustServerCertificate=True;" --project CarRentalBackend/CarRental.API
```

Tạo JWT key ngẫu nhiên bằng Node.js và lưu tại máy local:

```cmd
node -e "console.log(require('crypto').randomBytes(32).toString('hex'))"
dotnet user-secrets set "JwtSettings:Key" "REPLACE_WITH_GENERATED_KEY" --project CarRentalBackend/CarRental.API
```

Thay `REPLACE_WITH_GENERATED_KEY` bằng chuỗi vừa sinh. Không commit key hoặc mật khẩu SQL vào Git. Project đã có `UserSecretsId`, không cần chạy `user-secrets init`.

### 3.4. Chạy backend và frontend

Terminal 1 (từ thư mục gốc):

```cmd
dotnet restore CarRentalBackend/CarRentalBackend.slnx
dotnet dev-certs https --trust
dotnet run --project CarRentalBackend/CarRental.API --launch-profile https
```

Terminal 2 (từ thư mục gốc):

```cmd
cd rental-frontend
node --use-system-ca serve.mjs
```

Mở http://127.0.0.1:5500/ và giữ cả hai terminal đang chạy.

## 4. Thiết lập trên macOS (Intel và Apple Silicon)

Các lệnh macOS sử dụng Terminal (zsh/bash). Không cần SSMS, Visual Studio hoặc sửa source code.

### 4.1. Cài công cụ

Kiểm tra kiến trúc máy:

```bash
uname -m
```

`arm64` là Apple Silicon; `x86_64` là Intel (hoặc terminal chạy qua Rosetta). Cài .NET 10 SDK và Node.js 24 đúng kiến trúc máy từ các trang chính thức ở mục 2. Kiểm tra:

```bash
dotnet --version
node --version
```

### 4.2. Chuẩn bị SQL Server

SQL Server không có bản engine cài trực tiếp trên macOS. Chọn **một** phương án sau:

**A — Khuyến nghị, đặc biệt cho Apple Silicon:** sử dụng một SQL Server 2022 trên máy Windows hoặc máy Linux x86-64 có thể truy cập qua mạng. Nhờ quản trị viên cấp hostname/IP, TCP port, SQL login và quyền tạo database hoặc tạo database giúp. Không mở cổng SQL ra Internet công cộng. Có thể dùng máy chủ SQL của phòng lab qua mạng nội bộ/VPN.

**B — Docker Desktop để demo local:** cài [Docker Desktop](https://docs.docker.com/desktop/setup/install/mac-install/) đúng kiến trúc máy, mở Docker và đợi engine chạy. SQL Server container chính thức sử dụng x86-64. Trên Apple Silicon cần giả lập amd64 (có thể bật Rosetta trong Docker Desktop nếu khả dụng); Microsoft không hỗ trợ cấu hình giả lập này, do đó không bảo đảm container chạy ổn định. Nếu không chạy được, chuyển sang phương án A. Docker Desktop trên macOS cũng không phải máy chủ Linux x86-64 được Microsoft hỗ trợ trực tiếp.

Tạo container mới (chọn mật khẩu mạnh riêng; lệnh đọc mật khẩu không hiển thị):

```bash
printf 'SQL Server password: '
stty -echo
IFS= read -r SQL_PASSWORD
stty echo
printf '\n'
docker run --platform linux/amd64 --name rentgo-sql \
  -e ACCEPT_EULA=Y -e MSSQL_PID=Developer \
  -e MSSQL_SA_PASSWORD="$SQL_PASSWORD" \
  -p 127.0.0.1:1433:1433 \
  -v rentgo-sql-data:/var/opt/mssql \
  -d mcr.microsoft.com/mssql/server:2022-latest
unset SQL_PASSWORD
docker logs -f rentgo-sql
```

Mật khẩu phải thỏa chính sách SQL Server (tối thiểu 8 ký tự và có ít nhất 3 trong 4 nhóm ký tự: chữ hoa, chữ thường, số, ký tự đặc biệt). Chờ log báo SQL Server sẵn sàng nhận kết nối rồi nhấn Ctrl+C để thoát xem log, không dừng container. Nếu container đã tồn tại, dùng `docker start rentgo-sql` thay vì tạo lại. Developer edition chỉ dùng cho phát triển/kiểm thử.

### 4.3. Import SQL trên Mac

1. Mở VS Code, cài extension **SQL Server (mssql)** của Microsoft.
2. Tạo connection: với Docker dùng `localhost,1433`, SQL Login `sa`, mật khẩu vừa đặt. Với phương án A dùng server, port và login được cấp.
3. Với Docker local, có thể bật Trust Server Certificate cho chứng chỉ tự ký. Với server từ xa dùng chứng chỉ đáng tin cậy.
4. Kết nối database `master`, mở `RentGo_script_portable.sql`, thực thi toàn bộ file (gồm các batch `GO`).
5. Kiểm tra database `CarMotorbikeRentalDB`. Không chạy lại script tạo bảng trên database đã có dữ liệu.

### 4.4. Cấu hình connection string và JWT

Từ thư mục gốc, nhập mật khẩu SQL và lưu cấu hình local (ví dụ Docker local):

```bash
printf 'SQL Server password: '
stty -echo
IFS= read -r SQL_PASSWORD
stty echo
printf '\n'
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' \
  "Server=localhost,1433;Database=CarMotorbikeRentalDB;User Id=sa;Password=\"${SQL_PASSWORD//\"/\"\"}\";Encrypt=True;TrustServerCertificate=True;" \
  --project CarRentalBackend/CarRental.API
unset SQL_PASSWORD

dotnet user-secrets set 'JwtSettings:Key' "$(openssl rand -hex 32)" \
  --project CarRentalBackend/CarRental.API
```

Nếu dùng server từ xa, thay `localhost,1433` và `sa` bằng thông tin thực tế, dùng `TrustServerCertificate=False` khi server có chứng chỉ hợp lệ. `Trusted_Connection=True` của Windows không phải cấu hình mặc định phù hợp cho SQL Login trên Mac. User Secrets được nạp bởi profile Development, không nằm trong repository và không phải kho bí mật mã hóa dùng cho production.

### 4.5. Khởi động ứng dụng

Terminal 1 (từ thư mục gốc):

```bash
dotnet restore CarRentalBackend/CarRentalBackend.slnx
dotnet dev-certs https --trust
dotnet run --project CarRentalBackend/CarRental.API --launch-profile https
```

Chấp nhận yêu cầu tin cậy chứng chỉ trong Keychain nếu xuất hiện. Terminal 2 (từ thư mục gốc):

```bash
cd rental-frontend
node --use-system-ca serve.mjs
```

Mở http://127.0.0.1:5500/. Nếu Node không tin cậy chứng chỉ HTTPS, xem mục 8 để dùng HTTP local. Không tắt kiểm tra chứng chỉ TLS toàn cục.

## 5. Dữ liệu mẫu và tài khoản

- `RentGo_script_portable.sql`: script chính để khởi tạo database và dữ liệu đã xuất.
- `01_seed_vehicles.sql`: dữ liệu xe bổ sung, chỉ chạy khi cần thêm dữ liệu demo.
- `02_seed_revenue_full.sql`: dữ liệu doanh thu demo, chỉ chạy khi cần kiểm thử báo cáo doanh thu; đọc chú thích trong file, sao lưu database, dừng ứng dụng và chạy sau seed xe. Không chạy phần cleanup nếu không chủ động muốn xóa dữ liệu demo.

Không cần chạy cả ba file để khởi động lần đầu. Kiểm tra dữ liệu hiện có trước khi seed bổ sung.

CUSTOMER có thể tạo tài khoản qua trang đăng ký rồi đăng nhập. ADMIN dùng tài khoản demo được nhóm cung cấp riêng. Nếu chưa có thông tin đăng nhập ADMIN, có thể đăng ký một tài khoản mới dành riêng cho demo, sau đó người quản trị database cấp vai trò ADMIN bằng câu lệnh sau (chỉ trên database local/test, thay email bằng email vừa đăng ký):

```sql
USE [CarMotorbikeRentalDB];
UPDATE dbo.users SET role = 'ADMIN'
WHERE email = N'REPLACE_WITH_DEMO_EMAIL' AND role = 'CUSTOMER';
```

Đăng xuất và đăng nhập lại để nhận JWT mới. Không cung cấp chức năng tự cấp ADMIN cho người dùng qua API công khai. Không đưa mật khẩu thật lên GitHub.

## 6. Chức năng và API chính

| Chức năng | API chính |
|---|---|
| Đăng ký, đăng nhập | `POST /api/auth/register`, `POST /api/auth/login` |
| Danh sách, chi tiết xe và mẫu xe | `GET /api/vehicles`, `GET /api/vehicle-models`, `GET /api/vehicles/{id}/images` và endpoint chi tiết |
| Đặt thuê | `POST /api/rental-orders` |
| Đơn thuê cá nhân | `GET /api/rental-orders/my`, `GET /api/rental-orders/{id}`, `PUT /api/rental-orders/{id}/cancel` |
| Hồ sơ cá nhân | `GET /api/profile/me`, `PUT /api/profile/me`, `PUT /api/profile/me/password` |
| Thanh toán và yêu cầu chuyển khoản | `/api/rental-orders/{orderId}/payments`, `/api/rental-orders/{orderId}/transfer-requests` |
| Lịch sử thanh toán cá nhân | `GET /api/payments/my`, `GET /api/payments/my/{id}` |
| ADMIN quản lý xe, mẫu xe và ảnh | `/api/vehicles`, `/api/vehicle-models`, `/api/vehicles/{id}/images` |
| ADMIN quản lý đơn thuê | `GET /api/rental-orders`, `PUT /api/rental-orders/{id}/status` và endpoint chi tiết/hủy |
| ADMIN quản lý thanh toán | `/api/admin/payments`, `/api/admin/payments/transfer-requests`, endpoint `confirm-manual` của đơn thuê |
| ADMIN báo cáo doanh thu | `GET /api/admin/payments/revenue`, `GET /api/admin/payments/summary` |
| ADMIN quản lý người dùng | `GET /api/admin/users`, `GET /api/admin/users/blacklist`, `PUT /api/admin/users/{id}/status` |

Thanh toán có luồng xác nhận thủ công; không giả định có cổng thanh toán ngân hàng tự động. JWT được frontend lưu theo phiên tab. Các API được bảo vệ cần token và đúng vai trò.

## 7. Kiểm thử

Từ thư mục gốc (Windows CMD hoặc macOS Terminal):

```sh
dotnet build CarRentalBackend/CarRentalBackend.slnx
dotnet test CarRentalBackend/CarRental.Tests/CarRental.Tests.csproj --logger "console;verbosity=normal" --logger "trx;LogFileName=RentGo_UnitTests.trx"
```

Dự án test đã nằm trong solution. Dự kiến phát hiện 12 unit test kiểm tra validation; không cần chạy SQL Server hoặc backend để chạy các test này. Đọc kết quả thực tế thay vì mặc định tất cả đã pass. File TRX nằm trong `CarRentalBackend/CarRental.Tests/TestResults/`.

Kiểm tra tích hợp sau khi chạy ứng dụng: đăng ký/đăng nhập, danh sách và ảnh xe, tạo đơn thuê, thanh toán, xác nhận thủ công, quản lý đơn và người dùng bằng ADMIN.

## 8. Xử lý lỗi thường gặp

| Hiện tượng | Cách kiểm tra |
|---|---|
| `Cấu hình JWT không hợp lệ` | Đặt `JwtSettings:Key` dài ít nhất 32 byte; chạy profile Development. |
| Lỗi kết nối SQL / login failed | Kiểm tra instance, TCP port, SQL login, mật khẩu, database và firewall. |
| API trả 502 qua frontend | Kiểm tra backend đã chạy và chứng chỉ local được tin cậy. |
| Cổng 5500 bị chiếm | Dừng Live Server hoặc chọn cổng khác bằng `RENTGO_PORT`. |
| Không hiển thị ảnh xe | Giữ nguyên `CarRentalBackend/CarRental.API/wwwroot/uploads/vehicles/` và dữ liệu đường dẫn ảnh trong SQL. |
| API trả 401/403 | Đăng nhập lại; kiểm tra token, trạng thái tài khoản và quyền CUSTOMER/ADMIN. |
| Restore/build lỗi | Kiểm tra .NET 10 SDK, NuGet và Internet. |

**HTTP local dự phòng (chỉ demo trên loopback):** dừng cả hai tiến trình HTTPS/frontend cũ. Chạy backend từ thư mục gốc:

```sh
dotnet run --project CarRentalBackend/CarRental.API --launch-profile http
```

Windows CMD, terminal thứ hai:

```cmd
cd rental-frontend
set "RENTGO_BACKEND=http://localhost:5183"
node serve.mjs
```

macOS, terminal thứ hai:

```bash
cd rental-frontend
RENTGO_BACKEND=http://localhost:5183 node serve.mjs
```

Frontend vẫn tại http://127.0.0.1:5500/. Nếu cổng này bị chiếm, đặt `RENTGO_PORT` thành cổng khác trước khi chạy Node. Node chỉ lắng nghe trên `127.0.0.1`, chuyển tiếp `/api/*` và `/uploads/vehicles/*` đến backend local. Không cần thay đổi CORS. Không sử dụng cấu hình demo HTTP này để triển khai production.

## 9. Dừng và chạy lại

Nhấn Ctrl+C ở terminal frontend và backend. Nếu dùng Docker local, chạy `docker stop rentgo-sql`; lần sau dùng `docker start rentgo-sql`. Volume `rentgo-sql-data` giữ dữ liệu; không xóa volume nếu muốn giữ database. User Secrets được giữ trên máy hiện tại, không tự chuyển sang máy khác.

## 10. Tài liệu tham khảo

- [Microsoft: Install .NET on macOS](https://learn.microsoft.com/en-us/dotnet/core/install/macos)
- [Microsoft: SQL Server Linux containers và giới hạn nền tảng](https://learn.microsoft.com/en-us/sql/linux/install-upgrade/quickstart-install-docker)
- [Microsoft: HTTPS development certificates](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-dev-certs)
- [Docker Desktop for Mac](https://docs.docker.com/desktop/setup/install/mac-install/)

Hướng dẫn macOS được đối chiếu với cấu hình mã nguồn và tài liệu chính thức; chưa xác nhận bằng một lần chạy toàn hệ thống trên máy Mac thực tế.
