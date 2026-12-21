public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        // Store each previously encountered number and its index.
        Dictionary<int, int> seen = new();

        for (int i = 0; i < nums.Length; i++)
        {
            // Calculate the number we need.
            int complement = target - nums[i];

            // Check if we've already encountered that number.
            if (seen.ContainsKey(complement))
            {
                return [seen[complement], i];
            }

            // Remember the current number and its index.
            seen[nums[i]] = i;
        }

        throw new InvalidOperationException("No solution found.");
    }
}

