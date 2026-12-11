// Question 5: Best Time to Buy and Sell Stock
// Difficulty: Easy

// You are given an array `prices` where `prices[i]` is the price of a stock on day `i`.

// You want to maximize your profit by choosing one day to buy and a different day in the future to sell.

// Return the maximum profit. If no profit is possible, return 0.

// Example 1:
// Input:  [7, 1, 5, 3, 6, 4]
// Output: 5

// Explanation: Buy at 1 and sell at 6.

// Example 2:
// Input:  [7, 6, 4, 3, 1]
// Output: 0

// Implement:
public int MaxProfit(int[] prices)
{
    if (prices.Length < 2)
        return 0;

    int minPrice = prices[0];
    int maxProfit = 0;

    for (int i = 1; i < prices.Length; i++)
    {
        int profit = prices[i] - minPrice;

        if (profit > maxProfit)
            maxProfit = profit;

        if (prices[i] < minPrice)
            minPrice = prices[i];
    }

    return maxProfit;
}
