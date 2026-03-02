using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic
{
    internal class Program
    {
        public static void Xuat<T>(T input)
        {
            Console.WriteLine($"[XUAT] Gia tri: {input} | Kieu: {typeof(T).Name}");
        }
        public static T Nhap<T>(string thongBao)
        {
            Console.Write(thongBao);
            string input = Console.ReadLine();
            return (T)Convert.ChangeType(input, typeof(T));
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            try
            {
                int tuoi = Nhap<int>("Mời bạn nhập tuổi: ");
                Xuat(tuoi);
                double diem = Nhap<double>("Mời bạn nhập điểm: ");
                Xuat(diem);
                string ten = Nhap<string>("Mời bạn nhập tên: ");
                Xuat(ten);
                Console.WriteLine("\n--- Khoi tao doi tuong Student ---");
                Person sv = new Person { Name = "Nguyen Van A" };
                Xuat(sv);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: Nhập sai định dạng dữ liệu! " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}
