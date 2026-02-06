using System;
using System.Drawing;
using System.Windows.Forms;

namespace NurseGuideApp
{
    public class ImageViewerForm : Form
    {
        private readonly Panel _canvas;
        private readonly PictureBox _picture;
        private readonly TrackBar _zoom;
        private readonly Label _lblZoom;
        private readonly Button _btnPlus;
        private readonly Button _btnMinus;
        private readonly Button _btnFit;
        private readonly Button _btnFullScreen;
        private readonly ToolTip _toolTip = new ToolTip();

        private bool _dragging;
        private Point _dragStart;
        private Point _scrollStart;

        private bool _isFullScreen;
        private FormBorderStyle _prevBorderStyle;
        private FormWindowState _prevWindowState;
        private Rectangle _prevBounds;

        public ImageViewerForm(Image image, string title)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 650);
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            KeyPreview = true;

            var top = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10), BackColor = Color.FromArgb(232, 238, 242) };
            _btnFit = new Button { Width = 110, Height = 30, Text = "🔎 اندازه مناسب" };
            _btnMinus = new Button { Width = 44, Height = 30, Text = "−" };
            _btnPlus = new Button { Width = 44, Height = 30, Text = "+" };
            _btnFullScreen = new Button { Width = 120, Height = 30, Text = "⛶ تمام‌صفحه" };
            _lblZoom = new Label { AutoSize = true, Text = "100%", TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(6, 6, 6, 6) };
            _zoom = new TrackBar { Minimum = 10, Maximum = 400, Value = 100, TickFrequency = 50, SmallChange = 10, LargeChange = 25, Width = 260 };

            top.Controls.Add(_btnFit);
            top.Controls.Add(_btnMinus);
            top.Controls.Add(_btnPlus);
            top.Controls.Add(_btnFullScreen);
            top.Controls.Add(_lblZoom);
            top.Controls.Add(_zoom);

            // Simple RTL layout
            _zoom.Left = 10;
            _zoom.Top = 10;
            _lblZoom.Left = _zoom.Right + 10;
            _lblZoom.Top = 12;
            _btnPlus.Left = _lblZoom.Right + 10;
            _btnPlus.Top = 10;
            _btnMinus.Left = _btnPlus.Right + 8;
            _btnMinus.Top = 10;
            _btnFit.Left = _btnMinus.Right + 10;
            _btnFit.Top = 10;
            _btnFullScreen.Left = _btnFit.Right + 10;
            _btnFullScreen.Top = 10;

            _canvas = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            _picture = new PictureBox
            {
                Image = image,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            _canvas.Controls.Add(_picture);

            Controls.Add(_canvas);
            Controls.Add(top);

            _zoom.ValueChanged += (_, __) => ApplyZoom(_zoom.Value);
            _btnPlus.Click += (_, __) => _zoom.Value = Math.Min(_zoom.Maximum, _zoom.Value + 10);
            _btnMinus.Click += (_, __) => _zoom.Value = Math.Max(_zoom.Minimum, _zoom.Value - 10);
            _btnFit.Click += (_, __) => FitToWindow();
            _btnFullScreen.Click += (_, __) => ToggleFullScreen();
            _toolTip.SetToolTip(_btnFullScreen, "تمام‌صفحه (F11) / خروج (Esc)");

            // Mouse wheel zoom
            _canvas.MouseWheel += Canvas_MouseWheel;
            _picture.MouseWheel += Canvas_MouseWheel;

            // Drag to pan
            _picture.MouseDown += Picture_MouseDown;
            _picture.MouseMove += Picture_MouseMove;
            _picture.MouseUp += (_, __) => _dragging = false;
            _picture.DoubleClick += (_, __) => ToggleFullScreen();

            KeyDown += ImageViewerForm_KeyDown;

            Shown += (_, __) => FitToWindow();
        }

        private void ImageViewerForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                ToggleFullScreen();
                e.Handled = true;
                return;
            }

            if (e.KeyCode == Keys.Escape && _isFullScreen)
            {
                ToggleFullScreen();
                e.Handled = true;
            }
        }

        private void ToggleFullScreen()
        {
            if (!_isFullScreen)
            {
                _prevBorderStyle = FormBorderStyle;
                _prevWindowState = WindowState;
                _prevBounds = Bounds;

                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                _btnFullScreen.Text = "⛶ خروج از تمام‌صفحه";
                _isFullScreen = true;
            }
            else
            {
                FormBorderStyle = _prevBorderStyle;
                WindowState = _prevWindowState;
                if (_prevBounds.Width > 0 && _prevBounds.Height > 0)
                    Bounds = _prevBounds;

                _btnFullScreen.Text = "⛶ تمام‌صفحه";
                _isFullScreen = false;
            }
        }

        private void Canvas_MouseWheel(object? sender, MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Control) == 0)
            {
                // Plain wheel scroll
                return;
            }

            int delta = e.Delta > 0 ? 10 : -10;
            _zoom.Value = Math.Max(_zoom.Minimum, Math.Min(_zoom.Maximum, _zoom.Value + delta));
        }

        private void Picture_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            _dragStart = e.Location;
            _scrollStart = _canvas.AutoScrollPosition;
        }

        private void Picture_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            var dx = e.Location.X - _dragStart.X;
            var dy = e.Location.Y - _dragStart.Y;
            // AutoScrollPosition uses negative values
            _canvas.AutoScrollPosition = new Point(-_scrollStart.X - dx, -_scrollStart.Y - dy);
        }

        private void ApplyZoom(int percent)
        {
            percent = Math.Max(10, Math.Min(400, percent));
            _lblZoom.Text = percent + "%";

            var img = _picture.Image!;
            int w = (int)Math.Round(img.Width * (percent / 100.0));
            int h = (int)Math.Round(img.Height * (percent / 100.0));
            _picture.Size = new Size(Math.Max(1, w), Math.Max(1, h));
        }

        private void FitToWindow()
        {
            var img = _picture.Image!;
            var viewport = _canvas.ClientSize;
            if (viewport.Width <= 0 || viewport.Height <= 0) return;

            // Leave some padding for scrollbars
            int maxW = Math.Max(1, viewport.Width - 20);
            int maxH = Math.Max(1, viewport.Height - 20);
            double scale = Math.Min((double)maxW / img.Width, (double)maxH / img.Height);
            int percent = (int)Math.Floor(scale * 100);
            percent = Math.Max(_zoom.Minimum, Math.Min(_zoom.Maximum, percent));
            _zoom.Value = percent;
        }
    }
}

