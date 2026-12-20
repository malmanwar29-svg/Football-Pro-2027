using UnityEngine;
using UnityEngine.Events;

namespace FootballPro2027
{
    public class MatchManagerV19 : MonoBehaviour
    {
        public static MatchManagerV19 Instance { get; private set; }

        [Header("Match")]
        [Min(1f)] public float matchDurationSeconds = 300f;
        public bool startOnPlay = true;
        public UnityEvent<int, int> onScoreChanged;
        public UnityEvent onMatchEnded;

        public int HomeScore { get; private set; }
        public int AwayScore { get; private set; }
        public float RemainingTime { get; private set; }
        public bool IsRunning { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            RemainingTime = matchDurationSeconds;
        }

        private void Start()
        {
            if (startOnPlay) StartMatch();
        }

        private void Update()
        {
            if (!IsRunning) return;
            RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
            if (RemainingTime <= 0f)
            {
                IsRunning = false;
                onMatchEnded?.Invoke();
            }
        }

        public void StartMatch()
        {
            RemainingTime = matchDurationSeconds;
            IsRunning = true;
        }

        public void PauseMatch() => IsRunning = false;
        public void ResumeMatch() { if (RemainingTime > 0f) IsRunning = true; }

        public void AddGoal(bool homeTeam)
        {
            if (!IsRunning) return;
            if (homeTeam) HomeScore++; else AwayScore++;
            onScoreChanged?.Invoke(HomeScore, AwayScore);
        }

        public void ResetMatch()
        {
            HomeScore = 0;
            AwayScore = 0;
            RemainingTime = matchDurationSeconds;
            IsRunning = false;
            onScoreChanged?.Invoke(HomeScore, AwayScore);
        }
    }
}
