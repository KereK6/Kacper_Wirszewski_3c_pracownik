using System;

namespace SystemZarzadzaniaPracownikami
{
    public class Pracownik
    {
        private decimal wynagrodzenie;
        protected string imie;
        internal string dzial;

        public Pracownik(string imie, string dzial, decimal wynagrodzenie)
        {
            this.imie = imie;
            this.dzial = dzial;
            if (wynagrodzenie > 0)
            {
                this.wynagrodzenie = wynagrodzenie;
            }
            else
            {
                this.wynagrodzenie = 0;
            }
        }

        public void PokazDane()
        {
            Console.WriteLine($"Pracownik: {imie} | Dział: {dzial} | Wynagrodzenie: {wynagrodzenie:C}");
        }

        public void ZmienWynagrodzenie(decimal kwota)
        {
            if (kwota > 0)
            {
                wynagrodzenie = kwota;
                Console.WriteLine($"Wynagrodzenie dla {imie} zostało zmienione na: {wynagrodzenie:C}");
            }
            else
            {
                Console.WriteLine("Błąd: Kwota wynagrodzenia musi być większa od zera!");
            }
        }
    }

    public class Kierownik : Pracownik
    {
        public Kierownik(string imie, string dzial, decimal wynagrodzenie)
            : base(imie, dzial, wynagrodzenie)
        {
        }

        public void PrzedstawSie()
        {
            Console.WriteLine($"Cześć, jestem kierownikiem. Mam na imię {imie}.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Pracownik pracownik = new Pracownik("Jan Kowalski", "IT", 4500m);
            Kierownik kierownik = new Kierownik("Anna Nowak", "Zarząd", 8000m);

            pracownik.PokazDane();
            kierownik.PokazDane();
            kierownik.PrzedstawSie();

            pracownik.ZmienWynagrodzenie(5200m);
            pracownik.PokazDane();

            Console.WriteLine($"Dział: {pracownik.dzial}");

            Console.ReadKey();
        }
    }
}