using System;
using CodingPractice.Inteface;
using CodingPractice.Helpers;

namespace CondingPractice.Questions.Strings
{
    ///Summery
    /// 1️⃣ Find Longest Streak of a Character in a String
    /// Input: "aaabbccccddeeeeef"
    /// Output: "e" → length 5
    /// Return both character and length.

    public class LongestCharStreak : ICodingQuestion
    {
        public void Execute()
        {
            ConsoleHelpers.WriteHeader("Q1 - Longest Streak of a Character in a string");

            string input = "aaabbccccddeeeeef";
            var (char, len) = FindLongestStreak(input);

            Console.WriteLine($"Input : {input}");
            Console.WriteLine($"Char  : '{ch}'");
            Console.WriteLine($"Length : {len}");
        }

        private static (char ch, int length) FindLongestStreak(string s)
        {
            if (string.IsNullOrEmpty(s))
            return ('\0', 0);

            char maxChar = s[0];
            int maxLen = 1;

            char currentChar = s[0];
            int currentLen = 1;

            for (int i = 1; i < s.Length; i++)
            {
                if (s[i] == currentChar)
                {
                    currentLen++;
                }
                else
                {
                    if (currentLen > maxLen)
                    {
                        maxLen = currentLen;
                        maxChar = currentChar;
                    }

                    currentChar = s[i];
                    currentLen = 1;
                }
            }

            // Check last streak
            if (currentLen > maxLen)
            {
                maxLen = currentLen;
                maxChar = currentChar;
            }
            return (maxChar, maxLen);
        }
    }
}