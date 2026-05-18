
using System;
class Program
{
    /*
   *  procedura stampa tabella 
   */
    static void Tabella()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("\n===== MENU OPERAZIONI =====");
        Console.ResetColor();

        Console.WriteLine("1) Somma");
        Console.WriteLine("2) Sottrazione");
        Console.WriteLine("3) Moltiplicazione");
        Console.WriteLine("4) Divisione");
        Console.WriteLine("5) Potenza");
        Console.WriteLine("===========================\n");
    }
    /*
    * funzione chiedo 1 operando
    */
    static double primoOperando()
    {
        double n1;
        Console.WriteLine("inserisci il primo operando");
        n1 = Convert.ToDouble(Console.ReadLine());
        return n1;
    }

    /*
    * funzione chiedo 2 operando
    */
    static double secondoOperando()
    {
        double n2;
        Console.WriteLine("inserisci il secondo operando");
        n2 = Convert.ToDouble(Console.ReadLine());
        return n2;
    }

    /*
     * funzione Addizione
     */
    static double Addizione(double N1, double N2)
    {
        double r;
        r = N1 + N2;
        return r;
    }
    /*
     * funzione Sottrazione
     */
    static double Sottrazione(double N1, double N2)
    {
        double r;
        r = N1 - N2;
        return r;
    }
    /*
     * funzione Moltiplicazione
     */
    static double Moltiplicazione(double N1, double N2)
    {
        double r;
        r = N1 * N2;
        return r;
    }
    /*
    * funzione Divisione
    */
    static double Divisione(double N1, double N2)
    {
        double r;
        r = N1 / N2;
        return r;
    }
    /*
   * funzione chiedo base
   */
    static int Base()
    {
        int n1;
        Console.WriteLine("inserisci la base");
        n1 = Convert.ToInt16(Console.ReadLine());
        return n1;
    }
    /*
  * funzione chiedo esponente
  */
    static int Esponente()
    {
        int n2;
        Console.WriteLine("inserisci l esponente ");
        n2 = Convert.ToInt16(Console.ReadLine());
        return n2;
    }
    /*
    * funzione Potenza 
    */
    static double Potenza(double N1, double N2)
    {
        double r = 1;
        if (N2 >= 0)
        {
            for (int i = 0; i < N2; i++)
            {
                r = r * N1;
            }
        }
        else
        {
            N2 = N2 * -1;
            for (int i = 0; i < N2; i++)
            {
                r = r * N1;
            }
            r = 1 / r;
        }
        return r;
    }
    static void Main()
    {
        int nOp, scelta;
        double N1 = 0, N2 = 0, risultato;
        string risultatoS;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("------------------------------------");
        Console.WriteLine("           CALCOLATRICE ON");
        Console.WriteLine("------------------------------------");
        Console.ResetColor();


        Console.WriteLine("Inserire quante operazioi vuoi fare:  ");
        nOp = Convert.ToInt16(Console.ReadLine());


        for (int i = 0; i < nOp; i++)
        {
            Console.Clear();
            Tabella();

            Console.WriteLine("quale operazione vuoi fare?");
            scelta = Convert.ToInt16(Console.ReadLine());

            switch (scelta)
            {
                case 1:

                    N1 = primoOperando();
                    N2 = secondoOperando();

                    /*
                    * chiamata alla funzione addizione
                   */
                    risultato = Addizione(N1, N2);
                    Console.WriteLine($"Il risultato dell addizione e: {risultato}");
                    break;

                case 2:

                    N1 = primoOperando();
                    N2 = secondoOperando();

                    /*
                    * chiamata alla funzione sottrazione
                   */
                    risultato = Sottrazione(N1, N2);
                    Console.WriteLine($"Il risultato della sottrazione e: {risultato}");
                    break;

                case 3:

                    N1 = primoOperando();
                    N2 = secondoOperando();

                    /*
                    * chiamata alla funzione moltiplicazione
                   */
                    risultato = Moltiplicazione(N1, N2);
                    Console.WriteLine($"Il risultato della moltiplicazione e: {risultato}");

                    break;

                case 4:
                    N1 = primoOperando();
                    N2 = secondoOperando();

                    if (N2 != 0)
                    {
                        /*
                        * chiamata alla funzione divisione
                       */
                        risultato = Divisione(N1, N2);
                        Console.WriteLine($"Il risultato della divisione e: {risultato}");
                    }
                    else if (N1 != 0)
                    {
                        risultatoS = "impossibile";
                        Console.WriteLine($"Il risultato della divisione e: {risultatoS}");
                    }
                    else
                    {
                        risultatoS = "indeterminata";
                        Console.WriteLine($"Il risultato della divisione e: {risultatoS}");
                    }
                    break;

                case 5:

                    N1 = Base();
                    N2 = Esponente();

                    /*
                     * chiamata alla funzione potenza
                    */
                    risultato = Potenza(N1, N2);

                    Console.WriteLine($"Il risultato della potenza e: {risultato}");

                    break;

                default:
                    Console.WriteLine("Operazione non riconosciuta.");
                    break;


            }
            Console.WriteLine("\n------------------------------------\n");
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("------------------------------------");
        Console.WriteLine("           CALCOLATRICE OFF");
        Console.WriteLine("------------------------------------");
        Console.ResetColor();
    }
}



