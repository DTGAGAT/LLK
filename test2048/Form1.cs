using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2048
{
    public partial class Tcp调试助手 : Form
    {
        private TcpClient client;
        private string IPAddress;
        private int Port;
        private NetworkStream stream;
        private Thread receiveThread;
        private bool isConnected;

        public Tcp调试助手()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isConnected)
            {
                Disconnect();
                return;
            }

            IPAddress = comboBox1.Text;
            Port = int.Parse(comboBox2.Text);
            try
            {
                client = new TcpClient();
                client.BeginConnect(IPAddress,Port,ConnectCallback,client);
                AppendMessage("正在连接到服务器。。。");
            }
            catch (Exception ex)
            {
                AppendMessage(ex.Message);
            }
        }

        private void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                TcpClient client = (TcpClient)ar.AsyncState;
                client.EndConnect(ar);

                if (client.Connected)
                {
                    isConnected = true;
                    stream = client.GetStream();
                    button1.Text = "断开";
                    AppendMessage("已成功连接到服务器");

                    // 启动接收线程
                    receiveThread = new Thread(ReceiveData);
                    receiveThread.IsBackground = true;
                    receiveThread.Start();
                }
                else
                {
                    AppendMessage("连接失败");
                }
            }
            catch (Exception ex)
            {
                AppendMessage($"连接错误: {ex.Message}");
            }
        }

        private void ReceiveData()
        {
            byte[] buffer = new byte[1024];
            int bytesRead;

            try
            {
                while (isConnected && (bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = "";
                    if (rdb_ascii.Checked)
                    {
                        message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    }
                    if (rdb_hex.Checked)
                    {
                        byte[] head = new byte[bytesRead];
                        Array.Copy(buffer, 0, head, 0, bytesRead);
                        message = BitConverter.ToString(head).Replace("-"," ");
                    }
                    
                    if (cbx_dayLog.Checked)
                    {
                        if (buffer[0] == 0x02)
                            AppendMessage("\n"+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss >>>")+"\n", Color.Green);
                        if (buffer[bytesRead] == 0x0D)
                        {
                            AppendMessage("\n");
                        }
                    }
                    
                    AppendMessage(message);
                }
            }
            catch (Exception ex)
            {
                AppendMessage($"接收数据错误: {ex.Message}");
            }

            // 如果跳出循环，说明已断开连接
            Disconnect();
        }

        private void Disconnect()
        {
            if (!isConnected) return;

            isConnected = false;

            if (stream != null)
                stream.Dispose();

            if (client != null)
                client.Close();

            if (receiveThread != null && receiveThread.IsAlive)
                receiveThread.Abort();

            button1.Text = "连接";
            AppendMessage("已与服务器断开连接");
        }

        private void AppendMessage(string msg)
        {
            if (richTextBox1.InvokeRequired)
            {
                richTextBox1.Invoke(new Action<string>(AppendMessage), msg);
                return;
            }
            richTextBox1.AppendText($"{msg}");
            // 自动滚动到底部
            richTextBox1.ScrollToCaret();
        }

        private void AppendMessage(string msg,Color color)
        {
            if (richTextBox1.InvokeRequired)
            {
                richTextBox1.Invoke(new Action<string,Color>(AppendMessage), msg,color);
                return;
            }
            int start = richTextBox1.TextLength;
            richTextBox1.AppendText($"{msg}");
            richTextBox1.Select(start, msg.Length);
            richTextBox1.SelectionColor = color;

            richTextBox1.SelectionStart = richTextBox1.TextLength;
            richTextBox1.SelectionLength = 0;
            richTextBox1.SelectionColor = richTextBox1.ForeColor;
            // 自动滚动到底部
            richTextBox1.ScrollToCaret();
        }

        private void btn_cleanText_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }
    }
}
