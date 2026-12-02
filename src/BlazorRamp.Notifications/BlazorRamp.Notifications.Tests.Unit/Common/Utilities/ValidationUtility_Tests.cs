using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Common.Utilities;
using BlazorRamp.Notifications.Components;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorRamp.Notifications.Tests.Unit.Common.Utilities;

public class ValidationUtility_Tests
{
    public static NotificationItem _notification = new NotificationItem
    {
        ActionFocusID = "123",
        ActionText = "View the full messagec",
        ActionUrl = "/message",
        Category = NotificationType.Info,
        Title = "Todo Task",
        DisplayTime = "Now",
        ID = "123",
        IsDeleted = false,
        Message = "You have recieved a new task, go look at the details"
    };


    public class ValidateNotificationItem
    {
        [Fact]
        public async Task Should_throw_if_the_notification_item_is_nul()
        
            =>  FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItem(null)).Should().ThrowExactly<ArgumentNullException>();

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Should_throw_if_notification_item_id_is_null_empty_or_whitespacel(string? ID)
        {
            var notification = _notification with { ID = ID! };

            FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItem(notification)).Should()
                            .ThrowExactly<ArgumentNullException>()
                            .WithMessage($"*{GlobalValues.Notification_Item_ID_Exception_Message}*");

        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Should_throw_if_notification_item_title_is_null(string? title)
        {
            var notification = _notification with { Title = title! };

            FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItem(notification)).Should()
                            .ThrowExactly<ArgumentNullException>()
                            .WithMessage($"*{GlobalValues.Notification_Item_Title_Exception_Message}*");

        }


        [Fact]
        public async Task Should_not_throw_if_id_and_title_are_not_null_empty_or_whitespace()

            => FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItem(_notification)).Should().NotThrow();

    }


    public class ValidateNotificationItems
    {
        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Should_throw_if_any_notification_item_id_is_null_empty_or_whitespacel(string? iD)
        {
            var notificationItemOne = _notification with { ID = iD! };
            var notificationItemTwo = _notification;

            FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItems([notificationItemOne, notificationItemTwo]))
                                .Should().ThrowExactly<ArgumentNullException>()
                                .WithMessage($"*{GlobalValues.Notification_Item_ID_Exception_Message}*");
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Should_throw_if_any_notification_item_title_is_null_empty_or_whitespacel(string? title)
        {
            var notificationItemOne = _notification with { Title = title! };
            var notificationItemTwo = _notification;

            FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItems([notificationItemOne, notificationItemTwo]))
                                .Should().ThrowExactly<ArgumentNullException>()
                                .WithMessage($"*{GlobalValues.Notification_Item_Title_Exception_Message}*");
        }

        [Fact]
        public async Task Should_not_throw_if_id_and_title_are_not_null_empty_or_whitespace()
        {
            var notificationItemOne = _notification with { Title = "Title One"! };
            var notificationItemTwo = _notification with { Title = "Title Two"! };

            FluentActions.Invoking(() => ValidationUtility.ValidateNotificationItems([notificationItemOne, notificationItemTwo])).Should().NotThrow();
        }

    }
}
