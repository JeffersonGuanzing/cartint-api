using AutoMapper;
using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Services;
using cartint_api.Modules.Booking.DTO;
using cartint_api.Services.Builders;
using cartint_api.Services.Intermediary.Keycloack;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace cartint_api.Modules.Booking.Features
{
    public class BookingService(
        IUnitOfWork _unitOfWork,
        ResponseBuilder<bookings> _responseBuilder,
        IClockService _clockService,
        IMapper _mapper,
        KeycloakTokenReader _keycloakTokenReader,
        IHttpContextAccessor _accessor
        ) : BaseService<bookings>(_unitOfWork, _responseBuilder, _clockService, _mapper, _keycloakTokenReader, _accessor)
    {
        public async Task<Response<bookings>> CreateAsync(BookingDTO input, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = _mapper.Map<bookings>(input);
                var userId = _keycloakTokenReader.GetUserId();

                if (!Guid.TryParse(userId, out var customerId))
                {
                    throw new UnauthorizedAccessException(
                        "The authenticated user's ID is missing or invalid.");
                }

                data.created_at = _clockService.Now;
                data.customer_id = customerId;

                var pendingStatus = _unitOfWork.Repository<status>()
                    .GetQueryable(cancellationToken)
                    .FirstOrDefault(x => x.status1 == "Pending");

                if (pendingStatus is null)
                    return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "Status does not exist.", "Status does not exist", data);

                data.status = pendingStatus;

                await _repository.AddAsync(data, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.Created, "Booking Created.", "Booking has been successfully created.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "BookingService", null);
            }
        }

        public async Task<Response<bookings>> UpdateAsync(BookingDTO input, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).Include(b => b.status).FirstOrDefaultAsync(x => x.guid == input.guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Booking with GUID " + input.guid + " does not exist.", null);
                }

                var isAdmin = _keycloakTokenReader.IsAdmin();
                var userId = _keycloakTokenReader.GetUserId();

                // Ownership check for non-admin callers
                if (!isAdmin)
                {
                    if (!Guid.TryParse(userId, out var callerCustomerId) || data.customer_id != callerCustomerId)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.Forbidden, "Forbidden.", "You are not allowed to modify this booking.", null);
                    }

                    // Eligibility: status check
                    string? statusName = data.status?.status1;
                    if (statusName == null && data.status_id != null)
                    {
                        var st = await _unitOfWork.Repository<status>().GetQueryable(cancellationToken).AsNoTracking().FirstOrDefaultAsync(s => s.guid == data.status_id);
                        statusName = st?.status1;
                    }
                    var ineligibleStatuses = new[] { "Completed", "Cancelled", "Canceled", "Done", "Closed", "No-Show", "Refunded" };
                    if (statusName != null && ineligibleStatuses.Contains(statusName, StringComparer.OrdinalIgnoreCase))
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.BadRequest, "Not Eligible.", $"Booking with status '{statusName}' cannot be rescheduled.", null);
                    }

                    // Past booking cannot be rescheduled
                    var today = _clockService.LocalNow.Date;
                    if (data.service_date < today)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.BadRequest, "Not Eligible.", "Past bookings cannot be rescheduled.", null);
                    }
                }

                // Validate new date/time if provided (applies to all callers)
                if (input.service_date != null)
                {
                    var today = _clockService.LocalNow.Date;
                    if (input.service_date < today)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.BadRequest, "Invalid Date.", "Service date cannot be in the past.", null);
                    }
                }

                if (input.service_date != null && input.service_time != null)
                {
                    // Prevent hard-coded unavailable slot (mirrors frontend: 11:00 AM)
                    if (input.service_time.Value.Hour == 11 && input.service_time.Value.Minute == 0)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.Conflict, "Slot Unavailable.", "The selected time slot is not available. Please choose another time.", null);
                    }

                    // Conflict: another booking already occupies the requested slot
                    var checkDate = input.service_date ?? data.service_date;
                    var checkTime = input.service_time ?? data.service_time;
                    var hasConflict = await _repository.GetQueryable(cancellationToken).AsNoTracking().AnyAsync(b => b.guid != data.guid && b.service_date == checkDate && b.service_time == checkTime);
                    if (hasConflict)
                    {
                        return _responseBuilder.BuildErrorResponse(HttpStatusCode.Conflict, "Slot Conflict.", "The selected time slot is already booked. Please choose another time.", null);
                    }
                }

                var originalCustomerId = data.customer_id;
                var originalStatusId = data.status_id;

                _mapper.Map(input, data);

                // Prevent ownership/status hijacking for non-admin reschedules
                if (!isAdmin)
                {
                    data.customer_id = originalCustomerId;
                    // Keep status unchanged unless explicitly allowed; for reschedule keep original
                    if (input.status_id != null && input.status_id != originalStatusId)
                    {
                        // Allow only if admin; otherwise revert
                        data.status_id = originalStatusId;
                        data.status = null;
                    }
                }

                data.updated_at = _clockService.Now;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Booking Updated.", "Booking has been successfully updated.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public async Task<Response<bookings>> DeleteAsync(Guid guid, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetQueryable(cancellationToken).FirstOrDefaultAsync(x => x.guid == guid);
                if (data is null)
                {
                    return _responseBuilder.BuildErrorResponse(HttpStatusCode.NotFound, "Not Found.", "Booking with GUID " + guid + " does not exist.", null);
                }
                _repository.Delete(data);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return _responseBuilder.BuildSuccessResponse(HttpStatusCode.OK, "Booking Deleted.", "Booking has been successfully deleted.", data);
            }
            catch (Exception ex)
            {
                return _responseBuilder.BuildErrorResponse(HttpStatusCode.InternalServerError, "Internal Server Error", ex.Message, ex.StackTrace ?? "No Stack Trace", "Service", null);
            }
        }

        public IQueryable<bookings> GetQueryable(CancellationToken cancellationToken)
        {
            var query = _repository.GetQueryable(cancellationToken).AsNoTracking();

            // Enforce per-customer isolation: non-admin callers only see their own bookings
            // Admins (role "admin"/"super-admin"/"base-admin-tf") bypass the filter and can see all bookings
            var isAdmin = _keycloakTokenReader.IsAdmin();
            if (!isAdmin)
            {
                var userId = _keycloakTokenReader.GetUserId();
                if (Guid.TryParse(userId, out var customerId) && customerId != Guid.Empty)
                {
                    query = query.Where(b => b.customer_id == customerId);
                }
                else
                {
                    // No valid authenticated customer identity -> return empty set
                    // Prevents unauthenticated or token-less queries from leaking data
                    query = query.Where(b => false);
                }
            }

            return query;
        }
    }
}
