using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    public class Record
    {
        public int id { get; set; }
        public int bestScore { get; set; }
        public string name { get; set; }
        public double timeInSeconds { get; set; }
        public bool[] levelComplete = { false, false, false };

        public Record(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
    }
}
