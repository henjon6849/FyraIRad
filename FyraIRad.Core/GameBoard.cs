namespace FyraIRad.Core
{
    public class GameBoard
    {
        public List<List<BoardPosition>> Positions { get; }

        public int Rows { get; private set; }

        public int Columns { get; private set; }

        public GameBoard()
        {
            Rows = 6;
            Columns = 7;
            Positions = new List<List<BoardPosition>>();
            for (int col = 0; col < Columns; col++)
            {
                Positions.Add(new List<BoardPosition>());
                for (int row = 0; row < Rows; row++)
                {
                    Positions[col].Add(new BoardPosition(row, col));
                }
            }
        }

        public BoardPosition GetPosition(int row, int column)
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
            {
                throw new ArgumentOutOfRangeException("Row or column is out of range.");
            }
            return Positions[column][row];
        }
    }
}