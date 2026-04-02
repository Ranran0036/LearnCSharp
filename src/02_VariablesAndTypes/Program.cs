// 第二课：变量与数据类型
// Lesson 2: Variables and Data Types

// ===== 整数类型 =====
int age = 25;                   // 32位整数
long population = 1_400_000_000L; // 64位整数（使用 _ 分隔数字提高可读性）
short smallNumber = 32767;      // 16位整数
byte byteValue = 255;           // 8位无符号整数

Console.WriteLine("=== 整数类型 ===");
Console.WriteLine($"int:   {age}");
Console.WriteLine($"long:  {population}");
Console.WriteLine($"short: {smallNumber}");
Console.WriteLine($"byte:  {byteValue}");

// ===== 浮点类型 =====
double pi = 3.14159265358979;   // 64位双精度浮点
float temperature = 36.6f;      // 32位单精度浮点（注意 f 后缀）
decimal price = 99.99m;         // 128位高精度小数（用于货币计算）

Console.WriteLine("\n=== 浮点类型 ===");
Console.WriteLine($"double:  {pi}");
Console.WriteLine($"float:   {temperature}");
Console.WriteLine($"decimal: {price}");

// ===== 文本类型 =====
char letter = 'A';              // 单个字符（使用单引号）
string greeting = "你好，C#！";  // 字符串（使用双引号）

Console.WriteLine("\n=== 文本类型 ===");
Console.WriteLine($"char:   {letter}");
Console.WriteLine($"string: {greeting}");

// ===== 布尔类型 =====
bool isLearning = true;
bool isHard = false;

Console.WriteLine("\n=== 布尔类型 ===");
Console.WriteLine($"isLearning: {isLearning}");
Console.WriteLine($"isHard:     {isHard}");

// ===== var 类型推断 =====
// C# 可以根据赋值自动推断变量类型
var inferredInt = 42;
var inferredString = "自动推断";
var inferredDouble = 3.14;

Console.WriteLine("\n=== var 类型推断 ===");
Console.WriteLine($"inferredInt 的类型: {inferredInt.GetType().Name}");
Console.WriteLine($"inferredString 的类型: {inferredString.GetType().Name}");
Console.WriteLine($"inferredDouble 的类型: {inferredDouble.GetType().Name}");

// ===== 可空类型 =====
int? nullableInt = null;        // 可以为 null 的整数
Console.WriteLine("\n=== 可空类型 ===");
Console.WriteLine($"nullableInt: {nullableInt ?? -1}"); // ?? 是空合并运算符
nullableInt = 10;
Console.WriteLine($"nullableInt: {nullableInt}");

// ===== 类型转换 =====
Console.WriteLine("\n=== 类型转换 ===");
int intValue = 42;
double doubleValue = intValue;          // 隐式转换（小类型 -> 大类型）
int backToInt = (int)3.99;              // 显式转换（截断小数部分）
string numStr = "123";
int parsed = int.Parse(numStr);         // 字符串转整数
bool success = int.TryParse("abc", out int result); // 安全转换

Console.WriteLine($"隐式转换: {intValue} -> {doubleValue}");
Console.WriteLine($"显式转换: 3.99 -> {backToInt}");
Console.WriteLine($"Parse: \"{numStr}\" -> {parsed}");
Console.WriteLine($"TryParse(\"abc\"): 成功={success}, 结果={result}");
