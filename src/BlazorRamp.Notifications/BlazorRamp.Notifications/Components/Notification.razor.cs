using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Globalization;

namespace BlazorRamp.Notifications.Components;

/// <summary>
/// A single notification in the notification centre, showing its title, how long ago it was created, its message, an optional
/// link and a button to remove it. It is rendered by the <see cref="NotificationCentre"/>, so there is normally no need to use
/// it directly.
/// </summary>
public partial class Notification
{
    /// <summary>
    /// Gets or sets the notification to show. The <see cref="NotificationCentre"/> always supplies it, but it must be set if the
    /// component is used on its own.
    /// </summary>
    [Parameter] public NotificationItem NotificationItem { get; set; } = default!;

    /// <summary>
    /// Gets or sets the accessible name of the remove button on each notification. <c>{title}</c> is replaced with the title of the
    /// notification. If it is <see langword="null"/>, empty or whitespace, the default text of "Remove {title}" is used.
    /// </summary>
    [Parameter] public string RemoveButtonAriaLabel { get; set; } = GlobalValues.Notification_Item_Remove_Button_AccName_Text;

    /// <summary>
    /// Gets or sets the visible text used by the remove button on each notification if the <see cref="RemoveButtonIconOnly"/> parameter has not been 
    /// set to true.
    /// If it is <see langword="null"/>, empty or whitespace, the default text of "Remove" is used.
    /// </summary>
    [Parameter] public string RemoveButtonText { get; set; } = GlobalValues.Notification_Item_Remove_Button_Text;

    /// <summary>
    /// Gets or sets whether the visible text on the remove button is shown or only the icon if set to true.
    /// Defaults to false.
    /// </summary>
    [Parameter] public bool RemoveButtonIconOnly { get; set; } = false;

    /// <summary>
    /// Gets or sets the text announced to screen reader users once the notification has been removed. If it is
    /// <see langword="null"/>, empty or whitespace uses the default of "Notification removed".
    /// </summary>
    [Parameter] public string RemovedText { get; set; } = GlobalValues.Notification_Item_Removed_Text;

    /// <summary>
    /// Gets or sets whether the announcement for the removal of a single notification message is made.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    [Parameter] public bool AnnounceRemovedText { get; set; } = true;

    [Inject] private INotificationService NotificationService { get; set; } = default!;

    // The datetime attribute needs a machine-readable value in the form HTML defines, with at most three fractional digits.
    // InvariantCulture is essential: in a custom format string ':' becomes the current culture's time separator, which is '.' in some
    // cultures (Finnish, for example) and would make the value invalid.
    private string CreatedAtDateTime => NotificationItem?.CreatedAt.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture) ?? "";

    private bool _displayActions = false;
    private string _removeAriaLabel = GlobalValues.Notification_Item_Remove_Button_AccName_Text;

    private string _removeButtonText = GlobalValues.Notification_Item_Remove_Button_Text;
    private string _removedText = GlobalValues.Notification_Item_Removed_Text;

    private string _formattedMessage = String.Empty;
    private bool _removing = false;

    /// <summary>
    /// Gets the CSS classes for the notification. While it is being removed, a modifier class is added that hides it visually
    /// but leaves it in the page, so that focus is not lost before the removal has been announced.
    /// </summary>
    private string GetItemClasses()
        => _removing ? $"{GlobalValues.Notification_Item_Class} {GlobalValues.Notification_Item_Modifier_Class}" : GlobalValues.Notification_Item_Class;

    /// <summary>
    /// Gets the CSS classes for the notification button.
    /// </summary>
    private string GetButtonClasses()

        => RemoveButtonIconOnly ? $"{GlobalValues.Notification_Item_Button_Class} {GlobalValues.Notification_Item_Button_Modifier_Class}" : GlobalValues.Notification_Item_Button_Class;

    /// <summary>
    /// Replaces blank text parameters with their defaults, trims the others, replaces <c>{title}</c> in the remove button text, and
    /// works out whether the link is shown. The link only appears when both the action text and the action URL have a value.
    /// </summary>
    protected override void OnParametersSet()
    {
        _removeAriaLabel  = String.IsNullOrWhiteSpace(RemoveButtonAriaLabel) ? GlobalValues.Notification_Item_Remove_Button_AccName_Text : RemoveButtonAriaLabel.Trim();
        _removeButtonText = String.IsNullOrWhiteSpace(RemoveButtonText) ? GlobalValues.Notification_Item_Remove_Button_Text : RemoveButtonText.Trim();
        _removedText      = String.IsNullOrWhiteSpace(RemovedText) ? GlobalValues.Notification_Item_Removed_Text : RemovedText.Trim();
        _removeAriaLabel  = _removeAriaLabel.Replace("{title}", NotificationItem?.Title ?? "");

        _formattedMessage = String.IsNullOrWhiteSpace(NotificationItem!.Message) ? "" : NotificationItem.Message.Trim().Replace("\r\n", "\n");

        _displayActions = (NotificationItem is null || String.IsNullOrWhiteSpace(NotificationItem.ActionText) || String.IsNullOrWhiteSpace(NotificationItem.ActionUrl)) ? false : true;
    }

    /// <summary>
    /// Hides the notification, then asks the service to announce its removal and remove it. Ignored if it is already being removed.
    /// </summary>
    private async Task HandleRemoveNotification(string notificationItemID)
    {
        if (_removing) return;

        _removing = true;

        await InvokeAsync(StateHasChanged);

        if (true == AnnounceRemovedText)
        {
            await ((NotificationService)NotificationService).RemoveNotificationAndAnnounce(notificationItemID, _removedText);

            return;
        }

        await ((NotificationService)NotificationService).RemoveNotificationAndFocus(notificationItemID);
    }

    /// <summary>
    /// Closes the notification centre when the link is followed, then moves focus to the element named by
    /// <see cref="NotificationItem.ActionFocusID"/>, if there is one. Clicks made while Ctrl, Meta or Shift is held are ignored, so
    /// that opening the link in a new tab or window leaves the centre open.
    /// </summary>
    /// <param name="mouseEventArgs">The details of the click.</param>
    private async Task HandleActionClick(MouseEventArgs mouseEventArgs)
    {
        if (mouseEventArgs.CtrlKey || mouseEventArgs.MetaKey || mouseEventArgs.ShiftKey) return;

        await Task.Yield();//would not scroll into view without the slight delay or yield in standalone WASM but was fin without it in the other templates

        if (false == String.IsNullOrWhiteSpace(NotificationItem?.ActionFocusID)) await ((NotificationService)NotificationService).SetFocus(NotificationItem.ActionFocusID);

    }

}
