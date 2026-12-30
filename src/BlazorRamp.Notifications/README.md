# Blazor Ramp - Notifications

The Blazor Ramp project aims to provide a suite of modular, accessibility-first Blazor components. 

Notifications is an accessibility-focused notification component a notification trigger and notification centre to keep users informed of important messages and updates. 
It supports individual and bulk notifications, actionable links, dismissal, optional session persistence, screen reader announcements, and a configurable keyboard shortcut 
for quick access to the notification centre, with careful attention to keyboard interaction, focus management and an inclusive user experience.

## Requirements
It is a requirement that the Blazor Ramp Core script, Live Region Service, and associated Announcement History component are added alongside this component’s specific 
requirements, as outlined below.

**Note**: Every package includes a reference to the Blazor Ramp Core project (where the aforementioned items reside) so there is no need to install 
this package separately (but it can be if you only require the Live Regions Service and Announcement History component).

**The full documentation is available at:** https://docs.blazorramp.uk 

## Installation


1. Add the BlazorRamp.Notifications nuget package to your project using the Nuget Package Manager or the dotnet CLI.

```c#
dotnet add package BlazorRamp.Notifications
```
2. Add the following Core and Notifications stylesheet references to the `<head>` section of your application:
- Blazor Web App / Blazor Server → App.razor
- Blazor WebAssembly → wwwroot/index.html
```html
<head>
	<link rel="stylesheet" href="_content/BlazorRamp.Core/assets/css/core.min.css" />
	<link rel="stylesheet" href="_content/BlazorRamp.Notifications/assets/css/notifications.min.css" />
</head>
```
 
3. Add the following Blazor Ramp Core live region script after Blazors script, as follows: 
- Blazor Web App / Blazor Server → App.razor
- Blazor WebAssembly → wwwroot/index.html

```html
<script src="_framework/blazor.web.js"></script>
<script type="module" src="_content/BlazorRamp.Core/assets/js/core-live-region.js"></script>
```
4. Register BlazorRamp services in the Program.cs file (Both server and client if using Server and WebAssembly interactive rendermode)

Add the following lines to the service registration section, for both the Core services and the Notifications service:

```
using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Extensions;

builder.Services.AddBlazorRampCore();
builder.Services.AddBlazorRampNotificationsService();
```

5. Add both the `<AnnouncementHistory />` and the `<NotificationCentre />`component with your preferred parameter values above the Router component contained in either:
- Blazor Web App / Blazor Server → Routes.razor
- Blazor WebAssembly → App.razor
 
 **Note:** If you are using Global InteractiveServer or Global InteractiveWebAssembly then no `@rendermode` will need assigning to
 the `<NotificationCentre />` component. 
 
 If you are using per page with interactiveAuto (so you have both InteractiveServer and InteractiveWebAssembly) then you will need to 
 add `@rendermode="InteractiveAuto"` to the NotificationCentre Component. 
 **Note:** this is not needed for the the `<AnnouncementHistory />` component.

 The following shows an example of the NotificationCentre component with all of its parameters completed, using the same values as any defaults.

 ```html
<AnnouncementHistory RefreshText="Refresh" ClearCloseText="Clear & Close" CloseText="Close" NoDataText="No announcements" 
Title="Recent Announcements" TriggerVisible="true" TriggerText="Alerts" />

<NotificationCentre CentreShortcut="@(new(Key: "x", Alt: true))" CloseButtonText="Close" HeadingText="Notifications" 
                    NoNotificationsText="No notifications" RemoveAllButtonText="Remove all" RemovedAllText="All notifications removed" 
                    RemovedText="Notification removed" AnnounceRemovedText="true" RemoveButtonAriaLabel="Remove {title}" 
                    RemoveButtonText="Remove"
                    RemoveButtonIconOnly="false" />

<Router AppAssembly . . .
```
6. Add the `<NotificationTrigger />` component to a suitable location with your preferred parameter values. You can place more than one instance of this component in any location of your choosing, but more than
likely you will just have one that is always visible.

**Note:** If your application uses global interactivity (not per page/component), no render mode is needed, because the components inherit the application's render mode.

If your application uses per page/component interactivity, add a render mode to the NotificationTrigger that is placed in a layout, for example @rendermode="InteractiveAuto". 
A component placed inside a page that already has a render mode inherits it, so don't set one.

The following is an example of the NotificationTrigger using the same values as its defaults which places visible text after the bell icon.
Regardless of whether the visible text is shown or not (`NotificationTriggerTextPosition.None`) the accessible name is the `AriaLabelText`, the `{count}` token
gets replaced with the count of notifications. 

**Note:** to satisfy WCAG 2.5.3 Label In Name, ensure that the visible text, is part of that used in the `AriaLabelText` parameter value. 

```html
    <NotificationTrigger TextPosition="NotificationTriggerTextPosition.InlineEnd" 
                         TriggerText="Notifications"
                         AriaLabelText="Notifications {count}" 
                         HasPopupText="Opens dialog" />
```

## Using the Notifications Service and Components

A typical usage would be that of notifying the user that some thing has occurred such as a new task being assigned to them and/or the completion of some long running process.
Both notification messages may have links to the item concerned but neither are critical requiring immediate attention. Notifications in this context are, just that simple 
notifications that the user can view in their own time and as such should not be use for critical or immediate intervention. For these types of alerts you would show an 
Alerts Dialog or Confirmation Dialog etc.


