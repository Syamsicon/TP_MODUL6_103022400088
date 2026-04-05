using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MODUL6_103022400088
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title) 
        {
            Debug.Assert(title != null, "Title tidak boleh null!");
            Debug.Assert(title.Length <= 100, "Title maksimal 100 karakter!");

            Random random = new Random();
            this.id = random.Next(10001, 99999);
            this.playCount = 0;
            this.title = title;
        }

        public void increasePlayCount(int count) 
        {
            Debug.Assert(count <= 10_000_000, "Input penambahan maksimal 10.000.000!");
            try
            {
                playCount = checked(playCount + count);
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("[OVERFLOW ERROR] PlayCount melebihi batas integer: " + ex.Message);
            }
        }

        public void printTrackDetail() 
        {
            Console.WriteLine("======= TRACK DETAILS =======");
            Console.WriteLine("ID         :" + id);
            Console.WriteLine("Title      :" + title);
            Console.WriteLine("Play Count :" + playCount);
            Console.WriteLine("=============================");
        }
    }
}
