using System;
using System.Collections.Generic;
using System.Text;

namespace FyraIRad.Core
{
    public class Game : Observable
    {
        public Player Player1 { get; private set; }

        public Player Player2 { get; private set; }

        private GameBoard _board;

        public GameBoard Board
        {
            get { return _board; }
            set { _board = value; OnPropertyChanged(); }
        }

        private Player _currentPlayer;

        public Player CurrentPlayer
        {
            get { return _currentPlayer; }
            set 
            { 
                _currentPlayer = value; OnPropertyChanged(); 
            }
        }

        public Game()
        {
            Player1 = new Player("Spelare 1", "Green");
            Player2 = new Player("Spelare 2", "Red");
            Board = new GameBoard();
            _currentPlayer = Player1;
            Player1.IsCurrent = true;
        }

        public void SwitchPlayer()
        {
            if (CurrentPlayer == Player1)
            {
                Player1.IsCurrent = false;
                CurrentPlayer = Player2;
                Player2.IsCurrent = true;
            }
            else
            {
                Player2.IsCurrent = false;
                CurrentPlayer = Player1;
                Player1.IsCurrent = true;
            }
        }


        public bool MakeMove(int column)
        {
            for (int row = Board.Rows-1; row >= 0; row--)
            {
                BoardPosition position = Board.GetPosition(row, column);
                if (position.OccupiedBy == null)
                {
                    position.OccupiedBy = CurrentPlayer;
                    return true;
                }
            }
            return false;
        }

        public bool CheckForWin()
        {
            // Check horizontal, vertical, and diagonal lines for a win
            for (int row = 0; row < Board.Rows; row++)
            {
                for (int col = 0; col < Board.Columns; col++)
                {
                    if (CheckLine(row, col, 1, 0) || // Horizontal
                        CheckLine(row, col, 0, 1) || // Vertical
                        CheckLine(row, col, 1, 1) || // Diagonal down-right
                        CheckLine(row, col, 1, -1))   // Diagonal down-left
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool CheckLine(int startRow, int startCol, int rowIncrement, int colIncrement)
        {
            Player? firstPlayer = Board.GetPosition(startRow, startCol).OccupiedBy;
            if (firstPlayer == null)
                return false;
            for (int i = 1; i < 4; i++)
            {
                int newRow = startRow + i * rowIncrement;
                int newCol = startCol + i * colIncrement;
                if (newRow < 0 || newRow >= Board.Rows || newCol < 0 || newCol >= Board.Columns)
                    return false;
                if (Board.GetPosition(newRow, newCol).OccupiedBy != firstPlayer)
                    return false;
            }
            for (int i = 0; i < 4; i++)
            {
                int newRow = startRow + i * rowIncrement;
                int newCol = startCol + i * colIncrement;
                var position = Board.GetPosition(newRow, newCol);
                position.IsInWinnerRow = true;
            }
            return true;
        }

        public void NewRound()
        {
            Board = new GameBoard();
        }

        public bool CheckForDraw()
        {
            for (int row = 0; row < Board.Rows; row++)
            {
                for (int col = 0; col < Board.Columns; col++)
                {
                    if (Board.GetPosition(row, col).OccupiedBy == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
