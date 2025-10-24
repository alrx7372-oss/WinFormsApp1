using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Bitmap loadedImage;

        private int hiddenSymbolsCount = 0;
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.png;*.jpg;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                loadedImage = new Bitmap(ofd.FileName);
                pictureBox1.Image = loadedImage;
            }
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            if (loadedImage == null || string.IsNullOrEmpty(txtMessage.Text))
            {
                MessageBox.Show("Загрузите картинку и введите сообщение!");
                return;
            }

            string binaryMessage = StringToBinary(txtMessage.Text) + "0000000"; 

            Bitmap newImage = new Bitmap(loadedImage);
            int bitIndex = 0;

            for (int y = 0; y < newImage.Height; y++)
            {
                for (int x = 0; x < newImage.Width; x++)
                {
                    if (bitIndex >= binaryMessage.Length) break;

                    Color pixel = newImage.GetPixel(x, y);
                    int newBlue = ModifyBlueChannel(pixel.B, binaryMessage[bitIndex]);
                    newImage.SetPixel(x, y, Color.FromArgb(pixel.R, pixel.G, newBlue));
                    bitIndex++;
                }
                if (bitIndex >= binaryMessage.Length) break;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG|*.png";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                newImage.Save(sfd.FileName);
                MessageBox.Show("Сообщение спрятано!");
            }
        }

        private void btnExtract_Click(object sender, EventArgs e)
        {
            if (loadedImage == null)
            {
                MessageBox.Show("Загрузите картинку!");
                return;
            }

            string binaryMessage = "";
            for (int y = 0; y < loadedImage.Height; y++)
            {
                for (int x = 0; x < loadedImage.Width; x++)
                {
                    Color pixel = loadedImage.GetPixel(x, y);
                    binaryMessage += (pixel.B & 1).ToString();

                    if (binaryMessage.Length >= 8 &&
                      binaryMessage.Substring(binaryMessage.Length - 8) == "00000000")
                    {
                        string extractedText = BinaryToString(binaryMessage.Substring(0, binaryMessage.Length - 8));
                        txtExtracted.Text = extractedText;
                        
                        hiddenSymbolsCount = extractedText.Length;

                        MessageBox.Show($"Количество спрятанных символов: {hiddenSymbolsCount}",
                         "Информация",
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Information);

                        return;
                    }
                    
                }
            }

            
        }

        static int ModifyBlueChannel(int blue, char bit) => bit == '1' ? blue | 1 : blue & ~1;

        static string StringToBinary(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            StringBuilder binary = new StringBuilder();
            foreach (byte b in bytes)
                binary.Append(Convert.ToString(b, 2).PadLeft(8, '0'));
            return binary.ToString();
        }

        static string BinaryToString(string binary)
        {
            List<byte> bytes = new List<byte>();
            for (int i = 0; i + 8 <= binary.Length; i += 8)
            {
                string byteStr = binary.Substring(i, 8);
                bytes.Add(Convert.ToByte(byteStr, 2));
            }
            return Encoding.UTF8.GetString(bytes.ToArray()); 
        }

    }
}
