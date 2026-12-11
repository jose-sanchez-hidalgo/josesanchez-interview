// Question 2: Contains Duplicate
// Difficulty: Easy

// Given an integer array `nums`, return true if any value appears at least twice. Return false if every element is unique.

// Example 1:
// Input:  [1, 2, 3, 1]
// Output: true

// Example 2:
// Input:  [1, 2, 3, 4]
// Output: false

// Example 3:
// Input:  [1, 1, 1, 3, 3, 4, 3, 2, 4, 2]
// Output: true

using System.Collections.Generic;

// Store each value in the dictionary and stop when a key is already present.
// Expected time O(n), extra space O(n).
public bool ContainsDuplicate(int[] nums)
{
    Dictionary<int, int> freq = new Dictionary<int, int>();
    foreach (var n in nums)
    {
        if (!freq.TryAdd(n, 1))
        {
            return true;
        }
    }

    return false;
}
