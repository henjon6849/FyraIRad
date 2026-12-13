namespace FyraIRad.Core
{
    public class BoardPosition : Observable
    {
        public int Row { get; }
        public int Col { get; }

        private Player? _occupiedBy;

        public Player? OccupiedBy
        {
            get { return _occupiedBy; }
            set { _occupiedBy = value; OnPropertyChanged(); }
        }

        private bool _isInWinnerRow;

        public bool IsInWinnerRow
        {
            get { return _isInWinnerRow; }
            set { _isInWinnerRow = value; OnPropertyChanged(); }
        }


        

        public BoardPosition(int row, int col)
        {
            this.Row = row;
            this.Col = col;
        }


    }
}