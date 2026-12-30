using BlazorRamp.Core.Common.Constants;
using BlazorRamp.Core.Common.Models;
using BlazorRamp.Core.Services;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Common.Utilities;
using Microsoft.JSInterop;

namespace BlazorRamp.Notifications.Services;

internal sealed class NotificationService : INotificationService, IAsyncDisposable
{
    private readonly DotNetObjectReference<NotificationService>? _serviceReference = null;
    private readonly IJSRuntime         _jsRuntime;
    private readonly ILiveRegionService _liveRegionService;
    private readonly SemaphoreSlim      _moduleLock =  new(1, 1);
    private readonly SemaphoreSlim       _registerLock = new(1, 1);
    private IJSObjectReference? _module;
    private bool _isDisposed   = false;
    private bool _isRegistered = false;
    private string _serviceID = Guid.NewGuid().ToString();

    private Action<NotificationItem[], string?>? _onNotificationsChanged;

    public event Action<NotificationItem[], string?> OnNotificationsChanged
    {
        add { _onNotificationsChanged += value; RegisterService().AwaitTask(_ => { }); }
        remove { _onNotificationsChanged -= value; }
    }

    public NotificationService(IJSRuntime jsRuntime, ILiveRegionService liveRegionService)
    {
        _serviceReference  = DotNetObjectReference.Create(this);
        _jsRuntime         = jsRuntime;
        _liveRegionService = liveRegionService;

    }

    private async Task<IJSObjectReference> GetModuleAsync()
    {
        await _moduleLock.WaitAsync();

        try
        {

            return _module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>("import", GlobalValues.JS_Module_File_Path);
        }
        finally
        {
            _moduleLock.Release();
        }


    }

    public async Task RegisterService()
    {
        var notificationModule = await GetModuleAsync();   // before the register lock, so the two locks never nest

        await _registerLock.WaitAsync();
        try
        {
            if (_isRegistered || _isDisposed) return;

            await notificationModule.InvokeVoidAsync(GlobalValues.JS_Register_Service_Func, _serviceID, _serviceReference, nameof(NotificationsChanged));

            _isRegistered = true;   // only after success, so a failure can retry
        }
        finally { _registerLock.Release(); }
    }


    public async Task<NotificationItem[]> GetNotifications(NotificationFilter filter = NotificationFilter.Active)
    {
        var module = await GetModuleAsync();
        return await module.InvokeAsync<NotificationItem[]>(GlobalValues.JS_Get_All_Notifications_Func, filter.ToString());
    }

    public async Task<int> GetActiveNotificationCount()
    {
        var module = await GetModuleAsync();
        return await module.InvokeAsync<int>(GlobalValues.JS_Get_Active_Notification_Count_Func);
    }



    public async Task AddNotificationItems(NotificationItem[] notificationItems, string announcementText = GlobalValues.Notification_Item_Bulk_New_Default_Text)
    {
        ArgumentNullException.ThrowIfNull(notificationItems);

        ValidationUtility.ValidateNotificationItems(notificationItems);

        var module = await GetModuleAsync();

        var itemsAdded = await module.InvokeAsync<bool>(GlobalValues.JS_Add_Notifications_Func, (object)notificationItems);

        announcementText = String.IsNullOrWhiteSpace(announcementText) ? GlobalValues.Notification_Item_Bulk_New_Default_Text : announcementText;

        if (true == itemsAdded) await _liveRegionService.MakeAnnouncement(new Announcement(announcementText, AnnouncementType.Info), true);
    }

    public async Task AddNotificationItem(NotificationItem notificationItem, string announcementText)
    {
        ValidationUtility.ValidateNotificationItem(notificationItem);

        var module = await GetModuleAsync();

        var itemAdded = await module.InvokeAsync<bool>(GlobalValues.JS_Add_Notification_Func, notificationItem);

        announcementText = String.IsNullOrWhiteSpace(announcementText) ? GlobalValues.Notification_Item_New_Default_Text : announcementText;

        if (true == itemAdded) await _liveRegionService.AriaAnnounce(new Announcement(announcementText, AnnouncementType.Info), true);
    }

