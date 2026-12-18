namespace BlazorRamp.DocSite.Common.Constants;

public class NotificationsSnippets
{
    public const string Add_Notifications_Style_Sheet = """
        <head>
            <link rel="stylesheet" href="_content/BlazorRamp.Core/assets/css/core.min.css" />
            <link rel="stylesheet" href="_content/BlazorRamp.Notifications/assets/css/notifications.min.css" />
        </head>
        """;


    public const string Placement_On_Router_Page = """
        <NotificationCentre CentreShortcut="@(new(Key: "x", Alt: true))" CloseButtonText="Close" HeadingText="Notifications" 
                            NoNotificationsText="No notifications" RemoveAllButtonText="Remove all" RemovedAllText="All notifications removed" 
                            RemovedText="Notification removed" RemoveButtonAriaLabel="Remove {title}" RemoveButtonText="Remove"
                            RemoveButtonIconOnly="false" />

         <Router AppAssembly="@typeof(App).Assembly" . . .

        """;


    public const string Notification_Trigger_Example = """
        <NotificationTrigger TextPosition="NotificationTriggerTextPosition.BlockEnd" 
                     TriggerText="Notifications"
                     AriaLabelText="Notifications {count}" 
                     HasPopupText="Opens dialog" 
                     style="border-radius:var(--br-unit-radius-4);padding-block:6px;padding-block-end:8px;" />
        """;

    public const string Notification_Trigger_Default_Settings = """
        <NotificationTrigger TextPosition="NotificationTriggerTextPosition.InlineEnd" 
                     TriggerText="Notifications"
                     AriaLabelText="Notifications {count}" 
                     HasPopupText="Opens dialog" />
        """;



    public const string Add_Notification_Example = """
        await NotificationService.AddNotificationItem(
            new NotificationItem
            {
                ID = serverNotification.Id,              // use your server's id so the same notification is never added twice
                Title = serverNotification.Title,
                Message = serverNotification.Message,
                ActionText = "View order",
                ActionUrl = $"/orders/{serverNotification.OrderId}"
            },
            $"New notification: {serverNotification.Title}");
        """;

    public const string Initialise_Session_Example = """
        [Inject] INotificationService NotificationService { get; set; } = default!;
        [Inject] IMyNotificationApi Api { get; set; } = default!;        // your own service that talks to your server

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            var userKey = GetUserKey();                                  // for example a hash of the user's id
            NotificationItem[] notifications = await Api.GetUnremovedNotificationsAsync();

            await NotificationService.InitialiseSession(userKey, notifications);
        }
        """;

    public const string Sync_Removed_Example = """
        private async Task SyncRemovedNotificationsAsync()
        {
            var removed = await NotificationService.GetNotifications(NotificationFilter.Deleted);

            if (removed.Length == 0) return;

            var ids = removed.Select(notification => notification.ID).ToArray();

            await Api.MarkNotificationsRemovedAsync(ids);                // your server call
            await NotificationService.PurgeRemovedNotifications(ids);    // only after the server has confirmed
        }
        """;

    public const string Log_Out_Example = """
        private async Task LogOutAsync()
        {
            await SyncRemovedNotificationsAsync();                       // send any last removals to your server
            await NotificationService.ClearSession();

            // ...then sign the user out
        }
        """;


    public const string Add_Notifications_Usage_Page_Code = """
        @code{
            [Inject] INotificationService NotificationService { get; set; } = default!;

            private async Task AddNotificationWithLink()
            {
                StaticData.NotificationMessageCounter++;

                var notificationItem = new NotificationItem
                {
                    Title = $"Example  {StaticData.NotificationMessageCounter} notification with link and a focus id.",
                    Message = "Added from the Notifications usage page with an id of a target to set focus on Use the keyboard to 
                               activate the link as the target uses focus-visible to show a focus indicator.", 
                    ActionText = "View the notification accessibility device testing",
                    ActionUrl = "/components/notifications/accessibility",
                    ActionFocusID = "device-testing"

                };

                await NotificationService.AddNotificationItem(notificationItem, $"New notification: {notificationItem.Title}");
            }
            private async Task AddNotificationNoLink()
            {
                StaticData.NotificationMessageCounter++;

                var notificationItem = new NotificationItem
                {
                    Title = $"Example  {StaticData.NotificationMessageCounter} notification without any actionable link.",
                    Message = "Added from the Notifications usage page.",
                    ActionText = "View the notification accessibility page"

                };

                await NotificationService.AddNotificationItem(notificationItem, $"New notification: {notificationItem.Title}");
            }
        }
        """;


}
