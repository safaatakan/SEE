using System;
using SEE.UI.Notification;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A placeholder for the Racing game mode of a small player, only used to
    /// demonstrate the game mode menu. After a 3-2-1 start, a stopwatch runs
    /// until the player presses Enter at the "finish line". The real race
    /// (checkpoints, grappling hook, wall run) is to be plugged in here by
    /// implementing the same <see cref="IGameMode"/> interface.
    /// </summary>
    public class RacingDemoGameMode : IGameMode
    {
        /// <summary>
        /// The key that stops the stopwatch.
        /// </summary>
        private const Key finishKey = Key.Enter;

        /// <summary>
        /// The time (<see cref="Time.time"/>) at which the race starts.
        /// </summary>
        private float raceStart;

        /// <summary>
        /// The number of the last countdown step that was announced (3, 2, 1, 0).
        /// </summary>
        private int lastStep;

        /// <summary>
        /// Whether the race has started.
        /// </summary>
        private bool running;

        /// <inheritdoc/>
        public string DisplayName => "Racing (Demo)";

        /// <inheritdoc/>
        public string Description => "Placeholder for the race of a small player: press Enter at the finish.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => scale == PlayerScale.Small;

        /// <inheritdoc/>
        public void StartMode()
        {
            running = false;
            lastStep = 4;
            raceStart = Time.time + 3f;
            GameModeTicker.Tick += OnTick;
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            GameModeTicker.Tick -= OnTick;
        }

        /// <summary>
        /// Runs the start countdown and then waits for the finish key.
        /// </summary>
        private void OnTick()
        {
            if (!running)
            {
                int step = Mathf.CeilToInt(raceStart - Time.time);
                if (step < lastStep && step > 0)
                {
                    lastStep = step;
                    ShowNotification.Info("Racing", step.ToString(), 1f);
                }
                else if (step <= 0)
                {
                    running = true;
                    ShowNotification.Success("Racing", "GO! Press Enter at the finish line.", 3f);
                }
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard[finishKey].wasPressedThisFrame)
            {
                float seconds = Time.time - raceStart;
                ShowNotification.Success("Racing", $"Finished in {seconds:F2} seconds.", 6f);
                Finished?.Invoke();
            }
        }

        /// <summary>
        /// Registers this game mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new RacingDemoGameMode());
        }
    }
}
