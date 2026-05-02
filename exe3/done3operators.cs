namespace exe3
{
    internal class done3operaters
    {
        public static void Main_bai1(string[] args)
        {           Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("BÀI 1: MÁY TÍNH CƠ BẢN");
            Console.Write("Nhập số thứ nhất: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Nhập toán tử (+, -, *, /): ");
            char op = char.Parse(Console.ReadLine()); 

            Console.Write("Nhập số thứ hai: ");
            double num2 = double.Parse(Console.ReadLine());

            if (op == '+') Console.WriteLine($"Kết quả: {num1} + {num2} = {num1 + num2}");
            else if (op == '-') Console.WriteLine($"Kết quả: {num1} - {num2} = {num1 - num2}");
            else if (op == '*') Console.WriteLine($"Kết quả: {num1} * {num2} = {num1 * num2}");
            else if (op == '/')
            {
                if (num2 != 0) Console.WriteLine($"Kết quả: {num1} / {num2} = {num1 / num2}");
                else Console.WriteLine("Lỗi: Không thể chia cho 0.");
            }

           
            Console.WriteLine(" BÀI 2: GIÁ TRỊ HÀM SỐ x = y² + 2y + 1 (y từ -5 đến 5)");
            Console.WriteLine("y\t x");
            for (int y = -5; y <= 5; y++)
            { int x = y * y + 2 * y + 1;
                Console.WriteLine($"{y}\t {x}");
            }

            
            Console.WriteLine("BÀI 3: TÍNH VẬN TỐC");
            Console.Write("Nhập quãng đường (mét): ");
            float met = float.Parse(Console.ReadLine());

            Console.Write("Giờ: "); float h = float.Parse(Console.ReadLine());
            Console.Write("Phút: "); float min = float.Parse(Console.ReadLine());
            Console.Write("Giây: "); float s= float.Parse(Console.ReadLine());

            // Đổi hết ra tổng số giờ
            float totalTimeInHours = h + (min / 60) + (s / 3600);
            float kmh = (met / 1000) / totalTimeInHours;
            float mh = kmh / 1.609f;

            Console.WriteLine($"Vận tốc: {kmh:F2} km/h");
            Console.WriteLine($"Vận tốc: {mh:F2} miles/h");


            Console.WriteLine(" BÀI 4: HÌNH CẦU");
            Console.Write("Nhập bán kính r: ");
            double r = double.Parse(Console.ReadLine());

            double S = 4 * Math.PI * Math.Pow(r, 2);
            double V = (4.0 / 3.0) * Math.PI * Math.Pow(r, 3);

            Console.WriteLine($"Diện tích mặt: {S:F2}");
            Console.WriteLine($"Thể tích: {V:F2}");

        
            Console.WriteLine(" BÀI 5: KIỂM TRA KÝ TỰ");
            Console.Write("Nhập một ký tự: ");
            char kt = char.Parse(Console.ReadLine().ToLower()); 

            if (char.IsDigit(kt))
                Console.WriteLine("Đây là chữ số.");
            else if (kt == 'a' || kt == 'e' || kt == 'i' || kt == 'o' || kt == 'u')
                Console.WriteLine("Đây là nguyên âm.");
            else
                Console.WriteLine("Đây là một ký tự khác hoặc phụ âm.");
            Console.WriteLine("Hoàn thành");

        }
    }
}
