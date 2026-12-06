using UnityEngine;

namespace TapRush.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "TapRush/Game Config")]
    public class GameConfigSO : ScriptableObject
    {
        [Header("Gameplay Rules")]
        public float roundDurationSeconds = 20f;
        public float spawnIntervalSeconds = 0.55f;
        public float orbLifetimeSeconds = 1.6f;
        public int pointsPerHit = 100;

        [Header("Pool Settings")]
        public int defaultPoolCapacity = 15;
        public int maxPoolSize = 40;

        [Header("Leaderboard API")]
        [Tooltip("Endpoint mock REST API (JSONPlaceholder / MockAPI / server lokal)")]
        public string leaderboardEndpoint = "https://jsonplaceholder.typicode.com/posts";
        public int requestTimeoutSeconds = 5;
    }
}