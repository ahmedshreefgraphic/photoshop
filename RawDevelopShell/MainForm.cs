using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RawDevelopShell
{
    internal sealed class MainForm : Form
    {
        private readonly MenuStrip _menu = new MenuStrip();
        private readonly Panel _workspace = new Panel();
        private readonly CanvasPanel _canvas = new CanvasPanel();
        private readonly Label _placeholder = new Label();
        private readonly StatusStrip _status = new StatusStrip();
        private readonly ToolStripStatusLabel _statusFile = new ToolStripStatusLabel();
        private readonly ToolStripStatusLabel _statusZoom = new ToolStripStatusLabel();
        private readonly ToolStripStatusLabel _statusHint = new ToolStripStatusLabel();
        private readonly ToolStripMenuItem _cameraRawItem = new ToolStripMenuItem("Camera Raw…");

        private CameraRawView _cameraRaw;
        private MemoryStream _imageStream;
        private string _filePath;
        private bool _fullScreen;
        private FormBorderStyle _savedBorder = FormBorderStyle.Sizable;
        private FormWindowState _savedState = FormWindowState.Normal;

        public MainForm()
        {
            Text = "RAW Develop Studio";
            BackColor = Theme.Window;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9.75f);
            StartPosition = FormStartPosition.CenterScreen;

            // Never open bigger than the screen it lands on (small laptops).
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            int width = Math.Min(1220, area.Width - 40);
            int height = Math.Min(820, area.Height - 40);
            MinimumSize = new Size(Math.Min(880, width), Math.Min(560, height));
            Size = new Size(width, height);

            BuildMenu();
            BuildStatus();
            BuildWorkspace();

            Controls.Add(_workspace);
            Controls.Add(_status);
            Controls.Add(_menu);
            MainMenuStrip = _menu;

            _canvas.ZoomChanged += (s, e) => UpdateZoomLabel();
            UpdateTitle();
            UpdateZoomLabel();
        }

        // ---------------- menus ----------------

        private void BuildMenu()
        {
            _menu.Dock = DockStyle.Top;
            _menu.BackColor = Theme.MenuBar;
            _menu.ForeColor = Theme.Text;
            _menu.Renderer = new DarkRenderer();
            _menu.Font = new Font("Segoe UI", 10f);
            _menu.Padding = new Padding(8, 3, 8, 3);

            var file = new ToolStripMenuItem("ملف");
            var open = new ToolStripMenuItem("فتح صورة…", null, (s, e) => OpenImage());
            open.ShortcutKeys = Keys.Control | Keys.O;
            var closeImage = new ToolStripMenuItem("إغلاق الصورة", null, (s, e) => CloseImage());
            var exit = new ToolStripMenuItem("خروج", null, (s, e) => Close());
            file.DropDownItems.AddRange(new ToolStripItem[]
            {
                open, closeImage, new ToolStripSeparator(), exit
            });

            var view = new ToolStripMenuItem("عرض");
            var zoomIn = new ToolStripMenuItem("تكبير", null, (s, e) => ZoomBy(1.25f));
            zoomIn.ShortcutKeys = Keys.Control | Keys.Oemplus;
            var zoomOut = new ToolStripMenuItem("تصغير", null, (s, e) => ZoomBy(1f / 1.25f));
            zoomOut.ShortcutKeys = Keys.Control | Keys.OemMinus;
            var fit = new ToolStripMenuItem("ملء النافذة", null, (s, e) => FitImage());
            fit.ShortcutKeys = Keys.Control | Keys.D0;
            var actual = new ToolStripMenuItem("الحجم الفعلي 100%", null, (s, e) => SetZoom(1f));
            view.DropDownItems.AddRange(new ToolStripItem[] { zoomIn, zoomOut, fit, actual });

            var filter = new ToolStripMenuItem("فلتر");
            _cameraRawItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.A;
            _cameraRawItem.Click += (s, e) => OpenCameraRaw();
            filter.DropDownItems.Add(_cameraRawItem);

            var help = new ToolStripMenuItem("مساعدة");
            var about = new ToolStripMenuItem("حول البرنامج", null, (s, e) => ShowAbout());
            help.DropDownItems.Add(about);

            _menu.Items.AddRange(new ToolStripItem[] { file, view, filter, help });
        }

        private void BuildStatus()
        {
            _status.Dock = DockStyle.Bottom;
            _status.BackColor = Theme.MenuBar;
            _status.SizingGrip = false;
            _status.Renderer = new DarkRenderer();

            _statusFile.ForeColor = Theme.Text;
            _statusFile.Text = "لا توجد صورة";
            _statusFile.Padding = new Padding(6, 0, 6, 0);

            _statusZoom.ForeColor = Theme.TextDim;
            _statusZoom.Text = "100%";
            _statusZoom.Padding = new Padding(6, 0, 6, 0);

            _statusHint.ForeColor = Theme.TextDim;
            _statusHint.Spring = true;
            _statusHint.TextAlign = ContentAlignment.MiddleRight;
            _statusHint.Text = "Camera Raw من قائمة فلتر  •  Ctrl+Shift+A";
            _statusHint.Padding = new Padding(6, 0, 6, 0);

            _status.Items.AddRange(new ToolStripItem[] { _statusFile, _statusZoom, _statusHint });
        }

        private void BuildWorkspace()
        {
            _workspace.Dock = DockStyle.Fill;
            _workspace.BackColor = Theme.Canvas;

            _placeholder.Dock = DockStyle.Fill;
            _placeholder.TextAlign = ContentAlignment.MiddleCenter;
            _placeholder.RightToLeft = RightToLeft.Yes;
            _placeholder.BackColor = Theme.Canvas;
            _placeholder.ForeColor = Theme.TextDim;
            _placeholder.Font = new Font("Segoe UI", 11f);
            _placeholder.Text = "افتح صورة من قائمة «ملف»\r\nأو افتح Camera Raw من قائمة «فلتر»";

            _canvas.Dock = DockStyle.Fill;
            _canvas.Visible = false;

            _workspace.Controls.Add(_canvas);
            _workspace.Controls.Add(_placeholder);
        }

        // ---------------- image ----------------

        private void OpenImage()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "فتح صورة";
                dlg.Filter = "الصور|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.webp|كل الملفات|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    byte[] bytes = File.ReadAllBytes(dlg.FileName);
                    var stream = new MemoryStream(bytes, false);
                    Image img = Image.FromStream(stream, true, true);
                    ApplyOrientation(img);
                    ShowImage(img, stream, dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "مش عارف أفتح الصورة:\r\n" + ex.Message, "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void ApplyOrientation(Image img)
        {
            try
            {
                const int OrientationId = 0x0112;
                int[] ids = img.PropertyIdList;
                if (ids == null || Array.IndexOf(ids, OrientationId) < 0)
                {
                    return;
                }

                System.Drawing.Imaging.PropertyItem item = img.GetPropertyItem(OrientationId);
                if (item == null || item.Value == null || item.Value.Length < 2)
                {
                    return;
                }

                int v = BitConverter.ToUInt16(item.Value, 0);
                RotateFlipType how;
                switch (v)
                {
                    case 2: how = RotateFlipType.RotateNoneFlipX; break;
                    case 3: how = RotateFlipType.Rotate180FlipNone; break;
                    case 4: how = RotateFlipType.Rotate180FlipX; break;
                    case 5: how = RotateFlipType.Rotate90FlipX; break;
                    case 6: how = RotateFlipType.Rotate90FlipNone; break;
                    case 7: how = RotateFlipType.Rotate270FlipX; break;
                    case 8: how = RotateFlipType.Rotate270FlipNone; break;
                    default: return;
                }

                img.RotateFlip(how);
                img.RemovePropertyItem(OrientationId);
            }
            catch
            {
                // orientation is a nicety; never block opening the image
            }
        }

        private void ShowImage(Image img, MemoryStream stream, string path)
        {
            ClearImage();
            _imageStream = stream;
            _filePath = path;
            _canvas.Image = img;
            _canvas.FitToWindow = true;
            _canvas.Visible = true;
            _placeholder.Visible = false;
            _statusFile.Text = Path.GetFileName(path);
            UpdateTitle();
            UpdateZoomLabel();
        }

        private void CloseImage()
        {
            ClearImage();
            _statusFile.Text = "لا توجد صورة";
            UpdateTitle();
            UpdateZoomLabel();
        }

        private void ClearImage()
        {
            Image old = _canvas.Image;
            _canvas.Image = null;
            if (old != null)
            {
                old.Dispose();
            }
            if (_imageStream != null)
            {
                _imageStream.Dispose();
                _imageStream = null;
            }
            _filePath = null;
            _canvas.Visible = false;
            _placeholder.Visible = true;
        }

        private void ZoomBy(float factor)
        {
            if (_canvas.Image == null)
            {
                return;
            }
            _canvas.Zoom = _canvas.Zoom * factor;
        }

        private void SetZoom(float zoom)
        {
            if (_canvas.Image == null)
            {
                return;
            }
            _canvas.Zoom = zoom;
        }

        private void FitImage()
        {
            if (_canvas.Image == null)
            {
                return;
            }
            _canvas.FitToWindow = true;
        }

        private void UpdateZoomLabel()
        {
            if (_canvas.Image == null)
            {
                _statusZoom.Text = "—";
                return;
            }
            _statusZoom.Text = Math.Round(_canvas.Zoom * 100) + "%";
        }

        private void UpdateTitle()
        {
            Text = _filePath == null
                ? "RAW Develop Studio"
                : Path.GetFileName(_filePath) + " - RAW Develop Studio";
        }

        // ---------------- Camera Raw ----------------

        private void OpenCameraRaw()
        {
            if (_cameraRaw != null)
            {
                _cameraRaw.BringToFront();
                return;
            }

            _cameraRaw = new CameraRawView();
            _cameraRaw.CloseRequested += (s, e) => CloseCameraRaw();
            _cameraRaw.FullScreenChanged += (s, e) => SetFullScreen(e.Value);

            _placeholder.Visible = false;
            _canvas.Visible = false;
            _workspace.Controls.Add(_cameraRaw);
            _cameraRaw.BringToFront();
            _cameraRaw.Focus();
            _statusHint.Text = "Camera Raw مفتوح  •  اقفله بالضغط على ✕ فوق";
        }

        private void CloseCameraRaw()
        {
            if (_cameraRaw == null)
            {
                return;
            }

            SetFullScreen(false);

            _workspace.Controls.Remove(_cameraRaw);
            _cameraRaw.Dispose();
            _cameraRaw = null;

            if (_canvas.Image != null)
            {
                _canvas.Visible = true;
                _canvas.BringToFront();
            }
            else
            {
                _placeholder.Visible = true;
                _placeholder.BringToFront();
            }

            _statusHint.Text = "Camera Raw من قائمة فلتر  •  Ctrl+Shift+A";
        }

        private void SetFullScreen(bool on)
        {
            if (on == _fullScreen)
            {
                return;
            }
            _fullScreen = on;

            if (on)
            {
                _savedBorder = FormBorderStyle;
                _savedState = WindowState;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                FormBorderStyle = _savedBorder;
                WindowState = _savedState;
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show(this,
                "RAW Develop Studio\r\n"
                + "غلاف ويندوز لمحرر Camera Raw بتاعك.\r\n"
                + "المحرر بيشتغل جوه البرنامج من قائمة فلتر، وأوفلاين بالكامل.\r\n\r\n"
                + "الإصدار 1.0",
                "حول البرنامج", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_cameraRaw != null)
            {
                _cameraRaw.Dispose();
                _cameraRaw = null;
            }
            ClearImage();
            base.OnFormClosing(e);
        }
    }
}
