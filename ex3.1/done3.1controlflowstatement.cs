namespace exe31
{
    internal class done3controlflowstatements
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("BÀI 1: KIỂM TRA SỐ CHẴN LẺ");
            Console.Write("Nhập vào một số nguyên: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 2 == 0)
                Console.WriteLine($"{n} là số chẵn.");
            else
                Console.WriteLine($"{n} là số lẻ.");

            Console.WriteLine("BÀI 2: TÌM SỐ LỚN NHẤT TRONG 3 SỐ");
            Console.Write("Nhập số thứ nhất: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Nhập số thứ hai: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Nhập số thứ ba: ");
            double c = double.Parse(Console.ReadLine());

            double max = a; // Giả sử a là lớn nhất
            if (b > max) max = b;
            if (c > max) max = c;

            Console.WriteLine($"Số lớn nhất là: {max}");

            Console.WriteLine("BÀI 3: XÁC ĐỊNH GÓC PHẦN TƯ");
            Console.Write("Nhập tọa độ X: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Nhập tọa độ Y: ");
            double y = double.Parse(Console.ReadLine());

            if (x > 0 && y > 0)
                Console.WriteLine($"Điểm ({x},{y}) nằm ở Góc phần tư thứ 1.");
            else if (x < 0 && y > 0)
                Console.WriteLine($"Điểm ({x},{y}) nằm ở Góc phần tư thứ 2.");
            else if (x < 0 && y < 0)
                Console.WriteLine($"Điểm ({x},{y}) nằm ở Góc phần tư thứ 3.");
            else if (x > 0 && y < 0)
                Console.WriteLine($"Điểm ({x},{y}) nằm ở Góc phần tư thứ 4.");
            else if (x == 0 && y == 0)
                Console.WriteLine("Điểm nằm tại Gốc tọa độ.");
            else
                Console.WriteLine("Điểm nằm trên trục tọa độ.");

        }
    }
}

