//Given an array of integers nums and an integer target,
//return indices of the two numbers such that they add up to target.

int targetNum = 9;
int[] numArray = { 2, 8, 11, 15 };

FindIndiciesOfTwoNumbersThatAddToTarget(numArray, targetNum);

static void FindIndiciesOfTwoNumbersThatAddToTarget(int[] nums, int target)
{
    // Solution using nested loops
    for (int i = 0; i < nums.Length; i++)
    {
        for (int j = i + 1; j < nums.Length; j++)
        {
            if (nums[i] + nums[j] == target)
            {
                Console.WriteLine($"Indices: [{i}, {j}] add to {target}.");
                return;
            }
        }
    }
    Console.WriteLine("No two numbers add up to the target.");

    /*
     * Solution using dictionary suggested by AI
     * var dict = new Dictionary<int, int>();
    for (int i = 0; i < nums.Length; i++)
    {
        int complement = target - nums[i];
        if (dict.ContainsKey(complement))
        {
            Console.WriteLine($"Indices: [{dict[complement]}, {i}]");
            return;
        }
        dict[nums[i]] = i;
    }
    Console.WriteLine("No two numbers add up to the target.");
    */
}
