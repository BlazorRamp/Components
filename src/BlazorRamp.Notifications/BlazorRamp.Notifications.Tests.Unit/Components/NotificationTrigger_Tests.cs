using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using BlazorRamp.Notifications.Common.Models;
using BlazorRamp.Notifications.Services;
using Bunit;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.Extensions.DependencyInjection;
using NotificationsTriggerComponent = BlazorRamp.Notifications.Components.NotificationTrigger;

namespace BlazorRamp.Notifications.Tests.Unit.Components;

public class NotificationTrigger_Tests
{
    public const int Default_Item_Count = 10;

    public static (IRenderedComponent<NotificationsTriggerComponent> Component, BunitJSModuleInterop ModuleInterop) CreateNotificationsTrigger(
        BunitContext context,
        Action<ComponentParameterCollectionBuilder<NotificationsTriggerComponent>>? parameters = null,
        int activeCount = Default_Item_Count)
    {
        context.Services.AddBlazorRampCore();
        context.Services.AddBlazorRampNotificationsService();

        var moduleInterop = context.JSInterop.SetupModule(GlobalValues.JS_Module_File_Path);

        moduleInterop.SetupVoid(GlobalValues.JS_Register_Service_Func, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Unregister_Service_Func, _ => true).SetVoidResult();
        moduleInterop.SetupVoid(GlobalValues.JS_Show_Notification_Centre, _ => true).SetVoidResult();


        moduleInterop.Setup<int>(GlobalValues.JS_Get_Active_Notification_Count_Func, _ => true).SetResult(activeCount);

        var component = context.Render<NotificationsTriggerComponent>(
            builder =>
            {
                parameters?.Invoke(builder);
            });

        return (component, moduleInterop);
    }
    private static NotificationService GetService(BunitContext context) => (NotificationService)context.Services.GetRequiredService<INotificationService>();

    private static NotificationItem[] CreateItems(int count) => Enumerable.Range(1, count).Select(index => new NotificationItem { Title = $"Notification {index}" }).ToArray();

    private static string CounterSelector => $".{GlobalValues.Notification_Trigger_Counter_Class}";
    private const string VisibleTextSelector = "button > span[aria-hidden='true']";


    public class Parameters
    {
        [Fact]
        public async Task Should_be_able_to_add_the_trigger_buttons_text()
        {
            await using var context = new BunitContext();

            var triggerText = "My Trigger";

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, triggerText).Add(x => x.AriaLabelText, "Contains my trigger text to stop exception being thrown")
                                                                        .Add(x => x.TextPosition, NotificationTriggerTextPosition.BlockEnd));

