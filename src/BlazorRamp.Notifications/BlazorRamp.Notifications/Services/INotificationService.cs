using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;

namespace BlazorRamp.Notifications.Services;

/// <summary>
/// Adds, removes and shows notifications, and can keep them for the current user across page refreshes. The notifications are
/// listed by the <see cref="Components.NotificationCentre"/> and counted by the <see cref="Components.NotificationTrigger"/>.
/// The service is registered, as a scoped service, by <c>AddBlazorRampNotificationsService</c>. Every method uses JavaScript
/// interop, so none of them can be called while the page is being prerendered. Use <c>OnAfterRenderAsync</c> or an event
/// handler instead.
/// </summary>
public interface INotificationService
{

    /// <summary>
    /// Adds a notification and announces it to screen reader users. A notification whose <see cref="NotificationItem.ID"/> is
    /// already in the store, including one the user has removed, is ignored, and nothing is announced for it.
    /// </summary>
    /// <param name="notificationItem">The notification to add.</param>
    /// <param name="announcementText">
    /// The text announced to screen reader users when the notification has been added. If it is <see langword="null"/>, empty
    /// or whitespace, the default text is used. Keep it short, for example by including the title.
    /// </param>
    Task AddNotificationItem(NotificationItem notificationItem, string announcementText);

    /// <summary>
    /// Adds several notifications at once and makes a single announcement to screen reader users, however many were added. Any
    /// whose <see cref="NotificationItem.ID"/> is already in the store, including ones the user has removed, are ignored. If
    /// none were added, nothing is announced.
    /// </summary>
    /// <param name="notificationItems">The notifications to add.</param>
    /// <param name="announcementText">
    /// The text announced to screen reader users when at least one notification has been added. If it is
    /// <see langword="null"/>, empty or whitespace, the default text is used. Defaults to the standard text for several
    /// notifications.
    /// </param>
    Task AddNotificationItems(NotificationItem[] notificationItems, string announcementText = GlobalValues.Notification_Item_Bulk_New_Default_Text);

    /// <summary>
    /// Gets the notifications currently in the store.
    /// </summary>
    /// <param name="filter">
    /// Which notifications to return. Defaults to <see cref="NotificationFilter.Active"/>, the ones the user has not removed.
    /// </param>
    /// <returns>The notifications that match the filter.</returns>
    Task<NotificationItem[]> GetNotifications(NotificationFilter filter = NotificationFilter.Active);


    /// <summary>
    /// Removes a notification without making an announcement. Use it when your application has dealt with what the notification was
    /// about, for example when the user has completed the task its link led to. If there is no notification with the given
    /// <see cref="NotificationItem.ID"/>, or it has already been removed, nothing happens.
    /// </summary>
    /// <param name="notificationItemID">The <see cref="NotificationItem.ID"/> of the notification to remove.</param>
    /// <remarks>
    /// A removed notification is not deleted outright. Its text is cleared and the entry is kept as a placeholder, so that adding a
    /// notification with the same <see cref="NotificationItem.ID"/> again does not bring it back. Nothing tells a screen reader user
    /// that the notification has gone and focus is not moved to another notification, so it is intended for when the notification
    /// centre is closed. If the centre is open, focus can be lost when the notification that has it is removed.
    /// </remarks>
    Task RemoveNotification(string notificationItemID);

    /// <summary>
    /// Removes every notification without making an announcement. As with <see cref="RemoveNotification"/>, the entries are kept as
    /// placeholders. It is intended for when the notification centre is closed. If the centre is open, focus moves to the centre
    /// itself, because it is now empty.
    /// </summary>
    Task RemoveNotifications();

    /// <summary>
    /// Permanently discards the entries kept for notifications the user has removed. Call it once your server has recorded the
    /// removals, using the IDs from <see cref="GetNotifications"/> with <see cref="NotificationFilter.Deleted"/>.
    /// </summary>
    /// <param name="notificationItemIDs">
    /// The <see cref="NotificationItem.ID"/> of each removed notification to discard. IDs of notifications that have not been
    /// removed are ignored.
    /// </param>
    /// <remarks>
    /// Make sure your server stops supplying the notifications you discard, because one that is supplied again, for example to
    /// <see cref="InitialiseSession"/>, is added as new.
    /// </remarks>
    Task PurgeRemovedNotifications(string[] notificationItemIDs);



    /// <summary>
    /// Closes the <see cref="Components.NotificationCentre"/>.
    /// </summary>
    Task CloseNotificationCentre();

    /// <summary>
    /// Opens the <see cref="Components.NotificationCentre"/>, which must be on the page, and refreshes the times shown
    /// beside the notifications.
    /// </summary>
    Task ShowNotificationCentre();

    /// <summary>
    /// Gets the number of notifications the user has not removed. Use it instead of <see cref="GetNotifications"/> when only the
    /// count is needed.
    /// </summary>
    /// <returns>The number of notifications that have not been removed.</returns>
    Task<int> GetActiveNotificationCount();

    /// <summary>
    /// Ties the notifications to a user, so that they are kept in the browser's session storage and are still there after a
    /// page refresh. Call it on every full page load, once the user is known, and again after they log in.
    /// </summary>
    /// <param name="userStoreKey">
    /// A value that identifies the user, such as a hash of their user id. It is stored in the browser, so it must not be
    /// sensitive. If it is empty, the notifications are only held in memory and are lost on a refresh. Defaults to empty.
    /// </param>
    /// <param name="notificationItems">
    /// Notifications to add to the user's store, for example ones loaded from a server. Defaults to <see langword="null"/>.
    /// </param>
    /// <remarks>
    /// Calling it again with the same key is harmless. A different key replaces the current store, so one user's notifications
    /// are never shown to another. An empty key leaves the current key in place, so use <see cref="ClearSession"/> when the
    /// user logs out. Notifications added through this method do not ring the trigger's bell and are not announced.
    /// </remarks>
    Task InitialiseSession(string userStoreKey = "", NotificationItem[]? notificationItems = null);

    /// <summary>
    /// Removes every notification from memory and from session storage, and clears the user's key. Call it when the user
    /// logs out so that the next person using the browser cannot see their notifications.
    /// </summary>
    Task ClearSession();

    /// <summary>
    /// Occurs when the active notifications change, and when the <see cref="Components.NotificationCentre"/> is opened. The
    /// handler receives the notifications that have not been removed and, where focus should move, the
    /// <see cref="NotificationItem.ID"/> of the notification that should receive it, otherwise <see langword="null"/>.
    /// Handlers must be removed when the subscriber is disposed.
    /// </summary>
    event Action<NotificationItem[], string?> OnNotificationsChanged;


}