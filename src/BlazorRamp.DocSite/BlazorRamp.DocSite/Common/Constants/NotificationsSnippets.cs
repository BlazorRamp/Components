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
}
