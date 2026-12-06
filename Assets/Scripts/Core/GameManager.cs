using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TapRush.Gameplay;
using TapRush.Network;

namespace TapRush.Core
{
    [RequireComponent(typeof(UIDocument))]
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameConfigSO config;
        [SerializeField] private TargetSpawner spawner;
        [SerializeField] private LeaderboardService leaderboardService;

        private VisualElement startPanel, hudPanel, gameOverPanel, leaderboardContainer;
        private Label scoreLabel, timerLabel, finalScoreLabel, syncBadge;
        private TextField nameInput;
        private Button playButton, submitButton, replayButton;

        private int currentScore;
        private float remainingTime;
        private bool isPlaying;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            startPanel = root.Q<VisualElement>("StartPanel");
            hudPanel = root.Q<VisualElement>("HudPanel");
            gameOverPanel = root.Q<VisualElement>("GameOverPanel");
            leaderboardContainer = root.Q<VisualElement>("LeaderboardContainer");

            scoreLabel = root.Q<Label>("ScoreLabel");
            timerLabel = root.Q<Label>("TimerLabel");
            finalScoreLabel = root.Q<Label>("FinalScoreLabel");
            syncBadge = root.Q<Label>("SyncBadge");
            nameInput = root.Q<TextField>("NameInput");

            playButton = root.Q<Button>("PlayButton");
            submitButton = root.Q<Button>("SubmitButton");
            replayButton = root.Q<Button>("ReplayButton");

            playButton.clicked += StartGame;
            replayButton.clicked += StartGame;
            submitButton.clicked += HandleSubmitScore;
            spawner.OnTargetScored += HandleScored;

            ShowOnly(startPanel);
        }

        private void OnDisable()
        {
            if (playButton != null) playButton.clicked -= StartGame;
            if (replayButton != null) replayButton.clicked -= StartGame;
            if (submitButton != null) submitButton.clicked -= HandleSubmitScore;
            if (spawner != null) spawner.OnTargetScored -= HandleScored;
        }

        private void Update()
        {
            if (!isPlaying) return;

            remainingTime -= Time.deltaTime;
            timerLabel.text = $"TIME: {Mathf.Max(0f, remainingTime):0.0}s";

            if (remainingTime <= 0f)
            {
                EndGame();
            }
        }

        private void StartGame()
        {
            currentScore = 0;
            remainingTime = config.roundDurationSeconds;
            isPlaying = true;

            scoreLabel.text = "SCORE: 0";
            submitButton.SetEnabled(true);
            ShowOnly(hudPanel);
            spawner.StartSpawning();
        }

        private void HandleScored(int points)
        {
            if (!isPlaying) return;
            currentScore += points;
            scoreLabel.text = $"SCORE: {currentScore}";
        }

        private void EndGame()
        {
            isPlaying = false;
            spawner.StopSpawning();

            finalScoreLabel.text = $"FINAL SCORE: {currentScore}";
            RenderLeaderboard(leaderboardService.GetCachedLeaderboard());
            ShowOnly(gameOverPanel);
        }

        private void HandleSubmitScore()
        {
            submitButton.SetEnabled(false);
            leaderboardService.SubmitScore(nameInput.value, currentScore, entries =>
            {
                syncBadge.text = leaderboardService.LastSyncOnline ? "API SYNCED" : "OFFLINE CACHED";
                RenderLeaderboard(entries);
            });
        }

        private void RenderLeaderboard(List<LeaderboardEntry> entries)
        {
            leaderboardContainer.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                var row = new Label($"#{i + 1}   {entries[i].playerName}   —   {entries[i].score}");
                row.AddToClassList("lb-row");
                leaderboardContainer.Add(row);
            }
        }

        private void ShowOnly(VisualElement target)
        {
            startPanel.AddToClassList("hidden");
            hudPanel.AddToClassList("hidden");
            gameOverPanel.AddToClassList("hidden");
            target.RemoveFromClassList("hidden");
        }
    }
}