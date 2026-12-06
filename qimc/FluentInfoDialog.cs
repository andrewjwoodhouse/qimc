using System.Drawing.Drawing2D;

namespace qimc
{
    /// <summary>
    /// Modern 2026 Fluent Dark Studio information dialog matching the rest of Quick Image Converter.
    /// Automatically sizes its height cleanly to fit short or multi-paragraph explanatory text.
    /// </summary>
    public sealed class FluentInfoDialog : Form
    {
        private readonly Font _titleFont;
        private readonly Font _bodyFont;
        private readonly Font _iconFont;

        private FluentInfoDialog(string title, string message, int formWidth = 490)
        {
            Text = string.IsNullOrWhiteSpace(title) ? "Information" : title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            _titleFont = ModernTheme.CreateFont(11.5f, FontStyle.Bold);
            _bodyFont = ModernTheme.CreateFont(9.5f, FontStyle.Regular);
            _iconFont = ModernTheme.CreateFont(13f, FontStyle.Bold);

            const int pad = 18;
            int contentW = formWidth - pad * 2;

            // Normalize newlines cleanly for WinForms Label rendering
            string normalizedMessage = (message ?? string.Empty).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

            // 1. Header row with circular Fluent accent 'i' icon badge + bold title
            var iconBadge = new Panel
            {
                Location = new Point(pad, 16),
                Size = new Size(34, 34),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };
            iconBadge.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                var rect = new Rectangle(1, 1, iconBadge.Width - 3, iconBadge.Height - 3);
                using var fillBrush = new SolidBrush(ModernTheme.AccentSubtle);
                using var ringPen = new Pen(ModernTheme.Accent, 1.5f);
                g.FillEllipse(fillBrush, rect);
                g.DrawEllipse(ringPen, rect);

                using var textBrush = new SolidBrush(ModernTheme.Accent);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("i", _iconFont, textBrush, new RectangleF(0, 1, iconBadge.Width, iconBadge.Height), sf);
            };

            var lblTitle = new Label
            {
                Text = Text,
                Font = _titleFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(pad + 44, 22),
                Size = new Size(contentW - 44, 24),
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            // 2. Rounded dark surface card holding the wrapped explanatory text (scrolls cleanly if tall)
            int cardPadX = 16;
            int cardPadY = 14;
            int maxCardHeight = Math.Max(280, Screen.PrimaryScreen.WorkingArea.Height - 220);
            int textMaxW = contentW - cardPadX * 2 - 4;
            var measured = TextRenderer.MeasureText(
                normalizedMessage,
                _bodyFont,
                new Size(textMaxW, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            int fullTextHeight = Math.Max(28, measured.Height + 6);
            bool needsScroll = (fullTextHeight + cardPadY * 2) > maxCardHeight;

            if (needsScroll)
            {
                textMaxW -= SystemInformation.VerticalScrollBarWidth + 4;
                measured = TextRenderer.MeasureText(
                    normalizedMessage,
                    _bodyFont,
                    new Size(textMaxW, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                fullTextHeight = Math.Max(28, measured.Height + 6);
            }

            int cardHeight = needsScroll ? maxCardHeight : (fullTextHeight + cardPadY * 2);
            int cardY = 62;

            var card = new Panel
            {
                Location = new Point(pad, cardY),
                Size = new Size(contentW, cardHeight),
                BackColor = ModernTheme.Surface,
                Tag = "PreserveColors"
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = ModernTheme.CreateRoundedRectanglePath(rect, 8);
                using var pen = new Pen(ModernTheme.Border, 1f);
                g.DrawPath(pen, path);

                using var accentBrush = new SolidBrush(ModernTheme.Accent);
                g.FillRectangle(accentBrush, 0, 10, 3, Math.Max(4, card.Height - 20));
            };
            ModernTheme.ApplyRoundedRegion(card, 8);

            if (needsScroll)
            {
                var scrollHost = new Panel
                {
                    Location = new Point(4, 2),
                    Size = new Size(contentW - 6, cardHeight - 4),
                    AutoScroll = true,
                    BackColor = ModernTheme.Surface,
                    Tag = "PreserveColors"
                };

                var lblMessage = new Label
                {
                    Text = normalizedMessage,
                    Font = _bodyFont,
                    ForeColor = ModernTheme.TextPrimary,
                    Location = new Point(cardPadX - 2, cardPadY - 2),
                    Size = new Size(textMaxW, fullTextHeight + 10),
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors"
                };
                scrollHost.Controls.Add(lblMessage);
                card.Controls.Add(scrollHost);
            }
            else
            {
                var lblMessage = new Label
                {
                    Text = normalizedMessage,
                    Font = _bodyFont,
                    ForeColor = ModernTheme.TextPrimary,
                    Location = new Point(cardPadX + 2, cardPadY),
                    Size = new Size(textMaxW, fullTextHeight),
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors"
                };
                card.Controls.Add(lblMessage);
            }

            // 3. Footer buttons (Copy + Primary OK)
            int footerY = cardY + cardHeight + 16;

            var btnCopy = new Button
            {
                Text = "Copy",
                Location = new Point(pad, footerY),
                Size = new Size(80, 32)
            };
            btnCopy.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText(normalizedMessage);
                    btnCopy.Text = "Copied!";
                }
                catch
                {
                    // Ignore clipboard lock issues
                }
            };

            var btnOk = new Button
            {
                Text = "OK",
                Location = new Point(formWidth - pad - 92, footerY),
                Size = new Size(92, 32),
                DialogResult = DialogResult.OK
            };

            ClientSize = new Size(formWidth, footerY + 32 + 16);
            Controls.AddRange(new Control[] { iconBadge, lblTitle, card, btnCopy, btnOk });

            AcceptButton = btnOk;
            CancelButton = btnOk;

            ModernTheme.Apply(this, btnOk);
        }

        public static void Show(IWin32Window owner, string message, string title = "Information", int width = 490)
        {
            using var dlg = new FluentInfoDialog(title, message, width);
            dlg.StartPosition = owner != null ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
            if (owner != null)
                dlg.ShowDialog(owner);
            else
                dlg.ShowDialog();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _titleFont?.Dispose();
            _bodyFont?.Dispose();
            _iconFont?.Dispose();
            base.OnFormClosed(e);
        }
    }
}

