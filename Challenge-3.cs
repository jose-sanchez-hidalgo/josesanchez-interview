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

// Implement:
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
            word.Add(s, 1);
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
    foreach (var t in word)
    {
        if (t.Value != 0)
            return false;
    }
    return true;
    // Your code
}
