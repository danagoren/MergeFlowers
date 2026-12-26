using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Collections;
using System.Globalization;

public class LeaderboardAPI : MonoBehaviour
{
    private const string SERVER_URL = "https://dana1998.pythonanywhere.com";

    [SerializeField] private Text[] _playerNameTexts = new Text[5];
    [SerializeField] private Text[] _playerXpTexts = new Text[5];

    public IEnumerator SubmitScore(string username, int xp)
    {
        ScoreData data = new ScoreData(username, xp);
        string json = JsonUtility.ToJson(data);
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(SERVER_URL + "/submit", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
                Debug.Log("Score submitted: " + request.downloadHandler.text);
            else
                Debug.LogError("Submit failed: " + request.error);
        }
    }

    public IEnumerator GetLeaderboard()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(SERVER_URL + "/leaderboard"))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string response = request.downloadHandler.text;
                Debug.Log("Leaderboard: " + response);
                UpdateLeaderboard(response);
            }
            else
                Debug.LogError("Get leaderboard failed: " + request.error);
        }
    }

    private void UpdateLeaderboard(string json)
    {
        try
        {
            string wrappedJson = "{\"entries\":" + json + "}";
            LeaderboardResponse response = JsonUtility.FromJson<LeaderboardResponse>(wrappedJson);
            LeaderboardEntry[] entries = response != null && response.entries != null
                ? response.entries
                : Array.Empty<LeaderboardEntry>();

            Array.Sort(entries, (left, right) => ParseXp(right?.xp).CompareTo(ParseXp(left?.xp)));

            int rowCount = Mathf.Max(_playerNameTexts?.Length ?? 0, _playerXpTexts?.Length ?? 0);
            for (int i = 0; i < rowCount; i++)
            {
                LeaderboardEntry entry = i < entries.Length && i < 5 ? entries[i] : null;

                if (_playerNameTexts != null && i < _playerNameTexts.Length && _playerNameTexts[i] != null)
                    _playerNameTexts[i].text = string.IsNullOrWhiteSpace(entry?.username)
                        ? "-"
                        : entry.username;

                if (_playerXpTexts != null && i < _playerXpTexts.Length && _playerXpTexts[i] != null)
                    _playerXpTexts[i].text = string.IsNullOrWhiteSpace(entry?.xp)
                        ? "-"
                        : entry.xp;
            }
        }
        catch (Exception exception)
        {
            Debug.LogError("Could not parse leaderboard response: " + exception.Message, this);
        }
    }

    private static int ParseXp(string xp)
    {
        int.TryParse(xp, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value);
        return value;
    }

    [System.Serializable]
    public class ScoreData
    {
        public string username;
        public int xp;

        public ScoreData(string username, int xp)
        {
            this.username = username;
            this.xp = xp;
        }
    }

    [Serializable]
    private class LeaderboardResponse
    {
        public LeaderboardEntry[] entries;
    }

    [Serializable]
    private class LeaderboardEntry
    {
        public string username;
        public string xp;
    }
}
