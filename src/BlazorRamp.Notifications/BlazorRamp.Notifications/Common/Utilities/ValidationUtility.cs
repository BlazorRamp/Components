using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;
using System.Runtime.CompilerServices;

namespace BlazorRamp.Notifications.Common.Utilities;

internal static class ValidationUtility
{
    public static void ValidateNotificationItem(NotificationItem? notificationItem, [CallerArgumentExpression(nameof(notificationItem))] string parameterName = "")
    {
        ArgumentNullException.ThrowIfNull(notificationItem, parameterName);

        if (String.IsNullOrWhiteSpace(notificationItem.ID)) throw new ArgumentNullException(GlobalValues.Notification_Item_ID_Exception_Message, parameterName);

        if (String.IsNullOrWhiteSpace(notificationItem.Title) && notificationItem.IsDeleted== false) throw new ArgumentNullException(GlobalValues.Notification_Item_Title_Exception_Message, parameterName);
    }

    public static void ValidateNotificationItems(NotificationItem[] notificationItems)
    {
        foreach (var notificationItem in notificationItems) ValidateNotificationItem(notificationItem);
    }
}
