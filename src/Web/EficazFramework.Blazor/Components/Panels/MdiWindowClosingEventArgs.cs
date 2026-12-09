using EficazFramework.Application;

namespace EficazFramework.Components;

/// <summary>
/// Event data raised before an <see cref="MdiWindow"/> is closed. Set <see cref="Cancel"/> to true to keep the window open.
/// </summary>
public class MdiWindowClosingEventArgs(MdiWindow window) : EventArgs
{
    /// <summary>
    /// The window that is about to be closed.
    /// </summary>
    public MdiWindow Window { get; } = window;

    /// <summary>
    /// The application instance hosted by the window.
    /// </summary>
    public ApplicationInstance ApplicationInstance => Window.ApplicationInstance;

    /// <summary>
    /// Gets or sets whether the close operation must be cancelled.
    /// </summary>
    public bool Cancel { get; set; }
}
