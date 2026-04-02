// 第三课：控制流
// Lesson 3: Control Flow

// ===== if / else if / else =====
Console.WriteLine("=== if / else if / else ===");
int score = 85;

if (score >= 90)
{
    Console.WriteLine("优秀！");
}
else if (score >= 80)
{
    Console.WriteLine("良好！");
}
else if (score >= 60)
{
    Console.WriteLine("及格");
}
else
{
    Console.WriteLine("不及格");
}

// ===== switch 表达式（C# 8.0+） =====
Console.WriteLine("\n=== switch 表达式 ===");
string day = "Monday";
string dayType = day switch
{
    "Saturday" or "Sunday" => "周末",
    "Monday" or "Tuesday" or "Wednesday" or "Thursday" or "Friday" => "工作日",
    _ => "未知"
};
Console.WriteLine($"{day} 是{dayType}");

// ===== switch 语句 =====
Console.WriteLine("\n=== switch 语句 ===");
int month = 3;
switch (month)
{
    case 1:
    case 2:
    case 12:
        Console.WriteLine("冬季");
        break;
    case 3:
    case 4:
    case 5:
        Console.WriteLine("春季");
        break;
    case 6:
    case 7:
    case 8:
        Console.WriteLine("夏季");
        break;
    default:
        Console.WriteLine("秋季");
        break;
}

// ===== for 循环 =====
Console.WriteLine("\n=== for 循环 ===");
for (int i = 1; i <= 5; i++)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

// ===== while 循环 =====
Console.WriteLine("\n=== while 循环 ===");
int count = 0;
while (count < 5)
{
    Console.Write($"{count} ");
    count++;
}
Console.WriteLine();

// ===== do-while 循环 =====
Console.WriteLine("\n=== do-while 循环 ===");
int num = 0;
do
{
    Console.Write($"{num} ");
    num++;
} while (num < 5);
Console.WriteLine();

// ===== foreach 循环 =====
Console.WriteLine("\n=== foreach 循环 ===");
string[] fruits = { "苹果", "香蕉", "橙子", "葡萄" };
foreach (string fruit in fruits)
{
    Console.Write($"{fruit} ");
}
Console.WriteLine();

// ===== break 和 continue =====
Console.WriteLine("\n=== break 和 continue ===");
Console.Write("跳过偶数: ");
for (int i = 1; i <= 10; i++)
{
    if (i % 2 == 0) continue;  // 跳过偶数
    if (i > 7) break;           // 超过7时停止
    Console.Write($"{i} ");
}
Console.WriteLine();

// ===== 三元运算符 =====
Console.WriteLine("\n=== 三元运算符 ===");
int age = 20;
string status = age >= 18 ? "成年人" : "未成年人";
Console.WriteLine($"年龄 {age}: {status}");
