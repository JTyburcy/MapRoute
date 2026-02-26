using System.Windows;

namespace MapRoute.Form_Rendering
{
    /// <summary>
    /// Provides abstraction for managing the state and lifecycle
    /// of a WPF Window (minimize, maximize/restore, close).
    /// 
    /// This interface decouples UI layer (MainWindow)
    /// from window state logic and Win32 integrations.
    /// </summary>
    internal interface IWindowsStateManager
    {
        /// <summary>
        /// Attaches the manager to a specific Window instance.
        /// 
        /// Should be called once during window initialization.
        /// Enables internal hooks (e.g., maximize behavior fixes).
        /// </summary>
        /// <param name="window">
        /// The WPF Window that will be controlled by this manager.
        /// </param>
        void Attach(Window window);

        /// <summary>
        /// Closes the attached window.
        /// 
        /// Triggers the standard WPF window closing lifecycle.
        /// </summary>
        void CloseApplication();

        /// <summary>
        /// Minimizes the attached window.
        /// </summary>
        void MinimizeApplication();

        /// <summary>
        /// Toggles the window state between Maximized and Normal.
        /// 
        /// If the window is currently maximized, it will be restored.
        /// If it is in normal state, it will be maximized.
        /// </summary>
        void MaximizeApplication();
    }
}
