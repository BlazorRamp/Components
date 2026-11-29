using BlazorRamp.Notifications.Common.Constants;
using System.Text.Json.Serialization;

namespace BlazorRamp.Notifications.Common.Models;

/// <summary>
/// A single notification. Only <see cref="Title"/> is required, so one can be created with an object initialiser, for example
/// <c>new NotificationItem { Title = "Report ready" }</c>.
/// </summary>
public sealed record NotificationItem
{
    /// <summary>
    /// Gets the unique identifier of the notification. A notification is only added if no notification in the store already
    /// has the same identifier, including one the user has removed. Supply your own stable value when the same notification
    /// could be added more than once, for example one that is loaded from a server on every page load. Defaults to a new GUID.
    /// </summary>
    [JsonPropertyName("id")]
    public string ID { get; init; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Gets the heading of the notification, which also names its remove button. Required. Keep it short.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>
    /// Gets the body text of the notification. Defaults to empty.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; init; } = "";

    /// <summary>
    /// Gets the category of the notification. Defaults to <see cref="NotificationType.Info"/>.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [JsonPropertyName("category")]
    public NotificationType Category { get; init; } = NotificationType.Info;

    /// <summary>
    /// Gets the address of the link shown with the notification. The link is only shown when both <see cref="ActionUrl"/> and
    /// <see cref="ActionText"/> have a value. Defaults to <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("actionUrl")]
    public string? ActionUrl { get; init; }

    /// <summary>
    /// Gets the text of the link shown with the notification. It should make sense out of context, because screen reader users
    /// often hear links listed on their own. The link is only shown when both <see cref="ActionUrl"/> and
    /// <see cref="ActionText"/> have a value. Defaults to <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("actionText")]
    public string? ActionText { get; init; }

    /// <summary>
    /// Gets the id of the element that should receive focus when the link is activated. It is useful when
    /// <see cref="ActionUrl"/> points to somewhere on the same page. Defaults to <see langword="null"/>, which leaves focus
    /// to the link's normal behaviour.
    /// </summary>
    [JsonPropertyName("actionFocusId")]
    public string? ActionFocusID { get; init; }

    /// <summary>
    /// Gets the date and time the notification was created, which is used to order the notifications and to work out
    /// <see cref="DisplayTime"/>. Defaults to the current UTC time.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets how long ago the notification was created, in words such as "5 minutes ago". It is worked out and refreshed by the
    /// component, so there is no need to set it. Defaults to empty.
    /// </summary>
    [JsonPropertyName("displayTime")]
    public string DisplayTime { get; init; } = "";

    /// <summary>
    /// Gets a value indicating whether the user has removed the notification. A removed notification has its text cleared and is
    /// only kept so that it is not added again. It is set by the component, so there is no need to set it. Defaults to
    /// <see langword="false"/>.
    /// </summary>
    [JsonPropertyName("isDeleted")]
    public bool IsDeleted { get; init; } = false;
}