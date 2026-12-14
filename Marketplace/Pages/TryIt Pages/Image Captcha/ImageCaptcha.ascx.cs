using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Assignment05
{
    public partial class ImageCaptcha : UserControl
    {
        // Store code in ViewState
        private string CaptchaCode
        {
            get { return ViewState["CaptchaCode"] as string; }
            set { ViewState["CaptchaCode"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GenerateNewCaptcha();
            }
        }

        // Generate new captcha
        private void GenerateNewCaptcha()
        {
            CaptchaCode = GenerateRandomCode(6);
            CreateCaptchaImage(CaptchaCode);
        }

        // Generate alphanumeric code
        private string GenerateRandomCode(int length)
        {
            // 0 and o will be omitted to avoid confusion
            const string chars = "ABCDEFGHIJKLMNPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz123456789?!#";
            Random random = new Random();

            char[] code = new char[length];
            for (int i = 0; i < length; i++)
            {
                code[i] = chars[random.Next(chars.Length)];
            }

            return new string(code);
        }

        // Create complex captcha image
        private void CreateCaptchaImage(string captchaText)
        {
            int width = 220;
            int height = 90;

            Bitmap bitmap = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bitmap);

            g.Clear(Color.White);
            Random rnd = new Random();

            // --- NOISE LINES ---
            for (int i = 0; i < 20; i++)
            {
                int x1 = rnd.Next(width);
                int y1 = rnd.Next(height);
                int x2 = rnd.Next(width);
                int y2 = rnd.Next(height);

                Color noiseColor = Color.FromArgb(
                    rnd.Next(100, 200),
                    rnd.Next(100, 200),
                    rnd.Next(100, 200)
                );

                g.DrawLine(new Pen(noiseColor, 1), x1, y1, x2, y2);
            }

            // --- RANDOM DOT NOISE ---
            for (int i = 0; i < 300; i++)
            {
                int x = rnd.Next(width);
                int y = rnd.Next(height);
                bitmap.SetPixel(x, y, Color.FromArgb(
                    rnd.Next(255),
                    rnd.Next(255),
                    rnd.Next(255)
                ));
            }

            // --- CURVED ARC NOISE ---
            for (int i = 0; i < 3; i++)
            {
                Rectangle rect = new Rectangle(
                    rnd.Next(-40, width),
                    rnd.Next(-40, height),
                    rnd.Next(80, 200),
                    rnd.Next(80, 200)
                );

                g.DrawArc(
                    new Pen(Color.FromArgb(rnd.Next(255), rnd.Next(255), rnd.Next(255)), 2),
                    rect,
                    rnd.Next(360),
                    rnd.Next(180)
                );
            }

            // --- DRAW CHARACTERS WITH ROTATION ---
            for (int i = 0; i < captchaText.Length; i++)
            {
                // Random font style
                Font font = new Font(
                    "Arial",
                    rnd.Next(22, 30),
                    (FontStyle)(rnd.Next(4))
                );

                // Random color
                Brush brush = new SolidBrush(Color.FromArgb(
                    rnd.Next(20, 150),
                    rnd.Next(20, 150),
                    rnd.Next(20, 150)
                ));

                // Apply rotation + shift
                g.TranslateTransform(30 + i * 30, 45);
                g.RotateTransform(rnd.Next(-25, 25));

                g.DrawString(captchaText[i].ToString(), font, brush, 0, 0);

                g.ResetTransform();
            }

            // --- BORDER ---
            g.DrawRectangle(new Pen(Color.Gray, 2), 0, 0, width - 1, height - 1);

            // Convert to Base64
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, ImageFormat.Png);
                imgCaptcha.ImageUrl = "data:image/png;base64," +
                    Convert.ToBase64String(ms.ToArray());
            }

            g.Dispose();
            bitmap.Dispose();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            GenerateNewCaptcha();
            txtCaptchaInput.Text = string.Empty;
            lblMessage.Text = string.Empty;
        }

        protected void btnValidate_Click(object sender, EventArgs e)
        {
            string userInput = txtCaptchaInput.Text.Trim();

            if (string.IsNullOrEmpty(userInput))
            {
                lblMessage.Text = "⚠️ Please enter the captcha code!";
                lblMessage.ForeColor = Color.Orange;
                lblMessage.Style["background-color"] = "#fff3cd";
                return;
            }

            if (userInput == CaptchaCode)
            {
                lblMessage.Text = "✓ Success! Captcha verified!";
                lblMessage.ForeColor = Color.Green;
                lblMessage.Style["background-color"] = "#d4edda";
            }
            else
            {
                lblMessage.Text = "✗ Incorrect! Try again.";
                lblMessage.ForeColor = Color.Red;
                lblMessage.Style["background-color"] = "#f8d7da";

                GenerateNewCaptcha();
                txtCaptchaInput.Text = "";
            }
        }

        // Public method to check validity
        public bool IsCaptchaValid(string userInput)
        {
            return userInput == CaptchaCode;
        }

        // expose what the user typed into the textbox
        public string CaptchaInputText
        {
            get { return txtCaptchaInput.Text.Trim(); }
        }

        // Reset manually
        public void ResetCaptcha()
        {
            GenerateNewCaptcha();
            txtCaptchaInput.Text = "";
            lblMessage.Text = "";
        }
    }
}