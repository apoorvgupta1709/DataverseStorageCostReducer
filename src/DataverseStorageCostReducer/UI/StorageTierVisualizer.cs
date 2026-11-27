using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DataverseStorageCostReducer.AppCode.Models;

namespace DataverseStorageCostReducer.UI
{
    public class StorageTierVisualizer : UserControl
    {
        private double _databaseGB = 0;
        private double _fileGB = 0;
        private double _logGB = 0;
        private decimal _databasePrice = 40m;
        private decimal _filePrice = 10m;
        private decimal _logPrice = 10m;

        private TrackBar tbPurgeTarget = null!;
        private Label lblSliderVal = null!;
        private Label lblMonthlySavings = null!;
        private Label lblAnnualSavings = null!;
        private Label lblProjectedBill = null!;
        private Panel pnlRoiContainer = null!;

        public StorageTierVisualizer()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9f);
            InitializeControls();
        }

        private void InitializeControls()
        {
            pnlRoiContainer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 160,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(15)
            };

            var lblRoiHeader = new Label
            {
                Text = "⚡ Interactive ROI Cost Reduction Simulator",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblTargetPrompt = new Label
            {
                Text = "Target Storage Reduction:",
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(15, 40),
                AutoSize = true
            };

            lblSliderVal = new Label
            {
                Text = "30% (Recommended Quick Wins)",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(190, 39),
                AutoSize = true
            };

            tbPurgeTarget = new TrackBar
            {
                Minimum = 5,
                Maximum = 80,
                Value = 30,
                TickFrequency = 5,
                Location = new Point(15, 65),
                Width = 360,
                Height = 35
            };
            tbPurgeTarget.ValueChanged += TbPurgeTarget_ValueChanged;

            // Metric display panels
            lblMonthlySavings = CreateMetricCard("Estimated Monthly Savings", "$0.00", Color.FromArgb(5, 150, 105), new Point(400, 25), 180, 80);
            lblAnnualSavings = CreateMetricCard("Projected Annual Savings", "$0.00", Color.FromArgb(124, 58, 237), new Point(600, 25), 180, 80);
            lblProjectedBill = CreateMetricCard("New Monthly Run Rate", "$0.00", Color.FromArgb(37, 99, 235), new Point(800, 25), 180, 80);

            pnlRoiContainer.Controls.Add(lblRoiHeader);
            pnlRoiContainer.Controls.Add(lblTargetPrompt);
            pnlRoiContainer.Controls.Add(lblSliderVal);
            pnlRoiContainer.Controls.Add(tbPurgeTarget);

            Controls.Add(pnlRoiContainer);
        }

        private Label CreateMetricCard(string title, string initialVal, Color accentColor, Point location, int width, int height)
        {
            var pnl = new Panel
            {
                Location = location,
                Size = new Size(width, height),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(8, 8),
                AutoSize = true
            };

            var lblVal = new Label
            {
                Text = initialVal,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(8, 30),
                AutoSize = true
            };

            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblVal);
            pnlRoiContainer.Controls.Add(pnl);

            return lblVal;
        }

        private void TbPurgeTarget_ValueChanged(object? sender, EventArgs e)
        {
            UpdateRoiCalculations();
        }

        public void SetData(CostAnalysisResult? result)
        {
            if (result == null)
            {
                _databaseGB = 0;
                _fileGB = 0;
                _logGB = 0;
            }
            else
            {
                _databaseGB = result.DatabaseTotalGB;
                _fileGB = result.FileTotalGB;
                _logGB = result.LogTotalGB;
                _databasePrice = result.DatabasePricePerGb;
                _filePrice = result.FilePricePerGb;
                _logPrice = result.LogPricePerGb;
            }

            UpdateRoiCalculations();
            Invalidate();
        }

        private void UpdateRoiCalculations()
        {
            int pct = tbPurgeTarget.Value;
            lblSliderVal.Text = $"{pct}% Target Reduction";

            decimal currentMonthly = (decimal)_databaseGB * _databasePrice + (decimal)_fileGB * _filePrice + (decimal)_logGB * _logPrice;
            decimal monthlySavings = currentMonthly * (pct / 100m);
            decimal annualSavings = monthlySavings * 12m;
            decimal newBill = Math.Max(0m, currentMonthly - monthlySavings);

            lblMonthlySavings.Text = $"${monthlySavings:N2}";
            lblAnnualSavings.Text = $"${annualSavings:N2}";
            lblProjectedBill.Text = $"${newBill:N2}";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw header
            using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var subtitleBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            using var titleFont = new Font("Segoe UI", 12f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 9f);

            g.DrawString("Dataverse Storage Tier Distribution & Capacity Allocation", titleFont, titleBrush, 20, 15);
            g.DrawString("Comparing standard rates: Database ($40/GB/mo) vs File ($10/GB/mo) vs Log ($10/GB/mo)", subFont, subtitleBrush, 20, 38);

            double totalGB = _databaseGB + _fileGB + _logGB;
            int barX = 20;
            int barY = 70;
            int barWidth = Math.Max(300, Width - 40);
            int barHeight = 36;

            if (totalGB <= 0.001)
            {
                using var emptyBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
                using var emptyPen = new Pen(Color.FromArgb(203, 213, 225));
                g.FillRectangle(emptyBrush, barX, barY, barWidth, barHeight);
                g.DrawRectangle(emptyPen, barX, barY, barWidth, barHeight);
                g.DrawString("No scan data available. Connect and click 'Calculate Storage & Cost Footprint' to inspect tiers.", subFont, subtitleBrush, barX + 15, barY + 10);
                return;
            }

            int dbWidth = (int)Math.Round((_databaseGB / totalGB) * barWidth);
            int fileWidth = (int)Math.Round((_fileGB / totalGB) * barWidth);
            int logWidth = barWidth - dbWidth - fileWidth;

            // Palette
            Color dbColor = Color.FromArgb(37, 99, 235);     // Royal Blue
            Color fileColor = Color.FromArgb(5, 150, 105);   // Emerald Green
            Color logColor = Color.FromArgb(217, 119, 6);     // Amber

            int curX = barX;
            if (dbWidth > 0)
            {
                using var brush = new SolidBrush(dbColor);
                g.FillRectangle(brush, curX, barY, dbWidth, barHeight);
                curX += dbWidth;
            }
            if (fileWidth > 0)
            {
                using var brush = new SolidBrush(fileColor);
                g.FillRectangle(brush, curX, barY, fileWidth, barHeight);
                curX += fileWidth;
            }
            if (logWidth > 0)
            {
                using var brush = new SolidBrush(logColor);
                g.FillRectangle(brush, curX, barY, logWidth, barHeight);
            }

            // Outer border
            using var borderPen = new Pen(Color.FromArgb(148, 163, 184));
            g.DrawRectangle(borderPen, barX, barY, barWidth, barHeight);

            // Tier Cards below bar
            int cardY = barY + barHeight + 20;
            DrawTierCard(g, "DATABASE TIER ($40/GB)", _databaseGB, totalGB, _databasePrice, dbColor, 20, cardY, 260, 85);
            DrawTierCard(g, "FILE TIER ($10/GB)", _fileGB, totalGB, _filePrice, fileColor, 300, cardY, 260, 85);
            DrawTierCard(g, "LOG TIER ($10/GB)", _logGB, totalGB, _logPrice, logColor, 580, cardY, 260, 85);
        }

        private void DrawTierCard(Graphics g, string title, double gb, double totalGB, decimal rate, Color accent, int x, int y, int w, int h)
        {
            using var cardBrush = new SolidBrush(Color.White);
            using var cardPen = new Pen(Color.FromArgb(226, 232, 240));
            using var accentBrush = new SolidBrush(accent);
            using var textDark = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var textGray = new SolidBrush(Color.FromArgb(100, 116, 139));

            g.FillRectangle(cardBrush, x, y, w, h);
            g.DrawRectangle(cardPen, x, y, w, h);

            // Accent pill
            g.FillRectangle(accentBrush, x, y, 6, h);

            double pct = totalGB > 0 ? (gb / totalGB) * 100.0 : 0.0;
            decimal monthly = (decimal)gb * rate;

            using var fTitle = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var fVal = new Font("Segoe UI", 12f, FontStyle.Bold);
            using var fSub = new Font("Segoe UI", 8.5f);

            g.DrawString(title, fTitle, accentBrush, x + 16, y + 10);
            g.DrawString($"{gb:F2} GB ({pct:F1}%)", fVal, textDark, x + 16, y + 28);
            g.DrawString($"Cost: ${monthly:N2}/mo (${monthly * 12m:N2}/yr)", fSub, textGray, x + 16, y + 54);
        }
    }
}
