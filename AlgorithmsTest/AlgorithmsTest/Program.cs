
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

//2


