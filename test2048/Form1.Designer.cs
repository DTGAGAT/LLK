namespace test2048
{
    partial class Tcp调试助手
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.btn_cleanText = new System.Windows.Forms.Button();
            this.cbx_dayLog = new System.Windows.Forms.CheckBox();
            this.rdb_ascii = new System.Windows.Forms.RadioButton();
            this.rdb_hex = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.richTextBox1.Location = new System.Drawing.Point(42, 31);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(604, 562);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(674, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "地址";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(674, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "端口";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.Location = new System.Drawing.Point(779, 155);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(84, 42);
            this.button1.TabIndex = 5;
            this.button1.Text = "连接";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "172.18.150.203",
            "172.19.201.73"});
            this.comboBox1.Location = new System.Drawing.Point(727, 53);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(228, 27);
            this.comboBox1.TabIndex = 6;
            // 
            // comboBox2
            // 
            this.comboBox2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "950",
            "951"});
            this.comboBox2.Location = new System.Drawing.Point(727, 100);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(228, 27);
            this.comboBox2.TabIndex = 7;
            // 
            // btn_cleanText
            // 
            this.btn_cleanText.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_cleanText.Location = new System.Drawing.Point(678, 305);
            this.btn_cleanText.Name = "btn_cleanText";
            this.btn_cleanText.Size = new System.Drawing.Size(123, 32);
            this.btn_cleanText.TabIndex = 8;
            this.btn_cleanText.Text = "清除显示";
            this.btn_cleanText.UseVisualStyleBackColor = true;
            this.btn_cleanText.Click += new System.EventHandler(this.btn_cleanText_Click);
            // 
            // cbx_dayLog
            // 
            this.cbx_dayLog.AutoSize = true;
            this.cbx_dayLog.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_dayLog.Location = new System.Drawing.Point(678, 356);
            this.cbx_dayLog.Name = "cbx_dayLog";
            this.cbx_dayLog.Size = new System.Drawing.Size(161, 23);
            this.cbx_dayLog.TabIndex = 9;
            this.cbx_dayLog.Text = "按日志模式显示";
            this.cbx_dayLog.UseVisualStyleBackColor = true;
            // 
            // rdb_ascii
            // 
            this.rdb_ascii.AutoSize = true;
            this.rdb_ascii.Checked = true;
            this.rdb_ascii.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdb_ascii.Location = new System.Drawing.Point(678, 399);
            this.rdb_ascii.Name = "rdb_ascii";
            this.rdb_ascii.Size = new System.Drawing.Size(77, 23);
            this.rdb_ascii.TabIndex = 10;
            this.rdb_ascii.TabStop = true;
            this.rdb_ascii.Text = "ASCII";
            this.rdb_ascii.UseVisualStyleBackColor = true;
            // 
            // rdb_hex
            // 
            this.rdb_hex.AutoSize = true;
            this.rdb_hex.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdb_hex.Location = new System.Drawing.Point(779, 399);
            this.rdb_hex.Name = "rdb_hex";
            this.rdb_hex.Size = new System.Drawing.Size(57, 23);
            this.rdb_hex.TabIndex = 11;
            this.rdb_hex.Text = "HEX";
            this.rdb_hex.UseVisualStyleBackColor = true;
            // 
            // Tcp调试助手
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(977, 637);
            this.Controls.Add(this.rdb_hex);
            this.Controls.Add(this.rdb_ascii);
            this.Controls.Add(this.cbx_dayLog);
            this.Controls.Add(this.btn_cleanText);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.richTextBox1);
            this.Name = "Tcp调试助手";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button btn_cleanText;
        private System.Windows.Forms.CheckBox cbx_dayLog;
        private System.Windows.Forms.RadioButton rdb_ascii;
        private System.Windows.Forms.RadioButton rdb_hex;
    }
}