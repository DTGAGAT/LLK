using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2048
{
    public partial class Form2048 : Form
    {
        private bool _isMouseDown = false;
        private Point _startPoint;
        private int deltaY = 0;
        BlockPan pan = new BlockPan();

        public Form2048()
        {
            InitializeComponent();
            pan.Location = new Point(20, 40);
            this.Controls.Add( pan );

            Random rand = new Random();


            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    int mi = rand.Next(1,11);
                    pan.AddBlock(0, i, j);
                }
            }


            pan.GenerateNewBlock();
            pan.GenerateNewBlock();
            pan.DisplayMatrix();

            this.MouseDown += MainForm_MouseDown;
            this.MouseUp += MainForm_MouseUp;
            this.MouseMove += MainForm_MouseMove;

            this.KeyPreview = true;
        }



        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            _isMouseDown = true;
            _startPoint = e.Location;
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isMouseDown && e.Y > _startPoint.Y)
            {
                deltaY = e.Y - _startPoint.Y;
            }

        }

        private void MainForm_MouseUp(object sender, MouseEventArgs e)
        {
            _isMouseDown = false;
            if (deltaY > 0)
            {
                Console.WriteLine($"向下拖动，距离：{deltaY}");
                if(Math.Abs(deltaY)>200)
                    pan.MoveDown();
            }
            else
            {
                Console.WriteLine($"向下拖动，距离：{deltaY}");
                if (Math.Abs(deltaY) > 200)
                    pan.MoveUp();
            }
            deltaY = 0;
        }

        private void Form2048_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) { pan.MoveUp(); }
            else if (e.KeyCode == Keys.Down) { pan.MoveDown(); }
            else if (e.KeyCode == Keys.Left) { pan.MoveLeft(); }
            else if (e.KeyCode == Keys.Right) { pan.MoveRight(); }
            pan.DisplayMatrix();
            pan.GenerateNewBlock();
            pan.DisplayMatrix();
        }
    }

    public class BlockPan : Panel
    { 
        public int[,] matrix = new int[5, 5];
        public List<Block> blocks = new List<Block>();
        public BlockPan()
        {
            this.BackColor = Color.SkyBlue;
            this.Size = new Size(625, 625);
            for(int i = 0; i < 5; i++)
            {
                for(int j = 0;j < 5; j++)
                {
                    matrix[i, j] = 0;
                }
            }
        }

        public void AddBlock(int value,int x,int y)
        {
            Block b = new Block(value);
            b.Location = new Point(x * 125 + 3, y * 125 + 3);
            blocks.Add(b);
            this.Controls.Add(b);
        }

        public void GenerateNewBlock()
        {
            Random random = new Random();
            while(true)
            {
                int i = random.Next(0, 5);
                int j = random.Next(0, 5);
                if (matrix[i, j] == 0)
                {
                    matrix[i, j] = 2;
                    break;
                }
            }
        }

        #region 上下左右移动
        public void MoveDown()
        {
            //首先判断有没有0，有0则这一列全部下移
            //m计数，每次有0下移一格，最多移动四次
            for(int m = 0; m < 4; m++)
            {
                for (int i = 0; i < 5; i++) //i是列号，j是行号
                {
                    for (int j = 4; j > 0; j--)
                    {
                        if (matrix[i, j] == 0)
                        {
                            for (int k = j; k > 0; k--)
                            {
                                matrix[i, k] = matrix[i, k - 1];
                                matrix[i,k-1] = 0;
                            }
                        }
                    }
                }
            }

            for (int i = 0; i < 5; i++) //i是列号，j是行号
            {
                for (int j = 4; j > 0; j--)
                {
                    //如果相邻两个格子数字相同则可以相加
                    if (matrix[i,j] == matrix[i,j-1])
                    {
                        matrix[i, j] = matrix[i, j] * 2;
                        matrix[i, j - 1] = 0;
                    }
                }
            }

        }

        public void MoveUp()
        {
            for (int m = 0; m < 4; m++)
            {
                for (int i = 0; i < 5; i++) //i是列号，j是行号
                {
                    for (int j = 0; j<4; j++)
                    {
                        if (matrix[i, j] == 0)
                        {
                            for (int k = j; k < 4; k++)
                            {
                                matrix[i, k] = matrix[i, k + 1];
                                matrix[i, k + 1] = 0;
                            }
                        }
                    }
                }
            }

            for (int i = 0; i < 5; i++) //i是列号，j是行号
            {
                for (int j = 0; j <4; j++)
                {
                    //如果相邻两个格子数字相同则可以相加
                    if (matrix[i, j] == matrix[i, j + 1])
                    {
                        matrix[i, j] = matrix[i, j] * 2;
                        matrix[i, j + 1] = 0;
                    }
                }
            }

        }

        public void MoveLeft()
        {
            for (int m = 0; m < 4; m++)
            {
                for (int j = 0; j < 5; j++) //i是列号，j是行号
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (matrix[i, j] == 0)
                        {
                            for (int k = i; k < 4; k++)
                            {
                                matrix[k, j] = matrix[k+1,j];
                                matrix[k+1,j] = 0;
                            }
                        }
                    }
                }
            }

            for (int j = 0; j < 5; j++) //i是列号，j是行号
            {
                for (int i = 0; i < 4; i++)
                {
                    if (matrix[i, j] == matrix[i+1,j])
                    {
                        for (int k = i; k < 4; k++)
                        {
                            matrix[k, j] = matrix[k, j]*2;
                            matrix[k + 1, j] = 0;
                        }
                    }
                }
            }

        }

        public void MoveRight()
        {
            for (int m = 0; m < 4; m++)
            {
                for (int j = 0; j < 5; j++) //i是列号，j是行号
                {
                    for (int i = 4; i > 0; i--)
                    {
                        if (matrix[i, j] == 0)
                        {
                            for (int k = i; k>0; k--)
                            {
                                matrix[k, j] = matrix[k - 1, j];
                                matrix[k - 1, j] = 0;
                            }
                        }
                    }
                }
            }

            for (int j = 0; j < 5; j++) //i是列号，j是行号
            {
                for (int i = 4; i > 0; i--)
                {
                    if (matrix[i, j] == matrix[i-1,j])
                    {
                        for (int k = i; k > 0; k--)
                        {
                            matrix[k, j] = matrix[k, j]*2;
                            matrix[k - 1, j] = 0;
                        }
                    }
                }
            }

        }
        #endregion

        //将矩阵的值显示到界面上
        public void DisplayMatrix()
        {
            for(int  i = 0; i < 5; i++)
            {
                for(int j=0;j < 5; j++)
                {
                    this.blocks[i * 5 + j].SetBlockValue(matrix[i,j]);
                }
            }
        }

        public void SetBlockValue(int new_value,int i,int j)
        {
            matrix[i, j] = new_value;
            this.blocks[i * 5 + j].SetBlockValue(new_value);
        }
    }

    public class Block : Button
    {
        public int value = 0;
        public Block(int value)
        {
            this.value = value;
            this.TextChanged += Block_TextChanged;
            if (this.value == 0)
            {
                this.Text = " ";
            }
            else
            {
                this.Text = value.ToString();
            }
            this.Font = new Font("SimHei", 40);
            this.ForeColor = Color.White;
            this.Size = new Size(119, 119);
            
        }

        private void Block_TextChanged(object sender, EventArgs e)
        {
            switch (this.Text)
            {
                case "2":
                    this.SetBackColor(0x4e, 0x72, 0xb8);
                    break;
                case "4":
                    this.SetBackColor(0x00, 0x7d, 0x65);
                    break;
                case "8":
                    this.SetBackColor(0xbb, 0x50, 0x5d);
                    break;
                case "16":
                    this.SetBackColor(0x69, 0x4d, 0x9f);
                    break;
                case "32":
                    this.SetBackColor(0xea, 0x66, 0xa6);
                    break;
                case "64":
                    this.SetBackColor(0xf1, 0x5a, 0x22);
                    break;
                case "128":
                    this.SetBackColor(0x87, 0x84, 0x3b);
                    break;
                default:
                    this.SetBackColor(160, 160, 160);
                    break;
            }
        }

        public void SetBackColor(int r,int g,int b)
        {
            this.BackColor = Color.FromArgb(r, g, b);
        }

        public void SetBlockValue(int new_value)
        {
            this.value = new_value;
            if (this.value == 0)
            {
                this.Text = " ";
            }
            else
            {
                this.Text = value.ToString();
            }
            
        }
    }
}
