namespace EvTapsirigiArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ededler = { 5, -3, 12, 7, -1, 20, 4 };


            // ===== 1. Arrayın elementlərinin cəmi =====
            int cem = 0;
            foreach (int eded in ededler)
            {
                cem = cem + eded;
            }
            Console.WriteLine("1) Cem: " + cem);


            // ===== 2. Ən böyük element =====
            int enBoyuk = ededler[0];
            foreach (int eded in ededler)
            {
                if (eded > enBoyuk)
                {
                    enBoyuk = eded;
                }
            }
            Console.WriteLine("2) En boyuk: " + enBoyuk);


            // ===== 3. İlk və son elementin cəmi =====
            int ilk = ededler[0];
            int son = ededler[ededler.Length - 1];
            Console.WriteLine("3) Ilk ve son elementin cemi: " + (ilk + son));


            // ===== 4. n ədədi 2-nin qüvvətidirmi? =====
            int n = 16;
            int x = n;
            while (x > 1 && x % 2 == 0)
            {
                x = x / 2;
            }
            if (x == 1)
            {
                Console.WriteLine("4) " + n + " 2-nin quvvetidir");
            }
            else
            {
                Console.WriteLine("4) " + n + " 2-nin quvveti deyil");
            }


            // ===== 5. Ədəd neçə rəqəmlidir =====
            int reqem = 23452;
            int say = 0;
            while (reqem > 0)
            {
                reqem = reqem / 10;
                say = say + 1;
            }
            Console.WriteLine("5) Reqem sayi: " + say);


            // ===== 6. Artan sıralı arrayda ədədin indexini tapmaq =====
            int[] sirali = { 10, 20, 30, 40, 50, 60, 70 };
            int axtarilan = 50;
            int index = -1;
            for (int i = 0; i < sirali.Length; i++)
            {
                if (sirali[i] == axtarilan)
                {
                    index = i;
                    break; // tapdıq, davam etməyə ehtiyac yoxdur
                }
                if (sirali[i] > axtarilan)
                {
                    break; // array artan sıradadır, daha irəlidə tapa bilmərik
                }
            }
            Console.WriteLine("6) " + axtarilan + " ededinin indexi: " + index);


            // ===== 6 (ikinci). Mənfi olmayan elementləri 2 artırmaq =====
            int[] ardicilliq = { -4, 0, 3, -1, 8 };
            for (int i = 0; i < ardicilliq.Length; i++)
            {
                if (ardicilliq[i] >= 0)
                {
                    ardicilliq[i] = ardicilliq[i] + 2;
                }
            }
            string netice = "";
            foreach (int eded in ardicilliq)
            {
                netice = netice + eded + " ";
            }
            Console.WriteLine("6b) Netice: " + netice);


            // ===== 7. Element neçə dəfə təkrarlanır =====
            int[] siyahi = { 1, 2, 3, 2, 4, 2 };
            int tapilacaq = 2;
            int tekrar = 0;
            foreach (int eded in siyahi)
            {
                if (eded == tapilacaq)
                {
                    tekrar = tekrar + 1;
                }
            }
            Console.WriteLine("7) " + tapilacaq + " ededi " + tekrar + " defe var");


            // ===== 8. Arrayı tərsinə çap etmək =====
            int[] tersArray = { 1, 2, 3, 4 };
            string ters = "";
            for (int i = tersArray.Length - 1; i >= 0; i--)
            {
                ters = ters + tersArray[i] + " ";
            }
            Console.WriteLine("8) Tersine: " + ters);


            // ===== 9. Ən kiçik element =====
            int enKicik = ededler[0];
            foreach (int eded in ededler)
            {
                if (eded < enKicik)
                {
                    enKicik = eded;
                }
            }
            Console.WriteLine("9) En kicik: " + enKicik);


            // ===== Sort: Array.Sort ilə sıralamaq =====
            int[] qarisiq = { 5, 1, 4, 2, 8 };
            Array.Sort(qarisiq);
            string sirali2 = "";
            foreach (int eded in qarisiq)
            {
                sirali2 = sirali2 + eded + " ";
            }
            Console.WriteLine("Sort) Siralanmis: " + sirali2);
        }
    }
}
