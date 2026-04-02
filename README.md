# LearnCSharp

一个使用 **GitHub Codespaces** 学习 C# 编程的仓库。无需本地安装任何环境，直接在浏览器中编写和运行 C# 代码！

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/Ranran0036/LearnCSharp)

---

## 🚀 快速开始

### 方式一：GitHub Codespaces（推荐）

1. 点击上方 **"Open in GitHub Codespaces"** 按钮
2. 等待环境初始化（约 1~2 分钟）
3. 环境启动后，直接在 VS Code 中编写和运行代码

### 方式二：本地运行

1. 安装 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. 克隆本仓库：
   ```bash
   git clone https://github.com/Ranran0036/LearnCSharp.git
   cd LearnCSharp
   ```
3. 恢复依赖：
   ```bash
   dotnet restore
   ```

---

## 📚 学习目录

| 编号 | 主题 | 路径 | 内容 |
|------|------|------|------|
| 01 | Hello World | `src/01_HelloWorld/` | 第一个程序、字符串输出、字符串插值 |
| 02 | 变量与数据类型 | `src/02_VariablesAndTypes/` | int/double/string/bool、类型推断、类型转换 |
| 03 | 控制流 | `src/03_ControlFlow/` | if/else、switch、for/while/foreach、break/continue |
| 04 | 方法 | `src/04_Methods/` | 方法定义、重载、递归、Lambda 表达式 |
| 05 | 面向对象编程 | `src/05_OOP/` | 类、继承、多态、接口、封装 |
| 06 | 集合 | `src/06_Collections/` | Array、List、Dictionary、HashSet、Queue、Stack、LINQ |

---

## ▶️ 运行示例

### 运行单个项目

```bash
# 运行第一课
dotnet run --project src/01_HelloWorld

# 运行第二课
dotnet run --project src/02_VariablesAndTypes

# 运行第三课
dotnet run --project src/03_ControlFlow

# 运行第四课
dotnet run --project src/04_Methods

# 运行第五课
dotnet run --project src/05_OOP

# 运行第六课
dotnet run --project src/06_Collections
```

### 构建整个解决方案

```bash
dotnet build
```

---

## 🛠️ 开发环境

本仓库已配置 **GitHub Codespaces**，包含：

- **.NET 8 SDK** — C# 运行时和编译器
- **C# Dev Kit** — VS Code C# 开发套件（语法高亮、智能提示、调试）
- **自动格式化** — 保存时自动格式化代码

---

## 📖 学习建议

1. **按顺序学习**：从 `01_HelloWorld` 开始，逐步深入
2. **动手实践**：阅读代码后，尝试修改并观察输出变化
3. **拓展练习**：每个示例后可以尝试自己编写类似的代码

---

## 许可证

[MIT](LICENSE)
