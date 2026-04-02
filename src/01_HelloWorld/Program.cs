// 第一课：Hello World
// 这是每个程序员学习新语言的第一个程序！
// Lesson 1: Hello World

// 使用 Console.WriteLine 在控制台输出一行文本
Console.WriteLine("Hello, World!");
Console.WriteLine("你好，世界！");

// Console.Write 输出文本但不换行
Console.Write("C# ");
Console.Write("is ");
Console.Write("awesome!");
Console.WriteLine(); // 输出一个空行

// 字符串插值：使用 $ 前缀在字符串中嵌入表达式
string name = "学习者";
Console.WriteLine($"欢迎来到 C# 的世界，{name}！");

// 多行字符串（逐字字符串）
string multiLine = @"C# 学习路线：
  1. Hello World
  2. 变量与数据类型
  3. 控制流
  4. 方法
  5. 面向对象编程
  6. 集合";
Console.WriteLine(multiLine);
