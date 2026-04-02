// 第六课：集合
// Lesson 6: Collections

using System.Collections.Generic;

// ===== 数组 =====
Console.WriteLine("=== 数组 ===");
int[] numbers = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };
Console.WriteLine($"原始数组: [{string.Join(", ", numbers)}]");
Array.Sort(numbers);
Console.WriteLine($"排序后:   [{string.Join(", ", numbers)}]");
Console.WriteLine($"最大值: {numbers[numbers.Length - 1]}, 最小值: {numbers[0]}");

// 二维数组
int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
Console.WriteLine("3x3 矩阵:");
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
        Console.Write($"{matrix[i, j]} ");
    Console.WriteLine();
}

// ===== List<T> =====
Console.WriteLine("\n=== List<T> ===");
List<string> fruits = new List<string> { "苹果", "香蕉", "橙子" };
fruits.Add("葡萄");
fruits.Insert(1, "芒果");           // 在索引1处插入
fruits.Remove("香蕉");              // 移除第一个匹配项

Console.WriteLine($"水果列表: [{string.Join(", ", fruits)}]");
Console.WriteLine($"数量: {fruits.Count}");
Console.WriteLine($"包含橙子: {fruits.Contains("橙子")}");
Console.WriteLine($"橙子的索引: {fruits.IndexOf("橙子")}");

// ===== Dictionary<TKey, TValue> =====
Console.WriteLine("\n=== Dictionary<TKey, TValue> ===");
Dictionary<string, int> studentScores = new()
{
    { "张三", 92 },
    { "李四", 85 },
    { "王五", 78 }
};

studentScores["赵六"] = 95;         // 添加或更新
studentScores["张三"] = 96;         // 更新已有键

Console.WriteLine("学生成绩:");
foreach (var (name, score) in studentScores)
{
    Console.WriteLine($"  {name}: {score}");
}

// 安全访问
if (studentScores.TryGetValue("李四", out int lisiScore))
{
    Console.WriteLine($"李四的成绩: {lisiScore}");
}

// ===== HashSet<T> =====
Console.WriteLine("\n=== HashSet<T>（不重复集合）===");
HashSet<int> setA = new() { 1, 2, 3, 4, 5 };
HashSet<int> setB = new() { 3, 4, 5, 6, 7 };

var intersection = new HashSet<int>(setA);
intersection.IntersectWith(setB);

var union = new HashSet<int>(setA);
union.UnionWith(setB);

Console.WriteLine($"集合A: {{{string.Join(", ", setA)}}}");
Console.WriteLine($"集合B: {{{string.Join(", ", setB)}}}");
Console.WriteLine($"交集: {{{string.Join(", ", intersection)}}}");
Console.WriteLine($"并集: {{{string.Join(", ", union)}}}");

// ===== Queue<T> 队列（先进先出）=====
Console.WriteLine("\n=== Queue<T>（先进先出）===");
Queue<string> taskQueue = new();
taskQueue.Enqueue("任务1");
taskQueue.Enqueue("任务2");
taskQueue.Enqueue("任务3");

Console.WriteLine($"队列中有 {taskQueue.Count} 个任务");
while (taskQueue.Count > 0)
{
    string task = taskQueue.Dequeue();
    Console.WriteLine($"处理: {task}");
}

// ===== Stack<T> 栈（后进先出）=====
Console.WriteLine("\n=== Stack<T>（后进先出）===");
Stack<string> history = new();
history.Push("页面A");
history.Push("页面B");
history.Push("页面C");

Console.WriteLine($"当前页面: {history.Peek()}");
while (history.Count > 0)
{
    Console.WriteLine($"返回: {history.Pop()}");
}

// ===== LINQ 查询 =====
Console.WriteLine("\n=== LINQ 查询 ===");
List<int> nums = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

var evenNums = nums.Where(n => n % 2 == 0).ToList();
var squared = nums.Select(n => n * n).ToList();
var sum = nums.Sum();
var average = nums.Average();
var bigNums = nums.Where(n => n > 5).OrderByDescending(n => n).ToList();

Console.WriteLine($"偶数: [{string.Join(", ", evenNums)}]");
Console.WriteLine($"平方: [{string.Join(", ", squared)}]");
Console.WriteLine($"总和: {sum}, 平均: {average}");
Console.WriteLine($"大于5(降序): [{string.Join(", ", bigNums)}]");
