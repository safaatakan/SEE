using System;
using UnityEngine;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// Gives game modes (which are plain C# classes, not <see cref="MonoBehaviour"/>s)
    /// a way to be called once per frame while they are running.
    /// A game mode subscribes to <see cref="Tick"/> in <see cref="IGameMode.StartMode"/>
    /// and unsubscribes in <see cref="IGameMode.StopMode"/>.
    /// </summary>
    public class GameModeTicker : MonoBehaviour
    {
        /// <summary>
        /// Raised once per frame.
        /// </summary>
        public static event Action Tick;

        /// <summary>
        /// Creates the ticker once when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOnLoad()
        {
            GameObject gameObject = new("Game Mode Ticker");
            DontDestroyOnLoad(gameObject);
            gameObject.AddComponent<GameModeTicker>();
        }

        /// <summary>
        /// Forwards the frame update to all subscribed game modes.
        /// </summary>
        private void Update()
        {
            Tick?.Invoke();
        }
    }
}
