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
                     HasPopupText="Opens Dialog" style="border-radius:var(--br-unit-radius-4);padding-block:6px;padding-block-end:8px;" />
        """;

    public const string Notification_Trigger_Default_Settings = """
        <NotificationTrigger TextPosition="NotificationTriggerTextPosition.InlineEnd" 
                     TriggerText="Notifications"
                     AriaLabelText="Notifications {count}" 
                     HasPopupText="Opens Dialog" />
        """;
}
