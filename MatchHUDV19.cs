using UnityEngine;
using UnityEngine.UI;

namespace FootballPro2027
{
    public class MatchHUDV19 : MonoBehaviour
    {
        public Text scoreText;
        public Text timerText;

        private void Update()
        {
            if (!MatchManagerV19.Instance) return;
            var match = MatchManagerV19.Instance;
            if (scoreText) scoreText.text = $"{match.HomeScore} - {match.AwayScore}";
            if (timerText)
            {
                int seconds = Mathf.CeilToInt(match.RemainingTime);
                timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
            }
        }
    }
}
