using System;

public class ScoreManager
{
    public event Action<int> OnCurrentScoreChanged;

    public int CurrentScore { get; private set; }

    /*public void start()
    {
        ResetScore();
    }*/

    public ScoreManager()
    {
        CurrentScore = 0;
    }

    public void AddScore(int amount)
    {
        CurrentScore += amount;
        OnCurrentScoreChanged?.Invoke(CurrentScore);
    }

    public void ResetScore()
    {
        CurrentScore = 0;
    }
}
