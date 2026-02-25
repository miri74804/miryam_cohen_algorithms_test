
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

//3
static int[] ToArray(Node head)
{
    List<int> arr = new List<int>();
    Node current = head;
    while (current != null)
    {
        arr.Add(current.value);
        current = current.next;
    }
    return arr.ToArray();
}
static int[] Lis(int[] arr)
{
    int[] dp = new int[arr.Length];
    if (arr.Length == 0) return dp;

    dp[0] = 1;
    for (int i = 1; i < arr.Length; i++)
    {
        int maxLen = 1;
        for (int j = 0; j < i; j++)
        {
            if (arr[j] <= arr[i])// Non-decreasing
            { 
                maxLen = Math.Max(maxLen, dp[j] + 1);
            }
        }
        dp[i] = maxLen;
    }
    return dp;
}
static List<int> LisBuildSolution(int[] arr, int[] dp)
{
    int max = 0, imax = 0;
    for (int i = 0; i < dp.Length; i++)
    {
        if (dp[i] > max)
        {
            max = dp[i];
            imax = i;
        }
    }

    List<int> ires = new List<int>();
    for (int i = imax; i >= 0; i--)
    {
        if (dp[i] == max)
        {
            ires.Add(i);
            max = max - 1;
        }
    }
    ires.Reverse();
    return ires;
}
static Node RemoveMinElements(Node head)
{
    int[] arr = ToArray(head);
    int[] dp = Lis(arr);
    List<int> ires = LisBuildSolution(arr, dp);

    int i = 0, j = 0;
    Node dummy = new Node(0, head);
    head = dummy;
    Node ptr = head;

    while (ptr.next != null)
    {
        if (i < ires.Count && ires[i] == j)
        {
            ptr = ptr.next;
            i = i + 1;
        }
        else
        {
            ptr.next = ptr.next.next; // Disconnecting
        }
        j = j + 1;
    }
    return dummy.next;
}
static void PrintList(Node head)
{
    Node current = head;
    while (current != null)
    {
        Console.Write(current.value + (current.next != null ? " -> " : ""));
        current = current.next;
    }
    Console.WriteLine();
}
Node list = new Node(10,
                    new Node(2,
                    new Node(5,
                    new Node(3,
                    new Node(7,
                    new Node(11,
                    new Node(4)))))));

Console.WriteLine("Original List:");
PrintList(list);
Node result = RemoveMinElements(list);
Console.WriteLine();
Console.WriteLine("After removing minimum elements (Non-decreasing):");
PrintList(result);

//4
int CountSubarrays(int[] arr, int x)
{
    Dictionary<int, int> sum = new Dictionary<int, int>();
    int curr = 0, count = 0;
    sum[0] = 1;
    for (int i = 0; i < arr.Length; i++)
    {
        curr += arr[i];
        if (sum.ContainsKey(curr - x))
            count += sum[curr - x];
        if (!sum.ContainsKey(curr))
        {
            sum[curr] = 0;
        }
        sum[curr]++;
    }
    return count;
}
int[] a = { 1, 2, 2, 2, 2, 4, 5, 3, 1, 3 };
Console.WriteLine("CountSubarrays: " + CountSubarrays(a,6));

//5
static int MinEgges(int N, int T, int S)
{
    return Math.Max(N - T, N - S) + 1;
}
int N = 10;
int T = 7;
int S = 8;

int result2 = MinEgges(N, T, S);
Console.WriteLine("Minimum eggs that need to take: " + result2);
