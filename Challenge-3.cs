// Question 3: Valid Anagram
// Difficulty: Easy

// Given two strings `s` and `t`, return true if `t` is an anagram of `s`, and false otherwise.

// An anagram is a word formed by rearranging the letters of another word.

// Example 1:
// Input:  s = "anagram", t = "nagaram"
// Output: true

// Example 2:
// Input:  s = "rat", t = "car"
// Output: false

using System.Collections.Generic;

// Count characters in s, subtract those in t, and check that all counts reach zero.
// Expected time O(s.Length + t.Length), extra space O(distinct characters in s).
public bool IsAnagram(string s, string t)
{
    Dictionary<char, int> word = new Dictionary<char, int>();
    foreach (var c in s)
    {
        if (word.TryGetValue(c, out int freq))
        {
            word[c] = freq + 1;
        }
        else
            word.Add(c, 1);
    }
    foreach (var c in t)
    {
        if (word.TryGetValue(c, out int freq))
        {
            if (freq == 0)
                return false;

            word[c] = freq - 1;
        }
        else
            return false;
    }
    foreach (var entry in word)
    {
        if (entry.Value != 0)
            return false;
    }
    return true;
}
