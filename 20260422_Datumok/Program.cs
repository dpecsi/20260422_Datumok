namespace _20260422_Datumok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dátum dátum = new Dátum(2026, 04, 22);
            Console.WriteLine($"{dátum}: {dátum.ÉvNapja}. napja az évnek, {dátum.HétNapja}, {(dátum.Ünnepnap ? "Ünnepnap" : dátum.Hétvége ? "Hétvége" : "Munkanap")}, az évben a {dátum.MunkanapSzáma}. munkanap");

            List<Dátum> dátumok = Dátum.LoadFromTxt("datumok_lista_v2.txt").ToList();
            foreach (var d in dátumok)
            {
                Console.WriteLine($"{d}: {d.ÉvNapja}. napja az évnek, {d.HétNapja}, {(d.Ünnepnap ? "Ünnepnap" : d.Hétvége ? "Hétvége" : "Munkanap")}, az évben a {d.MunkanapSzáma}. munkanap");
                d.Hozzáad(5);
                Console.WriteLine($"+ {d}");
            }
        }
    }
}
