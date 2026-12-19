using BlazorRamp.Core.Common.Constants;
using BlazorRamp.Core.Common.Models;
using BlazorRamp.Core.Services;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorRamp.Notifications.Components;

/// <summary>
/// A modal dialog that lists the user's notifications, with buttons to remove one or all of them and to close it. Add it once, to a
/// layout or router component, using an interactive render mode. It is opened by the <see cref="NotificationTrigger"/>, by its
/// keyboard shortcut (see <see cref="CentreShortcut"/>), or from code with
/// <see cref="Services.INotificationService.ShowNotificationCentre"/>.
/// </summary>
public partial class NotificationCentre : IAsyncDisposable
{
    /// <summary>
    /// Gets or sets the heading of the notification centre, which also provides its accessible name. If <see langword="null"/>,
    /// empty or whitespace, the default text is used.
    /// </summary>
    [Parameter] public string HeadingText { get; set; } = GlobalValues.Notification_Centre_Heading_Text;

    /// <summary>
    /// Gets or sets the text of the button that removes every notification. If it is <see langword="null"/>, empty or whitespace,
    /// the default text is used.
    /// </summary>
    [Parameter] public string RemoveAllButtonText { get; set; } = GlobalValues.Notification_Centre_Remove_All_Button_Text;

    /// <summary>
    /// Gets or sets the text announced to screen reader users once every notification has been removed. If it is
    /// <see langword="null"/>, empty or whitespace, the default text is used.
    /// </summary>
    [Parameter] public string RemovedAllText { get; set; } = GlobalValues.Notification_Centre_Removed_All_Text;

    /// <summary>
    /// Gets or sets the accessible name of the remove button on each notification. <c>{title}</c> is replaced with the title of the
    /// notification. If it is <see langword="null"/>, empty or whitespace, the default text of "Remove {title}" is used.
    /// In order to satisfy WCAG 2.5.3 Label in Name, this value must contain the <see cref="RemoveButtonText"/> value.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the label does not contain the visible text.</exception>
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
    /// Gets or sets the text announced to screen reader when a single notification item is being removed. If it is
    /// <see langword="null"/>, empty or whitespace uses the default of "Notification removed".
    /// </summary>
    [Parameter] public string RemovedText { get; set; } = GlobalValues.Notification_Item_Removed_Text;

    /// <summary>
    /// Gets or sets whether the announcement for the removal of a single notification message is made.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    [Parameter] public bool AnnounceRemovedText { get; set; } = true;

    /// <summary>
    /// Gets or sets the text of the button that closes the notification centre. If it is <see langword="null"/>, empty or
    /// whitespace, the default text is used.
    /// </summary>
    [Parameter] public string CloseButtonText { get; set; } = GlobalValues.Notification_Centre_Close_Button_Text;

    /// <summary>
    /// Gets or sets the text shown when there are no notifications. If it is <see langword="null"/>, empty or whitespace, the
    /// default text is used.
    /// </summary>
    [Parameter] public string NoNotificationsText { get; set; } = GlobalValues.Notification_Centre_No_Notifications_Text;

    /// <summary>
    /// Gets or sets the keyboard shortcut that opens the notification centre. It must be a single letter or digit combined with at least one of
    /// Alt, Ctrl or Meta, so that it isn't a character key shortcut under WCAG 2.1.4. If it is <see langword="null"/> or not valid,
    /// it is ignored and the previous shortcut stays in place. Defaults to Alt+X (Option+X on macOS).
    /// </summary>
    [Parameter] public CentreShortcut CentreShortcut { get; set; } = GlobalValues.Centre_Default_Shortcut_Model;


    [Inject] private INotificationService NotificationService { get; set; } = default!;
    private List<NotificationItem> _notificationItems = [];
    private bool _disposed = false;

    private string _headingText         = GlobalValues.Notification_Centre_Heading_Text;
    private string _removeAllText       = GlobalValues.Notification_Centre_Remove_All_Button_Text;
    private string _removedAllText      = GlobalValues.Notification_Centre_Removed_All_Text;
    private string _removeAriaLabel     = GlobalValues.Notification_Item_Remove_Button_AccName_Text;
    private string _removeButtonText    = GlobalValues.Notification_Item_Remove_Button_Text;
    private string _removedText         = GlobalValues.Notification_Item_Removed_Text;
    private string _closeText           = GlobalValues.Notification_Centre_Close_Button_Text;
    private string _noNotificationsText = GlobalValues.Notification_Centre_No_Notifications_Text;
    private string _closeButtonID       = Guid.NewGuid().ToString();
    private bool _removeAllCalled = false;

    private CentreShortcut _centreShortcut = GlobalValues.Centre_Default_Shortcut_Model;
    private CentreShortcut _lastShortcut   = GlobalValues.Centre_Default_Shortcut_Model;

