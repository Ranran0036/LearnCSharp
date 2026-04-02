// 方法重载放在独立的文件中（顶层语句不支持同名局部函数重载）
static class MathHelper
{
    // 方法重载：同名但参数不同
    public static int Multiply(int a, int b) => a * b;
    public static double Multiply(double a, double b) => a * b;
    public static int Multiply(int a, int b, int c) => a * b * c;
}
