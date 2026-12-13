# Blazor Ramp - Notifications

The Blazor Ramp project aims to provide a suite of modular, accessibility-first Blazor components. 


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

 The following shows an example of the NotificationCentre component with all of its paramaters completed, using the same values as any defaults.

 ```html
<AnnouncementHistory RefreshText="Refresh" ClearCloseText="Clear & Close" CloseText="Close" NoDataText="No announcements" 
Title="Recent Announcements" TriggerVisible="true" TriggerText="Alerts" />

<NotificationCentre CentreShortcut="@(new(Key: "x", Alt: true))" CloseButtonText="Close" HeadingText="Notifications" 
                    NoNotificationsText="No notifications" RemoveAllButtonText="Remove all" RemovedAllText="All notifications removed" 
                    RemovedText="Notification removed" RemoveButtonAriaLabel="Remove {title}" RemoveButtonText="Remove"
                    RemoveButtonIconOnly="false" />

<Router AppAssembly . . .
```
6. Add the `<NotificationTrigger />` component to a suitable location with your preferred paramter values. You can place more than one intance of this component in any location of your chosing, but more than
likely you will just have one that is always visible.

**Note:** If your application uses global interactivity (not per page/component), no render mode is needed, because the components inherit the application's render mode.

If your application uses per page/component interactivity, add a render mode to the NotificationTrigger that is placed in a layout, for example @rendermode="InteractiveAuto". 
A component placed inside a page that already has a render mode inherits it, so don't set one.

The following is an example of the NotificationTrigger using the same values as its defaults:

```html
<NotificationCentre CentreShortcut="@(new(Key: "x", Alt: true))" CloseButtonText="Close" HeadingText="Notifications" 
                    NoNotificationsText="No notifications" RemoveAllButtonText="Remove all" RemovedAllText="All notifications removed" 
                    RemovedText="Notification removed" RemoveButtonAriaLabel="Remove {title}" RemoveButtonText="Remove"
                    RemoveButtonIconOnly="false" />
```


## Using 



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
interrupt the screen reader immediately. 

**Full documentation available at:** https://docs.blazorramp.uk 

**Screen Reader Browser Combination Tests:** 
- On Windows 11 - JAWS, NVDA and Narrator each paired with Chrome, Edge and Firefox.
- On macOS (Sequoia) VoiceOver was paired with Safari
- On Android, TalkBack was paired with Chrome

**Note:** Unlike the other components no testing has yet been performed using VoiceOver on iPhone.

The testing matrix also includes Windows Voice access.
