using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2048
{

    public partial class llk : Form
    {
        // 游戏配置
        private const int ROW_COUNT = 10;       // 行数
        private const int COL_COUNT = 16;      // 列数
        private const int ITEM_SIZE = 80;      // 每个图标的大小
        private const int MARGIN = 10;         // 边距
        private const int ICON_NUM = 21;       // 图标种类数


        //进度条配置
        private const int InitialValue = 120;
        private const int DecrementStep = 1;
        private const int UpdateIntervalMs = 1000; // 每1000毫秒更新一次

        // 游戏状态
        private int[,] gameMap;                // 游戏地图，存储图标类型
        private bool[,] isRemoved;             // 标记是否已消除
        private Button[,] buttons;             // 图标按钮数组
        private Button firstSelected = null;   // 第一个选中的按钮
        private int score = 0;                 // 分数
        private int timeLeft = 120;            // 剩余时间(秒)
        private Timer gameTimer;               // 游戏计时器
        private ProgressBar progressBar;
        private SoundPlayer soundPlayer;

        // 图标颜色（代替实际图片）
        private Color[] iconColors = {
            Color.Red, Color.Blue, Color.Green, Color.Yellow,
            Color.Purple, Color.Orange, Color.Pink, Color.Cyan,
            Color.Brown, Color.Gray, Color.Lime, Color.Magenta
        };


        public llk()
        {
            InitializeComponent();
            InitializeGame();
            InitializeProgressBar();

            soundPlayer = new SoundPlayer(Properties.Resources.click);
            soundPlayer.Load();
        }

        private void InitializeProgressBar()
        {
            // 创建并配置进度条
            progressBar = new ProgressBar();
            progressBar.Name = "decreasingProgressBar";
            progressBar.Dock = DockStyle.Bottom;
            progressBar.Height = 20;
            progressBar.Maximum = InitialValue;
            progressBar.Minimum = 0;
            progressBar.Value = InitialValue;
            // 设置绿色
            progressBar.ForeColor = Color.LimeGreen;
            progressBar.Style = ProgressBarStyle.Continuous;

            // 创建计时器用于更新进度条
            gameTimer = new Timer();
            gameTimer.Interval = UpdateIntervalMs;
            gameTimer.Tick += (sender, e) =>
            {
                if (progressBar.Value > progressBar.Minimum)
                {
                    progressBar.Value -= DecrementStep;
                    // 随着进度减少，逐渐改变颜色（从绿色到黄色再到红色）
                    //UpdateProgressBarColor(progressBar);
                }
                else
                {
                    gameTimer.Stop();
                    MessageBox.Show($"游戏结束！您的得分是: {score}");
                }
            };

            // 添加进度条到窗体
            this.Controls.Add(progressBar);

            // 启动计时器
            this.Load += (sender, e) => gameTimer.Start();
        }

        private void InitializeGame()
        {
            // 设置窗体
            this.Text = "YYT连连看";
            this.ClientSize = new Size(
                COL_COUNT * ITEM_SIZE + MARGIN * 3 + 80,
                ROW_COUNT * ITEM_SIZE + MARGIN * 3 + 90 // 额外空间用于显示分数和时间
            );

            // 创建游戏地图
            gameMap = new int[ROW_COUNT, COL_COUNT];
            isRemoved = new bool[ROW_COUNT, COL_COUNT];
            buttons = new Button[ROW_COUNT, COL_COUNT];

            // 初始化分数和时间显示
            Label scoreLabel = new Label();
            scoreLabel.Location = new Point(MARGIN, ROW_COUNT * ITEM_SIZE + MARGIN * 2);
            scoreLabel.Text = "分数: 0";
            scoreLabel.Name = "scoreLabel";
            this.Controls.Add(scoreLabel);

            Label timeLabel = new Label();
            timeLabel.Location = new Point(150, ROW_COUNT * ITEM_SIZE + MARGIN * 2);
            timeLabel.Text = "剩余时间: 120秒";
            timeLabel.Name = "timeLabel";
            this.Controls.Add(timeLabel);

            // 重新开始按钮
            Button restartBtn = new Button();
            restartBtn.Location = new Point(300, ROW_COUNT * ITEM_SIZE + MARGIN * 2);
            restartBtn.Text = "重新开始";
            restartBtn.Click += (s, e) => RestartGame();
            this.Controls.Add(restartBtn);

            // 提示按钮
            Button hintBtn = new Button();
            hintBtn.Location = new Point(400, ROW_COUNT * ITEM_SIZE + MARGIN * 2);
            hintBtn.Text = "提示";
            hintBtn.Click += (s, e) => ShowHint();
            this.Controls.Add(hintBtn);

            // 生成游戏数据并创建按钮
            GenerateGameData();
            CreateGameButtons();

        }

        private void GenerateGameData()
        {
            // 计算总图标数和每种图标的数量
            int totalItems = ROW_COUNT * COL_COUNT;
            int pairCount = totalItems / 2;
            int iconTypeCount = Math.Min(pairCount, ICON_NUM);
            Console.WriteLine("icontypecount" + iconTypeCount);

            // 创建图标序列
            List<int> iconSequence = new List<int>();
            for (int i = 0; i < pairCount; i++)
            {
                // 循环使用图标类型
                int type = i % iconTypeCount;
                iconSequence.Add(type);
                iconSequence.Add(type);
            }

            // 随机打乱序列
            Random random = new Random();
            iconSequence = iconSequence.OrderBy(x => random.Next()).ToList();

            // 填充游戏地图
            int index = 0;
            for (int row = 0; row < ROW_COUNT; row++)
            {
                for (int col = 0; col < COL_COUNT; col++)
                {
                    gameMap[row, col] = iconSequence[index++];
                    isRemoved[row, col] = false;
                }
            }
        }

        // 创建游戏按钮
        private void CreateGameButtons()
        {
            for (int row = 1; row < ROW_COUNT-1; row++)
            {
                for (int col = 1; col < COL_COUNT-1; col++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(ITEM_SIZE - 2, ITEM_SIZE - 2);
                    btn.Location = new Point(
                        MARGIN + col * ITEM_SIZE,
                        MARGIN + row * ITEM_SIZE
                    );
                    btn.Tag = new Point(row, col);
                    int num = gameMap[row, col] % ICON_NUM;
                    switch (num){
                        case 0:
                            btn.BackgroundImage = Properties.Resources.apple;
                            break;
                        case 1:
                            btn.BackgroundImage = Properties.Resources.banana;
                            break;
                        case 2:
                            btn.BackgroundImage = Properties.Resources.nihoutao;
                            break;
                        case 3:
                            btn.BackgroundImage = Properties.Resources.boluo;
                            break;
                        case 4:
                            btn.BackgroundImage = Properties.Resources.caomei;
                            break;
                        case 5:
                            btn.BackgroundImage = Properties.Resources.juzi;
                            break;
                        case 6:
                            btn.BackgroundImage = Properties.Resources.putao;
                            break;
                        case 7:
                            btn.BackgroundImage = Properties.Resources.xigua;
                            break;
                        case 8:
                            btn.BackgroundImage = Properties.Resources.carrot;
                            break;
                        case 9:
                            btn.BackgroundImage = Properties.Resources.rabbit;
                            break;
                        case 10:
                            btn.BackgroundImage = Properties.Resources.yumi;
                            break;
                        case 11:
                            btn.BackgroundImage = Properties.Resources.tomato;
                            break;
                        case 12:
                            btn.BackgroundImage = Properties.Resources.cake;
                            break;
                        case 13:
                            btn.BackgroundImage = Properties.Resources.candies;
                            break;
                        case 14:
                            btn.BackgroundImage = Properties.Resources.cucumber;
                            break;
                        case 15:
                            btn.BackgroundImage = Properties.Resources.ice;
                            break;
                        case 16:
                            btn.BackgroundImage = Properties.Resources.hami;
                            break;
                        case 17:
                            btn.BackgroundImage = Properties.Resources.durian;
                            break;
                        case 18:
                            btn.BackgroundImage = Properties.Resources.potato;
                            break;
                        case 19:
                            btn.BackgroundImage = Properties.Resources.shiliu;
                            break;
                        case 20:
                            btn.BackgroundImage = Properties.Resources.milk;
                            break;

                        default:
                            btn.BackgroundImage = Properties.Resources.potato;
                            break;
                    }
                    btn.BackgroundImageLayout = ImageLayout.Stretch;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.Click += IconButton_Click;

                    buttons[row, col] = btn;
                    this.Controls.Add(btn);
                }
            }
        }

        // 图标按钮点击事件
        private void IconButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Point pos = (Point)btn.Tag;
            int row = pos.X;
            int col = pos.Y;

            // 忽略已消除的图标
            if (isRemoved[row, col])
                return;

            soundPlayer.Play();

            // 选中第一个图标
            if (firstSelected == null)
            {
                firstSelected = btn;
                //btn.BorderStyle = BorderStyle.Fixed3D;
                btn.ForeColor = Color.Red;
                return;
            }

            // 选中同一个图标
            if (firstSelected == btn)
            {
                //firstSelected.BorderStyle = BorderStyle.None;
                firstSelected.ForeColor = Color.Black;
                firstSelected = null;
                return;
            }

            // 选中第二个图标
            Point firstPos = (Point)firstSelected.Tag;
            int firstRow = firstPos.X;
            int firstCol = firstPos.Y;

            // 检查是否是相同类型且可以连接
            if (gameMap[firstRow, firstCol] == gameMap[row, col] &&
                CanConnect(firstRow, firstCol, row, col))
            {
                // 消除两个图标
                RemoveIcons(firstRow, firstCol, row, col);
                score += 10;
                if(progressBar.Value < progressBar.Maximum)
                {
                    progressBar.Value = progressBar.Value + 1;
                }
                ((Label)Controls["scoreLabel"]).Text = $"分数: {score}";

                // 检查游戏是否结束
                CheckGameOver();
            }
            else
            {
                // 不能连接，取消选中
                //firstSelected.BorderStyle = BorderStyle.None;
                firstSelected.ForeColor = Color.Black;
            }

            firstSelected = null;
        }

        // 检查两个图标是否可以连接
        private bool CanConnect(int r1, int c1, int r2, int c2)
        {
            // 直接相连（同一行或同一列，且中间无阻挡）
            if (IsDirectConnected(r1, c1, r2, c2))
                return true;

            // 一个转角连接
            if (IsOneCornerConnected(r1, c1, r2, c2))
                return true;

            // 两个转角连接
            if (IsTwoCornerConnected(r1, c1, r2, c2))
                return true;

            return false;
        }

        // 直接连接（同一行或列，无阻挡）
        private bool IsDirectConnected(int r1, int c1, int r2, int c2)
        {
            // 同一行
            if (r1 == r2)
            {
                int minCol = Math.Min(c1, c2);
                int maxCol = Math.Max(c1, c2);

                // 检查中间是否有未消除的图标
                for (int col = minCol + 1; col < maxCol; col++)
                {
                    if (!isRemoved[r1, col])
                        return false;
                }
                return true;
            }

            // 同一列
            if (c1 == c2)
            {
                int minRow = Math.Min(r1, r2);
                int maxRow = Math.Max(r1, r2);

                // 检查中间是否有未消除的图标
                for (int row = minRow + 1; row < maxRow; row++)
                {
                    if (!isRemoved[row, c1])
                        return false;
                }
                return true;
            }

            return false;
        }

        // 一个转角连接
        private bool IsOneCornerConnected(int r1, int c1, int r2, int c2)
        {
            // 检查(r1,c2)是否可以作为转角点
            if (isRemoved[r1, c2] &&
                IsDirectConnected(r1, c1, r1, c2) &&
                IsDirectConnected(r1, c2, r2, c2))
            {
                return true;
            }

            // 检查(r2,c1)是否可以作为转角点
            if (isRemoved[r2, c1] &&
                IsDirectConnected(r1, c1, r2, c1) &&
                IsDirectConnected(r2, c1, r2, c2))
            {
                return true;
            }

            return false;
        }

        // 两个转角连接
        private bool IsTwoCornerConnected(int r1, int c1, int r2, int c2)
        {
            // 检查同一行的所有可能转角点
            for (int col = 0; col < COL_COUNT; col++)
            {
                if (isRemoved[r1, col] &&
                    IsDirectConnected(r1, c1, r1, col) &&
                    IsOneCornerConnected(r1, col, r2, c2))
                {
                    return true;
                }
            }

            // 检查同一列的所有可能转角点
            for (int row = 0; row < ROW_COUNT; row++)
            {
                if (isRemoved[row, c1] &&
                    IsDirectConnected(r1, c1, row, c1) &&
                    IsOneCornerConnected(row, c1, r2, c2))
                {
                    return true;
                }
            }

            return false;
        }

        // 消除图标
        private void RemoveIcons(int r1, int c1, int r2, int c2)
        {
            // 标记为已消除
            isRemoved[r1, c1] = true;
            isRemoved[r2, c2] = true;

            // 隐藏按钮
            buttons[r1, c1].Visible = false;
            buttons[r2, c2].Visible = false;

            // 取消选中状态
            //firstSelected.BorderStyle = BorderStyle.None;
        }

        // 检查游戏是否结束
        private void CheckGameOver()
        {
            // 检查是否所有图标都已消除
            for (int row = 0; row < ROW_COUNT; row++)
            {
                for (int col = 0; col < COL_COUNT; col++)
                {
                    if (!isRemoved[row, col])
                        return; // 还有未消除的图标
                }
            }

            // 游戏结束
            gameTimer.Stop();
            MessageBox.Show($"恭喜您获胜！您的得分是: {score}，用时: {120 - timeLeft}秒");
        }

        // 重新开始游戏
        private void RestartGame()
        {
            // 清除现有按钮
            for (int row = 0; row < ROW_COUNT; row++)
            {
                for (int col = 0; col < COL_COUNT; col++)
                {
                    this.Controls.Remove(buttons[row, col]);
                }
            }

            // 重置游戏状态
            score = 0;
            timeLeft = 120;
            ((Label)Controls["scoreLabel"]).Text = "分数: 0";
            ((Label)Controls["timeLabel"]).Text = "剩余时间: 120秒";
            firstSelected = null;

            // 重新生成游戏
            GenerateGameData();
            CreateGameButtons();

            // 重启计时器
            gameTimer.Start();
        }

        // 显示提示
        private void ShowHint()
        {
            // 遍历所有图标对，找到可连接的一对
            for (int r1 = 0; r1 < ROW_COUNT; r1++)
            {
                for (int c1 = 0; c1 < COL_COUNT; c1++)
                {
                    if (isRemoved[r1, c1])
                        continue;

                    for (int r2 = 0; r2 < ROW_COUNT; r2++)
                    {
                        for (int c2 = 0; c2 < COL_COUNT; c2++)
                        {
                            if ((r1 == r2 && c1 == c2) || isRemoved[r2, c2])
                                continue;

                            if (gameMap[r1, c1] == gameMap[r2, c2] &&
                                CanConnect(r1, c1, r2, c2))
                            {
                                // 高亮显示提示的图标
                                buttons[r1, c1].BackColor = Color.White;
                                buttons[r2, c2].BackColor = Color.White;

                                // 1秒后恢复颜色
                                Timer hintTimer = new Timer();
                                hintTimer.Interval = 1000;
                                hintTimer.Tick += (s, e) =>
                                {
                                    buttons[r1, c1].BackColor = iconColors[gameMap[r1, c1]];
                                    buttons[r2, c2].BackColor = iconColors[gameMap[r2, c2]];
                                    hintTimer.Stop();
                                    hintTimer.Dispose();
                                };
                                hintTimer.Start();

                                return;
                            }
                        }
                    }
                }
            }
        }
    }
}
