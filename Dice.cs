using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RandomNumbers;

class Dice
{
    private bool isRingged;
    private int[] dieFaces;
    private int dieNumber;
    private Random dieGenerator;


    public Dice(Random dieGenerator, bool isRingged, int[] dieFaces)
    {
        this.dieGenerator = dieGenerator;
        this.isRingged = isRingged;
        this.dieFaces = dieFaces;
        this.dieNumber = 0;
    }

    public int RollDie()
    {
        if (this.isRingged)
        {
            return this.dieFaces[this.dieGenerator.Next(this.dieFaces.Length)];
        }
        else
        {
            return this.dieFaces[this.dieGenerator.Next(1, this.dieFaces.Length)];
        }
    }
}
