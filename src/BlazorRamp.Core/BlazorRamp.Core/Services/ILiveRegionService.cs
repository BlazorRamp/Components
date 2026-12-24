using BlazorRamp.Core.Common.Constants;
using BlazorRamp.Core.Common.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorRamp.Core.Services;

/// <summary>
/// Defines a service for sending accessible announcements to ARIA live regions.
/// </summary>
public interface ILiveRegionService
{
    /// <summary>
    /// Dispatches an announcement to be spoken by a screen reader.
    /// </summary>
    /// <param name="announcement">The <see cref="Announcement"/> object containing the message and priority details.</param>
    /// <param name="replayable">Determines if the announcement is added to the announcement history dialog, defaults to <c>true</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task MakeAnnouncement(Announcement announcement, bool replayable = true);

    /// <summary>
    /// Dispatches an announcement to be spoken by a screen reader.
    /// </summary>
    /// <param name="announcement">The <see cref="Announcement"/> object containing the message and priority details.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task MakeAnnouncement(Announcement announcement);

    /// <summary>
    /// Dispatches an announcement using <c>ariaNotify</c> where the library's browser checks allow it,
    /// otherwise falls back to the ARIA live regions.
    /// </summary>
    /// <param name="announcement">The <see cref="Announcement"/> object containing the message and priority details.</param>
    /// <param name="replayable">Determines if the announcement is added to the announcement history dialog, defaults to <c>true</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// <see cref="LiveRegionType.Polite"/> maps to <c>normal</c> priority and <see cref="LiveRegionType.Assertive"/> to <c>high</c>.
    /// Whether an announcement interrupts current speech depends on the screen reader and browser.
    /// Implementations that do not override this member use <see cref="MakeAnnouncement(Announcement, bool)"/>.
    /// </remarks>
    Task AriaAnnounce(Announcement announcement, bool replayable = true)

        => MakeAnnouncement(announcement, replayable);

    /// <summary>
    /// Dispatches an announcement using <c>ariaNotify</c> from a specific element where the library's browser
    /// checks allow it, otherwise falls back to the ARIA live regions.
    /// </summary>
    /// <param name="announcement">The <see cref="Announcement"/> object containing the message and priority details.</param>
    /// <param name="elementId">The id of the element to announce from. The document is used if the id is blank, or the element is not found, not visible or inert.</param>
    /// <param name="replayable">Determines if the announcement is added to the announcement history dialog, defaults to <c>true</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// The <paramref name="elementId"/> is ignored when the live regions are used.
    /// Implementations that do not override this member use <see cref="MakeAnnouncement(Announcement, bool)"/>.
    /// </remarks>
    Task AriaAnnounce(Announcement announcement, string elementId, bool replayable = true)
        
        => MakeAnnouncement(announcement, replayable);
}