    /// <summary>
    /// Replaces blank text parameters with their defaults, trims the others, and accepts the keyboard shortcut if it is valid.
    /// </summary>
    protected override void OnParametersSet()
    {
        _headingText         = String.IsNullOrWhiteSpace(HeadingText)           ? GlobalValues.Notification_Centre_Heading_Text             : HeadingText.Trim();
        _removeAllText       = String.IsNullOrWhiteSpace(RemoveAllButtonText)   ? GlobalValues.Notification_Centre_Remove_All_Button_Text   : RemoveAllButtonText.Trim();
        _removedAllText      = String.IsNullOrWhiteSpace(RemovedAllText)        ? GlobalValues.Notification_Centre_Removed_All_Text         : RemovedAllText.Trim();
        _removeAriaLabel     = String.IsNullOrWhiteSpace(RemoveButtonAriaLabel) ? GlobalValues.Notification_Item_Remove_Button_AccName_Text : RemoveButtonAriaLabel.Trim();
        _removeButtonText    = String.IsNullOrWhiteSpace(RemoveButtonText)      ? GlobalValues.Notification_Item_Remove_Button_Text         : RemoveButtonText.Trim();
        _removedText         = String.IsNullOrWhiteSpace(RemovedText)           ? GlobalValues.Notification_Item_Removed_Text               : RemovedText.Trim();
        _closeText           = String.IsNullOrWhiteSpace(CloseButtonText)       ? GlobalValues.Notification_Centre_Close_Button_Text        : CloseButtonText.Trim();
        _noNotificationsText = String.IsNullOrWhiteSpace(NoNotificationsText)   ? GlobalValues.Notification_Centre_No_Notifications_Text    : NoNotificationsText.Trim();

        if (CentreShortcut is not null && CentreShortcut.IsValid()) _centreShortcut = CentreShortcut;

        if (false == _removeAriaLabel.Contains(_removeButtonText, StringComparison.InvariantCultureIgnoreCase) && false == RemoveButtonIconOnly) throw new ArgumentException(GlobalValues.Notification_Label_In_Name_Exception_Message, nameof(RemoveButtonAriaLabel));
    }
    /// <summary>
    /// On first render, subscribes to changes in the notifications and registers the service and the keyboard shortcut with
    /// JavaScript. After that, the shortcut is only sent again when it has changed.
    /// </summary>
    /// <param name="firstRender"><see langword="true"/> the first time the component is rendered; otherwise <see langword="false"/>.</param>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var service = ((NotificationService)NotificationService);

        if (true == firstRender)
        {
            service.OnNotificationsChanged += NotificationCentre_OnNotificationsChanged;
            
            await service.RegisterService();
            await service.RegisterCentreShortcut(_centreShortcut);

            _lastShortcut = _centreShortcut;
        }


        if (_centreShortcut != _lastShortcut)
        {
            _lastShortcut = _centreShortcut;
            await service.SetCentreShortcut(_centreShortcut);
        }
    }

    /// <summary>
    /// Replaces the notifications that are listed, then moves focus to the notification named by <paramref name="focusID"/>, or to
    /// the dialog itself when none are left.
    /// </summary>
    /// <param name="notificationItems">The notifications that have not been removed.</param>
    /// <param name="focusID">The ID of the notification that should receive focus, or <see langword="null"/> to leave focus where it is.</param>
    private async void NotificationCentre_OnNotificationsChanged(NotificationItem[] notificationItems, string? focusID = null)
    {
        _notificationItems.Clear();
        _notificationItems = notificationItems.ToList();

        if (focusID is not null) await ((NotificationService)NotificationService).SetFocus(focusID);

        if (_notificationItems.Count == 0)  await ((NotificationService)NotificationService).SetFocus(GlobalValues.Notification_Centre_Dialog_ID);

        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Announces that every notification has been removed and then removes them. Ignored while a previous call is still running.
    /// </summary>
    private async Task RemoveNotifications()
    {
        if (true == _removeAllCalled) return;
        
        _removeAllCalled = true;

        await ((NotificationService)NotificationService).RemoveNotificationsAndAnnounce(_removedAllText);
        
        _removeAllCalled = false;
    }

    /// <summary>
    /// Closes the notification centre.
    /// </summary>
    private async Task CloseCentre()

        => await NotificationService.CloseNotificationCentre();

    /// <summary>
    /// Stops listening for changes to the notifications. Any exception is ignored.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (true == _disposed) return;

        try
        {
            ((NotificationService)NotificationService).OnNotificationsChanged -= NotificationCentre_OnNotificationsChanged;
            _disposed = true;
        }
        catch { }
    }
}
