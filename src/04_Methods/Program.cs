// 第四课：方法（函数）
// Lesson 4: Methods

// 调用本文件中定义的方法
Console.WriteLine("=== 基本方法 ===");
Greet("世界");
Greet("C# 学习者");

Console.WriteLine("\n=== 有返回值的方法 ===");
int sum = Add(10, 20);
Console.WriteLine($"10 + 20 = {sum}");

double area = CalculateCircleArea(5.0);
Console.WriteLine($"半径为 5 的圆面积: {area:F2}");

Console.WriteLine("\n=== 方法重载（MathHelper 类）===");
Console.WriteLine(MathHelper.Multiply(3, 4));
Console.WriteLine(MathHelper.Multiply(3.5, 2.0));
Console.WriteLine(MathHelper.Multiply(2, 3, 4));

Console.WriteLine("\n=== 可选参数 ===");
PrintInfo("张三");
PrintInfo("李四", 25);
PrintInfo("王五", 30, "工程师");

Console.WriteLine("\n=== 命名参数 ===");
PrintInfo(name: "赵六", job: "设计师", age: 28);

Console.WriteLine("\n=== 输出参数（out）===");
if (TryDivide(10, 3, out double quotient, out double remainder))
{
    Console.WriteLine($"10 / 3 = {quotient:F4}，余数 = {remainder:F4}");
}

Console.WriteLine("\n=== 引用参数（ref）===");
int x = 5;
Console.WriteLine($"Increment 前: x = {x}");
Increment(ref x);
Console.WriteLine($"Increment 后: x = {x}");

Console.WriteLine("\n=== params 参数 ===");
Console.WriteLine($"Sum(1,2,3) = {Sum(1, 2, 3)}");
Console.WriteLine($"Sum(1,2,3,4,5) = {Sum(1, 2, 3, 4, 5)}");

Console.WriteLine("\n=== 递归 ===");
Console.WriteLine($"5! = {Factorial(5)}");
Console.WriteLine($"斐波那契(10) = {Fibonacci(10)}");

Console.WriteLine("\n=== Lambda 表达式 ===");
var square = (int n) => n * n;
var isEven = (int n) => n % 2 == 0;
Console.WriteLine($"square(7) = {square(7)}");
Console.WriteLine($"isEven(4) = {isEven(4)}");

// ===== 方法定义 =====

// 无返回值的方法（void）
static void Greet(string name)
{
    Console.WriteLine($"你好，{name}！");
}

// 有返回值的方法
static int Add(int a, int b)
{
    return a + b;
}

static double CalculateCircleArea(double radius)
{
    return Math.PI * radius * radius;
}

// 可选参数（有默认值）
static void PrintInfo(string name, int age = 0, string job = "未知")
{
    Console.WriteLine($"姓名: {name}, 年龄: {(age == 0 ? "未知" : age.ToString())}, 职业: {job}");
}

// out 参数：方法可以返回多个值
static bool TryDivide(double dividend, double divisor, out double quotient, out double remainder)
{
    if (divisor == 0)
    {
        quotient = 0;
        remainder = 0;
        return false;
    }
    quotient = dividend / divisor;
    remainder = dividend % divisor;
    return true;
}

// ref 参数：传递引用（修改原变量）
static void Increment(ref int value)
{
    value++;
}

// params：接受可变数量的参数
static int Sum(params int[] numbers)
{
    int total = 0;
    foreach (int n in numbers)
        total += n;
    return total;
}

// 递归方法
static long Factorial(int n)
{
    if (n <= 1) return 1;
    return n * Factorial(n - 1);
}

static int Fibonacci(int n)
{
    if (n <= 1) return n;
    return Fibonacci(n - 1) + Fibonacci(n - 2);
}
