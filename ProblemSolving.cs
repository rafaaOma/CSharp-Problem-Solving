using System;
using System.Collections.Generic;

public class ProblemSolving
{
    // Day 1 - Best Time to Buy and Sell Stock
    // Time Complexity: O(n²), Space Complexity: O(1)
    public int MaxProfit(int[] prices) //nested loops for counting defferance price between different days and return max profit
    {
        int maxProfit = 0;
        for (int i = 0; i < prices.Length; i++)
        {
            for (int j = i + 1; j < prices.Length; j++)
            {
                int currentPrice = prices[j] - prices[i];
                if (currentPrice > maxProfit)
                {
                    maxProfit = currentPrice;
                }
            }
        }
        return maxProfit;
    }

    // Day 2 - Best Time to Buy and Sell Stock
    // Time Complexity: O(n), Space Complexity: O(1)
    public int MaxProfitshortmethod(int[] prices) //optimizing time complexity for counting difference price between different days and return max profit
    {
        int maxProfit = 0;
        int minprice = prices[0];
        for (int i = 0; i < prices.Length; i++)
        {
            int currnetp = prices[i] - minprice;
            if (prices[i] < minprice)
            {
                minprice = prices[i];
            }

            if (currnetp > maxProfit)
                maxProfit = currnetp;
        }
        return maxProfit;
    }
}