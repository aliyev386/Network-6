using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Server
{
    internal class Program
    {
        static TcpListener listener;
        static TcpClient player1, player2;
        static NetworkStream stream1, stream2;
        static char[] board = new char[9];
        static char currentPlayer = 'X';
        static bool gameOver = false;

        static void Main(string[] args)
        {
            listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Server started... Waiting for players...");

            player1 = listener.AcceptTcpClient();
            Console.WriteLine("Player 1 connected!");
            stream1 = player1.GetStream();
            Send(stream1, "ROLE:X");

            player2 = listener.AcceptTcpClient();
            Console.WriteLine("Player 2 connected!");
            stream2 = player2.GetStream();
            Send(stream2, "ROLE:O");

            Thread thread = new Thread(GameLoop);
            thread.Start();
        }

        static void GameLoop()
        {
            while (!gameOver)
            {
                NetworkStream currentStream = currentPlayer == 'X' ? stream1 : stream2;
                Send(currentStream, "YOUR_TURN");

                string move = Receive(currentStream);
                if (int.TryParse(move, out int index) && index >= 0 && index < 9 && board[index] == '\0')
                {
                    board[index] = currentPlayer;
                    string boardState = new string(board).Replace('\0', '-');
                    Broadcast($"BOARD:{boardState}");
                    if (CheckWin(currentPlayer))
                    {
                        Broadcast($"WINNER:{currentPlayer}");
                        gameOver = true;
                        break;
                    }
                    if (IsDraw())
                    {
                        Broadcast("DRAW");
                        gameOver = true;
                        break;
                    }
                    currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
                }
            }
        }
        static void Send(NetworkStream stream, string msg)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(msg);
            stream.Write(buffer, 0, buffer.Length);
        }
        static void Broadcast(string msg)
        {
            Send(stream1, msg);
            Send(stream2, msg);
        }

        static string Receive(NetworkStream stream)
        {
            byte[] buffer = new byte[1024];
            int bytes = stream.Read(buffer, 0, buffer.Length);
            return Encoding.UTF8.GetString(buffer, 0, bytes);
        }

        static bool CheckWin(char p)
        {
            int[,] wins = {
                {0,1,2}, {3,4,5}, {6,7,8},
                {0,3,6}, {1,4,7}, {2,5,8},
                {0,4,8}, {2,4,6}
            };
            for (int i = 0; i < 8; i++)
            {
                if (board[wins[i, 0]] == p && board[wins[i, 1]] == p && board[wins[i, 2]] == p)
                    return true;
            }
            return false;
        }

        static bool IsDraw()
        {
            foreach (char c in board)
                if (c == '\0') return false;
            return true;
        }
    }
}
