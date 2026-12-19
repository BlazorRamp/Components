using AngleSharp.Dom;
using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using BlazorRamp.Notifications.Common.Models;
using Bunit;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.AspNetCore.Components.Web;
using NotificationComponent = BlazorRamp.Notifications.Components.Notification;

namespace BlazorRamp.Notifications.Tests.Unit.Components;

public class Notification_Tests
{

    public static NotificationItem _notification = new NotificationItem 
                                             { ActionFocusID="123", ActionText="View the full messagec", ActionUrl="/message", CategoryID=1, Title="Todo Task",
                                               DisplayTime = "Now" , ID = "123", IsDeleted=false, Message="You have recieved a new task, go look at the details"
                                            };

    public static (IRenderedComponent<NotificationComponent> Component, BunitJSModuleInterop ModuleInterop) CreateNotificationWithModule(BunitContext context,Action<ComponentParameterCollectionBuilder<NotificationComponent>>? parameters = null)
    {
        context.Services.AddBlazorRampCore();
        context.Services.AddBlazorRampNotificationsService();

        // Following the action link closes the centre and may move focus, so fake the module and those two functions.
        var moduleInterop = context.JSInterop.SetupModule(GlobalValues.JS_Module_File_Path);

        moduleInterop.SetupVoid(GlobalValues.JS_Close_Notification_Centre, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Set_Focus_Func, _ => true).SetVoidResult();

        var component = context.Render<NotificationComponent>(
            builder =>
            {
                parameters?.Invoke(builder);
            });

        return (component, moduleInterop);
    }

    public static IRenderedComponent<NotificationComponent> CreateNotification(BunitContext context,Action<ComponentParameterCollectionBuilder<NotificationComponent>>? parameters = null)
        
        => CreateNotificationWithModule(context, parameters).Component;


