using System;
using System.Collections.Generic;

public class InterviewQuestionsUnique
{
    public static int FirstUniqChar(string s)
    {
        // Edge case: empty string
        if (string.IsNullOrEmpty(s)) return -1;

        // Step 1: Count frequencies of each character
        Dictionary<char, int> charCounts = new Dictionary<char, int>();
        foreach (char c in s)
        {
            if (charCounts.ContainsKey(c))
                charCounts[c]++;
            else
                charCounts[c] = 1;
        }

        // Step 2: Find the first character with a count of 1
        for (int i = 0; i < s.Length; i++)
        {
            if (charCounts[s[i]] == 1)
            {
                return i;
            }
        }

        return -1;
    }

    public static void Main()
    {
        Console.WriteLine(FirstUniqChar("leetcode"));     // Output: 0 (The 'l' is unique)
        Console.WriteLine(FirstUniqChar("loveleetcode")); // Output: 2 (The 'v' is unique)
        Console.WriteLine(FirstUniqChar("aabb"));         // Output: -1 (No unique characters)
    }
}
