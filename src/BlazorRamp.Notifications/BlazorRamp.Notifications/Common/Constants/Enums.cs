namespace BlazorRamp.Notifications.Common.Constants;

/// <summary>
/// Specifies the type or category of a notification for semantic classification.
/// </summary>
public enum NotificationType : int
{
    /// <summary>
    /// General informational notification.
    /// </summary>
    Info = 0,
}

/// <summary>
/// Specifies which notifications to return from the store.
/// </summary>
public enum NotificationFilter : int
{
    /// <summary>
    /// The notifications the user has not removed.
    /// </summary>
    Active = 0,

    /// <summary>
    /// The notifications the user has removed. Only placeholders remain for these, because their text is cleared.
    /// </summary>
    Deleted = 1,

    /// <summary>
    /// Both active and removed notifications.
    /// </summary>
    All = 2
}


public enum NotificationTriggerTextPosition : int
{
    None = 0,
    InlineEnd = 1,
    BlockEnd = 2
}
