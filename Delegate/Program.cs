internal class Program
{
    public delegate int MathOperation(int a, int b);

    static void Main(string[] args)
    {
        // Anonymous method
        MathOperation add = delegate (int a, int b)
        {
            return a + b;
        };

        MathOperation subtract = delegate (int a, int b)
        {
            return a - b;
        };
        Console.WriteLine(add(5, 3));
        Console.WriteLine(subtract(10, 2));


        //  Lambda expression
        MathOperation multiply = (int a, int b) => a * b;
        MathOperation devide = (int a, int b) => a / b;

        Console.WriteLine(multiply(5, 3));
        Console.WriteLine(devide(10, 2));

    }


         //    * SO SÁNH:
         //* 
         //* Anonymous Function:
         //* - Dùng từ khóa delegate.
         //* - Cú pháp dài hơn.

//             * Lambda Expression:
//         * - Dùng toán tử =>
//         *-Cú pháp ngắn gọn, dễ đọc.
//
}