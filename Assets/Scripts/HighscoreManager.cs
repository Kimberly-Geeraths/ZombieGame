using UnityEngine;
using TMPro;
public class HighscoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text normalHighscore;
    [SerializeField] private TMP_Text hardHighscore;

    public void SaveHighscore(float time, bool easyMode)
    {
        string difficulty = easyMode ? "Normal" : "Hard";
        for (int i = 1; i <= 5; i++)
        {
            string key = difficulty + "Highscore" + i;

            float savedTime = PlayerPrefs.GetFloat(key, float.MaxValue);

            if (time < savedTime)
            {
                for (int j = 5; j > i; j--)
                {
                    float previousTime = PlayerPrefs.GetFloat(difficulty + "Highscore" + (j - 1), float.MaxValue);

                    if (previousTime != float.MaxValue)
                    {
                        PlayerPrefs.SetFloat(difficulty + "Highscore" + j, previousTime);
                    }
                    else
                    {
                        PlayerPrefs.DeleteKey(difficulty + "Highscore" + j);
                    }
                }

                PlayerPrefs.SetFloat(key, time);
                PlayerPrefs.Save();
                break;
            }
        }
    }

    public void ShowHighscores()
    {
        normalHighscore.text = "NORMAL\n" + GetHighscores("Normal");
        hardHighscore.text = "HARD\n" + GetHighscores("Hard");

    }

    private string GetHighscores(string difficulty)
    {
        string scores = "";

        for (int i = 1; i <= 5; i++)
        {
            string key = difficulty + "Highscore" + i;

            if (PlayerPrefs.HasKey(key) &&
            PlayerPrefs.GetFloat(key) != float.MaxValue)
            {
                float time = PlayerPrefs.GetFloat(key);

                int minutes = (int)(time / 60);
                int seconds = (int)(time % 60);

                scores += i + ". " +
                minutes.ToString("00") + ":" +
                seconds.ToString("00") + "\n";
            }
            else
            {
                scores += i + ". --:--\n";
            }
        }
        return scores;
    }

    public float GetBestTime(bool easyMode)
    {
        string difficulty = easyMode ? "Normal" : "Hard";
        return PlayerPrefs.GetFloat(difficulty + "Highscore1", float.MaxValue);
    }
}
