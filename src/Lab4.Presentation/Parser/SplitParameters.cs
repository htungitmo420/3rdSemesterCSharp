namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public class SplitParameters
{
    public static string[] Split(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Array.Empty<string>();

        var parameters = new List<string>();
        bool inQuotes = false;
        var currentParameter = new System.Text.StringBuilder();

        foreach (char c in input)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            // If we're not inside quotes and we hit whitespace, finalize the current parameter
            if (!inQuotes && char.IsWhiteSpace(c))
            {
                if (currentParameter.Length > 0)
                {
                    parameters.Add(currentParameter.ToString());
                    currentParameter.Clear();
                }
            }
            else
            {
                currentParameter.Append(c);
            }
        }

        if (currentParameter.Length > 0)
        {
            parameters.Add(currentParameter.ToString());
        }

        return parameters.ToArray();
    }
}
