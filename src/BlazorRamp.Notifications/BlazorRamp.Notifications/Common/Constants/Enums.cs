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


/// <summary>
/// Specifies where the visible text of the <see cref="Components.NotificationTrigger"/> is shown in relation to its icon.
/// </summary>
public enum NotificationTriggerTextPosition : int
{
    /// <summary>
    /// No visible text is shown, only the icon.
    /// </summary>
    None = 0,

    /// <summary>
    /// The text is shown after the icon, in the inline direction. That is to the right in left-to-right languages and to the
    /// left in right-to-left languages.
    /// </summary>
    InlineEnd = 1,

    /// <summary>
    /// The text is shown below the icon, in the block direction.
    /// </summary>
    BlockEnd = 2
}
