using System.Collections.Generic;
using SEE.Controls.KeyActions;
using SEE.UI.Menu;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// The game mode menu. Lists the game modes available for the current
    /// player size and lets the player start one or leave the running one.
    ///
    /// The menu uses SEE's own <see cref="SimpleListMenu"/> so that it looks
    /// and behaves like the other menus of SEE. It creates itself at runtime
    /// (see <see cref="CreateOnLoad"/>), hence no scene or prefab of SEE needs
    /// to be changed.
    /// </summary>
    public class GameModeMenu : MonoBehaviour
    {
        /// <summary>
        /// Key that opens and closes the menu.
        ///
        /// TODO: This is a temporary choice. All letter keys are already bound in SEE
        /// (F = EchoFace, J = Ask SEE), see Assets/Resources/SEEKeyboardActions.inputactions,
        /// and F10 is taken by Unity's Recorder in the Editor.
        /// Backquote is the key left of 1 (on a German keyboard: ^).
        /// Agree on a key with the UI/controls team and then register a proper
        /// <see cref="KeyAction"/> instead of reading the keyboard directly.
        /// </summary>
        private const Key toggleKey = Key.Backquote;

        /// <summary>
        /// The SEE menu showing the game modes. Created lazily once the local
        /// player exists, because SEE's menus need the player's UI.
        /// </summary>
        private SimpleListMenu menu;

        /// <summary>
        /// Creates the game object holding this component when the game starts.
        /// The component itself waits until the local player is available.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOnLoad()
        {
            GameObject host = new() { name = "Game Mode Menu" };
            DontDestroyOnLoad(host);
            host.AddComponent<GameModeMenu>();
            // TODO: Remove the debug output once the menu works.
            Debug.Log("[GameModes] Game mode menu created.\n");
        }

        /// <summary>
        /// Opens or closes the menu when <see cref="toggleKey"/> is pressed.
        /// </summary>
        private void Update()
        {
            bool pressed = WasToggleKeyPressed();
            if (pressed)
            {
                // TODO: Remove the debug output once the menu works.
                Debug.Log($"[GameModes] {toggleKey} pressed. Local player present: {LocalPlayer.Instance != null}.\n");
            }
            if (LocalPlayer.Instance == null)
            {
                // Not in a SEE scene with a player (e.g., still in the opening menu).
                return;
            }
            if (pressed)
            {
                Toggle();
            }
        }

        /// <summary>
        /// True if the user pressed <see cref="toggleKey"/> in this frame and
        /// keyboard shortcuts are currently enabled (they are disabled, e.g.,
        /// while the user is typing into an input field).
        /// </summary>
        /// <returns>True if the menu should be toggled.</returns>
        private static bool WasToggleKeyPressed()
        {
            return SEEInput.KeyboardShortcutsEnabled
                && Keyboard.current != null
                && Keyboard.current[toggleKey].wasPressedThisFrame;
        }

        /// <summary>
        /// Opens the menu if it is closed, otherwise closes it.
        /// </summary>
        public void Toggle()
        {
            if (menu != null && menu.ShowMenu)
            {
                menu.ShowMenu = false;
            }
            else
            {
                Open();
            }
        }

        /// <summary>
        /// Opens the menu with the entries matching the current situation:
        /// the game modes for the current player size, or an entry to leave
        /// the game mode that is currently running.
        /// </summary>
        public void Open()
        {
            if (menu == null)
            {
                menu = gameObject.AddComponent<SimpleListMenu>();
                menu.Title = "Game Modes";
                menu.Description = "Choose a game to play in the code city.";
                menu.HideAfterSelection = true;
            }
            menu.ClearEntries();
            IList<MenuEntry> entries = CurrentEntries();
            menu.AddEntries(entries);
            menu.ShowMenu = true;
            // TODO: Remove the debug output once the menu works.
            Debug.Log($"[GameModes] Menu opened with {entries.Count} entries.\n");
        }

        /// <summary>
        /// Returns the menu entries for the current situation.
        /// </summary>
        /// <returns>The entries to be shown in the menu.</returns>
        private static IList<MenuEntry> CurrentEntries()
        {
            List<MenuEntry> entries = new();
            if (GameModeManager.IsRunning)
            {
                IGameMode running = GameModeManager.Current;
                entries.Add(new MenuEntry(SelectAction: GameModeManager.Stop,
                                          Title: $"Leave {running.DisplayName}",
                                          Description: "Ends the game and returns to normal SEE.",
                                          EntryColor: Color.red));
                return entries;
            }

            // TODO: Remove this demo entry once the real player size can be detected.
            PlayerScale other = demoScale == PlayerScale.Big ? PlayerScale.Small : PlayerScale.Big;
            entries.Add(new MenuEntry(SelectAction: () => demoScale = other,
                                      Title: $"Demo: pretend to be a {other.ToString().ToLower()} player",
                                      Description: $"Only for testing: shows the game modes for a {other.ToString().ToLower()} player. "
                                                   + "Open the menu again afterwards.",
                                      EntryColor: Color.blue));

            foreach (IGameMode mode in GameModeManager.AvailableFor(CurrentScale()))
            {
                entries.Add(new MenuEntry(SelectAction: () => GameModeManager.Start(mode),
                                          Title: mode.DisplayName,
                                          Description: mode.Description,
                                          EntryColor: Color.gray));
            }
            if (entries.Count == 0)
            {
                entries.Add(new MenuEntry(SelectAction: () => { },
                                          Title: "No game modes available",
                                          Description: "There is no game mode for the current view.",
                                          Enabled: false));
            }
            return entries;
        }

        /// <summary>
        /// Returns the current size of the player.
        ///
        /// TODO: Ask Batuhan how to find out whether the player is currently
        /// small (inside the city after pressing his key) or big (normal SEE).
        /// </summary>
        /// <returns>The current player size.</returns>
        private static PlayerScale CurrentScale()
        {
            return demoScale;
        }

        /// <summary>
        /// The player size used until the real size can be detected.
        /// Can be switched in the menu for demonstration purposes.
        /// </summary>
        private static PlayerScale demoScale = PlayerScale.Big;
    }
}
