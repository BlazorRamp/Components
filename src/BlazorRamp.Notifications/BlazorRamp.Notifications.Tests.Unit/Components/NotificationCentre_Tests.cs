using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Services;
using Bunit;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.Extensions.DependencyInjection;
using NotificationsCentreComponent = BlazorRamp.Notifications.Components.NotificationCentre;

namespace BlazorRamp.Notifications.Tests.Unit.Components;

public class NotificationCentre_Tests
{

    public static (IRenderedComponent<NotificationsCentreComponent> Component, BunitJSModuleInterop ModuleInterop) CreateNotificationsCentre(BunitContext context,
        Action<ComponentParameterCollectionBuilder<NotificationsCentreComponent>>? parameters = null)
    {
        context.Services.AddBlazorRampCore();
        context.Services.AddBlazorRampNotificationsService();

        var moduleInterop = context.JSInterop.SetupModule(GlobalValues.JS_Module_File_Path);

        moduleInterop.SetupVoid(GlobalValues.JS_Register_Service_Func, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Register_Centre_Shortcut_Func, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Set_Centre_Shortcut_Func, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Unregister_Service_Func, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Close_Notification_Centre, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Set_Focus_Func, _ => true).SetVoidResult();

        var component = context.Render<NotificationsCentreComponent>(
            builder =>
            {
                parameters?.Invoke(builder);
            });

        return (component, moduleInterop);
    }
    private static NotificationService GetService(BunitContext context) => (NotificationService)context.Services.GetRequiredService<INotificationService>();
    private static NotificationItem[] CreateItems(int count)  => Enumerable.Range(1, count).Select(index => new NotificationItem { Title = $"Notification {index}" }).ToArray();


    public class Parameters
    {
        [Fact]
        public async Task Should_be_able_to_set_the_heading_text()
        {
            await using var context = new BunitContext();

            var myHeadingText = "My Heading";

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.HeadingText, myHeadingText));

