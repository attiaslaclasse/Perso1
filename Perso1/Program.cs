
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Perso1
{
    internal class Program
    {
        static int saisieNbrNotes() 
        {
            //Saisie du nombre voulu de notes
            int nbrNotes = -1;
            do
            {
                Console.Write("Combien de notes désirez vous saisir ?    ");
                try
                {
                    nbrNotes = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Erreur de saisie... Veuillez recommencer ! ");
                }
            } while (nbrNotes <= 0);
            return nbrNotes;
        }
        static float totalNotes (int nbrNotes) 
        {
            float total = 0;
            for (int i = 1; i <= nbrNotes; i++)
            {
                bool noteCorrect = false;
                float note = -1;
                while (!noteCorrect)
                {
                    try
                    {
                        Console.Write("Saisir la note " + i + " :    ");
                        note = float.Parse(Console.ReadLine());
                        if (note >= 0 && note <= 20)
                        {
                            noteCorrect = true;
                            total += note;
                        }
                        else
                        {
                            Console.WriteLine("Veillez saisir une note entre 0 et 20 !");
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Erreur de saisie... Veuillez saisir correctement la note " + i + " :   ");
                    }
                }
            }
            return total;
        }

        static void Main(string[] args)
        {
            //Appeler la fonction pour saisir le nombre de notes
            int nbrNotes = saisieNbrNotes();
            //Appeler la fonction pour saisir les notes
            float total = totalNotes(nbrNotes);          
            //Calcul et affichage de la moyenne
            Console.WriteLine("La moyenne générale est de " + total / nbrNotes + "/20.");
            Console.ReadLine();
        }
    }

}