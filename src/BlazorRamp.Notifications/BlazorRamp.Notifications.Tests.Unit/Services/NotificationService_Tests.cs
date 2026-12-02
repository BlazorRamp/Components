using AngleSharp.Dom;
using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Components;
using BlazorRamp.Notifications.Services;
using Bunit;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.Extensions.DependencyInjection;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace BlazorRamp.Notifications.Tests.Unit.Services;

public class NotificationService_Tests
{

    private static (NotificationService Service, BunitJSModuleInterop ModuleInterop) CreateNotificationService(BunitContext context)
    {
        context.Services.AddBlazorRampCore();
        context.Services.AddBlazorRampNotificationsService();

        // No component is rendered. The service imports the module the first time one of its methods needs it.
        var moduleInterop    = context.JSInterop.SetupModule(GlobalValues.JS_Module_File_Path);
        var liveRegionModule = context.JSInterop.SetupModule("./_content/BlazorRamp.Core/assets/js/core-live-region.js");
        
        liveRegionModule.Mode = JSRuntimeMode.Loose;

        var service = (NotificationService)context.Services.GetRequiredService<INotificationService>();

        return (service, moduleInterop);
    }


    [Fact]
    public async Task Should_ask_javascript_to_open_the_notification_centre_with_its_dialog_id()
    {
        await using var context = new BunitContext();

        var (service, moduleInterop) = CreateNotificationService(context);

        // Only this function is set up. JavaScript calls are strict, so the test throws if the service calls anything else.
        moduleInterop.SetupVoid(GlobalValues.JS_Show_Notification_Centre, _ => true).SetVoidResult();

        await service.ShowNotificationCentre();

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Show_Notification_Centre);

        invocation.Arguments.Should().ContainSingle().Which.Should().Be(GlobalValues.Notification_Centre_Dialog_ID);
    }

    [Fact]
    public async Task Should_ask_javascript_to_close_the_notification_centre_with_its_dialog_id()
    {
        await using var context = new BunitContext();

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Close_Notification_Centre, _ => true).SetVoidResult();

        await service.CloseNotificationCentre();

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Close_Notification_Centre);

        invocation.Arguments.Should().ContainSingle().Which.Should().Be(GlobalValues.Notification_Centre_Dialog_ID);
    }

    [Fact]
    public async Task Should_ask_Javascript_to_set_focus_using_the_elements_id()
    {
        await using var context = new BunitContext();

        var elementID = Guid.NewGuid().ToString();
        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Set_Focus_Func, _ => true).SetVoidResult();

        await service.SetFocus(elementID);

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Set_Focus_Func);

        invocation.Arguments.Should().ContainSingle().Which.Should().Be(elementID);

    }

    [Fact]
    public async Task Should_ask_javascript_to_remove_a_notification_by_id()
    {
        await using var context = new BunitContext();
        
        var notificationID = Guid.NewGuid().ToString();

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Remove_Notification_Func, _ => true).SetVoidResult();

        await service.RemoveNotification(notificationID, "Remove");

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Remove_Notification_Func);
        
        invocation.Arguments.Should().ContainSingle().Which.Should().Be(notificationID);

    }

    [Fact]
    public async Task Should_ask_javascript_to_remove_notifications()//mark as deleted
    {
        await using var context = new BunitContext();

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Remove_Notifications_Func, _ => true).SetVoidResult();

        await service.RemoveNotifications();

        moduleInterop.VerifyInvoke(GlobalValues.JS_Remove_Notifications_Func);

    }

    [Fact]
    public async Task Should_ask_javascript_to_purge_removed_notifications()
    {
        await using var context = new BunitContext();

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Purge_Removed_Notifications_Func, _ => true).SetVoidResult();

        await service.PurgeRemovedNotifications(["1", "2"]);

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Purge_Removed_Notifications_Func);

        invocation.Arguments.Should().ContainSingle().Which.Should().BeEquivalentTo(new[] { "1", "2" });
    }

    [Fact]
    public async Task Should_ask_javascript_to_initialise_the_session()
    {
        await using var context = new BunitContext();
        
        var notificationItem = new NotificationItem { ID = "1", Title = "Test" };
        var userStoreKey     = "userkey";

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Initialise_Notification_Store, _ => true).SetVoidResult();

        await service.InitialiseSession(userStoreKey, [notificationItem]);

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Initialise_Notification_Store);

        using(new AssertionScope())
        {
            invocation.Arguments[0].Should().Be(userStoreKey);
            invocation.Arguments[1].Should().BeEquivalentTo(new[] { notificationItem });
        }

    }
    [Fact]
    public async Task Should_ask_javascript_to_register_the_centre_short_cut_keys()
    {
        await using var context = new BunitContext();

        var centreShortcut = GlobalValues.Centre_Default_Shortcut_Model;

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Register_Centre_Shortcut_Func, _ => true).SetVoidResult();

        await service.RegisterCentreShortcut(centreShortcut);

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Register_Centre_Shortcut_Func);

        using(new AssertionScope())
        {
            invocation.Arguments[0].Should().Be(GlobalValues.Notification_Centre_Dialog_ID);
            invocation.Arguments[1].Should().Be(centreShortcut);
        }
       
    }

    [Fact]
    public async Task Should_ask_javascript_to_add_a_notification_item()
    {
        await using var context = new BunitContext();

        var notificationItem = new NotificationItem { ID = "1", Title = "Test" };

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.Setup<bool>(GlobalValues.JS_Add_Notification_Func, _ => true).SetResult(true);

        await service.AddNotificationItem(notificationItem, "Item Added");

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Add_Notification_Func);

        invocation.Arguments[0].Should().Be(notificationItem);
    }

    [Fact]
    public async Task Should_ask_javascript_to_add_a_notification_items()
    {
        await using var context = new BunitContext();

        var notificationItem = new NotificationItem { ID = "1", Title = "Test" };

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.Setup<bool>(GlobalValues.JS_Add_Notifications_Func, _ => true).SetResult(true);

        await service.AddNotificationItems([notificationItem], "Items Added");

        var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Add_Notifications_Func);

        invocation.Arguments[0].Should().BeEquivalentTo(new NotificationItem[] { notificationItem });
    }

    [Fact]
    public async Task Should_ask_javascript_to_clear_the_session()
    {
        await using var context = new BunitContext();

        var (service, moduleInterop) = CreateNotificationService(context);

        moduleInterop.SetupVoid(GlobalValues.JS_Clear_Notification_Store, _ => true).SetVoidResult();

        await service.ClearSession();
        
        moduleInterop.VerifyInvoke(GlobalValues.JS_Clear_Notification_Store);
    }

}