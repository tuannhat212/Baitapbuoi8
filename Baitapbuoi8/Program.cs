//Bài tập C# về do-while, foreach, break, continue, goto
//Bài 1: Do-while in số
//Viết chương trình sử dụng do-while để in ra các số từ 1 đến 10.
int x = 1;
do
{
    Console.Write(x+" ");
    x++;
} while (x <= 10);
Console.WriteLine();
//Bài 2: Do-while nhập số dương
//Viết chương trình yêu cầu người dùng nhập vào một số nguyên. Nếu số nhập vào ≤ 0 thì yêu cầu nhập lại. Sử dụng do-while.
do
{
    Console.WriteLine("Nhap so nguyen x:");
    string soNguyenx = Console.ReadLine();
    if (int.TryParse(soNguyenx, out int sox) && sox > 0)
    {
        Console.WriteLine("Ban da nhap: "+sox);
        break;
    }
    else
    {
        Console.WriteLine("Vui long nhap so nguyen > 0");
    }
} while (true);
//Bài 3: Foreach mảng
//Khai báo một mảng int[] numbers = { 5, 12, 8, 3, 19 };
//Sử dụng foreach để in ra tất cả các phần tử của mảng.
int[] numbers = { 5, 12, 8, 3, 19 };
foreach (int n in numbers)
{
    Console.Write(n+" ");
}
Console.WriteLine();
//Bài 4: Do-while + break
//Viết chương trình in ra các số từ 1 đến 100. Khi gặp số chia hết cho 7 thì dùng break để dừng lại.
int soIn = 1;
do
{
    if (soIn % 7 == 0) break;
    Console.Write(soIn+" ");
    soIn++;
} while (soIn <= 100);
Console.WriteLine();
//Bài 5: Foreach + continue
//Có mảng: int[] arr = { 2, 5, 8, 11, 14, 17, 20 };
//Sử dụng foreach để in ra chỉ các số chẵn. Dùng continue để bỏ qua số lẻ.
int[] arr = { 2, 5, 8, 11, 14, 17, 20 };
foreach (int n in arr)
{
    if (n % 2 == 1)
    {
        continue;
    }
    Console.Write(n+" ");
}
Console.WriteLine();
//Bài 6: Tính tổng với continue
//Nhập vào một chuỗi các số nguyên cách nhau bởi dấu cách (ví dụ: 3 5 7 -2 8 4).
//Sử dụng foreach trên mảng sau khi split, tính tổng các số dương, bỏ qua số âm bằng continue.
string array = "3 5 7 -2 8 4";
int sumN = 0;
foreach (string s in array.Split(' '))
{
    int soN =  int.Parse(s);
    if (soN  < 0) continue;
    sumN += soN;
}
Console.WriteLine("Tong cac so duong: "+sumN);
//Bài 7: Menu lặp lại với do-while
//Tạo menu có các lựa chọn:
//In bảng cửu chương
//Tính tổng 1 đến n
//Thoát
//Sử dụng do-while để lặp lại menu cho đến khi người dùng chọn Thoát. Dùng break hoặc goto để thoát menu.
do
{
    Console.WriteLine("Nhap lua chon cua ban:");
    Console.WriteLine("1.In bang cuu chuong");
    Console.WriteLine("2. Tinh tong 1 den n");
    Console.WriteLine("3. Thoat");
    string luuChon = Console.ReadLine();
    if (luuChon == "1")
    {
        for (int i = 2; i < 10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine($"{i} x {j} = {i * j}");
            }
        }
    } 
    else if (luuChon == "2")
    {
        Console.WriteLine("Nhap so n can tinh:");
        int soN1 = int.Parse(Console.ReadLine());
        int sum1DenN = 0;
        for (int i = 1; i <= soN1; i++)
        {
            sum1DenN += i;
        }
        Console.WriteLine("Tong tu 1 den N la: "+sum1DenN);
    }
    else if (luuChon == "3")
    {
        break;
    }
    else
    {
        Console.WriteLine("Vui long nhap luu chon hop le");
    }
    
} while (true);
//Bài 9: Tìm số nguyên tố (kết hợp do-while & break)
//Viết chương trình in ra 10 số nguyên tố đầu tiên (bắt đầu từ 2).
//Sử dụng do-while cho vòng lặp ngoài, và for hoặc while bên trong để kiểm tra số nguyên tố. Dùng break khi đã tìm đủ 10 số.
int soDaIn = 0;
int soBatDau = 2;
do
{
    if (soDaIn == 10) break;
    bool soNguyenTo = true;
    for (int i = 2; i < soBatDau; i++)
    {
        if (soBatDau % i == 0)
        {
            soNguyenTo = false;
            break;
        }
    }
    if (soNguyenTo)
    {
        Console.Write(soBatDau+" ");
        soDaIn++;
    }
    soBatDau++;
} while (true);
Console.WriteLine();
//Bài 10: Foreach tìm và thoát
//Cho danh sách sinh viên:
//string[] students = { "An", "Bình", "Cường", "Dương", "Em", "Phương", "Giang" };
//Yêu cầu người dùng nhập tên. Dùng foreach để tìm tên.
//Nếu tìm thấy thì in ra "Tìm thấy tại vị trí X" và dùng break.
//Nếu không tìm thấy thì in "Không tìm thấy".
string[] students = { "An", "Bình", "Cường", "Dương", "Em", "Phương", "Giang" };
Console.WriteLine("Nhap ten cua ban:");
string tenNhap = Console.ReadLine();
int index = 0;
foreach (string s in students)
{
    if (s == tenNhap)
    {
        Console.WriteLine("Da tim thay o vi tri: "+index);
        break;
    }
    index++;
    if (index == students.Length)
    {
        Console.WriteLine("Khong tim thay");
    }
}
//Bài 11: Game đoán số với goto
//Tạo một trò chơi đoán số từ 1 đến 100.
//Máy tính random số bí mật.
//Người dùng đoán.
//Sau mỗi lần đoán, thông báo lớn hơn / nhỏ hơn.
//Sử dụng do-while cho vòng lặp đoán. Khi đoán đúng thì dùng goto để nhảy ra thông báo chúc mừng và hỏi có chơi lại không.
Random r = new Random();
int soCanDoan = r.Next(1,10);
do
{
    Console.WriteLine("Nhap so ban doan:");
    int soDoan = int.Parse(Console.ReadLine());
    if (soDoan > soCanDoan)
    {
        Console.WriteLine("So ban doan > so can doan");
    }
    else if (soDoan < soCanDoan)
    {
        Console.WriteLine("So ban doan < so can doan");
    }
    else
    {
       goto DoanDung;
    }
} while (true);
DoanDung: Console.WriteLine("Chuc mung, ban da doan dung!");
//Bài 12: In hình tam giác với goto (thách thức)
//Viết chương trình in ra tam giác sao như sau (cao n dòng, n do người dùng nhập):
/*
*
**
***
****
*****
*/ 
//Yêu cầu: Chỉ dùng một vòng lặp (do-while hoặc while), kết hợp goto để điều khiển việc xuống dòng và in sao.
Console.WriteLine("Nhap vao so n:");
int soNNhap = int.Parse(Console.ReadLine());
int dongHienTai = 1;
do
{
    int soSaoTrenDong = 0;
    inSao:
    if (soSaoTrenDong < dongHienTai)
    {
        Console.Write("*");
        soSaoTrenDong++;
        goto inSao;
    }
    dongHienTai++;
    Console.WriteLine();
    if (dongHienTai > soNNhap) break;
} while (true);
//Bài 13: Xử lý mảng phức tạp
//Cho mảng: int[] data = { 10, -5, 20, 0, 15, -8, 25, 30, -3, 40 };
//Yêu cầu:
//Dùng foreach duyệt mảng.
//Bỏ qua các số âm (continue).
//Khi gặp số 25 thì in "Đã tìm thấy mục tiêu" và dùng break.
//Tính tổng các số hợp lệ.
//Nếu tổng > 100 thì dùng goto nhảy đến nhãn "KetThuc" để in kết quả cuối cùng.
int[] data = { 10, -5, 20, 0, 15, -8, 25, 30, -3, 40 };
int sumSoHopLe = 0;
foreach (int n in data)
{
    
    if (n < 0) continue;
    if (n == 25)
    {
        Console.WriteLine("Da tim thay muc tieu");
        break;
    }
    sumSoHopLe += n;
    if (sumSoHopLe > 100)
    {
        goto ketThuc;
    }
}
ketThuc: Console.WriteLine("Tong cac so hop le: "+sumSoHopLe);