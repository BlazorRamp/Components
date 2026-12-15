using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorRamp.Notifications.Components;

/// <summary>
/// A button that opens the <see cref="NotificationCentre"/> and shows how many notifications the user has not removed. The page
/// must also contain a <see cref="NotificationCentre"/>, and both must use an interactive render mode.
/// </summary>
/// <remarks>
/// The count is drawn as a badge that is hidden from assistive technology. Screen reader users get it from the button's
/// accessible name instead, and the hint in <see cref="HasPopupText"/> tells them the button opens a dialog.
/// </remarks>
public partial class NotificationTrigger: IDisposable
{
    /// <summary>
    /// Gets or sets the visible text shown with the icon. It is only shown when <see cref="TextPosition"/> is not
    /// <see cref="NotificationTriggerTextPosition.InlineEnd"/>. If it is <see langword="null"/>, empty or whitespace, the default
    /// text is used.
    /// </summary>
    /// <remarks>
    /// The visible text is hidden from assistive technology, because the button's accessible name comes from
    /// <see cref="AriaLabelText"/>. Keep that name containing this text, so that voice control users can say what they see
    /// (WCAG 2.5.3).
    /// </remarks>
    [Parameter] public string TriggerText { get; set; } = GlobalValues.Notification_Trigger_Text;

    /// <summary>
    /// Gets or sets the accessible name of the button. <c>{count}</c> is replaced with the number of notifications. If it is
    /// <see langword="null"/>, empty or whitespace, the default text is used.
    /// In order to satisfy WCAG 2.5.3 Label in Name, this value must contain the <see cref="TriggerText"/> value when the text is visible.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the label does not contain the visible text, ignored when icon-only.</exception>
    [Parameter] public string AriaLabelText { get; set; } = GlobalValues.Notification_Trigger_Aria_Label_Text;
 
    /// <summary>
    /// Gets or sets the hint read after the button's name to tell screen reader users that it opens a dialog. If it is
    /// <see langword="null"/>, empty or whitespace, the default text is used.
    /// This was added due to a Narrator bug with the aria-haspopup="dialog" attribute
    /// </summary>
    [Parameter] public string HasPopupText { get; set; } = GlobalValues.Notification_Trigger_Popup_Text;

    /// <summary>
    /// Gets or sets where the visible text is shown in relation to the icon. Defaults to
    /// <see cref="NotificationTriggerTextPosition.InlineEnd"/>, which shows the text to the right of the icon in LTR.
    /// </summary>
    [Parameter] public NotificationTriggerTextPosition TextPosition { get; set; } = NotificationTriggerTextPosition.InlineEnd;

    /// <summary>
    /// Gets or sets additional attributes that will be applied to the component.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)] public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Inject] private INotificationService NotificationService { get; set; } = default!;

    private bool _disposed = false;
    private int  _notificationCount = 0;

    private string _ariaLabelTemplateText = GlobalValues.Notification_Trigger_Aria_Label_Text;
    private string _ariaLabelText        = GlobalValues.Notification_Trigger_Text;
    private string _ariaDescribedText    = GlobalValues.Notification_Trigger_Popup_Text;
    private string _triggerText          = GlobalValues.Notification_Trigger_Text;

    private string _describedByID = Guid.NewGuid().ToString();

    /// <summary>
    /// Replaces blank text parameters with their defaults, trims the others, and works out the accessible name from the current count.
    /// </summary>
    protected override void OnParametersSet()
    {
        _ariaLabelTemplateText  = String.IsNullOrWhiteSpace(AriaLabelText) ? GlobalValues.Notification_Trigger_Aria_Label_Text : AriaLabelText.Trim();
        _ariaLabelText          = _ariaLabelTemplateText.Replace("{count}", _notificationCount.ToString());
        _ariaDescribedText      = String.IsNullOrWhiteSpace(HasPopupText) ? GlobalValues.Notification_Trigger_Popup_Text : HasPopupText.Trim();
        _triggerText            = String.IsNullOrWhiteSpace(TriggerText) ? GlobalValues.Notification_Trigger_Text : TriggerText.Trim();


        if (false == _ariaLabelText.Contains(_triggerText, StringComparison.InvariantCultureIgnoreCase) && TextPosition != NotificationTriggerTextPosition.None) throw new ArgumentException(GlobalValues.Notification_Label_In_Name_Exception_Message, nameof(AriaLabelText));

    }

    /// <summary>
    /// On first render, subscribes to changes in the notifications and loads the current count, so that notifications restored
    /// after a page refresh are counted.
    /// </summary>
    /// <param name="firstRender"><see langword="true"/> the first time the component is rendered; otherwise <see langword="false"/>.</param>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (true == firstRender)
        {
            ((NotificationService)NotificationService).OnNotificationsChanged += NotificationCentre_OnNotificationsChanged;
            _notificationCount = await NotificationService.GetActiveNotificationCount();
            _ariaLabelText = _ariaLabelTemplateText.Replace("{count}", _notificationCount.ToString());
            await InvokeAsync(StateHasChanged);
        }
    }

    /// <summary>
    /// Updates the count and the accessible name when the notifications change.
    /// </summary>
    /// <param name="notificationItems">The notifications that have not been removed.</param>
    /// <param name="focusID">Not used by the trigger.</param>
    private async void NotificationCentre_OnNotificationsChanged(NotificationItem[] notificationItems, string? focusID = null)
    {
        _notificationCount = notificationItems.Count();
        _ariaLabelText = _ariaLabelTemplateText.Replace("{count}", _notificationCount.ToString());

        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Opens the notification centre.
    /// </summary>
    private async Task ShowNotificationCentre()

        => await ((NotificationService)NotificationService).ShowNotificationCentre();



    private string GetTriggerClasses(NotificationTriggerTextPosition textPosition)
    {
        var classes = GlobalValues.Notification_Trigger_Class;

        if (textPosition == NotificationTriggerTextPosition.InlineEnd)
        {
            classes += " " + GlobalValues.Notification_Trigger_Text_Inline_Modifier;
        }
        else if (textPosition == NotificationTriggerTextPosition.BlockEnd)
        {
            classes += " " + GlobalValues.Notification_Trigger_Text_Block_Modifier;
        }
           

        if (AdditionalAttributes?.TryGetValue("class", out var extra) == true && extra is string extraClasses && !String.IsNullOrWhiteSpace(extraClasses)) classes += " " + extraClasses.Trim();
 
        return classes;
    }



    /// <summary>
    /// Stops listening for changes to the notifications. Any exception is ignored.
    /// </summary>
    public void Dispose()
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
