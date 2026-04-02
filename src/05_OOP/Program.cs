// 第五课：面向对象编程（OOP）
// Lesson 5: Object-Oriented Programming

Console.WriteLine("=== 创建对象 ===");
Animal dog = new Animal("旺财", "狗", 3);
dog.Speak();
dog.DisplayInfo();

Console.WriteLine("\n=== 继承 ===");
Dog myDog = new Dog("小黑", 2, "拉布拉多");
myDog.Speak();
myDog.Fetch("球");
myDog.DisplayInfo();

Cat myCat = new Cat("咪咪", 5);
myCat.Speak();
myCat.DisplayInfo();

Console.WriteLine("\n=== 多态 ===");
Animal[] animals = { new Dog("大黄", 1, "金毛"), new Cat("花花", 3), new Animal("小鸟", "鸟", 1) };
foreach (Animal animal in animals)
{
    animal.Speak(); // 调用各自重写的方法
}

Console.WriteLine("\n=== 接口 ===");
IShape circle = new Circle(5);
IShape rectangle = new Rectangle(4, 6);
Console.WriteLine($"圆形面积: {circle.GetArea():F2}, 周长: {circle.GetPerimeter():F2}");
Console.WriteLine($"矩形面积: {rectangle.GetArea():F2}, 周长: {rectangle.GetPerimeter():F2}");

Console.WriteLine("\n=== 属性与封装 ===");
BankAccount account = new BankAccount("张三", 1000);
account.Deposit(500);
account.Withdraw(200);
Console.WriteLine($"账户余额: {account.Balance}");

Console.WriteLine("\n=== 静态成员 ===");
Console.WriteLine($"创建的动物总数: {Animal.TotalCount}");

// ===== 类定义 =====

// 基类
class Animal
{
    // 静态字段
    private static int _totalCount = 0;
    public static int TotalCount => _totalCount;

    // 属性
    public string Name { get; private set; }
    public string Species { get; private set; }
    public int Age { get; private set; }

    // 构造函数
    public Animal(string name, string species, int age)
    {
        Name = name;
        Species = species;
        Age = age;
        _totalCount++;
    }

    // 虚方法（可被子类重写）
    public virtual void Speak()
    {
        Console.WriteLine($"{Name} 发出了叫声");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"  [{Species}] 姓名: {Name}, 年龄: {Age} 岁");
    }
}

// 派生类（继承 Animal）
class Dog : Animal
{
    public string Breed { get; private set; }

    public Dog(string name, int age, string breed) : base(name, "狗", age)
    {
        Breed = breed;
    }

    // override 重写基类虚方法
    public override void Speak()
    {
        Console.WriteLine($"{Name} 汪汪叫！");
    }

    public void Fetch(string item)
    {
        Console.WriteLine($"{Name} 捡回了{item}！");
    }
}

class Cat : Animal
{
    public Cat(string name, int age) : base(name, "猫", age) { }

    public override void Speak()
    {
        Console.WriteLine($"{Name} 喵喵叫～");
    }
}

// 接口
interface IShape
{
    double GetArea();
    double GetPerimeter();
    string ShapeName { get; }
}

class Circle : IShape
{
    private double _radius;
    public string ShapeName => "圆形";

    public Circle(double radius) => _radius = radius;

    public double GetArea() => Math.PI * _radius * _radius;
    public double GetPerimeter() => 2 * Math.PI * _radius;
}

class Rectangle : IShape
{
    private double _width, _height;
    public string ShapeName => "矩形";

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public double GetArea() => _width * _height;
    public double GetPerimeter() => 2 * (_width + _height);
}

// 封装示例
class BankAccount
{
    private decimal _balance;

    public string Owner { get; }
    public decimal Balance => _balance; // 只读属性

    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        _balance = initialBalance;
        Console.WriteLine($"账户创建成功！账户持有人: {owner}, 初始余额: {initialBalance}");
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("存款金额必须为正数");
        _balance += amount;
        Console.WriteLine($"存入 {amount} 元，当前余额: {_balance}");
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("取款金额必须为正数");
        if (amount > _balance)
        {
            Console.WriteLine("余额不足！");
            return false;
        }
        _balance -= amount;
        Console.WriteLine($"取出 {amount} 元，当前余额: {_balance}");
        return true;
    }
}
