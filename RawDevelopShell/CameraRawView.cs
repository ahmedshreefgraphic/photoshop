using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace RawDevelopShell
{
    /// <summary>
    /// Hosts his Camera Raw HTML editor (Assets/index.html) inside the program,
    /// loaded from a local virtual host so the page behaves like a normal secure
    /// page while nothing at all is fetched from the internet.
    /// </summary>
    internal sealed class CameraRawView : Panel
    {
        private const string VirtualHost = "rawdevelop.local";
        private const string StartUrl = "https://" + VirtualHost + "/index.html";

        private readonly WebView2 _web = new WebView2();
        private readonly Panel _header = new Panel();
        private readonly Label _title = new Label();
        private readonly Button _close = new Button();
        private readonly Label _loading = new Label();
        private bool _started;

        public event EventHandler CloseRequested;
        public event EventHandler<BooleanEventArgs> FullScreenChanged;

        public CameraRawView()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Canvas;

            _title.Text = "Camera Raw";
            _title.Dock = DockStyle.Fill;
            _title.TextAlign = ContentAlignment.MiddleLeft;
            _title.Padding = new Padding(12, 0, 0, 0);
            _title.ForeColor = Theme.Text;
            _title.Font = new Font("Segoe UI", 10f);

            _close.Text = "✕";
            _close.Dock = DockStyle.Right;
            _close.Width = 44;
            _close.FlatStyle = FlatStyle.Flat;
            _close.FlatAppearance.BorderSize = 0;
            _close.BackColor = Theme.Panel;
            _close.ForeColor = Theme.Text;
            _close.Cursor = Cursors.Hand;
            _close.TabStop = false;
            _close.Click += (s, e) =>
            {
                EventHandler h = CloseRequested;
                if (h != null) h(this, EventArgs.Empty);
            };

            _header.Dock = DockStyle.Top;
            _header.Height = 34;
            _header.BackColor = Theme.Panel;
            _header.Controls.Add(_title);
            _header.Controls.Add(_close);

            _loading.Text = "جاري فتح Camera Raw…";
            _loading.Dock = DockStyle.Fill;
            _loading.TextAlign = ContentAlignment.MiddleCenter;
            _loading.RightToLeft = RightToLeft.Yes;
            _loading.ForeColor = Theme.TextDim;
            _loading.BackColor = Theme.Canvas;

            _web.Dock = DockStyle.Fill;
            _web.DefaultBackgroundColor = Theme.Canvas;

            Controls.Add(_web);
            Controls.Add(_loading);
            Controls.Add(_header);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (_started)
            {
                return;
            }
            _started = true;
            // Fire and forget; failures are reported inside the view.
            var unused = StartAsync();
        }

        private async System.Threading.Tasks.Task StartAsync()
        {
            try
            {
                string assets = AppPaths.EnsureAssets();
                string userData = Path.Combine(AppPaths.DataDir, "webview2");
                Directory.CreateDirectory(userData);

                CoreWebView2Environment env =
                    await CoreWebView2Environment.CreateAsync(null, userData, null);

                if (IsDisposed || Disposing)
                {
                    return;
                }

                await _web.EnsureCoreWebView2Async(env);

                if (IsDisposed || Disposing)
                {
                    return;
                }

                CoreWebView2 core = _web.CoreWebView2;

                core.Settings.AreDefaultContextMenusEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                core.Settings.IsZoomControlEnabled = false;
                core.Settings.IsSwipeNavigationEnabled = false;
                core.Settings.IsGeneralAutofillEnabled = false;
                core.Settings.AreBrowserAcceleratorKeysEnabled = true;

                core.PermissionRequested += (s, e) =>
                {
                    if (e.PermissionKind == CoreWebView2PermissionKind.ClipboardRead)
                    {
                        e.State = CoreWebView2PermissionState.Allow;
                    }
                };

                core.NewWindowRequested += (s, e) => { e.Handled = true; };

                core.NavigationStarting += (s, e) =>
                {
                    if (e.Uri == null)
                    {
                        return;
                    }
                    if (e.Uri.StartsWith("https://" + VirtualHost + "/", StringComparison.OrdinalIgnoreCase)
                        || e.Uri.StartsWith("about:", StringComparison.OrdinalIgnoreCase)
                        || e.Uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                    e.Cancel = true;
                };

                core.ContainsFullScreenElementChanged += (s, e) =>
                {
                    EventHandler<BooleanEventArgs> h = FullScreenChanged;
                    if (h != null) h(this, new BooleanEventArgs(core.ContainsFullScreenElement));
                };

                core.SetVirtualHostNameToFolderMapping(
                    VirtualHost, assets, CoreWebView2HostResourceAccessKind.Allow);

                core.Navigate(StartUrl);

                _loading.Visible = false;
                _web.BringToFront();
                _web.Focus();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing)
                {
                    return;
                }
                _loading.Text = "تعذّر فتح المحرر داخل البرنامج.";
                _loading.Visible = true;
                OfferBrowserFallback(ex);
            }
        }

        private void OfferBrowserFallback(Exception ex)
        {
            string html = AppPaths.HtmlPath;
            bool missingRuntime = ex is WebView2RuntimeNotFoundException;

            string message = missingRuntime
                ? "محرر Camera Raw جوه البرنامج محتاج مكوّن اسمه WebView2 من مايكروسوفت، وهو مش موجود على الجهاز ده.\r\n\r\n"
                  + "تحب أفتحلك نفس المحرر في المتصفح؟ كل حاجة هتشتغل زي ما هي."
                : "حصل خطأ وأنا بفتح المحرر:\r\n" + ex.Message
                  + "\r\n\r\nتحب أفتحلك المحرر في المتصفح؟";

            DialogResult answer = MessageBox.Show(this, message, "Camera Raw",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(html) { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show(this, "مش عارف أفتح المتصفح. مكان الملف:\r\n" + html,
                        "Camera Raw", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }

    internal sealed class BooleanEventArgs : EventArgs
    {
        public BooleanEventArgs(bool value)
        {
            Value = value;
        }

        public bool Value { get; private set; }
    }
}
