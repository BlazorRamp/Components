using AngleSharp.Dom;
using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using BlazorRamp.Notifications.Common.Models;
using Bunit;
using FluentAssertions;
using FluentAssertions.Execution;
using NotificationComponent = BlazorRamp.Notifications.Components.Notification;

namespace BlazorRamp.Notifications.Tests.Unit.Components;

public class Notification_Tests
{

    public static NotificationItem _notification = new NotificationItem 
                                             { ActionFocusID="123", ActionText="View the full messagec", ActionUrl="/message", Category=NotificationType.Info, Title="Todo Task",
                                               DisplayTime = "now" , ID = "123", IsDeleted=false, Message="You have recieved a new task, go look at the details"
                                            };

    public static IRenderedComponent<NotificationComponent> CreateNotification(BunitContext context, Action<ComponentParameterCollectionBuilder<NotificationComponent>>? parameters = null)
    {
        context.Services.AddBlazorRampCore();
        context.Services.AddBlazorRampNotificationsService();

        var component = context.Render<NotificationComponent>(
            builder =>
            {
                parameters?.Invoke(builder);
            });

        return component;
    }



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

            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification).Add(x => x.RemoveText,removeText));

            var removeButton = notification.Find("button");

            using(new AssertionScope())
            {
                removeButton.TextContent.Should().BeEmpty();
                removeButton.GetAttribute("aria-label").Should().Be(removeText.Replace("{title}",_notification.Title));
            }
        }


        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Remove_text_should_use_a_default_if_null_empty_or_whitespace(string? removeText)
        {
            await using var context = new BunitContext();


            var notification = CreateNotification(context, p => p.Add(x => x.NotificationItem, _notification).Add(x => x.RemoveText, removeText));

            var removeButton = notification.Find("button");

            using (new AssertionScope())
            {
                removeButton.TextContent.Should().BeEmpty();
                removeButton.GetAttribute("aria-label").Should().Be(GlobalValues.Notification_Item_Remove_Text.Replace("{title}",_notification.Title));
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


    }

}
