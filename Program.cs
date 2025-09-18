using RandomNumbers;

namespace RandomNumbers;

internal class Program
{
    static int[] dieFaces = { 1, 2, 3, 4, 5, 6, 7 };
    static Dice globalDie = new Dice(new Random(), false, dieFaces);

    public static void RunGame()
    {

    }

    static void Main(string[] args)
    {
        Player player1 = new Player(globalDie);
        Player player2 = new Player(globalDie);


        while (true)
        {
            int player1Number = player1.RollDie();
            int player2Number = player2.RollDie();

            if (player1Number == player2Number)
            {
                Console.WriteLine("Empate!");
                continue;
            } else if(player1Number > player2Number)
            {
                player1.UpdateWins();
            } else
            {
                player2.UpdateWins();
            }

            if (player1.GetWins() == 2)
            {
                Console.WriteLine("Player1 wins");
                break;
            } else if (player2.GetWins() == 2)
            {
                Console.WriteLine("Player2 wins");
                break;
            }

        }
    }
}
