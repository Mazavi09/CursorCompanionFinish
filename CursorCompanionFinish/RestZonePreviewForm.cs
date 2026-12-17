
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CursorCompanionFinish
{
    public class RestZonePreviewForm : Form
    {
        public RestZonePreviewForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;

            BackColor = Color.FromArgb(80, 190, 160);
            Opacity = 0.40;

            Size = new Size(300, 200);
            TopMost = true;
        }

        public void UpdateZone(int x, int y, int width, int height)
        {
            if (IsDisposed)
                return;

            Bounds = new Rectangle(x, y, width, height);
            Invalidate();
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;

                cp.ExStyle |= 0x00000020; // WS_EX_TRANSPARENT
                cp.ExStyle |= 0x00080000; // WS_EX_LAYERED
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE

                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen pen = new Pen(Color.FromArgb(220, 30, 180, 145), 3))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    1,
                    1,
                    Width - 3,
                    Height - 3
                );
            }
        }
    }
}
