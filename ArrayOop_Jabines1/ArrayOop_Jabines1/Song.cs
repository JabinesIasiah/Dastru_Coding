using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayOop_Jabines1
{
    public class Song //Base Class
    {
        public string Name {  get; set; }
        public string OwnerSong {  get; set; }
        public string Date { get; set; }

        //parameterized Constructor 
        public Song(string name, string ownersong, string date) 
        {
            Name = name;
            OwnerSong = ownersong;
            Date = date;
        }
        public virtual void DisplayInfo()               
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Creator: " + OwnerSong);
            Console.WriteLine("Date: " + Date);
        }

       
    }

    public class Songlist : Song //Derived Class
    {
        public string Genre { get; set; }


        public Songlist(string name, string ownersong, string date, string genre) : base(name, ownersong, date)
        {
            Genre = genre;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("\n ~~~~~ Song Detail ~~~~~");
            Console.WriteLine("Genre: " + Genre);
            base.DisplayInfo();
        }
    }
}
