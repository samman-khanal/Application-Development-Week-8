public partial class Calculator
{
    public double Num1 { get; set; }
    public double Num2 { get; set; }
    public double Result { get; set; }

    public void Add() => Result = Num1 + Num2;

    public void Subtract() => Result = Num1 - Num2;

    public void Multiply() => Result = Num1 * Num2;

    public void Divide()
    {
        if (Num2 == 0)
        {
            Result = 0;
        }
        else
        {
            Result = Num1 / Num2;
        }
    }
}