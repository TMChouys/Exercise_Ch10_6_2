namespace Exercise_Ch10_6_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 建立Order物件
            Order order1 = new Order("order001", false, false);
            Order order2 = new Order("order002", true, false);
            // 顯示訂單資料
            Console.WriteLine(order1.GetOrder());
            Console.WriteLine(order2.GetOrder());
            Console.Read();

        }
    }
}
