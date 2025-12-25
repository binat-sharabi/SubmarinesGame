using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubmarinesGame
{
    public class GameUtil
    {
        public enum HitResult
        {
            Hit,
            Miss,
            Boom
        }

        Location[] startLocations = new Location[4]{
            new Location()
        {
            X = 1,
            Y = 0,
            Value = true
        },
            new Location()
        {
            X = 4,
            Y = 0,
            Value = true
        },
          new Location()
        {
           X = 0,
            Y = 1,
            Value = true
        },
          new Location()
        {
            X = 4,
            Y = 4,
            Value = true
        }

    };
        public void SetBoard(Location[][] board)
        {

            // TODO: Implement SetBoard

            // --------------------- // 
            // - X -   -   -   - X - // 
            // --------------------- // 
            // - X -   -   -   - X - // 
            // --------------------- // 
            // -   -   -   -   - X - // 
            // --------------------- // 
            // - X - X - X -   - X - // 
            // --------------------- // 
            // -   - X -   -   -   - // 
            // --------------------- // 

            //selected locations:
            /*
             * 1,0
             * 0,1
             * 1,1
             * 2,1
             * 4,1
             * 4,2
             * 4,3
             * 4,4
             * 0,3
             * 0,4
             */
            initBoard(board);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {

                    if (board[i][j]?.Value == true)
                    {
                        continue;
                    }
                    int startIndex = StartArray(board[i][j].X, board[i][j].Y);


                    if (startIndex > 0)
                    {
                        bool isHorizontal = startIndex % 2 == 0;

                        if (isHorizontal)
                        {
                            for (int k = 0, m = i; k < startIndex; k++, m--)
                            {
                                board[m][j] = new Location()
                                {
                                    X = k,
                                    Y = j,
                                    Value = true
                                };
                            }
                        }
                        else
                        {
                            for (int k = 0, m = j; k < startIndex; k++, m++)
                            {
                                board[i][m] = new Location()
                                {
                                    X = i,
                                    Y = k,
                                    Value = true
                                };
                            }
                        }

                    }
                    else
                    {
                        board[i][j] = new Location()
                        {
                            X = i,
                            Y = j,
                            Value = false
                        };
                    }
                }
            }
        }

        private void initBoard(Location[][] board)
        {
            for (int i = 0; i < 5; i++)
            {
                board[i] = new Location[5];
                for (int j = 0; j < 5; j++)
                {
                    board[i][j] = new Location()
                    {
                        X = i,
                        Y = j,
                        Value = false
                    };
                }
            }
        }

        //   y
        //   ^
        // 4 |
        //   |
        // 3 |
        //   |
        // 2 |
        //   |
        // 1 |
        //   |
        // 0 L__________________> x
        //   0   1   2   3   4  




        public int StartArray(int x, int y)
        {
            for (int i = 0; i < startLocations.Length; i++)
            {
                if (startLocations[i].X == x && startLocations[i].Y == y)
                {
                    return i + 1; //return index of array
                }
            }
            return 0;
        }

        public HitResult Hit(int x, int y, Location[][] board)
        {
            if (board[x][y].Value == true)
            {
                board[x][y].IsHit = true;
                if (AllInArrayAreHit(x, y, board))
                {
                    return HitResult.Boom;
                }
                return HitResult.Hit;
            }
            return HitResult.Miss;
        }

        private bool AllInArrayAreHit(int x, int y, Location[][] board)
        {
            bool isAllHit = true;
            for (int q= 0; q < startLocations.Length; q++)
            {
                bool isHorizontal = (q+1) % 2 == 0;

                if (isHorizontal)
                {
                    for (int k = 0, m = y; k <= q && m>=0; k++, m--)
                    {
                        if (!board[x][m].IsHit)
                        {
                            isAllHit = false;
                            break;
                        }
                    }
                }
                else
                {
                    for (int k = 0, m = x; k <= q && m<startLocations.Length; k++, m++)
                    {
                        if (!board[m][y].IsHit)
                        {
                            isAllHit = false;
                            break;
                        }
                    }
                }
            }
            return isAllHit;
        }
    }
}