            using (new AssertionScope())
            {
                trigger.Instance.TriggerText.Should().Be(triggerText);
                trigger.Find(VisibleTextSelector).TextContent.Should().Be(triggerText);
            }
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Trigger_text_should_use_a_default_if_null_empty_or_whitespace(string? triggerText)
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, triggerText)
                                                                        .Add(x => x.TextPosition, NotificationTriggerTextPosition.BlockEnd));

            trigger.Find(VisibleTextSelector).TextContent.Should().Be(GlobalValues.Notification_Trigger_Text);
        }

        [Fact]
        public async Task Should_trim_the_trigger_text()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, "  My Trigger  ").Add(x => x.AriaLabelText,"My trigger name in label")
                                                                        .Add(x => x.TextPosition, NotificationTriggerTextPosition.InlineEnd));

            trigger.Find(VisibleTextSelector).TextContent.Should().Be("My Trigger");
        }

        [Fact]
        public async Task Should_be_able_to_set_the_aria_label_text_with_the_count_replacement()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.AriaLabelText, "Notifications {count} label").Add(x => x.TriggerText, "Notifications"));//trigger text must be in the name

            trigger.Find("button").GetAttribute("aria-label").Should().Be($"Notifications {Default_Item_Count} label");
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Aria_label_text_should_use_a_default_if_null_empty_or_whitespace(string? ariaLabelText)
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.AriaLabelText, ariaLabelText).Add(x => x.TriggerText, "Notifications"));//trigger text must be in the name

                trigger.Find("button").GetAttribute("aria-label").Should().Be(GlobalValues.Notification_Trigger_Aria_Label_Text.Replace("{count}", Default_Item_Count.ToString()));
        }

        [Fact]
        public async Task Should_be_able_to_add_the_has_popup_text_for_aria_describedby()
        {
            await using var context = new BunitContext();

            var hasPopupText = "Has Popup";

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.HasPopupText, hasPopupText));

            using (new AssertionScope())
            {
                var describedByID = trigger.Find("button").GetAttribute("aria-describedby");
                var hiddenSpan = trigger.Find("button > span[hidden]");

                hiddenSpan.GetAttribute("id").Should().Be(describedByID);
                hiddenSpan.TextContent.Should().Be(hasPopupText);
            }
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Has_popup_text_should_use_a_default_if_null_empty_or_whitespace(string? hasPopupText)
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.HasPopupText, hasPopupText));

            using (new AssertionScope())
            {
                var describedByID = trigger.Find("button").GetAttribute("aria-describedby");
                var hiddenSpan = trigger.Find("button > span[hidden]");

                hiddenSpan.GetAttribute("id").Should().Be(describedByID);
                hiddenSpan.TextContent.Should().Be(GlobalValues.Notification_Trigger_Popup_Text);
            }
        }

        [Theory]
        [InlineData(NotificationTriggerTextPosition.InlineEnd, GlobalValues.Notification_Trigger_Text_Inline_Modifier, GlobalValues.Notification_Trigger_Text_Block_Modifier)]
        [InlineData(NotificationTriggerTextPosition.BlockEnd, GlobalValues.Notification_Trigger_Text_Block_Modifier, GlobalValues.Notification_Trigger_Text_Inline_Modifier)]
        public async Task Should_be_able_to_set_the_position_of_the_trigger_text(NotificationTriggerTextPosition textPosition, string expectedClass, string otherClass)
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, "My Trigger").Add(x => x.TextPosition, textPosition).Add(x => x.AriaLabelText, "My trigger text in label name"));

            using (new AssertionScope())
            {
                var classList = trigger.Find("button").ClassList;

                trigger.Instance.TextPosition.Should().Be(textPosition);
                classList.Should().Contain(GlobalValues.Notification_Trigger_Class);
                classList.Should().Contain(expectedClass);
                classList.Should().NotContain(otherClass);
            }
        }

        [Fact]
        public async Task Text_position_should_default_to_inline_end_so_in_ltr_the_text_is_to_the_left_of_the_icon()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, "My Trigger").Add(x => x.AriaLabelText, "My trigger text in label name"));

            using (new AssertionScope())
            {
                var classList = trigger.Find("button").ClassList;

                using(new AssertionScope())
                {
                    classList.Count.Should().Be(2);
                    classList[0].Should().Be(GlobalValues.Notification_Trigger_Class);
                    classList[1].Should().Be(GlobalValues.Notification_Trigger_Text_Inline_Modifier);
                    trigger.Instance.TextPosition.Should().Be(NotificationTriggerTextPosition.InlineEnd);
                    trigger.FindAll("Button > span")[1].TextContent.Should().Be("My Trigger");
                }

            }
        }

        [Fact]
        public async Task Should_capture_unmatched_attributes_and_apply_to_the_component()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.AddUnmatched("style", "color:red;"));

            using (new AssertionScope())
            {
                trigger.Instance.AdditionalAttributes.Should().ContainKey("style").WhoseValue.Should().Be("color:red;");

                trigger.Find($".{GlobalValues.Notification_Trigger_Class}").GetAttribute("style").Should().Be("color:red;");
            }
        }

        [Fact]
        public async Task Should_add_an_unmatched_class_to_the_classes_of_the_trigger()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.AddUnmatched("class", "my-class")
                                                                        .Add(x => x.TextPosition, NotificationTriggerTextPosition.InlineEnd));

            var classList = trigger.Find("button").ClassList;

            using (new AssertionScope())
            {
                classList.Should().Contain(GlobalValues.Notification_Trigger_Class);
                classList.Should().Contain(GlobalValues.Notification_Trigger_Text_Inline_Modifier);
                classList.Should().Contain("my-class");
            }
        }

        [Fact]
        public async Task Should_not_let_an_unmatched_attribute_replace_the_buttons_type()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, p => p.AddUnmatched("type", "submit"));

            trigger.Find("button").GetAttribute("type").Should().Be("button");
        }

        [Fact]
        public async Task Should_throw_when_trigger_text_is_not_in_the_aria_label()
        {
            await using var context = new BunitContext();

           FluentActions.Invoking(() => CreateNotificationsTrigger(context, p => p.Add(x => x.AriaLabelText,"Label without button text").Add(x => x.TriggerText, "My trigger text")))
                .Should().ThrowExactly<ArgumentException>();
                
        }
    }

    public class Markup
    {
        [Fact]
        public async Task Should_hide_the_icon_from_assistive_technology()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            trigger.Find($".{GlobalValues.Notification_Trigger_Icon_Class}").GetAttribute("aria-hidden").Should().Be("true");
        }

        [Fact]
        public async Task Should_show_the_count_in_a_counter_hidden_from_assistive_technology()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            // The count is loaded from JavaScript after the first render.

                var counter = trigger.Find(CounterSelector);

                counter.TextContent.Should().Be(Default_Item_Count.ToString());
                counter.GetAttribute("aria-hidden").Should().Be("true");

        }

        [Fact]
        public async Task Should_put_the_count_on_the_icon_as_a_data_attribute()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            trigger.WaitForAssertion(() =>
                trigger.Find($".{GlobalValues.Notification_Trigger_Icon_Class}").GetAttribute("data-br-notification-count")
                       .Should().Be(Default_Item_Count.ToString()));
        }

        [Fact]
        public async Task Should_not_show_the_counter_when_there_are_no_notifications()
        {
            await using var context = new BunitContext();

            var (trigger, moduleInterop) = CreateNotificationsTrigger(context, activeCount: 0);

            // Wait for the count to have been requested so that the check is not made before the first render has finished.
            trigger.WaitForAssertion(() => moduleInterop.VerifyInvoke(GlobalValues.JS_Get_Active_Notification_Count_Func));

            trigger.FindAll(CounterSelector).Should().BeEmpty();
        }

        [Fact]
        public async Task Should_render_a_button_that_does_not_submit_forms()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            trigger.Find("button").GetAttribute("type").Should().Be("button");
        }
    }

    public class Behaviour
    {
        [Fact]
        public async Task Should_register_the_service_with_javascript_on_first_render()
        {
            await using var context = new BunitContext();

            var (trigger, moduleInterop) = CreateNotificationsTrigger(context);

            trigger.WaitForAssertion(() =>
            {
                var invocation = moduleInterop.VerifyInvoke(GlobalValues.JS_Register_Service_Func);

                // The third argument is the name JavaScript calls back when the notifications change.
                invocation.Arguments[2].Should().Be(nameof(NotificationService.NotificationsChanged));
            });
        }

        [Fact]
        public async Task Should_only_register_the_service_once_however_many_times_it_renders()
        {
            await using var context = new BunitContext();

            var (trigger, moduleInterop) = CreateNotificationsTrigger(context);

            trigger.WaitForAssertion(() => moduleInterop.VerifyInvoke(GlobalValues.JS_Register_Service_Func));

            await trigger.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(2)));
            await trigger.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(3)));

            moduleInterop.VerifyInvoke(GlobalValues.JS_Register_Service_Func, calledTimes: 1);
        }

        [Fact]
        public async Task Should_load_the_current_count_from_javascript_on_first_render()
        {
            await using var context = new BunitContext();

            var (trigger, moduleInterop) = CreateNotificationsTrigger(context, activeCount: 4);

            trigger.WaitForAssertion(() =>
            {
                moduleInterop.VerifyInvoke(GlobalValues.JS_Get_Active_Notification_Count_Func);
                trigger.Find(CounterSelector).TextContent.Should().Be("4");
            });
        }

        [Fact]
        public async Task Should_include_the_loaded_count_in_the_accessible_name()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context, activeCount: 4);

            // Screen reader users only get the count from the accessible name, because the counter is hidden from them.
            trigger.WaitForAssertion(() =>
                trigger.Find("button").GetAttribute("aria-label").Should()
                       .Be(GlobalValues.Notification_Trigger_Aria_Label_Text.Replace("{count}", "4")));
        }

        [Fact]
        public async Task Should_update_the_counter_and_accessible_name_when_the_notifications_change()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            trigger.WaitForAssertion(() => trigger.Find(CounterSelector).TextContent.Should().Be(Default_Item_Count.ToString()));

            await trigger.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(3)));

            trigger.WaitForAssertion(() =>
            {
                using (new AssertionScope())
                {
                    trigger.Find(CounterSelector).TextContent.Should().Be("3");
                    trigger.Find("button").GetAttribute("aria-label").Should()
                           .Be(GlobalValues.Notification_Trigger_Aria_Label_Text.Replace("{count}", "3"));
                }
            });
        }

        [Fact]
        public async Task Should_remove_the_counter_when_the_notifications_change_to_none()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            trigger.WaitForAssertion(() => trigger.FindAll(CounterSelector).Should().HaveCount(1));

            await trigger.InvokeAsync(() => GetService(context).NotificationsChanged([]));

            trigger.WaitForAssertion(() => trigger.FindAll(CounterSelector).Should().BeEmpty());
        }

        [Fact]
        public async Task Should_ask_javascript_to_open_the_notification_centre_when_clicked()
        {
            await using var context = new BunitContext();

            var (trigger, moduleInterop) = CreateNotificationsTrigger(context);

            await trigger.Find("button").ClickAsync();

            moduleInterop.VerifyInvoke(GlobalValues.JS_Show_Notification_Centre).Arguments[0].Should().Be(GlobalValues.Notification_Centre_Dialog_ID);
        }

        [Fact]
        public async Task Should_stop_listening_for_changes_once_disposed()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            trigger.WaitForAssertion(() => trigger.Find(CounterSelector).TextContent.Should().Be(Default_Item_Count.ToString()));

            trigger.Instance.Dispose();

            await trigger.InvokeAsync(() => GetService(context).NotificationsChanged(CreateItems(3)));

            // Still showing the loaded count, because the change was not seen.
            trigger.Find(CounterSelector).TextContent.Should().Be(Default_Item_Count.ToString());
        }



        [Fact]
        public async Task Should_be_safe_to_dispose_more_than_once()
        {
            await using var context = new BunitContext();

            var (trigger, _) = CreateNotificationsTrigger(context);

            var dispose = () =>
            {
                trigger.Instance.Dispose();
                trigger.Instance.Dispose();
            };

            dispose.Should().NotThrow();
        }
    }
}