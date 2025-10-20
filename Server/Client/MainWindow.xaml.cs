using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Client
{
    public partial class MainWindow : Window
    {
        TcpClient client;
        NetworkStream stream;
        string role = "";
        bool myTurn = false;

        public MainWindow()
        {
            InitializeComponent();
            Connect();
        }

        void Connect()
        {
            client = new TcpClient("127.0.0.1", 5000);
            stream = client.GetStream();

            Thread listener = new Thread(ListenServer);
            listener.Start();
        }

        void ListenServer()
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                int bytes = stream.Read(buffer, 0, buffer.Length);
                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);

                Dispatcher.Invoke(() => HandleMessage(msg));
            }
        }

        void HandleMessage(string msg)
        {
            if (msg.StartsWith("ROLE:"))
            {
                role = msg.Split(':')[1];
                Title = $"Tic Tac Toe - {role}";
            }
            else if (msg == "YOUR_TURN")
            {
                myTurn = true;
            }
            else if (msg.StartsWith("BOARD:"))
            {
                string board = msg.Split(':')[1];
                UpdateBoard(board);
            }
            else if (msg.StartsWith("WINNER:"))
            {
                string winner = msg.Split(':')[1];
                MessageBox.Show($"{winner} qazandı!");
                myTurn = false;
            }
            else if (msg == "DRAW")
            {
                MessageBox.Show("Bərabərlik!");
                myTurn = false;
            }
        }

        void UpdateBoard(string board)
        {
            for (int i = 0; i < 9; i++)
            {
                ((Button)GameGrid.Children[i]).Content = board[i] == '-' ? "" : board[i].ToString();
            }
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (!myTurn) return;

            Button btn = (Button)sender;
            int index = GameGrid.Children.IndexOf(btn);
            if (btn.Content != null && btn.Content.ToString() != "") return;

            Send(index.ToString());
            myTurn = false;
        }

        void Send(string msg)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(msg);
            stream.Write(buffer, 0, buffer.Length);
        }
    }
}
