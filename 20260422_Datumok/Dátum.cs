using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260422_Datumok
{
    ///
    /// TODO: 1. Számoljuk ki, hogy a dátum hányadik napja az évnek
    /// TODO: 2. Számoljuk ki, hogy hétvége van-e
    /// TODO: 3. Számoljuk ki, hogy a hétnek milyen napja
    /// TODO: 4. Számoljuk ki, hogy ünnepnap van-e
    /// TODO: 5. Számoljuk ki, hogy munkanap van-e
    /// TODO: 6. Számoljuk ki, hogy hányadik munkanapja az évnek
    /// TODO: Lehessen hozzáadni napokat a dátumhoz
    /// 

    public class Dátum
    {
        private int év;
        private int hónap;
        private int nap;

        public static IEnumerable<Dátum> LoadFromTxt(string fájl)
        {
            foreach (string sor in File.ReadAllLines(fájl))
            {
                Dátum d;
                try
                {
                    d = new Dátum(sor);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"{sor}: {e.Message}");
                    continue;
                }
                yield return d;
            }
        }

        public Dátum(string sor, char elválasztójel = '.')
        {
            string[] segéd = sor
                                .Trim(new char[] { '\t', '\r', '\n', ' ', elválasztójel })
                                .Split(elválasztójel);
            this.Év = int.Parse(segéd[0]);
            this.Hónap = int.Parse(segéd[1]);
            this.Nap = int.Parse(segéd[2]);
        }

        public Dátum(int év, int hónap, int nap)
        {
            this.Év = év;
            hónapokNapjai[2] = this.Szökőév ? 29 : 28;
            this.Hónap = hónap;
            this.Nap = nap;
        }

        public enum Napok
        {
            Hétfő,
            Kedd,
            Szerda,
            Csütörtök,
            Péntek,
            Szombat,
            Vasárnap
        }

        private static readonly List<(int, int)> _ünnepnapok = new List<(int, int)>
            { (1, 1), (3, 15), (5, 1), (8, 20), (10, 23), (11, 1), (12, 25), (12, 26) };

        private readonly int[] hónapokNapjai = new int[13]
            { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        public int HónapNapjainakSzáma
        {
            get
            {
                return hónapokNapjai[this.Hónap];
            }
        }

        public bool Szökőév
        {
            get
            {
                return (this.Év % 4 == 0 && this.Év % 100 != 0) ||
                    (this.Év % 400 == 0);
            }
        }

        public int ÉvNapja
        {
            get
            {
                return hónapokNapjai[..(Hónap)].Sum() + Nap;
            }
        }

        public bool Hétvége
        {
            get
            {
                return HétNapja >= Napok.Szombat;
            }
        }

        // Zeller-kongruencia
        public Napok HétNapja
        {
            get
            {
                return Dátum.AHétNapja(Év, Hónap, Nap);
            }
        }

        public static Napok AHétNapja(int év, int hónap, int nap)
        {
            int évmód = hónap <= 2 ? 1 : 0;
            int hómód = hónap <= 2 ? 12 : 0;
            int évszázad = (év - évmód) / 100;
            int évszám = (év - évmód) % 100;
            return (Napok)(((nap + ((13 * (hónap + hómód + 1)) / 5) + évszám + (évszám / 4) + (évszázad / 4) - (2 * évszázad)) % 7 + 700 + 5) % 7);
        }

        public bool Ünnepnap
        {
            get
            {
                return EzÜnnep(Hónap, Nap);
            }
        }

        public static bool EzÜnnep(int hónap, int nap)
        {
            return Dátum._ünnepnapok.Where(ünnep => ünnep.Item1 == hónap && ünnep.Item2 == nap).Count() > 0;
        }

        public bool Munkanap
        {
            get
            {
                return !Hétvége && !Ünnepnap;
            }
        }

        public int MunkanapSzáma
        {
            get
            {
                int munka = 0;
                for (int hó = 1; hó <= Hónap; hó++)
                {
                    for(int n = 1; n <= hónapokNapjai[Hónap]; n++)
                    {
                        if (hó == Hónap && n > Nap)
                            break;
                        if(EzÜnnep(hó, n) || AHétNapja(Év, hó, n) >= Napok.Szombat)
                        {
                            continue;
                        }
                        munka++;
                    }
                }
                return munka;
            }
        }

        public Dátum Hozzáad(int napokSzáma)
        {
            while(napokSzáma > 0)
            {
                int különbség = hónapokNapjai[Hónap] - Nap + 1;
                if (különbség > napokSzáma)
                {
                    Nap += napokSzáma;
                    napokSzáma = 0;
                }
                else
                {
                    if (Hónap < 12)
                    {
                        Hónap++;
                    }
                    else
                    {
                        Év++;
                        Hónap = 1;
                    }
                    Nap = 1;
                    napokSzáma -= különbség;
                }
            }
            return this;
        }

        public int Év { get => év; set => év = value; }
        public int Hónap {
            get => hónap;
            set
            {
                if(value <= 0 || value > 12)
                {
                    throw new ArgumentOutOfRangeException(nameof(Hónap), "A hónap értéke 1 és 12 között kell lennie");
                }
                hónap = value;
            }
        }
        public int Nap
        {
            get => nap;
            set
            {
                if(value <= 0 || value > this.hónapokNapjai[this.Hónap])
                {
                    throw new ArgumentOutOfRangeException(nameof(Nap), $"A nap értéke 1 és {this.hónapokNapjai[this.Hónap]} között kell lennie");
                }
                nap = value;
            }
        }

        public override string ToString()
        {
            return $"{this.Év}.{this.Hónap:D2}.{this.Nap:D2}";
        }
    }
}
