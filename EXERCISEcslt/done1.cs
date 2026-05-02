internal class Program1
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;


        Console.WriteLine("BÀI TẬP 1");

        Console.WriteLine("1. Tính tổng hai số");
        Console.Write("Nhập số thứ nhất: ");
        double n1 = double.Parse(Console.ReadLine());
        Console.Write("Nhập số thứ hai: ");
        double n2 = double.Parse(Console.ReadLine());
        Console.WriteLine($"Tổng: {n1}+{n2} = {n1 + n2}");
        Console.ReadLine();

        // --- BÀI 2: Hoán đổi giá trị ---
        Console.WriteLine("2. Hoán đổi giá trị");
        Console.Write("Nhập số a: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Nhập số b: ");
        double b = double.Parse(Console.ReadLine());
        double temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"Sau khi hoán đổi: a = {a}, b = {b}");
        Console.ReadLine();

        // --- BÀI 3: Nhân hai số thực ---
        Console.WriteLine("3. Nhân hai số thực ");
        Console.Write("Nhập số thực thứ nhất: ");
        double f1 = double.Parse(Console.ReadLine());
        Console.Write("Nhập số thực thứ hai: ");
        double f2 = double.Parse(Console.ReadLine());
        Console.WriteLine($"Tích: {f1} * {f2} = {f1 * f2}");
        Console.ReadLine();

        // --- BÀI 4: Đổi Feet sang Mét ---
        Console.WriteLine("4. Đổi feet sang met");
        Console.Write("Nhập số Feet: ");
        double feet = double.Parse(Console.ReadLine());
        double meter = feet * 0.3048;
        Console.WriteLine($"{feet} feet = {meter} m");
        Console.ReadLine();

        // --- BÀI 5: Đổi độ C sang F và ngược lại ---
        Console.WriteLine("5. Đổi nhiệt độ");
        Console.Write("Nhập độ Celsius (C): ");
        double C = double.Parse(Console.ReadLine());
        double F = (C * 9 / 5) + 32;
        Console.WriteLine($"{C}°C = {F}°F");

        Console.Write("Nhập độ Farahit (C): ");
        double F1 = double.Parse(Console.ReadLine());
        double C1 = (F1 - 32) * 5 / 9;
        Console.WriteLine($"{F1}°F = {C1}°C");
        Console.ReadLine();

        // --- BÀI 6: Kích thước các kiểu dữ liệu ---
        Console.WriteLine("6. Kích thước dữ liệu ( bytes)");
        Console.WriteLine($"int: {sizeof(int)} bytes");
        Console.WriteLine($"float: {sizeof(float)} bytes");
        Console.WriteLine($"double: {sizeof(double)} bytes");
        Console.WriteLine($"char: {sizeof(char)} bytes");
        Console.ReadLine();

        // --- BÀI 7: In mã ASCII ---
        Console.WriteLine("7. In mã ASCII");
        Console.Write("Nhập một ký tự bất kỳ: ");
        char kyTu = Console.ReadKey().KeyChar;
        Console.WriteLine($" Mã ASCII cua '{kyTu}' la: {(int)kyTu}");
        Console.ReadLine();

        // --- BÀI 8: Diện tích hình tròn ---
        Console.WriteLine("8. Diện tích hình tròn");
        Console.Write("Nhập bán kính r: ");
        double r = double.Parse(Console.ReadLine());
        double sTron = Math.PI * r * r;
        Console.WriteLine($"Diện tích hình tròn bán kính r= {r} là: {sTron:F2}");
        Console.ReadLine();

        // --- BÀI 9: Diện tích hình vuông ---
        Console.WriteLine("9. Diện tích hình vuông ");
        Console.Write("Nhập chiều dài cạnh: ");
        double canh = double.Parse(Console.ReadLine());
        Console.WriteLine($"Diện tích hình vuông cạnh = {canh} là: {canh * canh}");
        Console.ReadLine();

        // --- BÀI 10: Đổi ngày sang Năm/Tuần/Ngày ---
        Console.WriteLine("10. Quy đổi ngày");
        Console.Write("Nhập tổng số ngày: ");
        int total = int.Parse(Console.ReadLine());
        int years = total / 365;
        int weeks = (total % 365) / 7;
        int days = (total % 365) % 7;
        Console.WriteLine($"{total} Ngày = {years} năm, {weeks} tuần, {days} ngày");

        Console.ReadLine();
    }
}
