using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyfirstCSharpApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region YazdirmaKomutlari
            //Console.WriteLine("Selam"); //yazdiktan sonra alt satira geciyor
            //Console.Write("Hello world!"); //yazdiktan sonra yazdigi yerde duruyor
            //Console.WriteLine("Selam");
            //Console.Read(); //ekran geldiginde enter a basana kadar durmasi icin
            #endregion

            #region Degiskenler-String

            //Degisken_turu degisken_adi;

            // string name;
            // name = "Zeynep";
            // Console.Write(name);

            // string customerName;
            // string customerSurname;
            // string customerPhone, email, district, city;
            // customerName = "Zeynep";
            // customerSurname = "Bayraktar";
            // customerPhone = "+90 123 456 78 90";
            // email = "abcdef@gmail.com";
            // district = "Buca";
            // city = "Izmir";

            // Console.WriteLine("**** Rezervasyon Karti ****");
            // Console.WriteLine();
            // Console.WriteLine("Musteri: "+ customerName + " " + customerSurname);
            // Console.WriteLine("Iletisim: "+ customerPhone);
            // Console.WriteLine("Email: "+ email);
            // Console.WriteLine("Adres: " + district + "/" + city);
        
            #endregion

            #region Degiskenler-Int
            // int number = 24;
            // Console.WriteLine(number);

            // int hamburgerPrice = 300;
            // int cokePrice = 50;
            // int waterPrice = 10;

            // Console.WriteLine("Menu fiyati");
            // Console.WriteLine();
            // Console.WriteLine("Hamburger: " +hamburgerPrice+ "TL");
            // Console.WriteLine("Kola: " +cokePrice+ "TL");
            // Console.WriteLine("Su: " +waterPrice+ "TL");
            // Console.WriteLine();

            // int hamburgerCount = 2;
            // int cokeCount = 2;
            // int waterCount = 1;
            // int totalPrice = 0;
            // int totalHamburger = 0;
            // totalHamburger = hamburgerCount*hamburgerPrice;
            // totalPrice  = totalHamburger + cokeCount*cokePrice +waterCount*waterPrice;
            // Console.WriteLine(totalHamburger);
            // Console.WriteLine(totalPrice);
            #endregion

            #region Degiskenler-Double

            // double number;
            // number = 4.85;
            // Console.WriteLine(number);

            #endregion

            #region Degiskenler-Char

            // char symbol;
            // symbol = 'a';

            #endregion

            #region klavyedenVeriGirisi-String

            // string isim;
            // Console.Write("Ad: ");
            // isim = Console.ReadLine();
            // Console.WriteLine();
            // Console.WriteLine(isim);

            #endregion

            #region klavyedenVeriGirisi-Tam sayi girisi ve donusumler

            // int shoePrice;
            // shoePrice = 1000;
            // int shoeCount;
            // shoeCount = 0;
            // Console.Write("Ayakkabi sayisi: ");
            // shoeCount = int.Parse(Console.ReadLine()); //int'e donusturduk
            // Console.WriteLine("toplam fiyat: " + shoePrice*shoeCount + "TL");

            #endregion

            #region klavyedenOndalikliSayi- Double

            // double exam1, exam2, exam3, result;
            // Console.Write("exam 1: ");
            // exam1 = double.Parse(Console.ReadLine());
            // Console.Write("exam 2: ");
            // exam2 = double.Parse(Console.ReadLine());
            // Console.Write("exam 3: ");
            // exam3 = double.Parse(Console.ReadLine());
            // result = (exam1+exam2+exam3)/3;
            // Console.WriteLine();
            // Console.WriteLine(result);

            #endregion

            #region klavyedenChar

            // char gender;
            // Console.Write("Cinsiyet: ");
            // gender = char.Parse(Console.ReadLine());
            // Console.WriteLine(gender);

            #endregion

            #region kararYapilari- if else
            
            // Console.Write("sifre: ");
            // string password;
            // password = Console.ReadLine();
            // if (password == "abcd")
            // {
            //     Console.WriteLine("Sifre dogru");
            // }
            // else
            // {
            //     Console.WriteLine("sifre yanlis");
            // }

            // string capital, country;
            // Console.WriteLine("baskent: ");
            // capital = Console.ReadLine();
            // Console.WriteLine("ulke: ");
            // country = Console.ReadLine();

            // if(capital=="ankara" & country == "turkiye") // & ve 
            // {
            //     Console.WriteLine("Veriler dogrulandi");
            // }
            // else
            // {
            //     Console.WriteLine("dogrulanamadi");
            // }

            // string city;
            // Console.Write("sehir: ");
            // city = Console.ReadLine();

            // if(city=="bursa" | city=="izmir" | city=="ankara"| city == "istanbul") // | veya
            // {
            //     Console.WriteLine("sehir mevcut");
            // }
            // else
            // {
            //     Console.WriteLine("sehir mevcut degil");
            // }

            // != esit degil

            #endregion

            #region modIslemleri
            
            // int number;
            // number = 26;
            // int result = number % 5;
            // Console.WriteLine(result);

            #endregion

            #region switch case

            // Console.Write("ay girisi: ");
            // int monthNumber = int.Parse(Console.ReadLine());
            // switch (monthNumber)
            // {
            //     case 1: Console.Write("Ocak"); break;
            //     case 2: Console.Write("Subat"); break;
            //     case 3: Console.Write("Mart"); break;
            //     case 4: Console.Write("Nisan"); break;
            //     case 5: Console.Write("Mayis"); break;
            //     case 6: Console.Write("Haziran"); break;
            //     case 7: Console.Write("Temmuz"); break;
            //     case 8: Console.Write("Agustos"); break;
            //     case 9: Console.Write("Eylul"); break;
            //     case 10: Console.Write("Ekim"); break;
            //     case 11: Console.Write("Kasim"); break;
            //     case 12: Console.Write("Aralik"); break;
            // }

            #endregion

            #region for dongusu

            // int i;
            // for (i = 1; i <= 5; i++)
            // {
            //     Console.WriteLine("C# Egitim Kampi");
            // }

            #endregion

            #region while

            // int i =1;
            // while (i <= 10)
            // {
            //     Console.WriteLine("Merhaba Donguler");
            //     i++;
            // }

            // int i=1;
            // int sum=0;

            // while (i <= 10)
            // {
            //     sum += i;
            //     i++;
            // }
            // Console.WriteLine(sum);

            #endregion

            #region ornek
            //klavyeden girilen  3 basamakli sayinin basamakalari toplamini hesaplayan program

            // Console.Write("3 basamakli bir sayi girin: ");
            // int number = int.Parse(Console.ReadLine());
            // int ones, tens, hundreds;
            // int sum;

            // ones = number % 10;
            // hundreds = number / 100;
            // tens = (number % 100)/10;

            // sum = hundreds + tens + ones;
            // Console.Write(hundreds + "+" + tens + "+" + ones + "=");
            // Console.WriteLine(sum);

            #endregion

            #region dongulerde pratik uygulamalar
            
            //alt alta 10 yildiz
            // for(int i=1; i<=10; i++)
            // {
            //     Console.WriteLine("*");
            // }

            //yildiz ile dik ucgen 
            // for(int i=1; i<=5; i++)
            // {
            //     for(int j=1; j<=i; j++)
            //     {
            //       Console.Write("*");
            //     }
            //     Console.WriteLine();
            // }

            //yildiz ile ters dik ucgen 
            // for(int i=5; i>=1; i--)
            // {
            //     for(int j=1; j<=i; j++)
            //     {
            //       Console.Write("*");
            //     }
            //     Console.WriteLine();
            // }

            //*
            //**
            //***
            //****
            //*****
            //****
            //***
            //**
            //*  

            // for(int i=1; i<=5; i++)
            // {
            //     for(int j=1; j<=i; j++)
            //     {
            //       Console.Write("*");
            //     }
            //     Console.WriteLine();
            // }
            // for(int k=4; k>=1; k--)
            // {
            //     for(int l=1; l<=k; l++)
            //     {
            //       Console.Write("*");
            //     }
            //     Console.WriteLine();
            // }

            
            #endregion

            #region temel dizi ornekleri - arrays

            //DegiskenTuru [] DiziAdi = new DegiskenTuru[ElemanSayisi]

            // string[] colors=new string[4];
            // colors[0]="Kirmizi";
            // colors[1]="Sari";
            // colors[2]="Beyaz";
            // colors[3]="Mavi";

            // Console.WriteLine(colors[2]);

            // string[] cities = new string[5];
            // cities[0] = "Milano";
            // cities[1] = "Budapeste";
            // cities[2] = "Lyon";
            // cities[3] = "Kahire";
            // cities[4] = "Uskup";

            // Console.WriteLine(cities[4]);

            // string[] cities = {"Prag", "Roma", "Atina"};
            // Console.WriteLine(cities[2]);

            // int[] numbers = {4, 9, 12, 13, 25, 27, 38, 49, 51, 81, 90};
            // for(int i=0;i < numbers.Length; i++)
            // {
            //    if(numbers[i] % 3 == 0)
            //     {
            //         Console.WriteLine(numbers[i]);
            //     }
            // }

            // char[] symbols = {'a', 'b', 'c', '-', '*'};

            // int[] myArray = {47, 85, 95, 41, 25,635, 789, 86, 100};

            // int maxNumber = myArray[0];

            // for(int i = 0; i < myArray.Length; i++)
            // {
            //     if(myArray[i] > maxNumber)
            //     {
            //         maxNumber = myArray[i];
            //     }
            // }
            // Console.WriteLine(maxNumber);

            #endregion

            #region dizi metodlari

            // dizi.Length; -> uzunluk
            //Array.Sort(dizi); -> siralama
            //Array.Reverse(dizi); -> diziyi tersten yaz
            //Array.IndexOf(dizi, eleman); -> elemanin indexini verir
            //dizi.Max(); dizi.Min(); -> max ve min elemani bulmak icin

            #endregion
            
            #region Kullanicidan deger alma

            // string[] cities = new string[5];

            // for(int i = 0; i < cities.Length; i++)
            // {
            //     Console.Write($"Lutfen {i+1}. Sehri Giriniz: ");
            //     cities[i] = Console.ReadLine();
            // }

            // Console.WriteLine();
            // Console.WriteLine("----------------------");
            // for(int i = 0; i < cities.Length; i++)
            // {
            //     Console.WriteLine(cities[i]);
            // }

            #endregion

            #region ornek
            
            // int[] numbers = {12, 32, 43, 46, 75, 86, 79, 88, 92, 30};

            // Console.WriteLine("Cift Sayilar");
            // Console.WriteLine();

            // for(int i = 0; i < numbers.Length; i++)
            // {
            //     if(numbers[i] % 2 == 0)
            //     {
            //         Console.WriteLine(numbers[i]);
            //     }
            // }

            // Console.WriteLine();
            // Console.WriteLine("Tek Sayilar");
            // Console.WriteLine();


            // for(int i = 0; i < numbers.Length; i++)
            // {
            //     if(numbers[i] % 2 == 1)
            //     {
            //         Console.WriteLine(numbers[i]);
            //     }
            // }

            #endregion

            #region forearch dongusu

            //Forearch(1;2;3;4)

            //1: degiskem turu
            //2: degisken adi
            //3: in
            //4: liste, koleksiyon, dizi

            // string[] cities = {"milano", "roma", "budapeste", "ankara", "istanbul", "varsova"};

            // foreach(string city in cities)
            // {
            //     Console.WriteLine(city);
            // }

            // int[] numbers = {45, 13, 32, 5, 44, 9, 3957, 48};

            // foreach(int number in numbers)
            // {
            //     Console.WriteLine(number);
            // }

            // int[] numbers = {45, 13, 32, 5, 44, 9, 3957, 48};

            // foreach(int number in numbers)
            // {
            //     if(number % 2 == 0)
            //     {
            //         Console.WriteLine(number);
            //     }
                
            // }

            // int[] numbers = {45, 13, 32, 5, 44, 9, 3957, 48};

            // int total = 0;

            // foreach(int number in numbers)
            // {
            //     total += number;
            // }

            // Console.WriteLine(total);

            #endregion

            #region list ile forearch

            // List<int> numbers = new List<int>()
            // {
            //     1, 2, 3, 4, 5, 6, 7, 8, 9, 0
            // };

            // foreach(int number in numbers)
            // {
            //     Console.WriteLine(number);
            // }

            #endregion

            #region ornek-sinav sistemi

            Console.Write("***** C# Egitim Kampi Sinav Uygulamasi *****");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("-----------------------------------------");
            Console.Write("Sinifinizda kac ogrenci var: ");
            int studentCount = int.Parse(Console.ReadLine());
            Console.WriteLine("-----------------------------------------");

            string[] studentNames = new string[studentCount];
            double[] studentExamAvg = new double[studentCount];

            for(int i = 0; i < studentCount; i++)
            {
                Console.Write($"{i+1}. ogrencinim ismini giriniz:");
                studentNames[i] = Console.ReadLine();

                double totalExamResult = 0;

                for(int j = 0; j < 3; j++)
                {
                    Console.Write($"{studentNames[i]} isimli ogrencinin {j+1}. sinav notunu giriniz: ");
                    double value = double.Parse(Console.ReadLine());
                    totalExamResult += value;
                }
                Console.WriteLine();
                studentExamAvg[i] = totalExamResult/3;
            }

            for(int i = 0; i < studentCount; i++)
            {
                Console.WriteLine($"{studentNames[i]} adli ogrencinin ortalmasi: {studentExamAvg[i]}");

                if(studentExamAvg[i] >= 50)
                {
                    Console.WriteLine($"{studentNames[i]} adli ogrenci dersi gecti");
                }
                else
                {
                    Console.WriteLine($"{studentNames[i]} adli ogrenci dersten kaldi");
                }
            }

            #endregion

            Console.Read();



        }
    }
}
