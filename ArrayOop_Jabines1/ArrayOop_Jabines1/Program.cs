using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayOop_Jabines1
{
    //Name: Jabines, Iasiah James D.
    //Activity Name: Array of Object OOP


    public class Program
    {
        static void Main(string[] args)
        {
            //Create an Array of Song 
            Song[] songs = new Song[4];

            //The Data for the Song
            songs[0] = new Songlist("Bury the light", "Casey Edwards", "Sep 21,2020", "Metalcore");
            songs[1] = new Songlist("White Night", "Hoyo-mix", "Jan 26,2024", "Pop and Electronic");
            songs[2] = new Songlist("PARTY OF YOUR LIFETIME", "On lyne", "Jul 21, 1999", "Pop");
            songs[3] = new Songlist("My love Mine All Mine", "Mitski", "Sep 15,2023", "Indie Pop");

            //Display Information for each Song
            foreach (Song s in songs) 
            {
                s.DisplayInfo();
            }

            // Preventing the Console to closed 
            Console.ReadKey();

        }
    }
}
