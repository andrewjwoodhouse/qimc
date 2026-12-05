using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace qimc
{
    /// <summary>
    /// Centralized 2026 Windows 11 Fluent Dark Studio theme engine for all forms and controls.
    /// </summary>
    public static class ModernTheme
    {
        // Core 2026 Fluent Dark Studio palette
        public static readonly Color Background = Color.FromArgb(22, 24, 29);          // #16181D
        public static readonly Color Canvas = Color.FromArgb(16, 18, 22);              // #101216
        public static readonly Color Surface = Color.FromArgb(31, 34, 42);             // #1F222A
        public static readonly Color SurfaceElevated = Color.FromArgb(40, 44, 54);     // #282C36
        public static readonly Color SurfaceHover = Color.FromArgb(50, 56, 69);        // #323845
        public static readonly Color InputBackground = Color.FromArgb(36, 40, 50);     // #242832
        public static readonly Color Border = Color.FromArgb(54, 60, 74);              // #363C4A
        public static readonly Color TextPrimary = Color.FromArgb(243, 245, 248);      // #F3F5F8
        public static readonly Color TextSecondary = Color.FromArgb(155, 163, 180);    // #9BA3B4
        public static readonly Color Accent = Color.FromArgb(59, 130, 246);            // #3B82F6
        public static readonly Color AccentHover = Color.FromArgb(37, 99, 235);        // #2563EB
        public static readonly Color AccentPressed = Color.FromArgb(29, 78, 216);      // #1D4ED8
        public static readonly Color AccentSubtle = Color.FromArgb(40, 54, 82);        // #283652

        private static readonly string PreferredFontFamily = ResolvePreferredFontFamily();

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private static string ResolvePreferredFontFamily()
        {
            using var installed = new System.Drawing.Text.InstalledFontCollection();
            foreach (var candidate in new[] { "Segoe UI Variable Text", "Segoe UI Variable Display", "Segoe UI" })
            {
                if (installed.Families.Any(f => f.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase)))
                    return candidate;
            }
            return SystemFonts.DefaultFont.FontFamily.Name;
        }

        public static Font CreateFont(float size, FontStyle style = FontStyle.Regular)
        {
            try
            {
                return new Font(PreferredFontFamily, size, style);
            }
            catch
            {
                return new Font("Segoe UI", size, style);
            }
        }

        public static Color GetContrastingTextColor(Color background)
        {
            double luminance = (0.299 * background.R + 0.587 * background.G + 0.114 * background.B) / 255.0;
            return luminance > 0.55 ? Color.FromArgb(20, 22, 26) : Color.White;
        }

        /// <summary>
        /// Enables native Windows 11 dark title bar, rounded corners, and dark border on the form.
        /// </summary>
        public static void ApplyWindowChrome(Form form)
        {
            if (form == null)
                return;

            void ApplyNativeAttributes()
            {
                if (!form.IsHandleCreated)
                    return;

                try
                {
                    int darkMode = 1;
                    DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));

                    int cornerPref = DWMWCP_ROUND;
                    DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPref, sizeof(int));

                    // COLORREF is 0x00BBGGRR
                    int borderColor = Border.R | (Border.G << 8) | (Border.B << 16);
                    DwmSetWindowAttribute(form.Handle, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
                }
                catch
                {
                    // Gracefully ignore on older Windows builds that do not support these DWM attributes
                }
            }

            if (form.IsHandleCreated)
                ApplyNativeAttributes();
            else
                form.HandleCreated += (s, e) => ApplyNativeAttributes();
        }

        /// <summary>
        /// Applies the Fluent Dark Studio theme recursively to a Form and all of its child controls.
        /// </summary>
        public static void Apply(Form form, params Button[] primaryButtons)
        {
            if (form == null)
                return;

            var primarySet = new HashSet<Button>(primaryButtons ?? Array.Empty<Button>());

            ApplyWindowChrome(form);
            form.BackColor = Background;
            form.ForeColor = TextPrimary;

            ApplyToControlTree(form.Controls, primarySet);
        }

        public static void StyleToolStrip(ToolStrip strip)
        {
            if (strip == null)
                return;

            strip.Renderer = new ModernToolStripRenderer();
            strip.BackColor = Surface;
            strip.ForeColor = TextPrimary;
            strip.GripStyle = ToolStripGripStyle.Hidden;

            if (strip is MenuStrip)
            {
                strip.Padding = new Padding(6, 3, 6, 3);
            }
            else if (strip is StatusStrip)
            {
                strip.BackColor = Surface;
                strip.Padding = new Padding(8, 2, 12, 2);
            }
            else
            {
                strip.Padding = new Padding(6, 4, 6, 4);
            }

            foreach (ToolStripItem item in strip.Items)
            {
                StyleToolStripItem(item);
            }
        }

        private static void StyleToolStripItem(ToolStripItem item)
        {
            if (item.Tag as string != "PreserveColors")
            {
                item.ForeColor = TextPrimary;
            }

            if (item is ToolStripComboBox cb)
            {
                cb.FlatStyle = FlatStyle.Flat;
                cb.BackColor = InputBackground;
                cb.ForeColor = TextPrimary;
            }
            else if (item is ToolStripDropDownItem dropDown)
            {
                dropDown.DropDown.BackColor = SurfaceElevated;
                dropDown.DropDown.ForeColor = TextPrimary;
                foreach (ToolStripItem child in dropDown.DropDownItems)
                {
                    StyleToolStripItem(child);
                }
            }
        }

        public static void StyleButton(Button btn, bool isPrimary = false)
        {
            if (btn == null)
                return;

            // Preserve color-swatch buttons while still giving them a clean flat dark frame
            if (btn.Tag as string == "ColorSwatch")
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Border;
                btn.Cursor = Cursors.Hand;
                return;
            }

            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;

            if (isPrimary)
            {
                btn.BackColor = Accent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = AccentHover;
                btn.FlatAppearance.MouseDownBackColor = AccentPressed;
            }
            else
            {
                btn.BackColor = SurfaceElevated;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Border;
                btn.FlatAppearance.MouseOverBackColor = SurfaceHover;
                btn.FlatAppearance.MouseDownBackColor = Surface;
            }

            ApplyRoundedRegion(btn, 6);
        }

        public static void ApplyRoundedRegion(Control control, int radius)
        {
            void UpdateRegion()
            {
                if (control.Width <= 0 || control.Height <= 0)
                    return;

                using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, control.Width, control.Height), radius);
                var oldRegion = control.Region;
                control.Region = new Region(path);
                oldRegion?.Dispose();
            }

            UpdateRegion();
            control.SizeChanged += (s, e) => UpdateRegion();
        }

        public static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
        {
            int diameter = Math.Max(1, radius * 2);
            var path = new GraphicsPath();

            if (bounds.Width < diameter || bounds.Height < diameter)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void ApplyToControlTree(Control.ControlCollection controls, HashSet<Button> primaryButtons)
        {
            foreach (Control ctrl in controls)
            {
                switch (ctrl)
                {
                    case ToolStrip ts:
                        StyleToolStrip(ts);
                        break;

                    case GroupBox gb:
                        StyleGroupBox(gb);
                        ApplyToControlTree(gb.Controls, primaryButtons);
                        break;

                    case Button btn:
                        bool isPrimary = primaryButtons.Contains(btn) ||
                                         (btn.FindForm()?.AcceptButton == btn && btn.Tag as string != "ColorSwatch");
                        StyleButton(btn, isPrimary);
                        break;

                    case TextBox tb:
                        tb.BackColor = (tb.ReadOnly && tb.BorderStyle == BorderStyle.None)
                            ? (tb.Parent?.BackColor ?? Background)
                            : (tb.ReadOnly ? Surface : InputBackground);
                        tb.ForeColor = TextPrimary;
                        if (tb.BorderStyle != BorderStyle.None)
                            tb.BorderStyle = BorderStyle.FixedSingle;
                        break;

                    case NumericUpDown num:
                        num.BackColor = InputBackground;
                        num.ForeColor = TextPrimary;
                        num.BorderStyle = BorderStyle.FixedSingle;
                        break;

                    case ComboBox cb:
                        cb.BackColor = InputBackground;
                        cb.ForeColor = TextPrimary;
                        cb.FlatStyle = FlatStyle.Flat;
                        break;

                    case CheckBox chk:
                        chk.ForeColor = TextPrimary;
                        chk.BackColor = Color.Transparent;
                        break;

                    case RadioButton rb:
                        rb.ForeColor = TextPrimary;
                        rb.BackColor = Color.Transparent;
                        break;

                    case TrackBar track:
                        track.BackColor = Background;
                        break;

                    case DataGridView dgv:
                        StyleDataGridView(dgv);
                        break;

                    case Label lbl:
                        if (lbl.Tag as string != "PreserveColors")
                        {
                            lbl.ForeColor = lbl.Tag as string == "Muted" ? TextSecondary : TextPrimary;
                        }
                        break;

                    case Panel pnl:
                        if (pnl.Tag as string == "Canvas")
                        {
                            pnl.BackColor = Canvas;
                        }
                        else if (pnl.Tag as string != "PreserveColors")
                        {
                            pnl.BackColor = pnl.Parent is GroupBox ? Surface : Background;
                        }
                        ApplyToControlTree(pnl.Controls, primaryButtons);
                        break;

                    default:
                        if (ctrl.HasChildren)
                        {
                            ApplyToControlTree(ctrl.Controls, primaryButtons);
                        }
                        break;
                }
            }
        }

        private static void StyleGroupBox(GroupBox gb)
        {
            gb.BackColor = Surface;
            gb.ForeColor = TextPrimary;
            gb.Paint -= GroupBox_CustomPaint;
            gb.Paint += GroupBox_CustomPaint;
        }

        private static void GroupBox_CustomPaint(object sender, PaintEventArgs e)
        {
            if (sender is not GroupBox gb)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(gb.Parent?.BackColor ?? Background);

            var textSize = TextRenderer.MeasureText(gb.Text, gb.Font);
            int topOffset = Math.Max(8, textSize.Height / 2);
            var cardRect = new Rectangle(0, topOffset, gb.Width - 1, gb.Height - topOffset - 1);

            using (var path = CreateRoundedRectanglePath(cardRect, 8))
            using (var fillBrush = new SolidBrush(Surface))
            using (var borderPen = new Pen(Border, 1f))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            if (!string.IsNullOrEmpty(gb.Text))
            {
                var headerRect = new Rectangle(12, 0, textSize.Width + 8, textSize.Height);
                using var bgBrush = new SolidBrush(gb.Parent?.BackColor ?? Background);
                g.FillRectangle(bgBrush, headerRect);
                TextRenderer.DrawText(g, gb.Text, gb.Font, new Point(14, 0), Accent, TextFormatFlags.Left);
            }
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Surface;
            dgv.GridColor = Border;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = SurfaceElevated;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = SurfaceElevated;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Surface;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = AccentSubtle;
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(26, 29, 36);
            dgv.RowTemplate.Height = 30;
        }
    }

    /// <summary>
    /// Fluent dark MenuStrip / ToolStrip / StatusStrip renderer with clean hover pills and borders.
    /// </summary>
    public class ModernToolStripRenderer : ToolStripProfessionalRenderer
    {
        public ModernToolStripRenderer() : base(new ModernColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected || e.Item.Pressed)
            {
                var rect = new Rectangle(3, 2, e.Item.Width - 6, e.Item.Height - 4);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = ModernTheme.CreateRoundedRectanglePath(rect, 5);
                using var brush = new SolidBrush(e.Item.Pressed ? ModernTheme.AccentSubtle : ModernTheme.SurfaceHover);
                e.Graphics.FillPath(brush, path);
            }
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item is not ToolStripButton btn)
                return;

            var rect = new Rectangle(2, 2, btn.Width - 4, btn.Height - 4);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color fillColor;
            if (btn.Tag as string == "PreserveColors")
            {
                fillColor = btn.BackColor;
            }
            else if (btn.Tag as string == "Primary")
            {
                fillColor = btn.Pressed ? ModernTheme.AccentPressed : btn.Selected ? ModernTheme.AccentHover : ModernTheme.Accent;
            }
            else if (btn.Checked || btn.Pressed)
            {
                fillColor = ModernTheme.AccentSubtle;
            }
            else if (btn.Selected)
            {
                fillColor = ModernTheme.SurfaceHover;
            }
            else
            {
                fillColor = ModernTheme.SurfaceElevated;
            }

            using var path = ModernTheme.CreateRoundedRectanglePath(rect, 5);
            using var brush = new SolidBrush(fillColor);
            e.Graphics.FillPath(brush, path);

            if (btn.Tag as string != "Primary")
            {
                using var pen = new Pen(ModernTheme.Border, 1f);
                e.Graphics.DrawPath(pen, path);
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using var pen = new Pen(ModernTheme.Border, 1f);
            if (e.Vertical)
            {
                int x = e.Item.Width / 2;
                e.Graphics.DrawLine(pen, x, 5, x, e.Item.Height - 5);
            }
            else
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(ModernTheme.Border, 1f);
            if (e.ToolStrip is ToolStripDropDown)
            {
                e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
            }
            else if (e.ToolStrip is StatusStrip)
            {
                e.Graphics.DrawLine(pen, 0, 0, e.AffectedBounds.Width, 0);
            }
            else
            {
                e.Graphics.DrawLine(pen, 0, e.AffectedBounds.Height - 1, e.AffectedBounds.Width, e.AffectedBounds.Height - 1);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Tag as string != "PreserveColors")
            {
                e.TextColor = e.Item.Enabled ? ModernTheme.TextPrimary : ModernTheme.TextSecondary;
            }
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item.Enabled ? ModernTheme.TextSecondary : ModernTheme.Border;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(e.ImageRectangle.X, e.ImageRectangle.Y, e.ImageRectangle.Width, e.ImageRectangle.Height);
            using var bgBrush = new SolidBrush(ModernTheme.Accent);
            using var path = ModernTheme.CreateRoundedRectanglePath(rect, 4);
            g.FillPath(bgBrush, path);

            using var checkPen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLines(checkPen, new[]
            {
                new Point(rect.X + 4, rect.Y + rect.Height / 2),
                new Point(rect.X + rect.Width / 2 - 1, rect.Bottom - 4),
                new Point(rect.Right - 4, rect.Y + 4)
            });
        }
    }

    internal sealed class ModernColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => ModernTheme.Surface;
        public override Color MenuStripGradientEnd => ModernTheme.Surface;
        public override Color ToolStripGradientBegin => ModernTheme.Surface;
        public override Color ToolStripGradientMiddle => ModernTheme.Surface;
        public override Color ToolStripGradientEnd => ModernTheme.Surface;
        public override Color ToolStripDropDownBackground => ModernTheme.SurfaceElevated;
        public override Color ImageMarginGradientBegin => ModernTheme.SurfaceElevated;
        public override Color ImageMarginGradientMiddle => ModernTheme.SurfaceElevated;
        public override Color ImageMarginGradientEnd => ModernTheme.SurfaceElevated;
        public override Color MenuBorder => ModernTheme.Border;
        public override Color MenuItemBorder => ModernTheme.Accent;
        public override Color MenuItemSelected => ModernTheme.SurfaceHover;
        public override Color MenuItemPressedGradientBegin => ModernTheme.AccentSubtle;
        public override Color MenuItemPressedGradientEnd => ModernTheme.AccentSubtle;
        public override Color ToolStripBorder => ModernTheme.Border;
        public override Color StatusStripGradientBegin => ModernTheme.Surface;
        public override Color StatusStripGradientEnd => ModernTheme.Surface;
    }
}
