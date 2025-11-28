using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kostkikonsolowa
{

   
    internal class Program
    {
        Random rand = new Random();

        /************************************************ 
 nazwa:    rozpocznij

 opis: Funkcja rozpoczynająca grę w rzuty kostkami. Prosi użytkownika o podanie liczby kostek do rzutu (od 3 do 10). Jeśli podana liczba jest poza tym zakresem, funkcja wywołuje samą siebie ponownie, aż do uzyskania prawidłowej wartości. Po uzyskaniu prawidłowej liczby kostek, wywołuje funkcję losujKostki, przekazując jej tę wartość.   
 parametry:brak;
 zwracany typ i opis: break
 autor: Miłosz Todys

 ************************************************/




        public void rozpocznij()
        {
            Console.WriteLine("Ile kostek chcesz rzucić (3-10)");
            var iloscKostek = int.Parse(Console.ReadLine());
            if (iloscKostek < 3 || iloscKostek > 10)
            {
                rozpocznij();
               


            }
            else
            {
                
                var suma = losujKostki(iloscKostek);
                Console.WriteLine("Liczba uzyskanych punktów  to: " + suma);
                Console.WriteLine("Jeszcze raz? (t/n)");
                var kontynuuj = Console.ReadLine();
                if (kontynuuj == "t")
                {
                    rozpocznij();
                }
            }

        }

/************************************************ 
        nazwa:    losuj kostki

        opis:    losuje wartość kostki dla podanej liczby kostek i wyświetla wyniki oraz sumę punktów. Następnie pyta użytkownika, czy chce kontynuować grę. Jeśli użytkownik wpisze "t", funkcja rozpoczyna grę ponownie, wywołując funkcję rozpocznij.
        parametry: int ilosc - przetrzymuje ilość kostek do wylosowania;   


        zwracany typ i opis: typ int - zwraca sumę punktów uzyskanych z rzutów kostkami;
        autor: Miłosz Todys
************************************************/



        public int losujKostki(int ilosc)
        {
            var id = 0;
            var suma = 0;
            for (int i =0 ; i<ilosc; i++)
            {
                id++;

                int wynik = rand.Next(1, 7);
                Console.WriteLine($"Kostka {id} : {wynik}");
                suma += wynik;

                
            }
            return suma;           
            
        }

        
        static void Main(string[] args)
        {
            Program program = new Program();
            program.rozpocznij();
        }
    }
}
