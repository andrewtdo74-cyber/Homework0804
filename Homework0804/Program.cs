Console.WriteLine("====================================bai 1=====================================");

Console.Write("Nhap diem Toan: ");
double toan = double.Parse(Console.ReadLine());

Console.Write("Nhap diem Ly: ");
double ly = double.Parse(Console.ReadLine());

Console.Write("Nhap diem Hoa: ");
double hoa = double.Parse(Console.ReadLine());

// Tinh diem trung binh
double dtb = (toan + ly + hoa) / 3;
dtb = Math.Round(dtb, 2);

// Xep loai
string xepLoai;

if (dtb >= 8.0)
    xepLoai = "Gioi";
else if (dtb >= 6.5)
    xepLoai = "Kha";
else if (dtb >= 5.0)
    xepLoai = "Trung binh";
else
    xepLoai = "Yeu";

// In ket qua
Console.WriteLine($"Diem trung binh: {dtb:F2}");
Console.WriteLine($"Xep loai: {xepLoai}");

Console.WriteLine("====================================bai 2=====================================");

Console.Write("Nhap so tien USD: ");
decimal usd = decimal.Parse(Console.ReadLine());

decimal tyGia = 25300m;

// Quy doi sang VND
decimal vnd = usd * tyGia;

// Tinh phi 0.5%
decimal phi = vnd * 0.005m;

// Tong tien
decimal tong = vnd + phi;

// In ket qua
Console.WriteLine($"So tien USD: {usd}");
Console.WriteLine($"So tien VND: {vnd:N0}");
Console.WriteLine($"Phi chuyen khoan: {phi:N0}");
Console.WriteLine($"Tong tien phai tra: {tong:N0} VND");