static class RowFormatter
{
    // Условие: README.md, пункт 2.
    public static string FormatRow(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 5)
            throw new FormatException($"полей {parts.Length}, а нужно 5");

        int a = ScoreParser.ParseScore(parts[2]);
        int b = ScoreParser.ParseScore(parts[3]);
        int c = ScoreParser.ParseScore(parts[4]);
        int average = (int)Math.Round((a + b + c) / 3.0);

        return $"Команда {parts[0].Trim()} ({parts[1].Trim()}): {average}";
    }
}   
