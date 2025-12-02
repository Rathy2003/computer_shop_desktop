using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public class CircleAvatar : PictureBox
    {
        protected override void OnPaint(PaintEventArgs pe)
        {
            // Create a circular path
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(0, 0, this.Width, this.Height);

            // Set the region property to the circular path
            this.Region = new Region(circlePath);

            // Call the base class OnPaint to ensure base class behavior
            base.OnPaint(pe);

            // Check if there is an image to draw
            if (this.Image != null)
            {
                // Calculate the zoomed rectangle
                Rectangle imageRect = GetZoomedRectangle();

                // Set up the graphics to draw high-quality images
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                pe.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                pe.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Draw the image inside the circular path
                pe.Graphics.SetClip(circlePath);
                pe.Graphics.DrawImage(this.Image, imageRect);
            }

            // Draw the circular border if needed
            using (Pen pen = new Pen(Color.Transparent, 2))
            {
                pe.Graphics.DrawEllipse(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        private Rectangle GetZoomedRectangle()
        {
            // Calculate the aspect ratio of the image
            float imageAspect = (float)this.Image.Width / this.Image.Height;
            float controlAspect = (float)this.Width / this.Height;

            int drawWidth, drawHeight;
            if (imageAspect > controlAspect)
            {
                // Image is wider relative to the control
                drawWidth = this.Width;
                drawHeight = (int)(this.Width / imageAspect);
            }
            else
            {
                // Image is taller relative to the control
                drawWidth = (int)(this.Height * imageAspect);
                drawHeight = this.Height;
            }

            // Calculate the position to center the image
            int drawX = (this.Width - drawWidth) / 2;
            int drawY = (this.Height - drawHeight) / 2;

            return new Rectangle(drawX, drawY, drawWidth, drawHeight);
        }

    }

}
