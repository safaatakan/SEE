using System;
using SEE.UI.Notification;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A placeholder for the Bomb Defusal game mode of big players, only used
    /// to demonstrate the game mode menu. A bomb ticks for 40 seconds; the player
    /// has to cut the right one of three wires with the keys 1, 2 and 3.
    /// The real game (bomb in the city, one player defuses, one advises) is to
    /// be plugged in here by implementing the same <see cref="IGameMode"/> interface.
    /// </summary>
    public class BombDefusalDemoGameMode : IGameMode
    {
        /// <summary>
        /// Seconds until the bomb explodes.
        /// </summary>
        private const float fuseSeconds = 40f;

        /// <summary>
        /// The keys for the three wires.
        /// </summary>
        private static readonly Key[] wireKeys = { Key.Digit1, Key.Digit2, Key.Digit3 };

        /// <summary>
        /// The index (0 to 2) of the wire that defuses the bomb.
        /// </summary>
        private int correctWire;

        /// <summary>
        /// The time (<see cref="Time.time"/>) at which the bomb explodes.
        /// </summary>
        private float explodeTime;

        /// <summary>
        /// Whether the warning for the last ten seconds was already shown.
        /// </summary>
        private bool warned;

        /// <inheritdoc/>
        public string DisplayName => "Bomb Defusal (Demo)";

        /// <inheritdoc/>
        public string Description => "Placeholder: cut the right wire (1, 2 or 3) within 40 seconds.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => scale == PlayerScale.Big;

        /// <inheritdoc/>
        public void StartMode()
        {
            correctWire = UnityEngine.Random.Range(0, wireKeys.Length);
            explodeTime = Time.time + fuseSeconds;
            warned = false;
            GameModeTicker.Tick += OnTick;
            ShowNotification.Info("Bomb Defusal",
                                  $"The bomb explodes in {fuseSeconds:F0} seconds. Cut a wire: press 1, 2 or 3.",
                                  6f);
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            GameModeTicker.Tick -= OnTick;
        }

        /// <summary>
        /// Checks the fuse and the wire keys every frame.
        /// </summary>
        private void OnTick()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                for (int i = 0; i < wireKeys.Length; i++)
                {
                    if (keyboard[wireKeys[i]].wasPressedThisFrame)
                    {
                        if (i == correctWire)
                        {
                            ShowNotification.Success("Bomb Defusal", "Bomb defused. Well done!", 5f);
                        }
                        else
                        {
                            ShowNotification.Error("Bomb Defusal", "Wrong wire. BOOM!", 5f);
                        }
                        Finished?.Invoke();
                        return;
                    }
                }
            }

            float remaining = explodeTime - Time.time;
            if (!warned && remaining <= 10f)
            {
                warned = true;
                ShowNotification.Warn("Bomb Defusal", "10 seconds left!", 3f);
            }
            if (remaining <= 0f)
            {
                ShowNotification.Error("Bomb Defusal", "Time is up. BOOM!", 5f);
                Finished?.Invoke();
            }
        }

        /// <summary>
        /// Registers this game mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new BombDefusalDemoGameMode());
        }
    }
}
