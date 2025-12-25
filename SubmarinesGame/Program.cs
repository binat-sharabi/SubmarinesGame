using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubmarinesGame
{
    class Program
    {
        static void Main(string[] args)
        {
            var util = new GameUtil();
            var gameBoard = new Location[5][];
            util.SetBoard(gameBoard);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 4; j >= 0; j--)
                {
                    Console.Write(gameBoard[i][j].Value);
                }
                Console.WriteLine('\n');
            }

            Console.WriteLine(gameBoard[0]);
            Console.WriteLine(gameBoard[1]);

            Console.WriteLine(gameBoard[2]);

            Console.WriteLine(gameBoard[3]);
            Console.WriteLine(gameBoard[4]);

            Console.WriteLine(util.Hit(0, 0, gameBoard)); // TODO: should result Miss
            Console.WriteLine(util.Hit(1, 0, gameBoard)); // TODO: should result Boom
            Console.WriteLine(util.Hit(0, 3, gameBoard)); // TODO: should result Hit
            Console.WriteLine(util.Hit(0, 4, gameBoard)); // TODO: should result Boom
            Console.WriteLine(util.Hit(4, 1, gameBoard)); // TODO: should result Hit
            Console.WriteLine(util.Hit(4, 2, gameBoard)); // TODO: should result Hit
            Console.WriteLine(util.Hit(4, 3, gameBoard)); // TODO: should result Hit
            Console.WriteLine(util.Hit(4, 4, gameBoard)); // TODO: should result Boom
            Console.WriteLine(util.Hit(4, 0, gameBoard)); // TODO: should result Miss

            Console.ReadLine();
        }
    }
}