            centreComponent.Find($".{@GlobalValues.Notification_Centre_Header_Class}").TextContent.Should().Be(myHeadingText);
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Heading_text_should_use_a_default_if_null_empty_or_whitespace(string? headingText)
        {
            await using var context = new BunitContext();

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.HeadingText, headingText));

            centreComponent.Find($".{@GlobalValues.Notification_Centre_Header_Class}").TextContent.Should().Be(GlobalValues.Notification_Centre_Heading_Text);
        }

        [Fact]
        public async Task Should_be_able_to_set_the_remove_all_buttons_text()
        {
            await using var context = new BunitContext();

            var removeAllText = "Remove all notifications";

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveAllButtonText, removeAllText));

            await centreComponent.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(2)));

            centreComponent.Find($".{GlobalValues.Notification_Centre_Button_Class} > span:last-child").TextContent.Should().Be(removeAllText);

        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Remove_all_text_should_use_a_default_if_null_empty_or_whitespace(string? removeAllText)
        {
            await using var context = new BunitContext();

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveAllButtonText, removeAllText));

            await centreComponent.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(2)));

            centreComponent.Find($".{GlobalValues.Notification_Centre_Button_Class} > span:last-child").TextContent.Should().Be(GlobalValues.Notification_Centre_Remove_All_Button_Text);
        }

        [Fact]
        public async Task Remove_all_button_should_not_be_present_when_there_are_no_notifications()
        {
            await using var context = new BunitContext();
            var removeAllText = "Remove all notifications";

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveAllButtonText, removeAllText));

            var removeAllButtons = centreComponent.FindAll($".{GlobalValues.Notification_Centre_Button_Class} > span:last-child");

            removeAllButtons.Count.Should().Be(0);
        }


        [Fact]
        public async Task Should_be_able_to_set_the_close_buttons_text()
        {
            await using var context = new BunitContext();

            var closeText = "Close dialog";

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.CloseButtonText, closeText));
            /*
                * With no items should be the only button on the dialog. 
            */
            centreComponent.Find($".{GlobalValues.Notification_Centre_Button_Class}").TextContent.Should().Be(closeText);

        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Close_text_should_use_a_default_if_null_empty_or_whitespace(string? closeText)
        {
            await using var context = new BunitContext();

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.CloseButtonText, closeText));

            /*
                * With no items should be the only button on the dialog. 
            */
            centreComponent.Find($".{GlobalValues.Notification_Centre_Button_Class}").TextContent.Should().Be(GlobalValues.Notification_Centre_Close_Button_Text);
        }


        [Fact]
        public async Task Should_be_able_to_set_the_no_notifications_text()
        {
            await using var context = new BunitContext();

            var noNotificationsText = "No notifications";

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.NoNotificationsText, noNotificationsText));

            centreComponent.Find($"p.{GlobalValues.Notification_Centre_No_Items_Class}").TextContent.Should().Be(noNotificationsText);

        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task No_notifications_text_should_use_a_default_if_null_empty_or_whitespace(string? noNotificationsText)
        {
            await using var context = new BunitContext();

            var (centreComponent, _) = CreateNotificationsCentre(context, p => p.Add(x => x.NoNotificationsText, noNotificationsText));

            centreComponent.Find($"p.{GlobalValues.Notification_Centre_No_Items_Class}").TextContent.Should().Be(GlobalValues.Notification_Centre_No_Notifications_Text);
        }


        [Fact]
        public async Task Should_pass_the_remove_aria_label_text_to_each_notification_with_its_title_replaced()
        {
            await using var context = new BunitContext();

            var (centre, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveButtonAriaLabel, "Remove {title} now"));

            await centre.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(2)));

            centre.WaitForAssertion(() =>
            {
                var labels = centre.FindAll("li button[aria-label]").Select(button => button.GetAttribute("aria-label")).ToArray();

                labels.Should().Equal("Remove Notification 1 now", "Remove Notification 2 now");
            });
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Remove_button_aria_label_text_should_use_a_default_if_null_empty_or_whitespace(string? ariaLabelText)
        {
            await using var context = new BunitContext();

            var (centre, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveButtonAriaLabel, ariaLabelText));

            await centre.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(1)));

            centre.WaitForAssertion(() =>
                centre.Find("li button[aria-label]").GetAttribute("aria-label").Should()
                      .Be(GlobalValues.Notification_Item_Remove_Button_AccName_Text.Replace("{title}", "Notification 1")));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Should_pass_the_remove_button_icon_only_value_to_each_notification(bool iconOnly)
        {
            await using var context = new BunitContext();

            var (centre, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveButtonIconOnly, iconOnly));

            await centre.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(1)));

            var messageSpans = centre.FindAll("li button > span");

            using(new AssertionScope())
            {
                if(true ==iconOnly)
                {
                    messageSpans.Count().Should().Be(1);
                    return;
                }

                messageSpans.Count().Should().Be(2);
                messageSpans[1].TextContent.Should().Be(GlobalValues.Notification_Item_Remove_Button_Text);
            }
        }


        [Fact]
        public async Task Should_pass_the_remove_text_to_each_notification()
        {
            await using var context = new BunitContext();

            var (centre, _) = CreateNotificationsCentre(context, p => p.Add(x => x.RemoveButtonText, "Remove message")
            .Add(x => x.RemoveButtonAriaLabel, "Remove message label in name")
            .Add(x => x.RemoveButtonIconOnly, false));

            await centre.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(2)));

            centre.WaitForAssertion(() =>
            {
                var buttonText = centre.Find("li button > span:last-child").TextContent;

                buttonText.Should().Be("Remove message");
            });
        }


        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Should_throw_for_label_in_name_error_if_not_icon_only(bool iconOnly)
        {
            await using var context = new BunitContext();

            if(false == iconOnly)
            {
                FluentActions.Invoking(() =>
                {
                    CreateNotificationsCentre(context, p => p.Add(x => x.RemoveButtonText, "missing")
                                                                              .Add(x => x.RemoveButtonAriaLabel, "Some aria label")
                                                                              .Add(x => x.RemoveButtonIconOnly, iconOnly));
                }).Should().ThrowExactly<ArgumentException>().WithParameterName("RemoveButtonAriaLabel").WithMessage($"*{GlobalValues.Notificaiton_Label_In_Name_Exception_Message}*");
            }
            else
            {
                FluentActions.Invoking(() =>
                {
                    CreateNotificationsCentre(context, p => p.Add(x => x.RemoveButtonText, "missing")
                                                                              .Add(x => x.RemoveButtonAriaLabel, "Some aria label")
                                                                              .Add(x => x.RemoveButtonIconOnly, iconOnly));
                }).Should().NotThrow();
            }



        }


    }




}