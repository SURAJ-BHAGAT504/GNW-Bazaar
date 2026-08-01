using GNW_Bazzar.Dto;

namespace GNW_Bazaar.Core.Interface.Services;

public interface INotificationService
{
    Task<ResponseDto<bool>> BroadcastToAllUsersAsync(NotificationDto request);
}
