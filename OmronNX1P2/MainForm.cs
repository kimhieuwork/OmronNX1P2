using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HslCommunication.Profinet.Omron;
using Newtonsoft.Json;

namespace OmronNX1P2
{
    public partial class MainForm : Form
    {

        public OmronCipNet client;
        public AppSettings config;
        public MainForm()
        {
            InitializeComponent();
            LoadConfig();
        }
        private void LoadConfig()
        {
            string filePath = "settings.json";
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                config = JsonConvert.DeserializeObject<AppSettings>(json);
                lstBxLog.Items.Add("Yên tâm bro, có file settings.json rồi!");
            }
            else
            {
                lstBxLog.Items.Add("Làm gì vậy, đừng cắt!! Ô mai gơ...");
            }
        }
        private async void btnConnectPLC_Click(object sender, EventArgs e)
        {

            // 1. Chuẩn bị UI (Disabled nút, bật thanh trạng thái)
            btnConnectPLC.Enabled = false;
            //prgStatus.Style = ProgressBarStyle.Marquee; // Chuyển sang chế độ tải
            lstBxLog.Items.Add("Có giòn không ???...");
            try
            {

                // 2. Tác vụ bất đồng bộ
                // *** DÒNG QUAN TRỌNG NHẤT ***
                // UI Thread sẽ được giải phóng ngay sau đây.
                // Mặc dù việc tải đang diễn ra, người dùng vẫn có thể kéo/thu nhỏ form.
                var result = await Task.Run(() =>
                {
                    client = new OmronCipNet(config.Omron.Ip); //, config.Omron.Port);
                    //client.SA1 = config.Omron.SA1;   // Node địa chỉ nguồn
                    //client.DA1 = config.Omron.DA1;   // Node địa chỉ đích
                    //client.DA2 = config.Omron.DA2;   // Unit (thường để 0)
                    
                    client.ConnectTimeOut = 3000;
                    return client.ConnectServer();
                });

                // 3. Xử lý kết quả (Sau khi await, code tự động quay về UI Thread)
                if (result.IsSuccess)
                {
                    lstBxLog.Items.Add("Giòn sần sật!!!");
                }
                else
                {
                    lstBxLog.Items.Add("Không giòn !!!!");
                }
                // Cũng là một tác vụ bất đồng bộ khác

            }
            catch (Exception ex)
            {

                // Xử lý lỗi kết nối
                lstBxLog.Items.Add("nOOOOO LAPO LI ZIII " + ex.Message);
            }
            finally
            {
                // 4. Khôi phục UI
                btnConnectPLC.Enabled = true;
            }
        }

        private void btnConfigPLC_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, "settings.json");

            if (File.Exists(path))
            {
                Process.Start("notepad.exe", path);
                lstBxLog.Items.Add("Notepad is comming for u Bae!");
            }
            else
            {
                lstBxLog.Items.Add("Where is my settings.json? R u kidding me ?");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstBxLog.Items.Clear();
        }
    }
}
