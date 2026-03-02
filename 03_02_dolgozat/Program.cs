using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_02_dolgozat
{
    internal class Program
    {
        static Random rnd = new Random();

        #region Lépj a csúcsra (1. feladat)
        static int[] jatekosok;
        static int[] hatosok;
        static void Haladas(int i)
        {
            int dobas = rnd.Next(1, 7);

            switch (dobas)
            {
                case 1:
                    if (jatekosok[i] < 3) { jatekosok[i] = 0; }
                    else { jatekosok[i] -= 3; }
                    hatosok[i] = 0;
                    Console.WriteLine($"Játékos {i + 1}. {dobas} dobot: Vissza csúszik 3 lépést,\n\tjelenlegi pozició: {jatekosok[i]}");
                    break;

                case 2:
                    jatekosok[i] += dobas;
                    hatosok[i] = 0;
                    Console.WriteLine($"Játékos {i + 1}. {dobas} dobot: 2 lépést tesz előre,\n\tjelenlegi pozició: {jatekosok[i]}");
                    break;

                case 3:
                    jatekosok[i] += dobas;
                    hatosok[i] = 0;
                    Console.WriteLine($"Játékos {i + 1}. {dobas} dobot: 3 lépést tesz előre,\n\tjelenlegi pozició: {jatekosok[i]}");
                    break;

                case 4:
                    jatekosok[i] += dobas;
                    hatosok[i] = 0;
                    Console.WriteLine($"Játékos {i + 1}. {dobas} dobot: 4 lépést tesz előre,\n\tjelenlegi pozició: {jatekosok[i]}");
                    break;

                case 5:
                    jatekosok[i] += dobas;
                    hatosok[i] = 0;
                    Console.WriteLine($"Játékos {i + 1}. {dobas} dobot: 5 lépést tesz előre,\n\tjelenlegi pozició: {jatekosok[i]}");
                    break;

                case 6:
                    jatekosok[i] += 10;
                    hatosok[i]++;
                    Console.WriteLine($"Játékos {i + 1}. {dobas} dobot: talált egy rövidétést, ezzel 10 lépést tesz előre,\n\tjelenlegi pozició: {jatekosok[i]}");
                    break;

                default:
                    break;
            }
        }
        static void Csucsjatek()
        {
            string jateksok_szama = "";
            int jsz = 0;

            Console.WriteLine("Lépj a csúcsra!");
            do
            {
                Console.Write("Kérem adja meg a játékosok számát: ");
                jateksok_szama = Console.ReadLine();
            }
            while (!int.TryParse(jateksok_szama, out jsz));
            Console.WriteLine();

            jatekosok = new int[jsz];
            hatosok = new int[jsz];
            bool nyert = false;
            int kor_szamalo = 0;

            while(!nyert)
            {
                kor_szamalo++;
                Console.WriteLine($"{kor_szamalo}. Kör:");
                for (int i = 0; i < jatekosok.Length; i++)
                {
                    if (jatekosok[i] >= 25)
                    {
                        Haladas(i);
                    }
                    Haladas(i);
                }
                Console.WriteLine();

                int jatekos_szamalo = 0;
                while(!nyert && jatekos_szamalo < jatekosok.Length)
                {
                    if (hatosok[jatekos_szamalo] == 3)
                    {
                        nyert = true;
                        Console.WriteLine($"{jatekos_szamalo + 1}. játékos három hatost dobot egymás után, ezzel megnyerve a játékot!");
                    }
                    jatekos_szamalo++;
                }

                jatekos_szamalo = 0;
                while (!nyert && jatekos_szamalo < jatekosok.Length)
                {
                    if (jatekosok[jatekos_szamalo] >= 50)
                    {
                        nyert = true;
                        Console.WriteLine($"{jatekos_szamalo + 1}. játékos elsőként érte el a csúcsót, ezzel megnyerve a játékot!");
                    }
                    jatekos_szamalo++;
                }
            }
            Console.WriteLine();

            int[] jatesok_rendezet = jatekosok.ToArray();
            Array.Sort(jatesok_rendezet);
            Array.Reverse(jatesok_rendezet);
            Console.WriteLine("Eredmény: ");
            for (int i = 0; i < jatesok_rendezet.Length; i++)
            {
                int jatekos = Array.IndexOf(jatekosok, jatesok_rendezet[i]);
                Console.WriteLine($"{i + 1}: Játékos {jatekos + 1}, {jatekosok[jatekos]} lépéssel");
            }

        }
        #endregion

        #region Bingo simulátor (2. feladat)
        static void Bingo()
        {
            Console.WriteLine("Bingo:");
            int[,] j_kartyak = new int[10, 5];
            int[] kihuzott = new int[20];

            for (int i = 0; i < j_kartyak.GetLength(0); i++)
            {
                for (int j = 0; j < j_kartyak.GetLength(1); j++)
                {
                    j_kartyak[i, j] = rnd.Next(1, 76);
                }
            }

            for (int i = 0; i < kihuzott.Length; i++)
            {
                kihuzott[i] = rnd.Next(1, 76);
            }

            for (int i = 0; i < j_kartyak.GetLength(0); i++)
            {
                int talalat = 0;
                for (int j = 0; j < j_kartyak.GetLength(1); j++)
                {
                    for (int k = 0; k < kihuzott.Length; k++)
                    {
                        if (kihuzott[k] == j_kartyak[i,j])
                        {
                            talalat++;
                        }
                    }
                }
                Console.Write($"Játékos {i + 1}-nak/-nek {talalat} helyes tippje volt!");
                Console.WriteLine();
            }
        }
        #endregion
        static void Main(string[] args)
        {
            //Lépj a csúcsra (1. feladat)
            Csucsjatek();
            Console.WriteLine();

            //Bingo simulátor (2. feladat)
            Bingo();

            Console.ReadKey();
        }
    }
}
