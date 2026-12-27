using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.DAL.Repositories;

namespace QuanLyVanTai.BLL.Services
{
    // =========================================================================
    // RouteManagementService — Business Logic tầng BLL cho Tuyến xe
    // =========================================================================
    // Trách nhiệm:
    //   1. Nhận dữ liệu từ UI (dưới dạng DTO hoặc primitive).
    //   2. Kiểm tra nghiệp vụ (validation, duplicate check, rule check).
    //   3. Gọi Repository tương ứng.
    //   4. Map Entity sang DTO trước khi trả về UI.
    //   5. Bắt mọi exception và throw lại custom exception — UI KHÔNG thấy
    //      DbUpdateException, SqlException hay bất kỳ exception DAL nào.
    //
    // Lưu ý: class này KHÔNG chứa bất kỳ logic hiển thị (MessageBox, DataGridView,
    // Control.Text,...) — đó là trách nhiệm thuần tuý của tầng UI.
    // =========================================================================

    public class RouteManagementService
    {
        // Context do bên ngoài truyền vào (unit test dùng InMemory) — null nghĩa là
        // service tự tạo context từ appsettings.json như các luồng chạy thật.
        private readonly AppDbContext? _injectedContext;

        public RouteManagementService()
        {
        }

        public RouteManagementService(AppDbContext context)
        {
            _injectedContext = context;
        }

        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        // ── Truy vấn ──────────────────────────────────────────────────────────

