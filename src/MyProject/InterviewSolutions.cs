using System.Collections.Generic;

public class InterviewSolutions {

    public static char FindFirstNonRepeatedChar(string str) {
        if (string.IsNullOrEmpty(str)) {
            return '\0';
        }

        Dictionary<char, int> charCountMap = new Dictionary<char, int>();

        // Count frequencies of each character.
        foreach (char c in str) {
            if (charCountMap.ContainsKey(c)) {
                charCountMap[c]++;
            }
            else {
                charCountMap[c] = 1;
            }
        }

        // Scan the original string to preserve character order.
        foreach (char c in str) {
            if (charCountMap[c] == 1) {
                return c;
            }
        }

        return '\0'; // Return the null character if all characters repeat.
    }
}