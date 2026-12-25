static class ScoreParser
{
    // Условие: README.md, пункт 1.
    public static int ParseScore(string text)
    {
        string t = text.Trim();
        if (t == "")
            return 0;
        if (!int.TryParse(t, out int score) || score < 0 || score > 100)
            throw new FormatException("неверный балл: " + t);
        return score;
    }
}
