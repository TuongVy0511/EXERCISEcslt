internal class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        //1. Print Hello and Name
        Console.WriteLine("1.Xin Chào : Lương Ngọc Tường Vy");

        //2. Sum of Two Numbers
        Console.WriteLine("2.Tổng 2 số:");
        Console.WriteLine("Nhập số thứ nhất:");
        double s1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 2:");
        double s2 = double.Parse(Console.ReadLine());
        Console.WriteLine($"Tổng {s1}+{s2}={s1 + s2}");
        Console.ReadLine();

        //3. Divide Two Numbers
        Console.WriteLine("3.Chia 2 số");
        Console.WriteLine("Nhập số thứ nhất:");
        double n1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 2:");
        double n2 = double.Parse(Console.ReadLine());
        Console.WriteLine($"Thương {n1}/{n2}={n1 / n2}");
        Console.ReadLine();

        //4. Specified Operations Results
        Console.WriteLine("4.In ra kết quả của những bài toán đặc biệt");
        Console.WriteLine(-1 + 4 * 6);
        Console.WriteLine((35 + 5) % 7);
        Console.WriteLine(14 + -4 * 6 / 11);
        Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
        Console.ReadLine();

        //5. Swap Two Numbers
        Console.WriteLine("5.Hoán đổi 2 số");
        Console.WriteLine("Nhập số thứ nhất");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 2");
        int b = int.Parse(Console.ReadLine());
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"Sau khi hoán đổi: a={a},b={b}");
        Console.ReadLine();

        //6. Multiply Three Numbers
        Console.WriteLine("6.Nhân 3 số");
        Console.WriteLine("Nhập số thứ nhất");
        int A = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 2");
        int B = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 3");
        int C = int.Parse(Console.ReadLine());
        Console.WriteLine($"Tích 3 số là : {A * B * C}");
        Console.ReadLine();

        //7. Arithmetic Operations
        Console.WriteLine("7.Các phép toán số học");
        Console.WriteLine("Nhập số thứ nhất");
        int S1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ hai");
        int S2 = int.Parse(Console.ReadLine());
        //Các phép toán đề bài cho 
        Console.WriteLine($"{S1}+{S2}={S1 + S2}");
        Console.WriteLine($"{S1}-{S2}={S1 - S2}");
        Console.WriteLine($"{S1}x{S2}={S1 * S2}");
        Console.WriteLine($"{S1}/{S2}={S1 / S2}");
        Console.WriteLine($"{S1}mod{S2}={S1 % S2}");
        Console.ReadLine();

        //8. Multiplication Table
        Console.WriteLine("8.Bảng cửu chương");
        Console.WriteLine("Hãy nhập bạn cửu chương mà bạn muốn in:");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i <= 10; i++)
        { Console.WriteLine($"{n}x{i}={n * i}"); }
        Console.ReadLine();

        //9. Average of Four Numbers
        Console.WriteLine("9.Trung bình cộng 4 số");
        Console.WriteLine("Nhập số thứ nhất");
        double a1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 2");
        double a2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 3");
        double a3 = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhập số thứ 4");
        double a4 = double.Parse(Console.ReadLine());
        double tb = (a1 + a2 + a3 + a4) / 4;
        Console.WriteLine($"Trung bình cộng của 4 số {a1},{a2},{a3},{a4} là: {tb}");
        Console.ReadLine();

        //10. Specified Formula with Three Numbers
        Console.WriteLine("10.Biểu thức toán học");
        Console.WriteLine("nhập x:"); int x = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhập y"); int y = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhập z"); int z = int.Parse(Console.ReadLine());
        Console.WriteLine($"Kết quả (x+y).z là : {(x + y) * z}");
        Console.WriteLine($"Kết quả x.y+y.z là: {x * y + y * z}");
        Console.ReadLine();

        //11. Print Age Message
        Console.WriteLine("11.In số tuổi");
        int tuoi = int.Parse(Console.ReadLine());
        Console.WriteLine($"You look older than {tuoi}");
        Console.ReadLine();

        //12. Repeat Number in Rows
        Console.WriteLine("12.In số theo định dạng");
        string d = Console.ReadLine();
        Console.WriteLine($"{d}{d}{d}{d}");
        Console.WriteLine($"{d} {d} {d} {d}");
        Console.ReadLine();

        //13. Rectangle Pattern with Number
        Console.WriteLine("13.Vẽ hình chữ nhật bằng số");
        Console.WriteLine("Nhập số");
        string hcn = Console.ReadLine();
        string d15 = string.Concat(Enumerable.Repeat(hcn, 3));
        Console.WriteLine(d15);
        for (int i = 0; i <= 3; i++)
        {
            Console.WriteLine($"{hcn} {hcn}");
        }
        Console.WriteLine(d15);
        Console.ReadLine();


        //14. Celsius to Kelvin and Fahrenheit
        Console.WriteLine("14.Đổi nhiệt độ");
        double cel = double.Parse(Console.ReadLine());

        double K = cel + 273.15;
        double F = cel * 1.8 + 32;

        Console.WriteLine($"Kelvin={K}");
        Console.WriteLine($"Fahrenheit={F}");
        Console.ReadLine();

        //15. Remove Character by Index
        Console.WriteLine("15.Bỏ đi 1 kí tự");
        Console.Write("Nhập vào một chuỗi: ");
        string input = Console.ReadLine();

        Console.Write("Nhập vị trí index bạn muốn xóa: ");
        int index = int.Parse(Console.ReadLine());

        // Kiểm tra xem vị trí nhập vào có hợp lệ không (phải nằm trong độ dài chuỗi)
        if (index >= 0 && index < input.Length)
        {
            // Lệnh Remove(vị trí, số lượng)
            string result = input.Remove(index, 1);
            Console.WriteLine($"Kết quả sau khi xóa:{result} ");
        }
        else
        {
            Console.WriteLine("Vị trí index không hợp lệ!");
        }
        Console.ReadLine();


        //16. Swap First and Last Characters
        Console.WriteLine("16.Đổi kí tự đầu và cuối");
        Console.Write("Nhập chuỗi: ");
        string s = Console.ReadLine();

        if (s.Length > 1)
        {
            char first = s[0]; // Lấy chữ cái đầu
            char last = s[s.Length - 1]; // Lấy chữ cái cuối
            // Lấy phần giữa (từ vị trí 1 và bỏ qua ký tự cuối)
            string middle = s.Substring(1, s.Length - 2);

            Console.WriteLine($"Kết quả:{last}{middle}{first} ");
        }
        else
        {
            Console.WriteLine($"Kết quả: {s}");
        }
        Console.ReadLine();

        //17. Add First Character to Front and Back
        Console.WriteLine("17.Thêm 1 kí tự vào trước và sau");
        Console.Write("Nhập một chuỗi: ");
        string text = Console.ReadLine();

        if (text.Length >= 1)
        {
            string firstChar = text.Substring(0, 1);
            Console.WriteLine($"Kết quả:{firstChar}{text}{firstChar}");
        }
        Console.ReadLine();

        //18. Check Positive and Negative Pair
        Console.WriteLine("18.Kiểm tra số âm và số dương");
        Console.Write("Nhập số thứ nhất: ");
        int X = int.Parse(Console.ReadLine()!);
        Console.Write("Nhập số thứ hai: ");
        int Y = int.Parse(Console.ReadLine()!);

        // Một số < 0 VÀ một số > 0 là đúng
        bool check = (X < 0 && Y > 0) || (X > 0 && Y < 0);
        Console.WriteLine($"Kết quả kiểm tra:{check} ");
        Console.ReadLine();

        //19. Sum or Triple Sum of Integers
        Console.WriteLine("19.Tính tổng ( hoặc nhân 3 nếu 2 số bằng nhau ");
        Console.Write("Nhập số thứ nhất: ");
        int T1 = int.Parse(Console.ReadLine()!);
        Console.Write("Nhập số thứ hai: ");
        int T2 = int.Parse(Console.ReadLine()!);

        if (T1 == T2)
        {
            Console.WriteLine($"Hai số bằng nhau, tổng nhân 3 là: {(T1 + T2) * 3}");
        }
        else
        {
            Console.WriteLine($"Tổng là:{T1 + T2} ");
        }
        Console.ReadLine();

        //20. Absolute Difference or Double It
        Console.WriteLine("20.Trị tuyệt đối");
        Console.Write("Nhập số thứ nhất: ");
        int ttd1 = int.Parse(Console.ReadLine()!);
        Console.Write("Nhập số thứ hai: ");
        int ttd2 = int.Parse(Console.ReadLine()!);

        // Lấy trị tuyệt đối của hiệu
        int diff = Math.Abs(ttd1 - ttd2);

        if (ttd1 > ttd2)
        {
            Console.WriteLine($"Số đầu lớn hơn, kết quả nhân đôi:{diff * 2} ");
        }
        else
        {
            Console.WriteLine($"Hiệu tuyệt đối là: {diff}");
        }
        Console.ReadLine();
    }
}
