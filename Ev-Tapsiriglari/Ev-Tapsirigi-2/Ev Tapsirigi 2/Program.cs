// ===== 1. 1-100 arasi cut ededlerin cemi =====
{
    int cem = 0;

    for (int i = 1; i <= 100; i++)
    {
        if (i % 2 == 0)
        {
            cem += i;
        }
    }

    Console.WriteLine("Cut ededlerin cemi: " + cem);
}

// ===== 2. Sade ve ya murekkeb =====
{
    Console.Write("Ededi daxil edin: ");
    int n = int.Parse(Console.ReadLine());

    if (n < 2)
    {
        Console.WriteLine("Ne sade, ne murekkebdir");
    }
    else
    {
        bool sadedir = true;

        for (int i = 2; i < n; i++)
        {
            if (n % i == 0)
            {
                sadedir = false;
                break;
            }
        }

        if (sadedir)
        {
            Console.WriteLine("Sadedir");
        }
        else
        {
            Console.WriteLine("Murekkebdir");
        }
    }
}

// ===== 3. Ededin mertebeleri =====
{
    Console.Write("Ededi daxil edin: ");
    int n = int.Parse(Console.ReadLine());

    int mertebe = 1;

    while (n > 0)
    {
        int reqem = n % 10;
        Console.WriteLine(mertebe + " mertebesi: " + reqem + " (deyeri: " + reqem * mertebe + ")");

        n /= 10;
        mertebe *= 10;
    }
}

// ===== 4. 2-nin quvvetidirmi =====
{
    Console.Write("Ededi daxil edin: ");
    int n = int.Parse(Console.ReadLine());

    if (n <= 0)
    {
        Console.WriteLine("Quvveti deyil");
    }
    else
    {
        while (n % 2 == 0)
        {
            n /= 2;
        }

        if (n == 1)
        {
            Console.WriteLine("Quvvetidir");
        }
        else
        {
            Console.WriteLine("Quvveti deyil");
        }
    }
}

// ===== 5. 1-den M-e qeder 3-e bolunenlerin sayi =====
{
    Console.Write("M-i daxil edin: ");
    int m = int.Parse(Console.ReadLine());

    int say = 0;

    for (int i = 1; i <= m; i++)
    {
        if (i % 3 == 0)
        {
            say++;
        }
    }

    Console.WriteLine("3-e bolunenlerin sayi: " + say);
}

// ===== 6. Ededin bolenleri =====
{
    Console.Write("Ededi daxil edin: ");
    int n = int.Parse(Console.ReadLine());

    Console.WriteLine(n + " ededinin bolenleri:");

    for (int i = 1; i <= n; i++)
    {
        if (n % i == 0)
        {
            Console.WriteLine(i);
        }
    }
}

// ===== 7. 0 ile x arasinda y-e bolunen en boyuk eded =====
{
    Console.Write("x: ");
    int x = int.Parse(Console.ReadLine());
    Console.Write("y: ");
    int y = int.Parse(Console.ReadLine());

    if (y == 0)
    {
        Console.WriteLine("y 0 ola bilmez");
    }
    else
    {
        int netice = -1;

        for (int i = x; i >= 1; i--)
        {
            if (i % y == 0)
            {
                netice = i;
                break;
            }
        }

        Console.WriteLine("Netice: " + netice);
    }
}

// ===== 8. 3 reqemli ededin reqemlerinin hasili =====
{
    Console.Write("3 reqemli ededi daxil edin: ");
    int n = int.Parse(Console.ReadLine());

    if (n < 100 || n > 999)
    {
        Console.WriteLine("Eded 3 reqemli deyil");
    }
    else
    {
        int yuzluk = n / 100;
        int onluq = (n / 10) % 10;
        int teklik = n % 10;

        int hasil = yuzluk * onluq * teklik;
        Console.WriteLine(yuzluk + " * " + onluq + " * " + teklik + " = " + hasil);
    }
}

// ===== 9. Supermarket aksiyasi =====
{
    Console.Write("1-ci mehsulun qiymeti: ");
    double a = double.Parse(Console.ReadLine());
    Console.Write("2-ci mehsulun qiymeti: ");
    double b = double.Parse(Console.ReadLine());
    Console.Write("3-cu mehsulun qiymeti: ");
    double c = double.Parse(Console.ReadLine());

    double enUcuz = a;

    if (b < enUcuz)
    {
        enUcuz = b;
    }

    if (c < enUcuz)
    {
        enUcuz = c;
    }

    double odenis = a + b + c - enUcuz;
    Console.WriteLine("Odenilecek mebleg: " + odenis + " AZN");
}

// ===== 10. X, Y, Z icinde en kiciyi =====
{
    Console.Write("X: ");
    int x = int.Parse(Console.ReadLine());
    Console.Write("Y: ");
    int y = int.Parse(Console.ReadLine());
    Console.Write("Z: ");
    int z = int.Parse(Console.ReadLine());

    int enKicik = x;

    if (y < enKicik)
    {
        enKicik = y;
    }

    if (z < enKicik)
    {
        enKicik = z;
    }

    Console.WriteLine("En kicik: " + enKicik);
}