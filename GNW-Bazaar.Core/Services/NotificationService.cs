using FirebaseAdmin.Messaging;
using GNW_Bazaar.Core.Interface.Services;
using GNW_Bazzar.Dto;

namespace GNW_Bazaar.Core.Services;

public class NotificationService : INotificationService
{
    public async Task<ResponseDto<bool>> BroadcastToAllUsersAsync(NotificationDto request)
    {
        var message = new Message()
        {
            Notification = new Notification
            {
                Title = request.Title,
                Body = request.Message
            },
            Data = new Dictionary<string, string>()
            {
                { "in_app_title", request.Title },
                { "in_app_body", request.Message },
                { "action_type", "broadcast" }
            },
            Topic = "all_users"
        };

        try
        {
            await FirebaseMessaging.DefaultInstance.SendAsync(message);
            
            return new ResponseDto<bool>
            {
                ResponseCode = 200,
                Value = true,
                Message = "Notification sent to all users successfully"
            };
        }
        catch (Exception ex)
        {
            return new ResponseDto<bool>
            {
                ResponseCode = 500,
                Value = false,
                Message = ex.Message
            };
        }
    }
}
