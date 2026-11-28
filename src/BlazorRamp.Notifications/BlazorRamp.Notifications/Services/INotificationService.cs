using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;

namespace BlazorRamp.Notifications.Services;

public interface INotificationService
{

    Task AddNotificationItem(NotificationItem notificationItem, string announcementText);
    Task AddNotificationItems(NotificationItem[] notificationItems);

    Task<NotificationItem[]> GetNotifications(NotificationFilter filter = NotificationFilter.Active);

    Task RemoveNotification(string notificationItemID, string removedText);

    Task RemoveNotifications();

    Task CloseNotificationCentre();
    Task ShowNotificationCentre();


    Task InitialiseSession(string userStoreKey = "", NotificationItem[]? notificationItems = null);

    Task ClearSession();

    event Action<NotificationItem[], string?> OnNotificationsChanged;


}
