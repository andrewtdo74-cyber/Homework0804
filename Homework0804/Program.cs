using System.Globalization;

Console.WriteLine("Nhap Diem Toan = ");
double Toan =  double.Parse(Console.ReadLine());

Console.WriteLine("Nhap Diem Ly = ");
double Ly = double.Parse(Console.ReadLine());

Console.WriteLine("Nhap Diem Hoa = ");
double Hoa = double.Parse(Console.ReadLine());

Double dtb = (Toan + Hoa + Ly) / 3;
Console.WriteLine("Diem Trung Binh = " + dtb);

String XepLoai;
if (dtb >= 8.0)
    XepLoai = "Gioi";
    else if (dtb >= 6.5)
    XepLoai = "Kha";
    else if (dtb >= 5.0)
        XepLoai = "Trung Binh";
    else
    XepLoai = "Yeu";

Console.WriteLine("Xep Loai = " + XepLoai);