    public async Task RemoveNotification(string notificationItemID)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Remove_Notification_Func, notificationItemID, false);
    }
    public async Task RemoveNotificationAndAnnounce(string notificationItemID, string removedAnnouncementText)
    {
        var module = await GetModuleAsync();

        removedAnnouncementText = String.IsNullOrWhiteSpace(removedAnnouncementText) ? GlobalValues.Notification_Item_Removed_Text : removedAnnouncementText.Trim();

        await _liveRegionService.AriaAnnounce(new Announcement(removedAnnouncementText, AnnouncementType.Info, "", LiveRegionType.Assertive), false);
        await Task.Delay(600);
        await module.InvokeVoidAsync(GlobalValues.JS_Remove_Notification_Func, notificationItemID);
    }
    public async Task RemoveNotificationAndFocus(string notificationItemID)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Remove_Notification_Func, notificationItemID, true);
    }
    public async Task RemoveNotifications()
    {
        var module = await GetModuleAsync();

        await module.InvokeVoidAsync(GlobalValues.JS_Remove_Notifications_Func);
    }
    public async Task RemoveNotificationsAndAnnounce(string removeAllAnnouncementText)
    {

        removeAllAnnouncementText = String.IsNullOrWhiteSpace(removeAllAnnouncementText) ? GlobalValues.Notification_Centre_Removed_All_Text : removeAllAnnouncementText.Trim();
        await RemoveNotifications();
        await Task.Delay(450);
        await _liveRegionService.AriaAnnounce(new Announcement(removeAllAnnouncementText, AnnouncementType.Info, "", LiveRegionType.Polite),false);
      
       
    }

    public async Task PurgeRemovedNotifications(string[] notificationItemIDs)
    {
        var module = await GetModuleAsync();

        // Cast to object so the array is passed as one argument, not expanded into one argument per ID.
        await module.InvokeVoidAsync(GlobalValues.JS_Purge_Removed_Notifications_Func, (object)notificationItemIDs);
    }

    public async Task CloseNotificationCentre()
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Close_Notification_Centre, GlobalValues.Notification_Centre_Dialog_ID);
    }

    public async Task ShowNotificationCentre()
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Show_Notification_Centre, GlobalValues.Notification_Centre_Dialog_ID);
    }

    public async Task SetFocus(string elementID)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Set_Focus_Func, elementID);
    }

    public async Task InitialiseSession(string userStoreKey = "", NotificationItem[]? notificationItems = null)
    {
        if (notificationItems is not null) ValidationUtility.ValidateNotificationItems(notificationItems);

        var module = await GetModuleAsync();

        await module.InvokeVoidAsync(GlobalValues.JS_Initialise_Notification_Store, userStoreKey, notificationItems);

    }
    public async Task ClearSession()
    {
        var module = await GetModuleAsync();

        await module.InvokeVoidAsync(GlobalValues.JS_Clear_Notification_Store);
    }

    [JSInvokable]
    public Task NotificationsChanged(NotificationItem[] notifications, string? focusID = null)
    {
        _onNotificationsChanged?.Invoke(notifications, focusID);

        return Task.CompletedTask;
    }

    public async Task RegisterCentreShortcut(CentreShortcut centreShortcut)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Register_Centre_Shortcut_Func, GlobalValues.Notification_Centre_Dialog_ID, centreShortcut);
    }
    public async Task SetCentreShortcut(CentreShortcut centreShortcut)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(GlobalValues.JS_Set_Centre_Shortcut_Func, centreShortcut);
    }

    public async ValueTask DisposeAsync()
    {
        if (_isDisposed) return;

        _isDisposed = true;

        try
        {
            if (_module is not null)
            {
                if (_isRegistered) await _module.InvokeVoidAsync(GlobalValues.JS_Unregister_Service_Func, _serviceID);

                await _module.DisposeAsync();
            }
        }
        catch (Exception exception) when (exception is JSDisconnectedException or InvalidOperationException)
        {
            // The circuit has already gone, or the module never loaded, so there is nothing to unregister.
        }
        finally
        {
            _serviceReference?.Dispose();
            _moduleLock.Dispose();
            _registerLock.Dispose();
        }
    }


}