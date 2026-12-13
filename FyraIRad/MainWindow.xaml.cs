using FyraIRad.Core;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FyraIRad
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Game = new Game();

            DataContext = Game;
        }

        public Game Game { get; private set; }

        

        private void BoardColumn_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if( sender is FrameworkElement fe && fe.DataContext is List<BoardPosition> positions)
            {
                MakeMove(positions[0].Col);
            }

        }

        private void MakeMove(int column)
        {
            if (Game.MakeMove(column))
            {
                if (Game.CheckForWin())
                {
                    Game.CurrentPlayer.Score++;
                    MessageBox.Show($"{Game.CurrentPlayer.Name} wins!");
                    Game.NewRound();
                    Game.SwitchPlayer();
                    if (Game.CurrentPlayer.AutoPlay)
                    {
                        var suggestedMove = Game.CurrentPlayer.SuggestMove(Game.Board);
                        MakeMove(suggestedMove);
                    }
                }
                else
                {
                    Game.SwitchPlayer();
                    if( Game.CurrentPlayer.AutoPlay )
                    {
                        var suggestedMove = Game.CurrentPlayer.SuggestMove(Game.Board);
                        MakeMove(suggestedMove);
                    }
                }
            }
        }

        private void PlayerBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if( sender is FrameworkElement fe && fe.DataContext is Player player && player.IsCurrent )
            {
                int bestMove = player.SuggestMove(Game.Board);
                MakeMove(bestMove);
            }
        }
    }
}