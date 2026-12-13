using System;
using System.Collections.Generic;

char[][] matrix =
    {
    new char[] { '1', '0', '1', '0', '0' },
    new char[] { '1', '0', '1', '1', '1' },
    new char[] { '1', '1', '1', '1', '1' },
    new char[] { '1', '0', '0', '1', '0' }
    };

Solution solution = new Solution();

Console.WriteLine(solution.MaximalRectangle(matrix));

public class Solution
{
    public int MaximalRectangle(char[][] matrix)
    {
        if (matrix == null || matrix.Length == 0)
            return 0;

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        int[] heights = new int[cols];
        int maxArea = 0;

        for (int r = 0; r < rows; r++)
        {
            // Build histogram heights for the current row
            for (int c = 0; c < cols; c++)
            {
                heights[c] = matrix[r][c] == '1'
                    ? heights[c] + 1
                    : 0;
            }

            // Find largest rectangle in histogram
            Stack<int> stack = new Stack<int>();

            for (int c = 0; c <= cols; c++)
            {
                int currentHeight = c == cols ? 0 : heights[c];

                while (stack.Count > 0 &&
                       heights[stack.Peek()] > currentHeight)
                {
                    int height = heights[stack.Pop()];

                    int width = stack.Count == 0
                        ? c
                        : c - stack.Peek() - 1;

                    maxArea = Math.Max(maxArea, height * width);
                }

                stack.Push(c);
            }
        }

        return maxArea;
    }
}
