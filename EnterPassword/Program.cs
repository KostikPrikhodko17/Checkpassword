using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Main(string[] argg)
        {
            Console.WriteLine("Чтобы получить доступ к аккаунту, введите пароль: ");

            string password = "Magnussen";
            string answer = Console.ReadLine();
            string PersonInfo = "1111";

            bool result = answer == password ? true : false;
            if (result == true)
            {
                Console.WriteLine("Вы вошли.\n ");
                Console.WriteLine("Личные даннные: " + PersonInfo);
            }
            else
            {
                Console.WriteLine("Парооль неверный");
            }
        }
    }
}