        /// <summary>
        /// Lấy danh sách tuyến xe kèm trạm dừng và phương tiện (Include join).
        /// Map kết quả sang RouteListDto để UI không phụ thuộc vào EF Entity.
        /// </summary>
        /// <param name="keyword">Từ khoá tìm kiếm theo mã, tên, trạng thái hoặc tên trạm.</param>
        /// <returns>Danh sách RouteListDto đã được sắp xếp theo ID giảm dần.</returns>
        /// <exception cref="DataAccessException">Ném ra khi có lỗi truy vấn database.</exception>
        public async Task<List<RouteListDto>> GetRouteListAsync(string? keyword = null)
        {
            var db = CreateContext();
            try
            {
                var repo = new RouteRepository(db);
                var routes = await repo.GetAllWithStationsAndVehiclesAsync(keyword);

                return routes.Select(r => new RouteListDto
                {
                    Id            = r.Id,
                    RouteCode     = r.RouteCode,
                    RouteName     = r.RouteName,
                    DistanceKm    = r.DistanceKm,
                    EstimatedHours = r.EstimatedHours,
                    BasePrice     = r.BasePrice,
                    Status        = r.Status,
                    StationCount  = r.Stations.Count,
                    StationNames  = string.Join(", ", r.Stations.Select(s => s.StationName)),
                    VehicleCount  = r.Vehicles.Count,
                    CreatedAt     = r.CreatedAt,
                    CreatedBy     = r.CreatedBy
                }).ToList();
            }
            catch (Exception ex) when (ex is not BusStationException)
            {
                throw new DataAccessException("Route", "GetRouteList", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Lấy danh sách Bảng giá vé niêm yết theo từng tuyến xe.
        /// </summary>
        public async Task<List<RouteFareDto>> GetFareTableAsync(string? keyword = null, string? status = null)
        {
            var db = CreateContext();
            try
            {
                var query = db.Routes
                    .Include(r => r.Vehicles)
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim().ToLower();
                    query = query.Where(r =>
                        r.RouteCode.ToLower().Contains(kw) ||
                        r.RouteName.ToLower().Contains(kw));
                }

                if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "Tất cả", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(r => r.Status == status);
                }

                var routes = await query
                    .OrderBy(r => r.RouteCode)
                    .ToListAsync();

                return routes.Select(r => new RouteFareDto
                {
                    Id = r.Id,
                    RouteCode = r.RouteCode,
                    RouteName = r.RouteName,
                    DistanceKm = r.DistanceKm,
                    EstimatedHours = r.EstimatedHours,
                    BasePrice = r.BasePrice,
                    Status = r.Status,
                    VehicleCount = r.Vehicles.Count(v => !v.IsDeleted),
                    UpdatedAt = r.UpdatedAt,
                    UpdatedBy = r.UpdatedBy
                }).ToList();
            }
            catch (Exception ex) when (ex is not BusStationException)
            {
                throw new DataAccessException("Route", "GetFareTable", ex);
            }
            finally
            {
                if (ShouldDisposeContext)
                    await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Cập nhật giá vé gốc niêm yết (và trạng thái khai thác nếu có) cho tuyến xe.
        /// Không làm thay đổi giá của các vé đã phát hành trước đó.
        /// </summary>
        public async Task<RouteFareDto> UpdateRouteFareAsync(int routeId, decimal newBasePrice, string? status = null, string? updatedBy = null)
        {
            if (routeId <= 0)
                throw new Exceptions.ValidationException("Route", "Id", "ID tuyến xe không hợp lệ.");

            if (newBasePrice <= 0)
                throw new Exceptions.ValidationException("Route", "BasePrice", "Giá vé niêm yết phải lớn hơn 0 VNĐ.");

            if (!string.IsNullOrWhiteSpace(status) && status is not ("Active" or "Suspended"))
                throw new Exceptions.ValidationException("Route", "Status", "Trạng thái chỉ chấp nhận Active hoặc Suspended.");

            var db = CreateContext();
            try
            {
                var route = await db.Routes
                    .Include(r => r.Vehicles)
                    .FirstOrDefaultAsync(r => r.Id == routeId)
                    ?? throw new EntityNotFoundException("Route", routeId);

                decimal oldPrice = route.BasePrice;
                string oldStatus = route.Status;

                route.BasePrice = newBasePrice;
                if (!string.IsNullOrWhiteSpace(status))
                    route.Status = status;
                route.UpdatedAt = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(updatedBy))
                    route.UpdatedBy = updatedBy;

                await db.SaveChangesAsync();

                try
                {
                    db.AuditLogs.Add(new AuditLog
                    {
                        Action = "Sửa",
                        EntityName = "Route",
                        RecordId = route.Id.ToString(),
                        Username = updatedBy ?? "System",
                        Role = "Quản trị",
                        OldValues = $"{{\"BasePrice\":{oldPrice:0},\"Status\":\"{oldStatus}\"}}",
                        NewValues = $"{{\"BasePrice\":{route.BasePrice:0},\"Status\":\"{route.Status}\"}}",
                        Timestamp = DateTime.UtcNow,
                        Details = $"Cập nhật bảng giá tuyến {route.RouteCode}: {oldPrice:N0} -> {route.BasePrice:N0} đ"
                    });
                    await db.SaveChangesAsync();
                }
                catch
                {
                    // Audit log phụ không làm thất bại giao dịch chính
                }

                return new RouteFareDto
                {
                    Id = route.Id,
                    RouteCode = route.RouteCode,
                    RouteName = route.RouteName,
                    DistanceKm = route.DistanceKm,
                    EstimatedHours = route.EstimatedHours,
                    BasePrice = route.BasePrice,
                    Status = route.Status,
                    VehicleCount = route.Vehicles.Count(v => !v.IsDeleted),
                    UpdatedAt = route.UpdatedAt,
                    UpdatedBy = route.UpdatedBy
                };
            }
            catch (BusStationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "UpdateRouteFare", ex);
            }
            finally
            {
                if (ShouldDisposeContext)
                    await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Lấy chi tiết tuyến xe theo ID, kèm danh sách trạm dừng và phương tiện.
        /// </summary>
        /// <exception cref="EntityNotFoundException">Nếu không tìm thấy tuyến xe.</exception>
        /// <exception cref="DataAccessException">Nếu có lỗi database.</exception>
        public async Task<RouteDetailDto> GetRouteDetailAsync(int id)
        {
            var db = CreateContext();
            try
            {
                var repo = new RouteRepository(db);
                var route = await repo.GetByIdWithDetailsAsync(id)
                    ?? throw new EntityNotFoundException("Route", id);

                return new RouteDetailDto
                {
                    Id             = route.Id,
                    RouteCode      = route.RouteCode,
                    RouteName      = route.RouteName,
                    DistanceKm     = route.DistanceKm,
                    EstimatedHours = route.EstimatedHours,
                    BasePrice      = route.BasePrice,
                    Status         = route.Status,
                    CreatedAt      = route.CreatedAt,
                    CreatedBy      = route.CreatedBy,
                    UpdatedAt      = route.UpdatedAt,
                    UpdatedBy      = route.UpdatedBy,
                    Stations = route.Stations.Select(s => new StationSummaryDto
                    {
                        Id          = s.Id,
                        StationCode = s.StationCode,
                        StationName = s.StationName,
                        Address     = s.Address,
                        City        = s.City,
                        Status      = s.Status,
                        Latitude    = s.Latitude,
                        Longitude   = s.Longitude
                    }).ToList(),
                    Vehicles = route.Vehicles.Select(v => new VehicleSummaryDto
                    {
                        Id           = v.Id,
                        LicensePlate = v.LicensePlate,
                        VehicleType  = v.VehicleType,
                        TotalSeats   = v.TotalSeats,
                        Status       = v.Status
                    }).ToList()
                };
            }
            catch (BusStationException)
            {
                throw; // Không bọc lại custom exception của chính mình
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "GetRouteDetail", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Thêm mới ──────────────────────────────────────────────────────────

        /// <summary>
        /// Thêm mới tuyến xe, liên kết trạm dừng và phân công phương tiện.
        /// Toàn bộ thao tác được bao bọc trong transaction tại repository.
        /// </summary>
        /// <param name="dto">Dữ liệu form nhập từ UI.</param>
        /// <exception cref="Exceptions.ValidationException">Nếu dữ liệu đầu vào không hợp lệ.</exception>
        /// <exception cref="DuplicateEntityException">Nếu mã tuyến đã tồn tại.</exception>
        /// <exception cref="DataAccessException">Nếu có lỗi lưu database.</exception>
        public async Task<RouteDetailDto> CreateRouteAsync(RouteFormDto dto)
        {
            // --- Validation ---
            ValidateRouteForm(dto);

            var db = CreateContext();
            try
            {
                var repo = new RouteRepository(db);

                // Toàn bộ thao tác ghi (tuyến + link trạm + gán xe) được bọc trong MỘT
                // transaction để đảm bảo tính nguyên tử: nếu bất kỳ bước nào thất bại
                // thì rollback toàn bộ, không để dữ liệu bị lệch giữa các bảng.
                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    // Kiểm tra trùng mã tuyến
                    if (await repo.IsRouteCodeExistsAsync(dto.RouteCode))
                        throw new DuplicateEntityException("Route", "RouteCode", dto.RouteCode.Trim().ToUpper());

                    // Kiểm tra trùng tên tuyến
                    if (await repo.IsRouteNameExistsAsync(dto.RouteName))
                        throw new DuplicateEntityException("Route", "RouteName", dto.RouteName.Trim());

                    var route = new Route
                    {
                        RouteCode      = dto.RouteCode.Trim().ToUpper(),
                        RouteName      = dto.RouteName.Trim(),
                        DistanceKm     = dto.DistanceKm,
                        EstimatedHours = dto.EstimatedHours,
                        BasePrice      = dto.BasePrice,
                        Status         = dto.Status
                    };

                    // Thêm entity trước để lấy ID
                    await repo.AddAsync(route);
                    await repo.SaveChangesAsync();

                    // Liên kết trạm dừng (N-N): KHÔNG dùng AsNoTracking để EF track được entity
                    // và chỉ insert vào RouteStations, không insert lại Station.
                    if (dto.SelectedStationIds.Count > 0)
                    {
                        var stations = await db.Stations
                            .Where(s => dto.SelectedStationIds.Contains(s.Id))
                            .ToListAsync(); // tracked entities
                        foreach (var station in stations)
                            route.Stations.Add(station);
                    }

                    // Phân công phương tiện (1-N: cập nhật RouteId trực tiếp)
                    if (dto.AssignedVehicleIds.Count > 0)
                    {
                        var vehicles = await db.Vehicles
                            .Where(v => dto.AssignedVehicleIds.Contains(v.Id))
                            .ToListAsync(); // tracked entities
                        foreach (var vehicle in vehicles)
                            vehicle.RouteId = route.Id;
                    }

                    await repo.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // Trả về detail DTO của bản ghi vừa tạo (ngoài transaction)
                    return await GetRouteDetailAsync(route.Id);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (BusStationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "CreateRoute", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Cập nhật ──────────────────────────────────────────────────────────

        /// <summary>
        /// Cập nhật thông tin tuyến xe, đồng bộ lại danh sách trạm và phương tiện.
        /// </summary>
        /// <exception cref="Exceptions.ValidationException">Nếu dữ liệu đầu vào không hợp lệ.</exception>
        /// <exception cref="EntityNotFoundException">Nếu tuyến xe không tồn tại.</exception>
        /// <exception cref="DuplicateEntityException">Nếu mã tuyến mới bị trùng với tuyến khác.</exception>
        /// <exception cref="DataAccessException">Nếu có lỗi lưu database.</exception>
        public async Task UpdateRouteAsync(RouteFormDto dto)
        {
            if (dto.Id <= 0)
                throw new Exceptions.ValidationException("Route", "Id", "ID tuyến xe không hợp lệ.");

            ValidateRouteForm(dto);

            var db = CreateContext();
            try
            {
                var repo = new RouteRepository(db);

                var route = await repo.GetByIdWithDetailsAsync(dto.Id)
                    ?? throw new EntityNotFoundException("Route", dto.Id);

                // Kiểm tra trùng mã tuyến (loại trừ bản ghi hiện tại)
                if (await repo.IsRouteCodeExistsAsync(dto.RouteCode, excludeId: dto.Id))
                    throw new DuplicateEntityException("Route", "RouteCode", dto.RouteCode.Trim().ToUpper());

                // Kiểm tra trùng tên tuyến (loại trừ bản ghi hiện tại)
                if (await repo.IsRouteNameExistsAsync(dto.RouteName, excludeId: dto.Id))
                    throw new DuplicateEntityException("Route", "RouteName", dto.RouteName.Trim());

                // Cập nhật scalar fields
                route.RouteCode      = dto.RouteCode.Trim().ToUpper();
                route.RouteName      = dto.RouteName.Trim();
                route.DistanceKm     = dto.DistanceKm;
                route.EstimatedHours = dto.EstimatedHours;
                route.BasePrice      = dto.BasePrice;
                route.Status         = dto.Status;

                // Đồng bộ Stations: xoá cũ, gán mới (dùng tracked entities để chỉ update RouteStations)
                route.Stations.Clear();
                if (dto.SelectedStationIds.Count > 0)
                {
                    var newStations = await db.Stations
                        .Where(s => dto.SelectedStationIds.Contains(s.Id))
                        .ToListAsync();
                    foreach (var s in newStations)
                        route.Stations.Add(s);
                }

                // Đồng bộ Vehicles (1-N: thao tác trực tiếp trên RouteId)
                var oldVehicles = await db.Vehicles
                    .Where(v => v.RouteId == route.Id)
                    .ToListAsync();
                foreach (var v in oldVehicles)
                    if (!dto.AssignedVehicleIds.Contains(v.Id))
                        v.RouteId = null;

                if (dto.AssignedVehicleIds.Count > 0)
                {
                    var newVehicles = await db.Vehicles
                        .Where(v => dto.AssignedVehicleIds.Contains(v.Id))
                        .ToListAsync();
                    foreach (var v in newVehicles)
                        v.RouteId = route.Id;
                }

                await repo.SaveChangesAsync();
            }
            catch (BusStationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "UpdateRoute", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Xóa ───────────────────────────────────────────────────────────────

        /// <summary>
        /// Xóa tuyến xe an toàn bằng IDbContextTransaction.
        /// Mặc định là soft-delete (IsDeleted = true).
        /// Hard-delete chỉ khi không có vé liên quan và được UI xác nhận rõ ràng.
        /// </summary>
        /// <param name="routeId">ID tuyến cần xóa.</param>
        /// <param name="softDelete">true = soft-delete (khuyến nghị), false = xóa vật lý.</param>
        /// <exception cref="EntityNotFoundException">Nếu tuyến xe không tồn tại.</exception>
        /// <exception cref="BusinessRuleViolationException">Nếu vi phạm ràng buộc nghiệp vụ.</exception>
        /// <exception cref="DataAccessException">Nếu có lỗi transaction/database.</exception>
        public async Task DeleteRouteAsync(int routeId, bool softDelete = true)
        {
            var db = CreateContext();
            try
            {
                var repo = new RouteRepository(db);
                await repo.DeleteWithTransactionAsync(routeId, softDelete);
            }
            catch (KeyNotFoundException ex)
            {
                throw new EntityNotFoundException("Route", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new BusinessRuleViolationException("Route", ex.Message);
            }
            catch (BusStationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "DeleteRoute", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Dashboard & Audit Trail ───────────────────────────────────────────

        /// <summary>
        /// Tính số liệu tổng hợp cho 4 thẻ KPI: tổng tuyến, tuyến đang hoạt động,
        /// tổng quãng đường và giá cước trung bình. Dùng aggregate trên CSDL
        /// (COUNT/SUM/AVG) thay vì tải toàn bộ danh sách về bộ nhớ.
        /// </summary>
        /// <exception cref="DataAccessException">Nếu có lỗi truy vấn database.</exception>
        public async Task<RouteDashboardStatsDto> GetDashboardStatsAsync()
        {
            var db = CreateContext();
            try
            {
                var query = db.Routes.AsNoTracking();

                return new RouteDashboardStatsDto
                {
                    TotalRoutes      = await query.CountAsync(),
                    ActiveRoutes     = await query.CountAsync(r => r.Status == "Active"),
                    TotalDistanceKm  = await query.SumAsync(r => (decimal?)r.DistanceKm) ?? 0m,
                    AverageBasePrice = await query.AverageAsync(r => (decimal?)r.BasePrice) ?? 0m
                };
            }
            catch (BusStationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "GetDashboardStats", ex);
            }
            finally
            {
                if (ShouldDisposeContext)
                    await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Lấy lịch sử thao tác của một tuyến xe từ bảng AuditLogs.
        /// Log của thao tác Sửa/Xóa khớp theo <c>RecordId</c>. Riêng log "Thêm" được ghi
        /// trước khi EF gán khóa chính nên RecordId còn là giá trị tạm — nhận diện bằng
        /// RouteCode nằm trong <c>NewValues</c>.
        /// </summary>
        /// <exception cref="EntityNotFoundException">Nếu tuyến xe không tồn tại (hoặc đã bị xóa mềm).</exception>
        /// <exception cref="DataAccessException">Nếu có lỗi truy vấn database.</exception>
        public async Task<List<RouteAuditHistoryDto>> GetRouteAuditHistoryAsync(int routeId)
        {
            var db = CreateContext();
            try
            {
                var route = await db.Routes.AsNoTracking()
                    .FirstOrDefaultAsync(r => r.Id == routeId)
                    ?? throw new EntityNotFoundException("Route", routeId);

                string recordId = routeId.ToString();
                string creationMarker = $"\"RouteCode\":\"{route.RouteCode}\"";

                var logs = await db.AuditLogs.AsNoTracking()
                    .Where(a => a.EntityName == "Route" &&
                                (a.RecordId == recordId ||
                                 (a.Action == "Thêm" &&
                                  a.NewValues != null &&
                                  a.NewValues.Contains(creationMarker))))
                    .OrderByDescending(a => a.Timestamp)
                    .Take(200)
                    .ToListAsync();

                return logs.Select(a => new RouteAuditHistoryDto
                {
                    Timestamp = a.Timestamp,
                    Username  = a.Username,
                    Role      = a.Role,
                    Action    = a.Action,
                    OldValues = a.OldValues,
                    NewValues = a.NewValues,
                    IpAddress = a.IpAddress
                }).ToList();
            }
            catch (BusStationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Route", "GetRouteAuditHistory", ex);
            }
            finally
            {
                if (ShouldDisposeContext)
                    await db.DisposeAsync();
            }
        }

        // ── Validation nội bộ ─────────────────────────────────────────────────

        private static void ValidateRouteForm(RouteFormDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RouteCode))
                throw new Exceptions.ValidationException("Route", "RouteCode", "Mã tuyến không được để trống.");

            if (dto.RouteCode.Trim().Length > 20)
                throw new Exceptions.ValidationException("Route", "RouteCode", "Mã tuyến không được vượt quá 20 ký tự.");

            if (string.IsNullOrWhiteSpace(dto.RouteName))
                throw new Exceptions.ValidationException("Route", "RouteName", "Tên tuyến không được để trống.");

            if (dto.DistanceKm <= 0)
                throw new Exceptions.ValidationException("Route", "DistanceKm", "Quãng đường phải lớn hơn 0 km.");

            if (dto.EstimatedHours <= 0)
                throw new Exceptions.ValidationException("Route", "EstimatedHours", "Thời gian chạy dự kiến phải lớn hơn 0 giờ.");

            if (dto.BasePrice <= 0)
                throw new Exceptions.ValidationException("Route", "BasePrice", "Giá vé cơ bản phải lớn hơn 0 VNĐ.");

            var validStatuses = new[] { "Active", "Suspended" };
            if (!validStatuses.Contains(dto.Status))
                throw new Exceptions.ValidationException("Route", "Status", $"Trạng thái không hợp lệ. Chỉ chấp nhận: {string.Join(", ", validStatuses)}.");
        }
    }
}
