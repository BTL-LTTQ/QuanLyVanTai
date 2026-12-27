using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.DAL.Repositories;

namespace QuanLyVanTai.BLL.Services
{
    // =========================================================================
    // ScheduleService — Lập lịch trình & Phân công tài xế
    // =========================================================================
    // Validate pipeline mỗi khi tạo / cập nhật chuyến:
    //
    //  1. Validate form (required fields, thời gian hợp lệ)
    //  2. Kiểm tra Route tồn tại và đang Active
    //  3. Kiểm tra Vehicle tồn tại, không đang Maintenance
    //  4. Kiểm tra GPLX tài xế còn hạn
    //  5. Detect conflict xe — xe đang chạy chuyến khác trùng giờ?
    //  6. Detect conflict tài xế — tài xế đang bận chuyến khác trùng giờ?
    //
    // Bất kỳ bước nào thất bại → throw custom exception với message cụ thể.
    // =========================================================================

    public class ScheduleService
    {
        // Khoảng đệm thời gian tối thiểu giữa 2 chuyến liên tiếp của cùng 1 xe (phút).
        // Dùng để xe có thời gian quay đầu, nạp nhiên liệu.
        private const int VehicleBufferMinutes = 30;

        // Khoảng đệm tài xế — nghỉ giải lao tối thiểu giữa 2 chuyến (phút).
        private const int DriverBufferMinutes = 15;

        /// <summary>Số ngày lặp lại hàng ngày tối đa cho phép trong một lần lập lịch.</summary>
        public const int MaxRecurrenceDays = 15;

        private readonly AppDbContext? _injectedContext;

        public ScheduleService() { }

        public ScheduleService(AppDbContext context)
        {
            _injectedContext = context;
        }

        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        // ── Truy vấn ──────────────────────────────────────────────────────────

