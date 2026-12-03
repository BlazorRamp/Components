using BlazorRamp.Notifications.Tests.Integration.Fixtures;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using System.Text.RegularExpressions;

namespace BlazorRamp.Notifications.Tests.Integration.Components;

[Collection("Sandbox")]
public class NotificationTrigger_Tests(SandboxServerFixture sandbox) : PageTest
{

    [Fact]
    public async Task Should_show_the_notifications_trigger_button()
    {
        await Page.GotoAsync(sandbox.BaseUrl);

        var trigger = Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("Playwright notifications") });

        // Interactive components appear after the circuit connects, so allow a little time.
        await Expect(trigger).ToBeVisibleAsync(new() { Timeout = 5_000 });
    }
}
