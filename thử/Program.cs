Console.WriteLine("Hello, World!");
Console.Write("Nhập giới hạn n để tìm số hoàn hảo: ");
int n = int.Parse(Console.ReadLine());

Console.WriteLine($"Các số hoàn hảo trong khoảng từ 1 đến {n} là:");

// Vòng lặp i: Duyệt qua từng số từ 1 đến n
for (int i = 1; i <= n; i++)
{
    int sum = 0; // Reset tổng ước về 0 với mỗi số i mới

    // Vòng lặp j: Tìm các ước của số i hiện tại
    for (int j = 1; j < i; j++)
    {
        if (i % j == 0) // Nếu i chia hết cho j thì j là ước
        {
            sum += j; // Cộng dồn ước vào tổng
        }
    }

    // Sau khi tìm xong tất cả ước, so sánh tổng với chính số i đó
    if (sum == i && i != 0)
    {
        Console.WriteLine(i);
    }
}