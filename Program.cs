using System;

class Program
{
    static void Main(string[] args)
    {
        // Bước 1: Khai báo và khởi tạo mảng
        int[] array = { 10, 4, 6, 7, 8, 6, 0, 0, 0, 0 };

        Console.WriteLine("Mảng ban đầu:");
        PrintArray(array);

        // Bước 2: Nhập phần tử cần xóa
        Console.Write("\nNhập phần tử cần xoá: ");
        int x = Convert.ToInt32(Console.ReadLine());

        // Bước 3 + 4: Gọi phương thức xoá phần tử
        array = DeleteElement(array, x);

        // Bước 5: In ra mảng sau khi xoá
        Console.WriteLine("\nMảng sau khi xoá:");
        PrintArray(array);
    }

    // Phương thức xoá phần tử khỏi mảng
    static int[] DeleteElement(int[] arr, int x)
    {
        int index_del = -1;

        // Tìm vị trí phần tử cần xóa
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == x)
            {
                index_del = i;
                break;
            }
        }

        if (index_del == -1)
        {
            Console.WriteLine($"Không tìm thấy phần tử {x} trong mảng!");
            return arr;
        }

        // Duyệt từ vị trí xóa -> dịch chuyển phần tử phía sau lên trước
        for (int i = index_del; i < arr.Length - 1; i++)
        {
            arr[i] = arr[i + 1];
        }

        // Gán phần tử cuối = 0
        arr[arr.Length - 1] = 0;

        return arr;
    }

    // Hàm in mảng
    static void PrintArray(int[] arr)
    {
        foreach (int item in arr)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
}
