using System.Diagnostics;

namespace FyraIRad.Core
{
    public class Player : Observable
    {

        public Player(string name, string color)
        {
            _name = name;
            _color = color;
        }

        private string _name;

        

        public string Name
		{
			get { return _name; }
			set { _name = value; OnPropertyChanged(); }
		}

        private string _color;

        public string Color
        {
            get { return _color; }
            set { _color = value; OnPropertyChanged(); }
        }

        private bool _isCurrent;

        public bool IsCurrent
        {
            get { return _isCurrent; }
            set { _isCurrent = value; OnPropertyChanged(); }
        }

        private int _score;

        public int Score
        {
            get { return _score; }
            set { _score = value; OnPropertyChanged(); }
        }

        private bool _autoPlay;

        public bool AutoPlay
        {
            get { return _autoPlay; }
            set { _autoPlay = value; OnPropertyChanged(); }
        }


        public int SuggestMove(GameBoard board)
        {
            // Suggest a move based on the current state of the board
            int bestScore = -1;
            int bestMove = board.Columns / 2; // Default to the middle column if no better move is found
            for (int col = 0; col < board.Columns; col++)
            {
                for (int row = board.Rows - 1; row >= 0; row--)
                {
                    if (board.GetPosition(row, col).OccupiedBy == null)
                    {
                        int ownScore = GetScoreFor(board, col, row, this);
                        
                        if ( ownScore > bestScore || (ownScore == bestScore && Random.Shared.Next(board.Columns) == 0)) 
                        {
                            bestScore = ownScore;
                            bestMove = col;
                        }

                        int opponentScore = GetScoreFor(board, col, row, null);
                        if (opponentScore > bestScore || (opponentScore == bestScore && Random.Shared.Next(board.Columns) == 0))
                        {
                            bestScore = opponentScore;
                            bestMove = col;
                        }
                        Debug.Print($"Column: {col} Own score: {ownScore} Opponent score: {opponentScore}");
                        break;
                    }
                }

            }
            return bestMove;
        }

        private int GetScoreFor(GameBoard board, int col, int row, Player? player)
        {
            
            int verticalScore = GetScoreForDirection(board, col, row, player, colDir: 0, rowDir: 1) +
                                GetScoreForDirection(board, col, row, player, colDir: 0, rowDir: -1);
            int horizontalScore = GetScoreForDirection(board, col, row, player, colDir: 1, rowDir: 0) + 
                                    GetScoreForDirection(board, col, row, player, colDir: -1, rowDir: 0);
            int diagonalScore1 = GetScoreForDirection(board, col, row, player, colDir: 1, rowDir: 1) +
                                GetScoreForDirection(board, col, row, player, colDir: -1, rowDir: -1);
            int diagonalScore2 = GetScoreForDirection(board, col, row, player, colDir: 1, rowDir: -1) +
                                GetScoreForDirection(board, col, row, player, colDir: -1, rowDir: 1);
            
            return Math.Max(Math.Max(verticalScore, horizontalScore), Math.Max(diagonalScore1, diagonalScore2));
        }

        private int GetScoreForDirection(GameBoard board, int col, int row, Player? player, int colDir, int rowDir)
        {
            int score = 0;
            // Implementation for calculating score in a specific direction
            for (int i = 1; i < 4; i++)
            {
                int newcol = col + colDir * i;
                int newrow = row + rowDir * i;
                if (newcol < 0 || newcol >= board.Columns || newrow < 0 || newrow >= board.Rows)
                {
                    break; // Out of bounds
                }
                var position = board.GetPosition(newrow, newcol);
                if(position.OccupiedBy is null )
                {
                    score += 1;
                }
                else if((player == this && position.OccupiedBy == this) || (player is null && position.OccupiedBy != this))
                {
                    score += 10;
                }
                else 
                {
                    break; // Stop if the position is occupied by other the player
                }
                
            }
            return score;
        }
    }
}