
using AlgorithmsTest;

//1
static List<int> MaxSumInSubarray(int[] arr)
{
    int lastSum = 0, max = int.MinValue, s = 0, start = 0, end = 0;
    List<int> res = new List<int>();
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] > lastSum + arr[i])
        {
            lastSum = arr[i];
            s = i;
        }
        else
        {
            lastSum += arr[i];
        }
        if (lastSum > max)
        {
            max = lastSum;
            start = s;
            end = i;
        }
    }

    for (int i = start; i <= end; i++)
    {
        res.Add(arr[i]);
    }
    return res;
}
int[] arr = { -5, 1, -9, 6, 4, -2, 2, 1, 6, -7, 20, -10, 1 };
List<int> res = MaxSumInSubarray(arr);
Console.WriteLine("The subarray that produces the maximum sum:");
foreach (int i in res)
    Console.Write(i + " ");
Console.WriteLine();

//2
Map map = new Map(20);
map.Set(2, 6);
map.Set(4, 8);
map.Set(0, 7);
map.SetAll(1);
map.Set(2, 8);
map.Set(11, 18);
Console.WriteLine(map.Get(2));
Console.WriteLine(map.Get(4));
Console.WriteLine(map.Get(0));
Console.WriteLine(map.Get(11));
Console.WriteLine(map.Get(12));

