namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        //把一開始的時間設為1500秒
        int totalSeconds = 1500;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //清空提醒文字
            lblMsg.Text = "";

            //開始計時
            tmrCount.Start();
        }

        private void tmrCount_Tick(object sender, EventArgs e)
        {
            //如果剩下的秒數大於0就繼續倒數
            if (totalSeconds > 0)
            {
                // 秒數減1
                totalSeconds = totalSeconds - 1;

                //算出分鐘數
                int min = totalSeconds / 60;

                //算出剩下的秒數
                int sec = totalSeconds % 60;

                //將分鐘與秒數用成兩位數，再組合成(分:秒)顯示
                lblTime.Text = min.ToString("00") + ":" + sec.ToString("00");
            }

            //如果倒數結束
            if (totalSeconds == 0)
            {
                //停止計時器
                tmrCount.Stop();

                //在訊息標籤顯示時間到
                lblMsg.Text = "時間到，休息一下！";
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            //停止計時器，讓倒數暫停
            tmrCount.Stop();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //停止計時器
            tmrCount.Stop();

            //把時間恢復成1500秒
            totalSeconds = 1500;

            //讓時間標籤重新顯示 "25:00"
            lblTime.Text = "25:00";

            //清空訊息標籤
            lblMsg.Text = "";
        }

        private void btnCheer_Click(object sender, EventArgs e)
        {
            //建立一個字串陣列，裡面存放鼓勵句子
            string[] messages = {
        "繼續努力不要放棄！",
        "繼續努力不要放棄，你一定做得到的！",
        "加油！堅持下去，繼續努力不要放棄！",
        "休息一下再出發，繼續努力不要放棄！"
    };

            //建立亂數產生器
            Random rnd = new Random();

            //產生0到「陣列長度 - 1」之間的隨機整數當作索引值
            int index = rnd.Next(0, messages.Length);

            //從陣列中取出對應位置的鼓勵文字，顯示在標籤上
            lblCheer.Text = messages[index];
        }
    }
}
