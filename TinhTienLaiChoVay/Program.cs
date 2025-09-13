using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhTienLaiChoVay
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double soTienChoVay = 0;
            bool checkSoTienChoVay = false;
            double tiLeLaiSuat = 1;
            bool checkTiLeLaiSuat = false;
            int soThangChoVay = 1;
            bool checkSoThangChoVay = false;
            while (checkSoTienChoVay==false)
            {
                Console.Write("Nhap so tien cho vay: ");
                checkSoTienChoVay = double.TryParse(Console.ReadLine(), out soTienChoVay);
                if (soTienChoVay<0) { checkSoTienChoVay=false; }
            }
            while (checkTiLeLaiSuat==false)
            {
                Console.Write("Nhap ti le lai suat cho vay (%/nam): ");
                checkTiLeLaiSuat = double.TryParse(Console.ReadLine(), out tiLeLaiSuat);
                if (tiLeLaiSuat < 0) { checkTiLeLaiSuat = false; }            
            }
            while (checkSoThangChoVay==false) 
            {
                Console.Write("Nhap so thang cho vay: ");
                checkSoThangChoVay= int.TryParse(Console.ReadLine(),out soThangChoVay); 
                if (soThangChoVay<0) { checkSoThangChoVay = false; }
            }
            double tienLaiNhanDuoc = 0;
            for (int i = 0; i < soThangChoVay; i++) 
            {
                tienLaiNhanDuoc +=soTienChoVay*(tiLeLaiSuat/100)/12;
            }
            Console.WriteLine("So tien lai duoc nhan: "+ tienLaiNhanDuoc);
        }
    }
}
