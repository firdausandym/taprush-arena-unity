using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using TapRush.Core;

namespace TapRush.Network
{
    public class LeaderboardService : MonoBehaviour
    {
        [SerializeField] private GameConfigSO config;

        private const string CacheKey = "TAPRUSH_LEADERBOARD_CACHE";
        public bool LastSyncOnline { get; private set; }

        public void SubmitScore(string playerName, int score, Action<List<LeaderboardEntry>> onComplete)
        {
            StartCoroutine(SubmitRoutine(playerName, score, onComplete));
        }

        private IEnumerator SubmitRoutine(string playerName, int score, Action<List<LeaderboardEntry>> onComplete)
        {
            string cleanName = string.IsNullOrWhiteSpace(playerName) ? "GUEST" : playerName.Trim().ToUpper();
            var payload = new LeaderboardPayload { title = cleanName, body = score };
            string jsonBody = JsonUtility.ToJson(payload);

            using (var req = new UnityWebRequest(config.leaderboardEndpoint, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
                req.uploadHandler = new UploadHandlerRaw(bodyRaw);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                req.timeout = config.requestTimeoutSeconds;

                yield return req.SendWebRequest();
                LastSyncOnline = req.result == UnityWebRequest.Result.Success;
            }

            List<LeaderboardEntry> updated = UpdateLocalLeaderboard(cleanName, score);
            onComplete?.Invoke(updated);
        }

        public List<LeaderboardEntry> GetCachedLeaderboard()
        {
            string raw = PlayerPrefs.GetString(CacheKey, string.Empty);
            if (string.IsNullOrEmpty(raw))
            {
                return new List<LeaderboardEntry>
                {
                    new LeaderboardEntry { playerName = "EXD", score = 1800 },
                    new LeaderboardEntry { playerName = "ANDY", score = 1500 },
                    new LeaderboardEntry { playerName = "NOVA", score = 1200 }
                };
            }

            var wrapper = JsonUtility.FromJson<LeaderboardListWrapper>(raw);
            return wrapper != null ? wrapper.entries : new List<LeaderboardEntry>();
        }

        private List<LeaderboardEntry> UpdateLocalLeaderboard(string playerName, int score)
        {
            var list = GetCachedLeaderboard();
            list.Add(new LeaderboardEntry { playerName = playerName, score = score });

            var top5 = list
                .OrderByDescending(e => e.score)
                .Take(5)
                .ToList();

            string serialized = JsonUtility.ToJson(new LeaderboardListWrapper { entries = top5 });
            PlayerPrefs.SetString(CacheKey, serialized);
            PlayerPrefs.Save();

            return top5;
        }
    }
}