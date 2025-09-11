using System;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Media;
using System.Reflection;
using System.Windows.Forms;

namespace InternetChecker
{
    public class MainForm : Form
    {
        private Label statusLabel;
        private System.Windows.Forms.Timer timer;
        private bool lastStatus = false; // وضعیت قبلی اینترنت

        public MainForm()
        {
            this.Text = "Internet Checker";
            this.Size = new Size(300, 100);
            this.TopMost = true; // همیشه بالای همه پنجره‌ها

            statusLabel = new Label();
            statusLabel.Text = "Checking...";
            statusLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(statusLabel);

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 10000; // 10 seconds
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            bool isConnected = CheckInternet();

            if (isConnected)
            {
                statusLabel.Text = "Connected";
                statusLabel.BackColor = Color.Green;

                if (!lastStatus) // فقط وقتی از قطع → وصل تغییر کرد
                {
                    try
                    {
                        PlaySound("InternetChecker.Sounds.connected.wav");

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error playing connected sound: " + ex.Message);
                    }
                }
            }
            else
            {
                statusLabel.Text = "Disconnected";
                statusLabel.BackColor = Color.Red;

                if (lastStatus) // فقط وقتی از وصل → قطع تغییر کرد
                {
                    try
                    {
                        PlaySound("InternetChecker.Sounds.disconnected.wav");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error playing disconnected sound: " + ex.Message);
                    }
                }
            }

            // وضعیت فعلی رو ذخیره می‌کنیم برای دفعه بعد
            lastStatus = isConnected;
        }

        private bool CheckInternet()
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send("8.8.8.8", 2000); // Google DNS
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }
        private void PlaySound(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (Stream? stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    using (SoundPlayer player = new SoundPlayer(stream))
                    {
                        player.Play();
                    }
                }
            }
        }
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}
