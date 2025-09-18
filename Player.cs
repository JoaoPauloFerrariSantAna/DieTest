using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomNumbers;

class Player
{
    private Dice die;
    private int wins;

    public Player(Dice die)
    {
        this.die = die;
        this.wins = 0;
    }

    public int RollDie()
    {
        return this.die.RollDie();
    }

    public int GetWins()
    {
        return this.wins;
    }

    public void UpdateWins()
    {
        this.wins += 1;
    }
}
