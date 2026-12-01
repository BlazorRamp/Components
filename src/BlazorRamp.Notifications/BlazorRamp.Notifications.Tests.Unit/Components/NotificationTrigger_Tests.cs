using AngleSharp.Text;
using BlazorRamp.Core.Common.Extensions;
using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Common.Extensions;
using Bunit;
using FluentAssertions;
using FluentAssertions.Execution;
using NotificationsTriggerComponent = BlazorRamp.Notifications.Components.NotificationTrigger;

namespace BlazorRamp.Notifications.Tests.Unit.Components;

public  class NotificationTrigger_Tests
{

    public const int Default_Item_Count = 10;
    public static IRenderedComponent<NotificationsTriggerComponent> CreateNotificationsTrigger(BunitContext context, Action<ComponentParameterCollectionBuilder<NotificationsTriggerComponent>>? parameters = null)
    {

        context.Services.AddBlazorRampCore();
        context.Services.AddBlazorRampNotificationsService();

        var moduleInterop = context.JSInterop.SetupModule(GlobalValues.JS_Module_File_Path);

        moduleInterop.Setup<int>(GlobalValues.JS_Get_Active_Notification_Count_Func, _ => true).SetResult(Default_Item_Count);


        var component = context.Render<NotificationsTriggerComponent>(
            builder =>
            {
                parameters?.Invoke(builder);
            });

        return component;
    }

    public class Parameters
    {
        [Fact]
        public async Task Should_be_able_to_add_the_trigger_buttons_text()
        {
            await using var context = new BunitContext();

            var triggerText = "My Trigger";

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, triggerText)
                                                    .Add(x => x.TextPosition, NotificationTriggerTextPosition.BlockEnd));//need a postion as default is None = no span element with the text

            var textSpan = trigger.FindAll("button > span")[1];

            using(new AssertionScope())
            {
                trigger.Instance.TriggerText.Should().Be(triggerText);
                textSpan.TextContent.Should().Be(triggerText);
            }
            
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Trigger_text_should_use_a_default_if_null_empty_or_whitespace(string? triggerText)
        {
            await using var context = new BunitContext();

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, triggerText)
                                                    .Add(x => x.TextPosition, NotificationTriggerTextPosition.BlockEnd));//need a postion as default is None = no span element with the text

            var textSpan = trigger.FindAll("button > span")[1];

            textSpan.TextContent.Should().Be(GlobalValues.Notification_Trigger_Text);
        }

        [Fact]
        public async Task Should_be_able_to_set_the_aria_label_text_with_the_count_replacement()
        {
            await using var context = new BunitContext();

            var ariaLabelText = "My {comt} label";

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.AriaLabelText, ariaLabelText));

            trigger.Find("button").GetAttribute("aria-label").Should().Be(ariaLabelText.Replace("{count}", Default_Item_Count.ToString()));
                                                    
        }

        [Theory]
        [InlineData("  ")]
        [InlineData("")]
        [InlineData(null)]
        public async Task Aria_label_text_should_use_a_default_if_null_empty_or_whitespace(string? ariaLabelText)
        {
            await using var context = new BunitContext();

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.AriaLabelText, ariaLabelText));

            trigger.Find("button").GetAttribute("aria-label").Should().Be(GlobalValues.Notification_Trigger_Aria_Label_Text.Replace("{count}", Default_Item_Count.ToString()));

        }


        [Fact]
        public async Task Should_be_able_to_add_the_has_popoup_text_for_aria_describedby()
        {
            await using var context = new BunitContext();

            var hasPopupText = "Has Popup";

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.HasPopupText, hasPopupText));

            using(new AssertionScope())
            {
                var describedByID = trigger.Find("button").GetAttribute("aria-describedby");
                var hiddenSpan    = trigger.Find("button > span[hidden]");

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

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.HasPopupText, hasPopupText));

            using (new AssertionScope())
            {
                var describedByID = trigger.Find("button").GetAttribute("aria-describedby");
                var hiddenSpan = trigger.Find("button > span[hidden]");

                hiddenSpan.GetAttribute("id").Should().Be(describedByID);
                hiddenSpan.TextContent.Should().Be(GlobalValues.Notification_Trigger_Popup_Text);
            }

        }

        [Theory]
        [InlineData(NotificationTriggerTextPosition.BlockEnd)]
        [InlineData(NotificationTriggerTextPosition.InlineEnd)]
        public async Task Should_be_able_to_set_the_position_of_the_trigger_text(NotificationTriggerTextPosition textPosition)
        {
            await using var context = new BunitContext();

            var triggerText = "My Trigger";

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, triggerText).Add(x => x.TextPosition, textPosition));

            using(new AssertionScope())
            {
                if(textPosition == NotificationTriggerTextPosition.InlineEnd)
                {
                    trigger.Find("button").ClassList.Should().Contain(GlobalValues.Notification_Trigger_Text_Inline_Modifier);
                    trigger.Instance.TextPosition.Should().Be(NotificationTriggerTextPosition.InlineEnd);
                    return;
                }

                trigger.Find("button").ClassList.Should().Contain(GlobalValues.Notification_Trigger_Text_Block_Modifier);
                trigger.Instance.TextPosition.Should().Be(NotificationTriggerTextPosition.BlockEnd);
            }
        }


        [Fact]
        public async Task Text_position_should_default_to_none_to_hide_the_visible_text()
        {
            await using var context = new BunitContext();

            var triggerText = "My Trigger";

            var trigger = CreateNotificationsTrigger(context, p => p.Add(x => x.TriggerText, triggerText));

            using(new AssertionScope())
            {
                var classList = trigger.Find("button").ClassList;
                classList.Count.Should().Be(1);
                classList[0].Should().Be(GlobalValues.Notification_Trigger_Class);
                trigger.Instance.TextPosition.Should().Be(NotificationTriggerTextPosition.None);

                trigger.FindAll("button > span[aria-hidden]").Count.Should().Be(0);

            }

        }


        [Fact]
        public async Task Should_capture_unmatched_attributed_and_apply_to_the_component()
        {
            await using var context = new BunitContext();

            var trigger = CreateNotificationsTrigger(context, p => p.AddUnmatched("style", "color:red;"));

            using (new AssertionScope())
            {
                trigger.Instance.AdditionalAttributes.Should().ContainKey("style").WhoseValue.Should().Be("color:red;");

                trigger.Find($".{GlobalValues.Notification_Trigger_Class}").GetAttribute("style").Should().Be("color:red;");
            }



        }







    }




}
