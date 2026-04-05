using System;
using System.Collections.Generic;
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
            Random random = new Random();
            this.id = random.Next(10001, 99999);
            this.playCount = 0;
            this.title = title;
        }

        public void increasePlayCount(int count) 
        {
            playCount += count;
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
