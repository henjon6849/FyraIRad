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
                    MessageBox.Show($"{Game.CurrentPlayer.Name} vann!");
                    Game.NewRound();
                    Game.SwitchPlayer();
                    if (Game.CurrentPlayer.AutoPlay)
                    {
                        var suggestedMove = Game.CurrentPlayer.SuggestMove(Game.Board);
                        MakeMove(suggestedMove);
                    }
                }
                else if (Game.CheckForDraw())
                {
                    Game.Player1.Score++;
                    Game.Player2.Score++;
                    MessageBox.Show("Oavgjort! Båda får poäng");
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

        private void AutoPlayCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is Player player )
            {
                if( player == Game.Player1) Game.Player2.AutoPlay = false;
                else Game.Player1.AutoPlay = false;
                if (player.IsCurrent)
                {
                    int bestMove = player.SuggestMove(Game.Board);
                    MakeMove(bestMove);
                }
            }
        }
    }
}