    public class Parameters
    {
        [Fact]
        public async Task Remove_button_should_use_the_remove_icon_instead_of_visible_text()
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification));

            var removeSpan = notification.Find("button > span");

            using (new AssertionScope())
            {
                removeSpan.GetAttribute("aria-hidden").Should().Be("true");
                removeSpan.ClassName.Should().Be(GlobalValues.Notification_Item_Remove_Icon_Class);
            }

        }

        [Fact]
        public async Task Should_be_able_to_set_the_remove_text_for_the_remove_buttons_aria_label()
        {
            await using var context = new BunitContext();

            var removeText = "Remove {title}";

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification)
                                                                 .Add(x => x.RemoveButtonAriaLabel, removeText));
     
            var removeButton = notification.Find("button");

            removeButton.GetAttribute("aria-label").Should().Be(removeText.Replace("{title}", _notification.Title));
        }


        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Remove_text_for_aria_Label_should_use_a_default_if_null_empty_or_whitespace(string? removeText)
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification).Add(x => x.RemoveButtonAriaLabel, removeText));

            var removeButton = notification.Find("button");
            
            removeButton.GetAttribute("aria-label").Should().Be(GlobalValues.Notification_Item_Remove_Button_AccName_Text.Replace("{title}",_notification.Title));

        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Remove_button_should_have_no_text_when_its_icon_only(bool iconOnly)
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification).Add(x => x.RemoveButtonIconOnly, iconOnly));
            var spans = notification.FindAll("button > span");

            using(new AssertionScope())
            {
                if (true == iconOnly)
                {
                    spans.Count.Should().Be(1);
                    return;
                }
                spans.Count().Should().Be(2);
                spans[1].TextContent.Should().Be(GlobalValues.Notification_Item_Remove_Button_Text);
            }
        }

        [Fact]
        public async Task Should_be_able_to_set_the_removed_text_used_for_announcments()
        {
            await using var context = new BunitContext();

            var removedText = "Some notification removed";

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification).Add(x => x.RemovedText, removedText));

            notification.Instance.RemovedText.Should().Be(removedText);
        }


        [Fact]
        public async Task Should_have_a_link_if_both_the_action_text_and_url_were_entered()
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification));

            var link = notification.Find("a");

            using (new AssertionScope())
            {
                link.TextContent.Should().Be(_notification.ActionText);
                link.GetAttribute("href").Should().Be(_notification.ActionUrl);
            }

        }

        [Theory]
        [InlineData("Action text", " ")]
        [InlineData("Action text", "")]
        [InlineData("Action text", null)]
        [InlineData(" ", "/url")]
        [InlineData("", "/url")]
        [InlineData(null, "/url")]
        public async Task Should_not_display_a_link_if_the_link_text_or_url_were_null_empty_or_whitespace(string? actionText, string? actionUrl)
        {
            await using var context = new BunitContext();

            var notificationItem = _notification with { ActionUrl = actionUrl, ActionText =actionText};

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, notificationItem));

            var links = notification.FindAll("a");

            links.Count().Should().Be(0);

        }

        [Fact]
        public async Task Should_display_title_from_the_notifictions_item()
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification));

            notification.Find($".{GlobalValues.Notification_Item_Title_Class}").TextContent.Should().Be(_notification.Title);

        }
        [Fact]
        public async Task Should_display_time_from_the_notifictions_item()
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification));

            notification.Find($".{GlobalValues.Notification_Item_Time_Class}").TextContent.Should().Be(_notification.DisplayTime);

        }

        [Fact]
        public async Task Should_display_the_message_from_the_notifictions_item()
        {
            await using var context = new BunitContext();

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification));

            notification.Find($".{GlobalValues.Notification_Item_Content_Class}").TextContent.Should().Be(_notification.Message);

        }



    }

    public class Removal
    {
        [Fact]
        public async Task Should_announce_the_removal_by_default()
        {
            await using var context = new BunitContext();

            var (notification, _) = CreateNotificationWithModule(context, p => p.Add(x => x.NotificationItem, _notification));

            notification.Instance.AnnounceRemovedText.Should().BeTrue();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Should_only_announce_the_removal_when_announce_removed_text_is_true(bool announceRemovedText)
        {
            await using var context = new BunitContext();

            var (notification, moduleInterop) = CreateNotificationWithModule(context, p => p.Add(x => x.NotificationItem, _notification)
                                                                                           .Add(x => x.AnnounceRemovedText, announceRemovedText));

            var liveRegionModule = context.JSInterop.SetupModule("./_content/BlazorRamp.Core/assets/js/core-live-region.js");
            liveRegionModule.Mode = JSRuntimeMode.Loose;

            moduleInterop.SetupVoid(GlobalValues.JS_Remove_Notification_Func, _ => true).SetVoidResult();

            await notification.Find("button").ClickAsync();

            var removeArguments = moduleInterop.VerifyInvoke(GlobalValues.JS_Remove_Notification_Func).Arguments;

            using (new AssertionScope())
            {
                removeArguments[0].Should().Be(_notification.ID);

                if (true == announceRemovedText)
                {
                    removeArguments.Should().ContainSingle();
                    liveRegionModule.Invocations.Should().ContainSingle();
                    return;
                }

                removeArguments.Should().Equal(_notification.ID, true);
                liveRegionModule.Invocations.Should().BeEmpty();
            }
        }
    }

    public class ActionLink
    {
        [Fact]
        public async Task Should_move_focus_to_the_action_focus_id_when_the_link_is_clicked()
        {
            await using var context = new BunitContext();

            var item = _notification with { ActionFocusID = "target-element" };

            var (notification, moduleInterop) = CreateNotificationWithModule(context, p => p.Add(x => x.NotificationItem, item));

            await notification.Find("a").ClickAsync();

            moduleInterop.VerifyInvoke(GlobalValues.JS_Set_Focus_Func).Arguments[0].Should().Be("target-element");
        }


        [Theory]
        [InlineData(true, false, false)]
        [InlineData(false, true, false)]
        [InlineData(false, false, true)]
        public async Task Should_leave_the_centre_open_and_focus_alone_when_ctrl_meta_or_shift_is_held(bool ctrlKey, bool metaKey, bool shiftKey)
        {
            await using var context = new BunitContext();

            var (notification, moduleInterop) = CreateNotificationWithModule(context, p => p.Add(x => x.NotificationItem, _notification));

            // Holding one of these opens the link in a new tab or window, so the centre must stay where it is.
            await notification.Find("a").ClickAsync(new MouseEventArgs { CtrlKey = ctrlKey, MetaKey = metaKey, ShiftKey = shiftKey });

            using (new AssertionScope())
            {
                moduleInterop.VerifyNotInvoke(GlobalValues.JS_Close_Notification_Centre);
                moduleInterop.VerifyNotInvoke(GlobalValues.JS_Set_Focus_Func);
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Should_not_move_focus_when_there_is_no_action_focus_id(string? actionFocusID)
        {
            await using var context = new BunitContext();

            var item = _notification with { ActionFocusID = actionFocusID };

            var (notification, moduleInterop) = CreateNotificationWithModule(context, p => p.Add(x => x.NotificationItem, item));

            await notification.Find("a").ClickAsync();

            moduleInterop.VerifyNotInvoke(GlobalValues.JS_Set_Focus_Func);
        }

        [Fact]
        public async Task Should_give_the_time_element_a_valid_datetime_attribute()
        {
            await using var context = new BunitContext();

            var item = _notification with { CreatedAt = new DateTimeOffset(2026, 12, 14, 10, 23, 45, 678, TimeSpan.FromHours(1)) };

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, item));

            // 10:23:45 at +01:00 is 09:23:45 UTC.
            notification.Find("time").GetAttribute("datetime").Should().Be("2026-12-14T09:23:45Z");
        }
    }

}
