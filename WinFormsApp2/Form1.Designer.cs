namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnStart = new Button();
            lblMsg = new Label();
            btnPause = new Button();
            btnReset = new Button();
            lblTime = new Label();
            tmrCount = new System.Windows.Forms.Timer(components);
            btnCheer = new Button();
            lblCheer = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(64, 100);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 0;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += button1_Click;
            // 
            // lblMsg
            // 
            lblMsg.AutoSize = true;
            lblMsg.Location = new Point(228, 193);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(0, 15);
            lblMsg.TabIndex = 1;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(64, 155);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 2;
            btnPause.Text = "暫停";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(64, 211);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 3;
            btnReset.Text = "重設";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Microsoft JhengHei UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblTime.Location = new Point(228, 118);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(101, 41);
            lblTime.TabIndex = 4;
            lblTime.Text = "25:00";
            // 
            // tmrCount
            // 
            tmrCount.Interval = 1000;
            tmrCount.Tick += tmrCount_Tick;
            // 
            // btnCheer
            // 
            btnCheer.Location = new Point(64, 269);
            btnCheer.Name = "btnCheer";
            btnCheer.Size = new Size(75, 23);
            btnCheer.TabIndex = 5;
            btnCheer.Text = "加油";
            btnCheer.UseVisualStyleBackColor = true;
            btnCheer.Click += btnCheer_Click;
            // 
            // lblCheer
            // 
            lblCheer.AutoSize = true;
            lblCheer.Location = new Point(228, 269);
            lblCheer.Name = "lblCheer";
            lblCheer.Size = new Size(0, 15);
            lblCheer.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label1.Location = new Point(180, 23);
            label1.Name = "label1";
            label1.Size = new Size(85, 30);
            label1.TabIndex = 7;
            label1.Text = "番茄鐘";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 329);
            Controls.Add(label1);
            Controls.Add(lblCheer);
            Controls.Add(btnCheer);
            Controls.Add(lblTime);
            Controls.Add(btnReset);
            Controls.Add(btnPause);
            Controls.Add(lblMsg);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "43050233";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Label lblMsg;
        private Button btnPause;
        private Button btnReset;
        private Label lblTime;
        private System.Windows.Forms.Timer tmrCount;
        private Button btnCheer;
        private Label lblCheer;
        private Label label1;
    }
}
