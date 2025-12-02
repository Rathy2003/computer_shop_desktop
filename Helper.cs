using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public class Helper
    {
        public static int ScreenX {  get; set; }
        public static int ScreenY { get; set; }
        public static Form LoadingFrm { get; set; }

        public static Form LoginFrm;
        public static byte[] convertImageToByte(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
        public static Image convertByteToImage(byte[] bytes)
        {
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);

            }
        }

        public static DialogResult blurBackground(Form openFrm)
        {
            Form bgFrm = new Form();
            //Background Form
            bgFrm.BackColor = Color.Black;
            bgFrm.Opacity = 0.70d;
            bgFrm.FormBorderStyle = FormBorderStyle.None;
            bgFrm.StartPosition = FormStartPosition.Manual;
            bgFrm.Width = ScreenX;
            bgFrm.Height = ScreenY;
            bgFrm.ShowInTaskbar = false;
            bgFrm.Show();
            openFrm.StartPosition = FormStartPosition.CenterParent;
            openFrm.ShowDialog(bgFrm);
            openFrm.ShowInTaskbar = false;
            if (openFrm.DialogResult == DialogResult.Cancel)
                openFrm.Dispose();
            bgFrm.Dispose();
            return openFrm.DialogResult;
        }

        public static void loadingAnimation()
        {
            Task mytask = Task.Run(() =>
            {
                LoadingFrm = new Form();
                //Loading Picture
                PictureBox pictureBox = new PictureBox();
                pictureBox.Image = Properties.Resources.loading_gif;
                pictureBox.Width = 100;
                pictureBox.Height = 100;
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;


                //Background Form
                LoadingFrm.BackColor = Color.Black;
                LoadingFrm.Opacity = 0.70d;
                LoadingFrm.FormBorderStyle = FormBorderStyle.None;
                LoadingFrm.StartPosition = FormStartPosition.Manual;
                LoadingFrm.Width = ScreenX;
                LoadingFrm.Height = ScreenY;
                LoadingFrm.ShowInTaskbar = false;
                pictureBox.Left = (LoadingFrm.ClientSize.Width - pictureBox.Width) / 2;
                pictureBox.Top = (LoadingFrm.ClientSize.Height - pictureBox.Height) / 2;
                LoadingFrm.Controls.Add(pictureBox);
                LoadingFrm.ShowDialog();
            }); 
        }

        public static void closeloadingAnimation()
        {
            LoadingFrm.Invoke((Action)(() => { 
                LoadingFrm.Dispose();
            }));
        }
    }
}
