using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Net;

namespace GUI
{
    public partial class frmMovieCalendar : Form
    {
        public frmMovieCalendar()
        {
            InitializeComponent();
            SetupUI();
            LoadMovies();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(950, 700); 
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "CGV Movie Schedule";
        }

        private void SetupUI()
        {
            Color darkBg = Color.FromArgb(20, 20, 20);
            this.BackColor = darkBg;

            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 80;
            pnlHeader.BackColor = Color.FromArgb(32, 32, 32);
            this.Controls.Add(pnlHeader);

            Label lblTitle = new Label();
            lblTitle.Text = $"MOVIE SCHEDULE - {DateTime.Now:dd/MM/yyyy}";
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblTitle);

            flpMovies = new FlowLayoutPanel();
            flpMovies.Dock = DockStyle.Fill;
            flpMovies.AutoScroll = true;
            flpMovies.Padding = new Padding(20);
            flpMovies.BackColor = darkBg;
            this.Controls.Add(flpMovies);
        }

        private FlowLayoutPanel flpMovies;

        private class MovieMock
        {
            public string Title { get; set; }
            public string Genre { get; set; }
            public string Duration { get; set; }
            public string ImageUrl { get; set; }
            public string[] Showtimes { get; set; }
        }

        private void LoadMovies()
        {
            var movies = new List<MovieMock>
            {
                new MovieMock { 
                    Title = "AVATAR 3: THE SEED BEARER", 
                    Genre = "Sci-Fi / Action", 
                    Duration = "3h 10m",
                    ImageUrl = "avatar3.jpg", 
                    Showtimes = new string[] { "09:00", "13:00", "17:00", "21:00" }
                },
                new MovieMock { 
                    Title = "MUFASA: THE LION KING", 
                    Genre = "Animation / Adventure", 
                    Duration = "2h 00m", 
                    ImageUrl = "MUFASA.jpg",
                    Showtimes = new string[] { "10:30", "14:30", "18:30" }
                },
                new MovieMock { 
                    Title = "SONIC THE HEDGEHOG 3", 
                    Genre = "Action / Comedy", 
                    Duration = "1h 50m", 
                    ImageUrl = "Sonic4.jpg",
                    Showtimes = new string[] { "09:30", "11:30", "13:30", "15:30", "19:30" }
                },
                new MovieMock { 
                    Title = "CAPTAIN AMERICA: BRAVE NEW WORLD", 
                    Genre = "Action / SuperHero", 
                    Duration = "2h 15m", 
                    ImageUrl = "Captain.jpg",
                    Showtimes = new string[] { "10:00", "16:00", "20:00", "23:00" }
                },
                 new MovieMock { 
                    Title = "NOSFERATU", 
                    Genre = "Horror", 
                    Duration = "2h 12m", 
                    ImageUrl = "nosferatu.jpg",
                    Showtimes = new string[] { "18:00", "21:30", "23:59" }
                }
            };

            flpMovies.Controls.Clear();
            foreach (var m in movies)
            {
                flpMovies.Controls.Add(CreateMovieItem(m));
            }
        }

        private Control CreateMovieItem(MovieMock m)
        {
            Panel pnl = new Panel();
            pnl.Size = new Size(880, 220); 
            pnl.Margin = new Padding(0, 0, 0, 20);
            pnl.BackColor = Color.FromArgb(40, 40, 40);

            PictureBox pb = new PictureBox();
            pb.Size = new Size(140, 200);
            pb.Location = new Point(10, 10);
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Black; 

            string folder = @"D:\LapTrinhWindows\CGV_System\CGV_System\VideoTrailer";
            string path = System.IO.Path.Combine(folder, m.ImageUrl);
            
            if (System.IO.File.Exists(path))
            {
                pb.ImageLocation = path;
            }
            else
            {
                pb.Paint += (s, e) => {
                    if (pb.Image == null) {
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(50,50,50)), 0,0,pb.Width, pb.Height);
                        StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        e.Graphics.DrawString(m.Title.Substring(0, Math.Min(m.Title.Length, 15)) + "...", 
                            new Font("Segoe UI", 9), Brushes.Gray, new RectangleF(0,0,pb.Width, pb.Height), sf);
                    }
                };
            }
            pnl.Controls.Add(pb);

            Label lblTitle = new Label();
            lblTitle.Text = m.Title;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Yellow;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(170, 15);
            pnl.Controls.Add(lblTitle);

            Label lblDetails = new Label();
            lblDetails.Text = $"{m.Genre}  |  Duration: {m.Duration}";
            lblDetails.Font = new Font("Segoe UI", 11F);
            lblDetails.ForeColor = Color.LightGray;
            lblDetails.AutoSize = true;
            lblDetails.Location = new Point(170, 50);
            pnl.Controls.Add(lblDetails);

            Label lblShow = new Label();
            lblShow.Text = "Showtimes:";
            lblShow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblShow.ForeColor = Color.White;
            lblShow.AutoSize = true;
            lblShow.Location = new Point(170, 90);
            pnl.Controls.Add(lblShow);

            int x = 170;
            int y = 120;
            foreach(var time in m.Showtimes)
            {
                Button btnTime = new Button();
                btnTime.Text = time;
                btnTime.Size = new Size(90, 40);
                btnTime.Location = new Point(x, y);
                btnTime.FlatStyle = FlatStyle.Flat;
                btnTime.FlatAppearance.BorderColor = Color.Gray;
                btnTime.ForeColor = Color.White;
                btnTime.BackColor = Color.FromArgb(60, 60, 60);
                btnTime.Cursor = Cursors.Hand;
                
                btnTime.MouseEnter += (s, e) => { btnTime.BackColor = Color.FromArgb(192, 57, 43); };
                btnTime.MouseLeave += (s, e) => { btnTime.BackColor = Color.FromArgb(60, 60, 60); };

                pnl.Controls.Add(btnTime);
                x += 100;
            }

            return pnl;
        }
    }
}
