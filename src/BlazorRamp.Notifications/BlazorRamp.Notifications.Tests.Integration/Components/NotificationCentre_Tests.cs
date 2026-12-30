using BlazorRamp.Notifications.Common.Constants;
using BlazorRamp.Notifications.Components;
using BlazorRamp.Notifications.Tests.Integration.Fixtures;
using Bunit;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.RegularExpressions;
namespace BlazorRamp.Notifications.Tests.Integration.Components;

[Collection("Sandbox")]
public class NotificationCentre_Tests(SandboxServerFixture sandbox) : PageTest
{

    public const string _triggerText = "Playwright notifications";
    public const string _playwrightRoute = "/playwright";

    private ILocator TriggerButton => Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("Playwright notifications") });
    private async Task<ILocator> OpenCentreFromTriggerAsync(bool useKeyboard = false)
    {
        if (useKeyboard)
        {
            await TriggerButton.FocusAsync();
            await Page.Keyboard.PressAsync("Enter");
        }
        else
        {
            await TriggerButton.ClickAsync();
        }

        var dialog = Page.GetByRole(AriaRole.Dialog);
        await Expect(dialog).ToBeVisibleAsync();

        return dialog;
    }
    private async Task GoToAsync(string route = "")
    {
        await Page.GotoAsync($"{sandbox.BaseUrl}{route}");

        // The centre is only rendered once the page is interactive, and a click before that is lost.
        await Expect(Page.Locator($"dialog.{GlobalValues.Notification_Centre_Class}")).ToBeAttachedAsync(new() { Timeout = 10_000 });
    }

    [Fact]
    public async Task Should_focus_the_dialog_when_opened_from_the_trigger_with_no_notifications()
    {
        await GoToAsync(_playwrightRoute);

        var dialog = await OpenCentreFromTriggerAsync();

        await Expect(dialog).ToBeFocusedAsync();
    }
    [Fact]
    public async Task Should_focus_the_heading_when_opened_from_the_trigger_with_notifications()
    {
        await GoToAsync(_playwrightRoute);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();

        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        await OpenCentreFromTriggerAsync();

        await Page.WaitForTimeoutAsync(300);

        await Expect(Page.Locator($"#{GlobalValues.Notification_Centre_Dialog_Heading_ID}")).ToBeFocusedAsync();
    }
    [Fact]
    public async Task Should_have_no_notifications_after_the_session_is_cleared_and_the_page_is_reloaded()
    {
        await GoToAsync(_playwrightRoute);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Clear Session" }).ClickAsync();

        // The services are told straight away, so the notifications leave the page without a reload.
        await Expect(Page.GetByText("Test Message PW-01.")).ToHaveCountAsync(0);

        // A reload empties JavaScript's memory, so anything that appears now was restored from session storage.
        await Page.ReloadAsync();
        await Expect(Page.Locator($"dialog.{GlobalValues.Notification_Centre_Class}")).ToBeAttachedAsync(new() { Timeout = 10_000 });

        await Page.WaitForTimeoutAsync(500); // give a wrongly restored list time to reach the centre

        await Expect(Page.GetByText("Test Message PW-01.")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Should_restore_the_notifications_from_session_storage_when_the_page_is_reloaded()
    {
        await GoToAsync(_playwrightRoute);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();


        await Page.ReloadAsync();
        await Expect(Page.Locator($"dialog.{GlobalValues.Notification_Centre_Class}")).ToBeAttachedAsync(new() { Timeout = 10_000 });

        // The button is not clicked again, so these can only have come back from session storage.
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();
        await Expect(Page.GetByText("Test Message PW-02.")).ToBeAttachedAsync();
    }

    [Fact]
    public async Task Should_move_focus_to_the_remaining_notification_when_one_is_removed()
    {
        await GoToAsync(_playwrightRoute);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        await OpenCentreFromTriggerAsync();

        var removedItem = Page.Locator("li > div").Filter(new() { HasText = "Test Message PW-01." });
        var remainingItem = Page.Locator("li > div").Filter(new() { HasText = "Test Message PW-02." });

        // Each item has one button, the remove button. The action link is an anchor, so it does not match.
        await removedItem.GetByRole(AriaRole.Button).ClickAsync();

        // The removal happens after a short delay, and focus moves once the list has been updated.
        await Expect(removedItem).ToHaveCountAsync(0);
        await Expect(remainingItem.GetByRole(AriaRole.Heading, new() { Level = 3 })).ToBeFocusedAsync();
    }

    [Fact]
    public async Task Should_focus_the_dialog_when_the_last_notification_is_removed()
    {
        await GoToAsync(_playwrightRoute);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();

        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        var dialog = await OpenCentreFromTriggerAsync();

        var first = Page.Locator("li > div").Filter(new() { HasText = "Test Message PW-01." });
        var second = Page.Locator("li > div").Filter(new() { HasText = "Test Message PW-02." });

        await first.GetByRole(AriaRole.Button).ClickAsync();
        //await Expect(second).ToBeFocusedAsync();   // the first removal has finished once focus has moved

        await Expect(second.GetByRole(AriaRole.Heading, new() { Level = 3 })).ToBeFocusedAsync();   // the first removal has finished once focus has moved

        await second.GetByRole(AriaRole.Button).ClickAsync();

        await Expect(Page.Locator("li")).ToHaveCountAsync(0);
        await Expect(dialog).ToBeFocusedAsync();
    }

    [Fact]
    public async Task Should_focus_the_dialog_when_all_notifications_are_removed()
    {
        await GoToAsync(_playwrightRoute);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();

        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        var dialog = await OpenCentreFromTriggerAsync();

        await dialog.GetByRole(AriaRole.Button, new() { Name = "Remove all" }).ClickAsync();

        await Expect(Page.Locator("li")).ToHaveCountAsync(0);
        await Expect(dialog).ToBeFocusedAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Should_close_the_dialog_and_return_focus_to_the_trigger_when_close_is_clicked(bool openWithKeyboard)
    {
        await GoToAsync(_playwrightRoute);

        var dialog = await OpenCentreFromTriggerAsync(openWithKeyboard);

        await dialog.GetByRole(AriaRole.Button, new() { Name = "Close" }).ClickAsync();

        await Expect(dialog).ToBeHiddenAsync();
        await Expect(TriggerButton).ToBeFocusedAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Should_close_the_dialog_and_return_focus_to_the_trigger_when_escape_is_pressed(bool openWithKeyboard)
    {
        await GoToAsync(_playwrightRoute);

        var dialog = await OpenCentreFromTriggerAsync(openWithKeyboard);

        await Page.Keyboard.PressAsync("Escape");

        await Expect(dialog).ToBeHiddenAsync();
        await Expect(TriggerButton).ToBeFocusedAsync();
    }

    [Fact]
    public async Task Should_close_the_dialog_when_an_action_link_is_followed()
    {
        await GoToAsync(_playwrightRoute);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        var dialog = await OpenCentreFromTriggerAsync();

        await dialog.Locator("li").Filter(new() { HasText = "Test Message PW-01." })
                    .GetByRole(AriaRole.Link).ClickAsync();

        await Expect(dialog).ToBeHiddenAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/counter"));
    }

    [Fact]
    public async Task Should_remove_a_notification_when_the_service_is_asked_to_remove_it_quietly()
    {
        await GoToAsync(_playwrightRoute);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();
        await Expect(Page.GetByText("Test Message PW-02.")).ToBeAttachedAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Remove PW-01", Exact = true }).ClickAsync();

        await Expect(Page.GetByText("Test Message PW-01.")).ToHaveCountAsync(0);
        await Expect(Page.GetByText("Test Message PW-02.")).ToBeAttachedAsync();

        // The count reaches the trigger's accessible name, which shows the services were told.
        await Expect(TriggerButton).ToHaveAccessibleNameAsync(new Regex(@"\b1\b"));
    }

    [Fact]
    public async Task Should_not_move_focus_when_a_notification_is_removed_quietly_from_an_open_centre()
    {
        await GoToAsync(_playwrightRoute);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Initialise Session" }).ClickAsync();
        await Expect(Page.GetByText("Test Message PW-01.")).ToBeAttachedAsync();

        // The page removes the notification after three seconds, which leaves time to open the centre first.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Remove PW-01 after 3 seconds" }).ClickAsync();

        await OpenCentreFromTriggerAsync();

        var removed = Page.Locator("li").Filter(new() { HasText = "Test Message PW-01." });
        await Expect(removed).ToBeVisibleAsync();   // still there, so the removal really does happen while the centre is open

        await Expect(removed).ToHaveCountAsync(0, new() { Timeout = 10_000 });

        // The removal button in the centre would have moved focus to the remaining notification. This must not.
        await Expect(Page.Locator("#blazor-ramp-notification-centre-heading")).ToBeFocusedAsync();
    }
}