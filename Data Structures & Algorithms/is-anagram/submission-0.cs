public class Solution {
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> counts = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (counts.ContainsKey(c))
            {
                counts[c]++;
            }
            else
            {
                counts.Add(c, 1);
            }
        }

        foreach (char c in t)
        {
            if (!counts.ContainsKey(c) || counts[c] == 0)
            {
                return false;
            }

            counts[c]--;
        }

        return true;
    }
}