        /// <summary>Lấy danh sách chuyến xe với bộ lọc tuỳ ý.</summary>
        public async Task<List<ScheduleListDto>> GetSchedulesAsync(
            DateTime? from = null,
            DateTime? to = null,
            string? status = null,
            int? routeId = null,
            int? vehicleId = null)
        {
            var db = CreateContext();
            try
            {
                var repo = new ScheduleRepository(db);
                var schedules = await repo.GetSchedulesAsync(from, to, status, routeId, vehicleId);
                return schedules.Select(MapToListDto).ToList();
            }
            catch (Exception ex) when (ex is not BusStationException)
            {
                throw new DataAccessException("Schedule", "GetSchedules", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Lấy 1 trang chuyến xe với bộ lọc — phân trang, đếm tổng và thống kê đều chạy ở DB
        /// để không phải kéo toàn bộ lịch trình trong khoảng ngày về client.
        /// Nếu <paramref name="keepId"/> nằm trong danh sách đã lọc thì tự chuyển tới trang chứa nó.
        /// </summary>
        public async Task<SchedulePageResultDto> GetSchedulesPagedAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            string? keyword,
            int page,
            int pageSize,
            int? routeId = null,
            int? vehicleId = null,
            int? keepId = null)
        {
            var db = CreateContext();
            try
            {
                var repo = new ScheduleRepository(db);
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;

                if (keepId.HasValue)
                {
                    int rank = await repo.GetScheduleRankAsync(from, to, status, keyword, keepId.Value, routeId, vehicleId);
                    if (rank >= 0)
                        page = rank / pageSize + 1;
                }

                var (items, totalCount) = await repo.GetSchedulesPagedAsync(from, to, status, keyword, page, pageSize, routeId, vehicleId);
                int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
                if (page > totalPages)
                {
                    page = totalPages;
                    (items, totalCount) = await repo.GetSchedulesPagedAsync(from, to, status, keyword, page, pageSize, routeId, vehicleId);
                }

                var counts = await repo.GetScheduleStatusCountsAsync(from, to, status, routeId, vehicleId);
                return new SchedulePageResultDto
                {
                    Items = items.Select(MapToListDto).ToList(),
                    TotalCount = totalCount,
                    Page = page,
                    TotalPages = totalPages,
                    Stats = new ScheduleStatsDto
                    {
                        Total = counts.Values.Sum(),
                        Active = counts.Where(kv => kv.Key is "Scheduled" or "InProgress").Sum(kv => kv.Value),
                        Completed = counts.TryGetValue("Completed", out int completed) ? completed : 0,
                        CancelledOrDelayed = counts.Where(kv => kv.Key is "Delayed" or "Cancelled").Sum(kv => kv.Value)
                    }
                };
            }
            catch (Exception ex) when (ex is not BusStationException)
            {
                throw new DataAccessException("Schedule", "GetSchedulesPaged", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        /// <summary>Lấy chi tiết 1 chuyến kèm tài xế phân công.</summary>
        public async Task<ScheduleDetailDto> GetScheduleDetailAsync(int id)
        {
            var db = CreateContext();
            try
            {
                var schedule = await new ScheduleRepository(db).GetByIdWithDetailsAsync(id)
                    ?? throw new EntityNotFoundException("Schedule", id);
                return MapToDetailDto(schedule);
            }
            catch (BusStationException) { throw; }
            catch (Exception ex) { throw new DataAccessException("Schedule", "GetScheduleDetail", ex); }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Lấy danh sách tài xế đang hoạt động (Status = Active) để phân công vào chuyến.
        /// Màn hình điều độ dùng API này thay vì truy cập trực tiếp tầng DAL.
        /// </summary>
        public async Task<List<DriverLookupDto>> GetActiveDriversAsync()
        {
            var db = CreateContext();
            try
            {
                var drivers = await new DriverRepository(db).GetActiveDriversAsync();
                return drivers.Select(d => new DriverLookupDto
                {
                    Id            = d.Id,
                    DriverCode    = d.DriverCode,
                    FullName      = d.FullName,
                    LicenseNumber = d.LicenseNumber,
                    LicenseClass  = d.LicenseClass
                }).ToList();
            }
            catch (Exception ex) when (ex is not BusStationException)
            {
                throw new DataAccessException("Driver", "GetActiveDrivers", ex);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Tạo mới chuyến xe ─────────────────────────────────────────────────

        /// <summary>
        /// Tạo một chuyến xe mới (hoặc chuyến đầu tiên nếu RepeatDaily), gán xe, tuyến, thời gian và phân công tài xế.
        /// Toàn bộ validate chạy trước khi bất kỳ thay đổi nào được ghi xuống DB.
        /// </summary>
        public async Task<ScheduleDetailDto> CreateScheduleAsync(CreateScheduleDto dto)
        {
            var batch = await CreateRecurringScheduleAsync(dto);
            return batch.CreatedSchedules[0];
        }

        /// <summary>
        /// Tạo lịch chạy xe và phân công tài xế lặp lại hàng ngày (tối đa <see cref="MaxRecurrenceDays"/> = 15 ngày).
        /// Toàn bộ ngày trong chuỗi được kiểm tra xung đột xe/tài xế/GPLX và lưu đồng bộ trong 1 transaction.
        /// </summary>
        public async Task<RecurringScheduleBatchResultDto> CreateRecurringScheduleAsync(CreateScheduleDto dto)
        {
            ValidateScheduleForm(dto);

            int totalDays = dto.RepeatDaily ? dto.RepeatDays : 1;
            var db = CreateContext();
            try
            {
                var route = await db.Routes.FindAsync(dto.RouteId)
                    ?? throw new EntityNotFoundException("Route", dto.RouteId);

                if (route.Status != "Active")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Tuyến [{route.RouteCode}] đang ở trạng thái '{route.Status}'. " +
                        "Chỉ có thể lập lịch cho tuyến Active.");

                var vehicle = await db.Vehicles.FindAsync(dto.VehicleId)
                    ?? throw new EntityNotFoundException("Vehicle", dto.VehicleId);

                if (vehicle.Status == "Maintenance")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Xe [{vehicle.LicensePlate}] đang trong trạng thái Bảo dưỡng. " +
                        "Không thể lập lịch cho xe này.");

                DateTime firstArrival = dto.EstimatedArrivalTime
                    ?? dto.DepartureTime.AddHours((double)route.EstimatedHours);
                TimeSpan tripDuration = firstArrival - dto.DepartureTime;

                if (totalDays > 1 && tripDuration.Add(TimeSpan.FromMinutes(VehicleBufferMinutes)) > TimeSpan.FromDays(1))
                {
                    throw new BusinessRuleViolationException("Schedule",
                        $"Thời lượng chuyến ({tripDuration.TotalHours:0.#} giờ) cộng thời gian quay đầu ({VehicleBufferMinutes} phút) vượt quá 24 giờ, " +
                        "nên không thể lặp lại hàng ngày cho cùng một xe/tài xế.");
                }

                // Kiểm tra GPLX của tất cả tài xế phải còn hạn tới hết ngày cuối cùng trong chuỗi lặp
                DateTime lastArrival = dto.DepartureTime.AddDays(totalDays - 1).Add(tripDuration);
                var driverEntities = await LoadAndValidateDriversAsync(db, dto.Drivers, lastArrival);

                // Kiểm tra xung đột xe & tài xế cho TỪNG NGÀY trước khi ghi DB
                var daySlots = new List<(DateTime Departure, DateTime Arrival)>(totalDays);
                for (int dayOffset = 0; dayOffset < totalDays; dayOffset++)
                {
                    DateTime dep = dto.DepartureTime.AddDays(dayOffset);
                    DateTime arr = dep.Add(tripDuration);
                    await CheckVehicleConflictAsync(db, vehicle, dep, arr, excludeScheduleIds: null);
                    await CheckDriverConflictsAsync(db, driverEntities, dep, arr, excludeScheduleIds: null);
                    daySlots.Add((dep, arr));
                }

                string? recurrenceGroupId = dto.RepeatDaily
                    ? $"REC-{dto.DepartureTime:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}"
                    : null;
                int? recurrenceDays = dto.RepeatDaily ? totalDays : null;

                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    var createdIds = new List<int>(totalDays);
                    foreach (var (dep, arr) in daySlots)
                    {
                        var schedule = new Schedule
                        {
                            ScheduleCode         = GenerateScheduleCode(dep),
                            RouteId              = dto.RouteId,
                            VehicleId            = dto.VehicleId,
                            DepartureTime        = dep,
                            EstimatedArrivalTime = arr,
                            Status               = "Scheduled",
                            Notes                = dto.Notes,
                            RecurrenceGroupId    = recurrenceGroupId,
                            RecurrenceDays       = recurrenceDays
                        };

                        db.Schedules.Add(schedule);
                        await db.SaveChangesAsync();

                        foreach (var assignDto in dto.Drivers)
                        {
                            db.DriverAssignments.Add(new DriverAssignment
                            {
                                ScheduleId       = schedule.Id,
                                DriverId         = assignDto.DriverId,
                                Role             = assignDto.Role,
                                AssignmentStatus = "Assigned",
                                Notes            = assignDto.Notes
                            });
                        }

                        await db.SaveChangesAsync();
                        createdIds.Add(schedule.Id);
                    }

                    await transaction.CommitAsync();

                    var repo = new ScheduleRepository(db);
                    var details = new List<ScheduleDetailDto>(createdIds.Count);
                    foreach (int id in createdIds)
                    {
                        var saved = await repo.GetByIdWithDetailsAsync(id);
                        if (saved != null)
                            details.Add(MapToDetailDto(saved));
                    }

                    return new RecurringScheduleBatchResultDto
                    {
                        RecurrenceGroupId = recurrenceGroupId,
                        TotalCreated      = details.Count,
                        CreatedSchedules  = details
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (BusStationException) { throw; }
            catch (Exception ex) { throw new DataAccessException("Schedule", "CreateSchedule", ex); }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Cập nhật chuyến xe ────────────────────────────────────────────────

        /// <summary>
        /// Cập nhật thông tin chuyến xe (thời gian, xe, tuyến).
        /// Re-validate toàn bộ conflict sau khi thay đổi, loại trừ chính chuyến đang sửa.
        /// </summary>
        public async Task<ScheduleDetailDto> UpdateScheduleAsync(int scheduleId, CreateScheduleDto dto)
        {
            ValidateScheduleForm(dto);

            var db = CreateContext();
            try
            {
                var scheduleRepo = new ScheduleRepository(db);

                var existing = await scheduleRepo.GetByIdWithDetailsAsync(scheduleId)
                    ?? throw new EntityNotFoundException("Schedule", scheduleId);

                if (existing.Status is "Completed" or "Cancelled")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Chuyến [{existing.ScheduleCode}] đã ở trạng thái '{existing.Status}'. " +
                        "Không thể chỉnh sửa.");

                bool changingTripIdentity = existing.RouteId != dto.RouteId
                    || existing.VehicleId != dto.VehicleId
                    || Math.Abs((existing.DepartureTime - dto.DepartureTime).TotalMinutes) >= 1;
                if (changingTripIdentity)
                {
                    int activeTicketCount = await CountActiveTicketsForScheduleAsync(db, existing);
                    if (activeTicketCount > 0)
                        throw new BusinessRuleViolationException("Schedule",
                            $"Chuyến [{existing.ScheduleCode}] đã có {activeTicketCount} vé đang hoạt động. " +
                            "Không thể đổi tuyến, xe hoặc giờ khởi hành (chỉ được cập nhật tài xế/ghi chú).");
                }

                var route = await db.Routes.FindAsync(dto.RouteId)
                    ?? throw new EntityNotFoundException("Route", dto.RouteId);

                if (route.Status != "Active")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Tuyến [{route.RouteCode}] đang ở trạng thái '{route.Status}'.");

                var vehicle = await db.Vehicles.FindAsync(dto.VehicleId)
                    ?? throw new EntityNotFoundException("Vehicle", dto.VehicleId);

                if (vehicle.Status == "Maintenance")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Xe [{vehicle.LicensePlate}] đang Bảo dưỡng.");

                DateTime arrival = dto.EstimatedArrivalTime
                    ?? dto.DepartureTime.AddHours((double)route.EstimatedHours);

                var driverEntities = await LoadAndValidateDriversAsync(db, dto.Drivers, arrival);

                var excludeIds = new HashSet<int> { scheduleId };
                await CheckVehicleConflictAsync(db, vehicle, dto.DepartureTime, arrival, excludeIds);
                await CheckDriverConflictsAsync(db, driverEntities, dto.DepartureTime, arrival, excludeIds);

                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    existing.RouteId              = dto.RouteId;
                    existing.VehicleId            = dto.VehicleId;
                    existing.DepartureTime        = dto.DepartureTime;
                    existing.EstimatedArrivalTime = arrival;
                    existing.Notes                = dto.Notes;

                    db.DriverAssignments.RemoveRange(existing.DriverAssignments);
                    await db.SaveChangesAsync();

                    foreach (var assignDto in dto.Drivers)
                    {
                        db.DriverAssignments.Add(new DriverAssignment
                        {
                            ScheduleId       = existing.Id,
                            DriverId         = assignDto.DriverId,
                            Role             = assignDto.Role,
                            AssignmentStatus = "Assigned",
                            Notes            = assignDto.Notes
                        });
                    }

                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();

                    var updated = await scheduleRepo.GetByIdWithDetailsAsync(scheduleId);
                    return MapToDetailDto(updated!);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (BusStationException) { throw; }
            catch (Exception ex) { throw new DataAccessException("Schedule", "UpdateSchedule", ex); }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Cập nhật đồng bộ chuyến đang chọn và các chuyến sắp tới trong cùng chuỗi lặp (<see cref="Schedule.RecurrenceGroupId"/>).
        /// </summary>
        public async Task<int> UpdateScheduleSeriesAsync(int scheduleId, CreateScheduleDto dto, bool applyToFollowingInSeries)
        {
            if (!applyToFollowingInSeries)
            {
                await UpdateScheduleAsync(scheduleId, dto);
                return 1;
            }

            ValidateScheduleForm(dto);

            var db = CreateContext();
            try
            {
                var scheduleRepo = new ScheduleRepository(db);
                var existing = await scheduleRepo.GetByIdWithDetailsAsync(scheduleId)
                    ?? throw new EntityNotFoundException("Schedule", scheduleId);

                if (string.IsNullOrWhiteSpace(existing.RecurrenceGroupId))
                {
                    await UpdateScheduleAsync(scheduleId, dto);
                    return 1;
                }

                if (existing.Status is "Completed" or "Cancelled")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Chuyến [{existing.ScheduleCode}] đã ở trạng thái '{existing.Status}'. Không thể chỉnh sửa.");

                var route = await db.Routes.FindAsync(dto.RouteId)
                    ?? throw new EntityNotFoundException("Route", dto.RouteId);
                if (route.Status != "Active")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Tuyến [{route.RouteCode}] đang ở trạng thái '{route.Status}'.");

                var vehicle = await db.Vehicles.FindAsync(dto.VehicleId)
                    ?? throw new EntityNotFoundException("Vehicle", dto.VehicleId);
                if (vehicle.Status == "Maintenance")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Xe [{vehicle.LicensePlate}] đang Bảo dưỡng.");

                var targets = await db.Schedules
                    .Include(s => s.DriverAssignments)
                    .Where(s => s.RecurrenceGroupId == existing.RecurrenceGroupId &&
                                s.DepartureTime >= existing.DepartureTime &&
                                s.Status != "Completed" &&
                                s.Status != "Cancelled")
                    .OrderBy(s => s.DepartureTime)
                    .ToListAsync();

                if (targets.Count == 0)
                    return 0;

                DateTime firstArrival = dto.EstimatedArrivalTime
                    ?? dto.DepartureTime.AddHours((double)route.EstimatedHours);
                TimeSpan tripDuration = firstArrival - dto.DepartureTime;
                TimeSpan dateShift = dto.DepartureTime.Date - existing.DepartureTime.Date;
                TimeSpan newTimeOfDay = dto.DepartureTime.TimeOfDay;

                if (targets.Count > 1 && tripDuration.Add(TimeSpan.FromMinutes(VehicleBufferMinutes)) > TimeSpan.FromDays(1))
                {
                    throw new BusinessRuleViolationException("Schedule",
                        $"Thời lượng chuyến ({tripDuration.TotalHours:0.#} giờ) cộng thời gian quay đầu ({VehicleBufferMinutes} phút) vượt quá 24 giờ, " +
                        "không thể áp dụng đồng bộ cho chuỗi lặp hàng ngày.");
                }

                var targetPlans = new List<(Schedule Entity, DateTime NewDep, DateTime NewArr)>(targets.Count);
                foreach (var target in targets)
                {
                    DateTime newDep = target.DepartureTime.Date.Add(dateShift).Add(newTimeOfDay);
                    if (newDep <= DateTime.Now)
                        throw new ValidationException("Schedule", "DepartureTime",
                            $"Thời gian khởi hành đồng bộ ({newDep:dd/MM/yyyy HH:mm}) phải là thời điểm trong tương lai.");

                    targetPlans.Add((target, newDep, newDep.Add(tripDuration)));
                }

                DateTime lastArrival = targetPlans[^1].NewArr;
                var driverEntities = await LoadAndValidateDriversAsync(db, dto.Drivers, lastArrival);

                var excludeIds = targets.Select(t => t.Id).ToHashSet();
                foreach (var (_, newDep, newArr) in targetPlans)
                {
                    await CheckVehicleConflictAsync(db, vehicle, newDep, newArr, excludeIds);
                    await CheckDriverConflictsAsync(db, driverEntities, newDep, newArr, excludeIds);
                }

                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    foreach (var (target, newDep, newArr) in targetPlans)
                    {
                        target.RouteId              = dto.RouteId;
                        target.VehicleId            = dto.VehicleId;
                        target.DepartureTime        = newDep;
                        target.EstimatedArrivalTime = newArr;
                        target.Notes                = dto.Notes;

                        db.DriverAssignments.RemoveRange(target.DriverAssignments);
                    }

                    await db.SaveChangesAsync();

                    foreach (var (target, _, _) in targetPlans)
                    {
                        foreach (var assignDto in dto.Drivers)
                        {
                            db.DriverAssignments.Add(new DriverAssignment
                            {
                                ScheduleId       = target.Id,
                                DriverId         = assignDto.DriverId,
                                Role             = assignDto.Role,
                                AssignmentStatus = "Assigned",
                                Notes            = assignDto.Notes
                            });
                        }
                    }

                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return targetPlans.Count;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (BusStationException) { throw; }
            catch (Exception ex) { throw new DataAccessException("Schedule", "UpdateScheduleSeries", ex); }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        /// <summary>
        /// Hủy đồng bộ tất cả các chuyến chưa hoàn tất trong cùng chuỗi lặp kể từ mốc <paramref name="fromDepartureTime"/>.
        /// </summary>
        public async Task<int> CancelScheduleSeriesAsync(string recurrenceGroupId, DateTime fromDepartureTime)
        {
            if (string.IsNullOrWhiteSpace(recurrenceGroupId))
                return 0;

            var db = CreateContext();
            try
            {
                var targets = await db.Schedules
                    .Where(s => s.RecurrenceGroupId == recurrenceGroupId &&
                                s.DepartureTime >= fromDepartureTime &&
                                s.Status != "Completed" &&
                                s.Status != "Cancelled")
                    .ToListAsync();

                foreach (var schedule in targets)
                {
                    EnsureValidStatusTransition(schedule.Status, "Cancelled", schedule.ScheduleCode);
                    int activeTicketCount = await CountActiveTicketsForScheduleAsync(db, schedule);
                    if (activeTicketCount > 0)
                        throw new BusinessRuleViolationException("Schedule",
                            $"Chuyến [{schedule.ScheduleCode}] ngày {schedule.DepartureTime:dd/MM/yyyy} đã có {activeTicketCount} vé chưa hủy. " +
                            "Vui lòng hủy/hoàn vé trước khi hủy chuỗi lịch.");
                    schedule.Status = "Cancelled";
                }

                await db.SaveChangesAsync();
                return targets.Count;
            }
            catch (BusStationException) { throw; }
            catch (Exception ex) { throw new DataAccessException("Schedule", "CancelScheduleSeries", ex); }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Cập nhật trạng thái ───────────────────────────────────────────────

        /// <summary>
        /// Cập nhật trạng thái chuyến (InProgress, Completed, Cancelled...).
        /// Khi Completed, ghi nhận thời gian đến thực tế.
        /// Khi Delayed, cho phép cập nhật lại thời gian dự kiến đến.
        /// </summary>
        public async Task UpdateScheduleStatusAsync(
            int scheduleId,
            string newStatus,
            DateTime? actualArrival = null,
            DateTime? newEstimatedArrival = null)
        {
            var validStatuses = new[] { "Scheduled", "InProgress", "Completed", "Cancelled", "Delayed" };
            if (!validStatuses.Contains(newStatus))
                throw new ValidationException("Schedule", "Status",
                    $"Trạng thái không hợp lệ. Chỉ chấp nhận: {string.Join(", ", validStatuses)}.");

            if (newStatus == "Delayed" && newEstimatedArrival.HasValue)
            {
                // Thời gian mới phải sau thời điểm hiện tại
                if (newEstimatedArrival.Value <= DateTime.Now)
                    throw new ValidationException("Schedule", "NewEstimatedArrival",
                        "Thời gian đến mới khi trễ phải ở tương lai.");
            }

            var db = CreateContext();
            try
            {
                var schedule = await db.Schedules.FindAsync(scheduleId)
                    ?? throw new EntityNotFoundException("Schedule", scheduleId);

                // Kiểm tra transition hợp lệ
                EnsureValidStatusTransition(schedule.Status, newStatus, schedule.ScheduleCode);

                if (newStatus == "Cancelled")
                {
                    int activeTicketCount = await CountActiveTicketsForScheduleAsync(db, schedule);
                    if (activeTicketCount > 0)
                        throw new BusinessRuleViolationException("Schedule",
                            $"Chuyến [{schedule.ScheduleCode}] đã có {activeTicketCount} vé chưa hủy. " +
                            "Vui lòng hủy/hoàn vé trước khi hủy chuyến.");
                }

                schedule.Status = newStatus;

                if (newStatus == "Completed")
                    schedule.ActualArrivalTime = actualArrival ?? DateTime.Now;

                if (newStatus == "Delayed" && newEstimatedArrival.HasValue)
                    schedule.EstimatedArrivalTime = newEstimatedArrival.Value;

                await db.SaveChangesAsync();
            }
            catch (BusStationException) { throw; }
            catch (Exception ex) { throw new DataAccessException("Schedule", "UpdateStatus", ex); }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        // ── Validate helpers ──────────────────────────────────────────────────

        private static void ValidateScheduleForm(CreateScheduleDto dto)
        {
            if (dto.RouteId <= 0)
                throw new ValidationException("Schedule", "RouteId", "Vui lòng chọn tuyến xe.");

            if (dto.VehicleId <= 0)
                throw new ValidationException("Schedule", "VehicleId", "Vui lòng chọn phương tiện.");

            if (dto.DepartureTime <= DateTime.Now)
                throw new ValidationException("Schedule", "DepartureTime",
                    "Thời gian khởi hành phải là thời điểm trong tương lai.");

            if (dto.EstimatedArrivalTime.HasValue &&
                dto.EstimatedArrivalTime.Value <= dto.DepartureTime)
                throw new ValidationException("Schedule", "EstimatedArrivalTime",
                    "Thời gian dự kiến đến phải sau thời gian khởi hành.");

            if (dto.RepeatDaily && (dto.RepeatDays < 1 || dto.RepeatDays > MaxRecurrenceDays))
                throw new ValidationException("Schedule", "RepeatDays",
                    $"Lịch lặp lại hàng ngày chỉ cho phép từ 1 đến tối đa {MaxRecurrenceDays} ngày.");

            if (dto.Drivers.Count == 0)
                throw new ValidationException("Schedule", "Drivers",
                    "Mỗi chuyến xe phải có ít nhất 1 tài xế được phân công.");

            // Mỗi chuyến chỉ có tối đa 1 lái chính
            int primaryCount = dto.Drivers.Count(d => d.Role == "Primary");
            if (primaryCount == 0)
                throw new ValidationException("Schedule", "Drivers",
                    "Phải có đúng 1 tài xế với vai trò Primary (lái chính).");
            if (primaryCount > 1)
                throw new ValidationException("Schedule", "Drivers",
                    $"Chỉ được phép 1 tài xế Primary, hiện đang có {primaryCount}.");

            // Không phân công cùng 1 tài xế 2 lần trong 1 chuyến
            var duplicateDrivers = dto.Drivers
                .GroupBy(d => d.DriverId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
            if (duplicateDrivers.Count > 0)
                throw new ValidationException("Schedule", "Drivers",
                    $"Tài xế ID [{string.Join(", ", duplicateDrivers)}] được phân công trùng lặp trong cùng 1 chuyến.");
        }

        /// <summary>
        /// Load thông tin tài xế từ DB và validate từng người:
        /// - Tài xế phải tồn tại và đang Active
        /// - GPLX chưa hết hạn tại thời điểm kết thúc chuyến
        /// </summary>
        private static async Task<List<Driver>> LoadAndValidateDriversAsync(
            AppDbContext db,
            List<AssignDriverDto> assignDtos,
            DateTime arrivalTime)
        {
            var driverIds = assignDtos.Select(d => d.DriverId).Distinct().ToList();
            var drivers = await db.Drivers
                .Where(d => driverIds.Contains(d.Id))
                .ToListAsync();

            // Kiểm tra tài xế không tồn tại
            var notFound = driverIds.Except(drivers.Select(d => d.Id)).ToList();
            if (notFound.Count > 0)
                throw new EntityNotFoundException("Driver",
                    $"Không tìm thấy tài xế với ID: [{string.Join(", ", notFound)}].");

            foreach (var driver in drivers)
            {
                // Tài xế phải đang hoạt động
                if (driver.Status != "Active")
                    throw new BusinessRuleViolationException("Schedule",
                        $"Tài xế [{driver.FullName}] đang ở trạng thái '{driver.Status}'. " +
                        "Không thể phân công tài xế không Active.");

                // GPLX không được hết hạn trước khi chuyến kết thúc
                if (driver.LicenseExpiryDate < arrivalTime)
                    throw new BusinessRuleViolationException("Schedule",
                        $"GPLX của tài xế [{driver.FullName}] (số: {driver.LicenseNumber}) " +
                        $"hết hạn ngày {driver.LicenseExpiryDate:dd/MM/yyyy}. " +
                        "Không thể phân công tài xế có GPLX hết hạn.");
            }

            return drivers;
        }

        /// <summary>
        /// Kiểm tra xe có đang bận chuyến khác trùng thời gian không.
        /// Áp dụng thêm buffer <see cref="VehicleBufferMinutes"/> để đảm bảo xe có thời gian quay đầu.
        /// </summary>
        private static async Task CheckVehicleConflictAsync(
            AppDbContext db,
            Vehicle vehicle,
            DateTime departure,
            DateTime arrival,
            HashSet<int>? excludeScheduleIds)
        {
            // Mở rộng cửa sổ kiểm tra bằng buffer
            DateTime checkStart = departure.AddMinutes(-VehicleBufferMinutes);
            DateTime checkEnd   = arrival.AddMinutes(VehicleBufferMinutes);

            var conflicts = await new ScheduleRepository(db)
                .GetActiveSchedulesForVehicleAsync(vehicle.Id, checkStart, checkEnd, null);

            var filtered = excludeScheduleIds is { Count: > 0 }
                ? conflicts.Where(c => !excludeScheduleIds.Contains(c.Id)).ToList()
                : conflicts;

            if (filtered.Count == 0) return;

            // Lấy conflict đầu tiên để tạo message cụ thể
            var conflict = filtered[0];
            string timeRange = FormatTimeRange(conflict.DepartureTime, conflict.EstimatedArrivalTime);
            string routeName = conflict.Route?.RouteName ?? $"Tuyến #{conflict.RouteId}";

            throw new BusinessRuleViolationException("Schedule",
                $"Xe {vehicle.LicensePlate} đang được phân công chạy tuyến {routeName} từ {timeRange}, không thể phân công.");
        }

        /// <summary>
        /// Kiểm tra từng tài xế có đang bận chuyến khác trùng thời gian không.
        /// Ném exception ngay khi phát hiện conflict đầu tiên với message đầy đủ chi tiết.
        /// </summary>
        private static async Task CheckDriverConflictsAsync(
            AppDbContext db,
            List<Driver> drivers,
            DateTime departure,
            DateTime arrival,
            HashSet<int>? excludeScheduleIds)
        {
            // Buffer tài xế nhỏ hơn: chỉ cần nghỉ ngắn giữa 2 chuyến
            DateTime checkStart = departure.AddMinutes(-DriverBufferMinutes);
            DateTime checkEnd   = arrival.AddMinutes(DriverBufferMinutes);

            var scheduleRepo = new ScheduleRepository(db);

            foreach (var driver in drivers)
            {
                var conflicts = await scheduleRepo.GetActiveSchedulesForDriverAsync(
                    driver.Id, checkStart, checkEnd, null);

                var filtered = excludeScheduleIds is { Count: > 0 }
                    ? conflicts.Where(c => !excludeScheduleIds.Contains(c.Id)).ToList()
                    : conflicts;

                if (filtered.Count == 0) continue;

                var conflict = filtered[0];
                string timeRange = FormatTimeRange(conflict.DepartureTime, conflict.EstimatedArrivalTime);
                string routeName = conflict.Route?.RouteName ?? $"Tuyến #{conflict.RouteId}";

                throw new BusinessRuleViolationException("Schedule",
                    $"Tài xế {driver.FullName} đang chạy chuyến tuyến {routeName} từ {timeRange}, không thể phân công.");
            }
        }

        /// <summary>Đảm bảo transition trạng thái theo state machine hợp lệ.</summary>
        private static void EnsureValidStatusTransition(string current, string next, string code)
        {
            // State machine: Scheduled → InProgress | Cancelled | Delayed
            //                InProgress → Completed | Delayed
            //                Delayed → InProgress | Cancelled
            //                Completed / Cancelled → terminal (không đổi được)
            bool valid = (current, next) switch
            {
                ("Scheduled",  "InProgress") => true,
                ("Scheduled",  "Cancelled")  => true,
                ("Scheduled",  "Delayed")    => true,
                ("InProgress", "Completed")  => true,
                ("InProgress", "Delayed")    => true,
                ("InProgress", "Cancelled")  => true,
                ("Delayed",    "InProgress") => true,
                ("Delayed",    "Cancelled")  => true,
                _ => false
            };

            if (!valid)
                throw new BusinessRuleViolationException("Schedule",
                    $"Chuyến [{code}]: không thể chuyển trạng thái từ '{current}' sang '{next}'.");
        }

        // ── Mapping & Helpers ─────────────────────────────────────────────────

        private static async Task<int> CountActiveTicketsForScheduleAsync(AppDbContext db, Schedule schedule)
        {
            DateTime depStart = schedule.DepartureTime.AddMinutes(-30);
            DateTime depEnd = schedule.DepartureTime.AddMinutes(30);
            return await db.Tickets
                .AsNoTracking()
                .CountAsync(t =>
                    t.RouteId == schedule.RouteId &&
                    t.VehicleId == schedule.VehicleId &&
                    t.DepartureTime >= depStart &&
                    t.DepartureTime <= depEnd &&
                    t.TicketStatus != "Cancelled");
        }

        private static string GenerateScheduleCode(DateTime departure)
            => $"SCH-{departure:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        private static string FormatTimeRange(DateTime start, DateTime end)
        {
            if (start.Date == end.Date)
                return $"{start:HH}h{start:mm} - {end:HH}h{end:mm} ngày {start:dd/MM/yyyy}";
            return $"{start:HH}h{start:mm} ngày {start:dd/MM} - {end:HH}h{end:mm} ngày {end:dd/MM/yyyy}";
        }

        private static ScheduleListDto MapToListDto(Schedule s)
        {
            var primaryAssignment = s.DriverAssignments
                .FirstOrDefault(a => a.Role == "Primary" && a.AssignmentStatus != "Cancelled");
            var secondaryAssignment = s.DriverAssignments
                .FirstOrDefault(a => a.Role == "Secondary" && a.AssignmentStatus != "Cancelled");

            return new ScheduleListDto
            {
                Id                   = s.Id,
                ScheduleCode         = s.ScheduleCode,
                RouteName            = s.Route?.RouteName ?? string.Empty,
                RouteCode            = s.Route?.RouteCode ?? string.Empty,
                VehicleId            = s.VehicleId,
                LicensePlate         = s.Vehicle?.LicensePlate ?? string.Empty,
                VehicleType          = s.Vehicle?.VehicleType ?? string.Empty,
                TotalSeats           = s.Vehicle?.TotalSeats ?? 0,
                DepartureTime        = s.DepartureTime,
                EstimatedArrivalTime = s.EstimatedArrivalTime,
                ActualArrivalTime    = s.ActualArrivalTime,
                Status               = s.Status,
                PrimaryDriverName    = primaryAssignment?.Driver?.FullName ?? string.Empty,
                SecondaryDriverName  = secondaryAssignment?.Driver?.FullName,
                Notes                = s.Notes,
                RecurrenceGroupId    = s.RecurrenceGroupId,
                RecurrenceDays       = s.RecurrenceDays,
                CreatedAt            = s.CreatedAt
            };
        }

        private static ScheduleDetailDto MapToDetailDto(Schedule s) => new()
        {
            Id                   = s.Id,
            ScheduleCode         = s.ScheduleCode,
            RouteId              = s.RouteId,
            RouteCode            = s.Route?.RouteCode ?? string.Empty,
            RouteName            = s.Route?.RouteName ?? string.Empty,
            DistanceKm           = s.Route?.DistanceKm ?? 0,
            VehicleId            = s.VehicleId,
            LicensePlate         = s.Vehicle?.LicensePlate ?? string.Empty,
            VehicleType          = s.Vehicle?.VehicleType ?? string.Empty,
            TotalSeats           = s.Vehicle?.TotalSeats ?? 0,
            DepartureTime        = s.DepartureTime,
            EstimatedArrivalTime = s.EstimatedArrivalTime,
            ActualArrivalTime    = s.ActualArrivalTime,
            Status               = s.Status,
            Notes                = s.Notes,
            RecurrenceGroupId    = s.RecurrenceGroupId,
            RecurrenceDays       = s.RecurrenceDays,
            CreatedAt            = s.CreatedAt,
            CreatedBy            = s.CreatedBy,
            UpdatedAt            = s.UpdatedAt,
            Assignments = s.DriverAssignments.Select(a => new DriverAssignmentDto
            {
                AssignmentId     = a.Id,
                DriverId         = a.DriverId,
                DriverCode       = a.Driver?.DriverCode ?? string.Empty,
                DriverName       = a.Driver?.FullName ?? string.Empty,
                LicenseNumber    = a.Driver?.LicenseNumber ?? string.Empty,
                Role             = a.Role,
                AssignmentStatus = a.AssignmentStatus,
                Notes            = a.Notes
            }).ToList()
        };
    }
}
