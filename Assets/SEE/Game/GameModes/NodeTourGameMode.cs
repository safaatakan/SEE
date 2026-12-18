using System;
using System.Collections.Generic;
using System.Linq;
using SEE.GraphElementRefs;
using SEE.Graphs;
using SEE.UI.Notification;
using UnityEngine;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A demo game mode that reads from the code city: every few seconds the name
    /// of a random class is announced as the next stop of a sightseeing tour.
    /// Shows that a game mode can access the loaded city. Ends after a fixed
    /// number of stops.
    /// </summary>
    public class NodeTourGameMode : IGameMode
    {
        /// <summary>
        /// Number of stops of the tour.
        /// </summary>
        private const int stops = 5;

        /// <summary>
        /// Seconds between two stops.
        /// </summary>
        private const float secondsPerStop = 8f;

        /// <summary>
        /// The leaf nodes the stops are chosen from.
        /// </summary>
        private List<Node> candidates;

        /// <summary>
        /// The number of stops announced so far.
        /// </summary>
        private int announced;

        /// <summary>
        /// The time (<see cref="Time.time"/>) of the next announcement.
        /// </summary>
        private float nextTime;

        /// <inheritdoc/>
        public string DisplayName => "Node Tour";

        /// <inheritdoc/>
        public string Description => "Visit five random classes of the city, one every few seconds.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => true;

        /// <inheritdoc/>
        public void StartMode()
        {
            candidates = UnityEngine.Object.FindObjectsByType<NodeRef>(FindObjectsSortMode.None)
                .Where(nodeRef => nodeRef.Value != null && nodeRef.Value.IsLeaf())
                .Select(nodeRef => nodeRef.Value)
                .ToList();
            if (candidates.Count == 0)
            {
                ShowNotification.Warn("Node Tour", "There is no code city with classes in this scene.");
                Finished?.Invoke();
                return;
            }
            announced = 0;
            nextTime = Time.time;
            GameModeTicker.Tick += OnTick;
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            GameModeTicker.Tick -= OnTick;
            candidates = null;
        }

        /// <summary>
        /// Announces the next stop when it is due.
        /// </summary>
        private void OnTick()
        {
            if (Time.time < nextTime)
            {
                return;
            }
            if (announced >= stops)
            {
                ShowNotification.Success("Node Tour", "The tour is over. Thanks for visiting!", 5f);
                Finished?.Invoke();
                return;
            }
            Node stop = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            string name = string.IsNullOrEmpty(stop.SourceName) ? stop.ID : stop.SourceName;
            announced++;
            ShowNotification.Info($"Stop {announced} of {stops}", $"Go to: {name}", secondsPerStop);
            nextTime = Time.time + secondsPerStop;
        }

        /// <summary>
        /// Registers this game mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new NodeTourGameMode());
        }
    }
}