As an example you may have provided a service where by the user can be notified of a report being produced. You could then use the Notification service to send a message for the user to view in the Notification Centre.

```html
@inject INotificationService NotificationService

@code {
    private async Task ReportReady()
    {
        var notification = new NotificationItem
        {
            Title = "Report ready",
            Message = "Your monthly report has finished.",
            ActionText = "View report",
            ActionUrl = "/reports/monthly"
        };

        await NotificationService.AddNotificationItem(notification, "New notification: Report ready");
    }
}
```
When a notification is added:
 
- The counter on the `<NotificationTrigger />` goes up and its bell rings (unless the user has asked for reduced motion).
- Screen reader users hear the announcement text you supplied, without their focus being moved. Keep it short.
- The notification waits in the centre until it is removed, so nothing disappears before the user has had a chance to read it.

**What you and your users can do from there**
 
- **Open the centre** from the trigger, or with `Alt + X` (`Option + X` on macOS).
- **Read each notification:** its title, how long ago it was created, its message and an optional link.
- **Follow a link.** The centre closes first. Set `ActionFocusID` to move focus to a particular element on the page the link goes to.
- **Remove one notification, or all of them,** from the centre. Removals are announced, and focus moves to a neighbouring notification so nobody loses their place.
- **Close the centre** with the Close button or `Escape`. Focus returns to where it was.
- **Add several notifications at once** with `AddNotificationItems`, which makes a single announcement however many were added.
- **Remove notifications from code,** silently, with `RemoveNotification(id)` or `RemoveNotifications()`, for example once the user has done what a notification was about.
- **Read the notifications back** with `GetNotifications` and `GetActiveNotificationCount`, or react to changes with the `OnNotificationsChanged` event.
- **Open or close the centre from code** with `ShowNotificationCentre` and `CloseNotificationCentre`.
- **Keep notifications across a page refresh** by calling `InitialiseSession` with a key that identifies the user, and `ClearSession` when they log out.
- **Synchronise with your server.** Seed the store from your server with `InitialiseSession`, read the removed notifications with `GetNotifications(NotificationFilter.Deleted)`, send them to your server, and then discard them with `PurgeRemovedNotifications`.
- **Make it your own:** change any of the text (which also makes it easy to localise), change the keyboard shortcut, show text beside or below the trigger's icon, and restyle everything with CSS variables.
 
**Note:** Every method on the service uses JavaScript interop, so none of them can be called while the page is being prerendered. Use `OnAfterRenderAsync` or an event handler instead.
 
The full documentation, including typical workflows for sessions and server synchronisation, is available at https://docs.blazorramp.uk

## Using the Live Region Service (directly)

Inject the `ILiveRegionService` into your desired component or class and make the appropriate calls by passing the `ILiveRegionSerivce.MakeAnnouncement` method an announcement object.

```
@inject ILiveRegionService _liveRegionService

@code{

	private async Task MakeAnnouncement()
	{
		var announcement = new Announcement("The site is now using a dark coloured theme.", AnnouncementType.Info, "Dark Theme Switch", LiveRegionType.Polite);
		await _liveRegionService.MakeAnnouncement(announcement);
	}
}

```
**Note:** Where possible make announcements using `LiveRegionType.Polite` and keep your messages brief and to the point. Long verbose messages are annoying and just slow the user down. 

The announcement object has the following constructor parameters:

- **Message** - a string value containing the message to be announced.
- **AnnouncementType** - an enumerated type describing the type category of announcement (for future use) the default is `AnnoucementType.Info`,
- **AnnouncementTrigger** - an optional string value with the user friendly display name of the element that triggered the announcement such as 'Save Button'
- **LiveRegionType** - the urgency of the announcement. Polite announcements wait for the screen reader to finish current speech before announcing where as assertive announcements 
interrupt the screen reader immediately. Polite and Assertive are also used to indicate Normal and High for the priority used in the newer `AriaAnnounce` method that uses `ariaNotify`


**Full documentation available at:** https://docs.blazorramp.uk 

**Screen Reader Browser Combination Tests:** 
- On Windows 11 - JAWS, NVDA and Narrator each paired with Chrome, Edge and Firefox.
- On macOS VoiceOver was paired with Safari
- On iPhone, VoiceOver was paired with Safari
- On Android, TalkBack was paired with Chrome

Windows 11 Voice access control is also used in testing.

**Note:** Currently, at the time of release, there is a known Chromium/TalkBack bug which causes TalkBack to announce `<dialog />` element content in triplicate. My testing also suggests
its caching content and as such in the case of the NotificationCentre messages, when deleting a single message in a list of many, the list is re-read but with the deleted message still present 
in the items announced. This behaviour is specific to Talkback when paired with Chromium/Edge and does not occur when TalkBack is paired with Firefox nor does it occur with any other 
screen reader pairing I tested with.

In this instance given the need for the top layer and the bugs that had to filed against JAWS, Narrator and NVDA regarding the use of the `popover API` there was/is no workaround.
I will update the documentation site when the bug has been resolved by the Chromium team.
