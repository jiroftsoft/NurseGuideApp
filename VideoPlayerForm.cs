using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Controls;
using System.Windows.Media;

namespace NurseGuideApp
{
    public class VideoPlayerForm : Form
    {
        private readonly ElementHost _host;
        private readonly MediaElement _media;
        private readonly System.Windows.Forms.Button _btnPlayPause;
        private readonly System.Windows.Forms.Button _btnStop;
        private bool _isPlaying;

        public VideoPlayerForm(string filePath)
        {
            Text = "پخش ویدیو";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new System.Drawing.Size(900, 600);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            var top = new System.Windows.Forms.Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8) };
            _btnPlayPause = new System.Windows.Forms.Button { Width = 110, Height = 28, Text = "⏸ توقف موقت" };
            _btnStop = new System.Windows.Forms.Button { Width = 90, Height = 28, Text = "⏹ توقف" };
            _btnPlayPause.Click += (_, __) => TogglePlayPause();
            _btnStop.Click += (_, __) => Stop();
            top.Controls.Add(_btnStop);
            top.Controls.Add(_btnPlayPause);
            _btnStop.Left = 8;
            _btnPlayPause.Left = _btnStop.Right + 8;

            _media = new MediaElement
            {
                LoadedBehavior = MediaState.Manual,
                UnloadedBehavior = MediaState.Manual,
                Stretch = Stretch.Uniform
            };
            _media.MediaEnded += (_, __) =>
            {
                _isPlaying = false;
                _btnPlayPause.Text = "▶ پخش";
                _media.Position = TimeSpan.Zero;
            };

            _host = new ElementHost { Dock = DockStyle.Fill, Child = _media };

            Controls.Add(_host);
            Controls.Add(top);

            Shown += (_, __) =>
            {
                try
                {
                    if (!File.Exists(filePath))
                    {
                        MessageBox.Show(this, "فایل ویدیو پیدا نشد.", "ویدیو", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Close();
                        return;
                    }

                    _media.Source = new Uri(filePath, UriKind.Absolute);
                    Play();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"خطا در پخش ویدیو: {ex.Message}", "ویدیو", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
            };

            FormClosing += (_, __) =>
            {
                try { _media.Stop(); } catch { /* ignore */ }
            };
        }

        private void Play()
        {
            _media.Play();
            _isPlaying = true;
            _btnPlayPause.Text = "⏸ توقف موقت";
        }

        private void Stop()
        {
            _media.Stop();
            _isPlaying = false;
            _btnPlayPause.Text = "▶ پخش";
        }

        private void TogglePlayPause()
        {
            if (_isPlaying)
            {
                _media.Pause();
                _isPlaying = false;
                _btnPlayPause.Text = "▶ ادامه";
            }
            else
            {
                Play();
            }
        }
    }
}

