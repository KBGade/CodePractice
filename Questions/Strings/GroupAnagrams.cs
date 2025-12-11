using System;
using System.Collections.Generic;
using System.Linq;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Strings
{
    /// summery
    /// 2️⃣ Group Anagrams Using Dictionary + Sorting
    /// Input: ["eat","tea","tan","ate","nat","bat"]
    /// Output: List of grouped anagrams.
    public class GroupAnagrams : ICodingQuestion
    {
        public void Execute()
        {
            ConsoleHelpers.WriteHeader("Q2 - Group Anagrams");
            string[] words = {"eat", "tea", "tan", "ate", "nat", "bat"};
            var group = Group(words);
            Console.WriteLine("Input: " + string.Join(", ", words));
            Console.WriteLine("Output: (groups): ");

            int i = 1;
            foreach (var g in groups)
            {
                Console.WriteLine($"Group {i++}: [{string.Join(", ", g)}]");
            }
        }

        private static List<List<string>> Group (string[] strs)
        {
            var dict = new Dictionary<string, List<string>>();
            foreach (var s in strs)
            {
                var chars = s.ToCharArray();
                Array.Sort(chars);
                string key = new string(chars);

                if (!dict.ContainsKey(key))
                {
                    dict[key] = new List<string>();
                }

                dict[key].Add(s);
            }

            return dict.Values.ToList();
        }
    }
}