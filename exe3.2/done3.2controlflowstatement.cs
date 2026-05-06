namespace exe32
{
    internal class done32controlflowstatements
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Bài 1: Kiểm tra xem một tam giác là tam giác Đều (Equilateral), Cân (Isosceles) hay tam giác Thường (Scalene) dựa trên 3 cạnh nhập vào.");
            Console.Write("Cạnh a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Cạnh b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Cạnh c: "); double c = double.Parse(Console.ReadLine());

            if (a == b && b == c)
                Console.WriteLine("Tam giác Đều.");
            else if (a == b || a == c || b == c)
                Console.WriteLine("Tam giác Cân.");
            else
                Console.WriteLine("Tam giác Thường.");

            Console.WriteLine("Bài 2:Nhập 10 số từ bàn phím, tính Tổng và Trung bình cộng của chúng");
            double sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                Console.Write($"Nhập số thứ {i}: ");
                sum += double.Parse(Console.ReadLine());
            }
            Console.WriteLine($"Tổng: {sum}, Trung bình: {sum / 10}");

            Console.WriteLine("Bài 3:Hiển thị bảng cửu chương của một số nguyên cho trước.");
            Console.Write("Nhập số muốn xem bảng cửu chương: ");
            int num = int.Parse(Console.ReadLine());

            Console.WriteLine($"\nBẢNG CỬU CHƯƠNG {num}");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{num} x {i} = {num * i}");
            }

            Console.WriteLine("Bài 4 & 5: Hiển thị các mẫu hình tam giác số");
            Console.WriteLine("\n --- Hình 1 ---");
            for (int i = 1; i <= 4; i++) // Chạy 4 hàng
            {
                for (int j = 1; j <= i; j++) // In từ 1 đến i
                {
                    Console.Write(j);
                }
                Console.WriteLine(); // Xuống hàng
            }

            Console.WriteLine("\n--- Hình 2 ---");
            int count = 1; // Biến bên ngoài chạy tăng dần
            for (int i = 1; i <= 4; i++)//để cố định số hàng
            {
                for (int j = 1; j <= i; j++)//vòng lặp con
                {
                    Console.Write(count + " ");
                    count++; // Sau mỗi lần in thì tăng lên 1
                }
                Console.WriteLine(); //xuống hàng và bắt đầu một vòng lặp mới 
            }

            Console.WriteLine("Bài 6: Viết chương trình hiển thị n số hạng của dãy số Harmonic và tính tổng của chúng");
            Console.Write("Nhập n: ");
            int n = int.Parse(Console.ReadLine());
            double s = 0;
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"1/{i} " + (i < n ? "+ " : ""));//lệnh + thêm phía sau được xem như một lệnh else if
                s += 1.0 / i;
            }
            Console.WriteLine($"\nTổng dãy: {s:F2}");//F2 làm tròn đến 2 chữ số thập phân


            Console.WriteLine("Bài 7: Tìm các số hoàn hảo (Perfect numbers) trong một khoảng cho trước. ");//(Số hoàn hảo là số có tổng các ước bằng chính nó, ví dụ: 6 = 1 + 2 + 3).
            Console.Write("Nhập giới hạn để tìm số hoàn hảo: ");
            int lim = int.Parse(Console.ReadLine());

            Console.WriteLine($"Các số hoàn hảo trong khoảng từ 1 đến {lim} là:");

            // Vòng lặp i: Duyệt qua từng số từ 1 đến lim
            for (int i = 1; i <= lim; i++)
            {
                int tong = 0; // Reset tổng ước về 0 với mỗi số i mới

                // Vòng lặp j: Tìm các ước của số i hiện tại
                for (int j = 1; j < i; j++)
                {
                    if (i % j == 0) // Nếu i chia hết cho j thì j là ước
                    {
                        tong += j; // Cộng dồn ước vào tổng
                    }
                }

                // Sau khi tìm xong tất cả ước, so sánh tổng với chính số i đó
                if (tong == i && i != 0)
                {
                    Console.WriteLine(i);
                }
            }


            Console.WriteLine("Bài 8: Kiểm tra một số nhập vào có phải là số nguyên tố (Prime number) hay không.");
            Console.Write("Nhập số: ");
            int p = int.Parse(Console.ReadLine());
            int uoc = 0;
            for (int i = 1; i <= p; i++)
            {
                if (p % i == 0) uoc++;
            }
            if (uoc == 2) Console.WriteLine("Đây là số nguyên tố.");
            else Console.WriteLine("Không phải số nguyên tố.");
        }
    }
}
