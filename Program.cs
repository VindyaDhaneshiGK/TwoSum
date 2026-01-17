// See https://aka.ms/new-console-template for more information
int[] TwoSum(int[] nums,int target)
{
    Dictionary<int, int> map = new();
    for (int i = 0; i < nums.Length; i++)
    {
        int diff = target - nums[i];
        if (map.ContainsKey(diff))
        {
            return new int[] { map[diff], i };
        }
        if (!map.ContainsKey(nums[i]))
        {
            map.Add(nums[i],i);
        }

    }

return Array.Empty<int>();
}
int[] result = TwoSum(new int[]{2,7,9,3,4},9);
if(result!=null && result.Length>0)
{
    Console.WriteLine("Resulting Two Sum Indexses are as follows:");
    Console.WriteLine("-----");
    foreach (var item in result)
    {
        Console.WriteLine(item);
        Console.WriteLine("-----" );
    }
}
Console.WriteLine("-----");
Console.WriteLine("Two Sum Puzzel by Vindya!");
