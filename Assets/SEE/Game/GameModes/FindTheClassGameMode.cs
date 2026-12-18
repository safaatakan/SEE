using System;
using System.Collections.Generic;
using System.Linq;
using SEE.Controls.Interactables;
using SEE.GraphElementRefs;
using SEE.Graphs;
using SEE.UI.Notification;
using UnityEngine;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A small educational game mode: the player is given the name of a random
    /// leaf node (e.g., a class or file) of a code city and has to find and select it.
    /// After a number of wrong guesses, the name of the containing node (e.g., the
    /// package) is given as a hint. The time needed is reported at the end.
    ///
    /// Meant as a first example of a game mode that teaches something about the
    /// structure of the code shown in the city.
    /// </summary>
    public class FindTheClassGameMode : IGameMode
    {
        /// <summary>
        /// Number of wrong guesses after which a hint is shown.
        /// </summary>
        private const int wrongGuessesUntilHint = 3;

        /// <summary>
        /// Seconds a notification stays on the screen.
        /// </summary>
        private const float notificationDuration = 8f;

        /// <summary>
        /// The game object of the node the player has to find.
        /// </summary>
        private GameObject target;

        /// <summary>
        /// The node the player has to find.
        /// </summary>
        private Node targetNode;

        /// <summary>
        /// The number of wrong guesses so far.
        /// </summary>
        private int wrongGuesses;

        /// <summary>
        /// The time (<see cref="Time.time"/>) at which the game was started.
        /// </summary>
        private float startTime;

        /// <inheritdoc/>
        public string DisplayName => "Find the Class";

        /// <inheritdoc/>
        public string Description => "Find the class whose name is given as fast as you can.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => scale == PlayerScale.Big;

        /// <inheritdoc/>
        public void StartMode()
        {
            List<NodeRef> candidates = UnityEngine.Object.FindObjectsByType<NodeRef>(FindObjectsSortMode.None)
                .Where(nodeRef => nodeRef.Value != null && nodeRef.Value.IsLeaf())
                .ToList();
            if (candidates.Count == 0)
            {
                ShowNotification.Warn("Find the Class", "There is no code city with classes in this scene.");
                Finished?.Invoke();
                return;
            }

            NodeRef chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            target = chosen.gameObject;
            targetNode = chosen.Value;
            wrongGuesses = 0;
            startTime = Time.time;

            InteractableObject.LocalAnySelectIn += OnSelected;
            ShowNotification.Info("Find the Class", $"Find and select: {NameOf(targetNode)}", notificationDuration);
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            InteractableObject.LocalAnySelectIn -= OnSelected;
            target = null;
            targetNode = null;
        }

        /// <summary>
        /// Called whenever the local player selects an object.
        /// Checks whether the selected object is the one to be found.
        /// </summary>
        /// <param name="selected">The object the player selected.</param>
        private void OnSelected(InteractableObject selected)
        {
            if (target == null || selected == null)
            {
                return;
            }
            if (selected.gameObject == target)
            {
                float seconds = Time.time - startTime;
                ShowNotification.Success("Found it!",
                                         $"You found {NameOf(targetNode)} in {seconds:F1} seconds "
                                         + $"with {wrongGuesses} wrong guess(es).",
                                         notificationDuration);
                Finished?.Invoke();
                return;
            }

            wrongGuesses++;
            string message = $"That is not {NameOf(targetNode)}. Keep looking!";
            if (wrongGuesses >= wrongGuessesUntilHint && targetNode.Parent != null)
            {
                message += $" Hint: it is inside {NameOf(targetNode.Parent)}.";
            }
            ShowNotification.Warn("Not quite", message, notificationDuration);
        }

        /// <summary>
        /// Returns a readable name of <paramref name="node"/>: its source name if
        /// it has one, otherwise its ID.
        /// </summary>
        /// <param name="node">The node whose name is requested.</param>
        /// <returns>The name of <paramref name="node"/>.</returns>
        private static string NameOf(Node node)
        {
            return string.IsNullOrEmpty(node.SourceName) ? node.ID : node.SourceName;
        }

        /// <summary>
        /// Registers this game mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new FindTheClassGameMode());
        }
    }
}
