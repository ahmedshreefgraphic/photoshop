using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RawDevelopShell
{
    /// <summary>Plain document view: shows one image, fit-to-window or a chosen zoom.</summary>
    internal sealed class CanvasPanel : Panel
    {
        private Image _image;
        private float _zoom = 1f;
        private bool _fit = true;

        public event EventHandler ZoomChanged;

        public CanvasPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Canvas;
        }

        public Image Image
        {
            get { return _image; }
            set
            {
                _image = value;
                if (_fit)
                {
                    RecalculateFit();
                }
                Invalidate();
                RaiseZoomChanged();
            }
        }

        public float Zoom
        {
            get { return _zoom; }
            set
            {
                _fit = false;
                float z = value;
                if (z < 0.02f) z = 0.02f;
                if (z > 8f) z = 8f;
                _zoom = z;
                Invalidate();
                RaiseZoomChanged();
            }
        }

        public bool FitToWindow
        {
            get { return _fit; }
            set
            {
                _fit = value;
                if (_fit)
                {
                    RecalculateFit();
                }
                Invalidate();
                RaiseZoomChanged();
            }
        }

        private void RaiseZoomChanged()
        {
            EventHandler h = ZoomChanged;
            if (h != null) h(this, EventArgs.Empty);
        }

        private void RecalculateFit()
        {
            if (_image == null || Width <= 0 || Height <= 0)
            {
                return;
            }

            float zx = (Width - 32f) / _image.Width;
            float zy = (Height - 32f) / _image.Height;
            float z = Math.Min(zx, zy);
            if (z < 0.02f) z = 0.02f;
            if (z > 4f) z = 4f;
            _zoom = z;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (_fit)
            {
                RecalculateFit();
                RaiseZoomChanged();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Canvas);

            if (_image == null)
            {
                return;
            }

            int w = (int)Math.Round(_image.Width * _zoom);
            int h = (int)Math.Round(_image.Height * _zoom);
            if (w < 1) w = 1;
            if (h < 1) h = 1;

            int x = (Width - w) / 2;
            int y = (Height - h) / 2;

            g.InterpolationMode = _zoom >= 1f
                ? InterpolationMode.NearestNeighbor
                : InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.None;

            using (var border = new Pen(Color.FromArgb(60, 60, 60)))
            {
                g.DrawRectangle(border, x - 1, y - 1, w + 1, h + 1);
            }

            g.DrawImage(_image, new Rectangle(x, y, w, h));
        }
    }
}
