using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapInputGroup : Panel
    {
        private string _prefixText = "";
        private string _suffixText = "";
        private Color _addonBackColor = Color.FromArgb(233, 236, 239); // Bootstrap #e9ecef
        private Color _addonForeColor = Color.FromArgb(33, 37, 41);    // Bootstrap #212529
        private Color _borderColor = Color.FromArgb(206, 212, 218);    // Bootstrap #ced4da
        private Color _focusBorderColor = Color.FromArgb(134, 183, 254); // Bootstrap #86b7fe
        private Color _focusRingColor = Color.FromArgb(64, 13, 110, 253);
        private int _borderRadius = 6;
        private bool _isInputFocused = false;

        public BootstrapInputGroup()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);

            Size = new Size(280, 38);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);
            Padding = new Padding(1);
        }

        [Category("Bootstrap")]
        [Description("Teks tambahan di sisi kiri input (contoh: Rp, @, https://). Kosongkan jika tidak dipakai.")]
        [DefaultValue("")]
        public string PrefixText
        {
            get => _prefixText;
            set { _prefixText = value; ArrangeChildren(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Teks tambahan di sisi kanan input (contoh: .00, %, kg). Kosongkan jika tidak dipakai.")]
        [DefaultValue("")]
        public string SuffixText
        {
            get => _suffixText;
            set { _suffixText = value; ArrangeChildren(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna latar bagian addon teks.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color AddonBackColor
        {
            get => _addonBackColor;
            set { _addonBackColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna teks bagian addon.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color AddonForeColor
        {
            get => _addonForeColor;
            set { _addonForeColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna garis tepi container.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna garis tepi saat kontrol input di dalamnya mendapat fokus.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set { _focusBorderColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Radius sudut container.")]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            AttachFocusEvents(e.Control);
            ConfigureChildStyle(e.Control);
            ArrangeChildren();
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            DetachFocusEvents(e.Control);
            ArrangeChildren();
        }

        private void AttachFocusEvents(Control c)
        {
            c.Enter += Child_Enter;
            c.Leave += Child_Leave;
            foreach (Control sub in c.Controls)
                AttachFocusEvents(sub);
        }

        private void DetachFocusEvents(Control c)
        {
            c.Enter -= Child_Enter;
            c.Leave -= Child_Leave;
            foreach (Control sub in c.Controls)
                DetachFocusEvents(sub);
        }

        private void Child_Enter(object sender, EventArgs e)
        {
            _isInputFocused = true;
            Invalidate();
        }

        private void Child_Leave(object sender, EventArgs e)
        {
            _isInputFocused = false;
            Invalidate();
        }

        private void ConfigureChildStyle(Control c)
        {
            if (c is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None;
            }
            else if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ArrangeChildren();
        }

        private void ArrangeChildren()
        {
            int inset = 3;
            int prefixWidth = GetPrefixWidth();
            int suffixWidth = GetSuffixWidth();

            int leftX = inset + prefixWidth;
            int rightX = Width - inset - suffixWidth;

            Control inputControl = null;
            Control actionButton = null;

            foreach (Control c in Controls)
            {
                if (c is Button)
                    actionButton = c;
                else if (inputControl == null)
                    inputControl = c;
            }

            if (actionButton != null)
            {
                int btnWidth = actionButton.Width;
                actionButton.Bounds = new Rectangle(rightX - btnWidth, inset + 1, btnWidth, Height - (inset * 2) - 2);
                rightX -= btnWidth;
            }

            if (inputControl != null)
            {
                int inputHeight = inputControl.PreferredSize.Height;
                int inputY = (Height - inputHeight) / 2;
                int availableWidth = Math.Max(20, rightX - leftX - 16);

                inputControl.Location = new Point(leftX + 8, inputY);
                inputControl.Width = availableWidth;
            }
        }

        private int GetPrefixWidth()
        {
            if (string.IsNullOrEmpty(_prefixText)) return 0;
            return TextRenderer.MeasureText(_prefixText, Font).Width + 20;
        }

        private int GetSuffixWidth()
        {
            if (string.IsNullOrEmpty(_suffixText)) return 0;
            return TextRenderer.MeasureText(_suffixText, Font).Width + 20;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int inset = 3;
            Rectangle mainRect = new Rectangle(inset, inset, Width - (inset * 2), Height - (inset * 2));

            if (_isInputFocused)
            {
                Rectangle ringRect = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath ringPath = GetRoundedRectPath(ringRect, _borderRadius + 3))
                using (Pen ringPen = new Pen(_focusRingColor, 3f))
                {
                    g.DrawPath(ringPen, ringPath);
                }
            }

            using (GraphicsPath mainPath = GetRoundedRectPath(mainRect, _borderRadius))
            {
                g.SetClip(mainPath);

                using (SolidBrush bgBrush = new SolidBrush(BackColor))
                {
                    g.FillRectangle(bgBrush, mainRect);
                }

                int prefixW = GetPrefixWidth();
                if (prefixW > 0)
                {
                    Rectangle prefixRect = new Rectangle(inset, inset, prefixW, mainRect.Height);
                    using (SolidBrush addonBrush = new SolidBrush(_addonBackColor))
                    {
                        g.FillRectangle(addonBrush, prefixRect);
                    }
                    using (Pen divPen = new Pen(_borderColor, 1f))
                    {
                        g.DrawLine(divPen, prefixRect.Right, prefixRect.Top, prefixRect.Right, prefixRect.Bottom);
                    }
                    TextRenderer.DrawText(g, _prefixText, Font, prefixRect, _addonForeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                int suffixW = GetSuffixWidth();
                if (suffixW > 0)
                {
                    Rectangle suffixRect = new Rectangle(mainRect.Right - suffixW, inset, suffixW, mainRect.Height);
                    using (SolidBrush addonBrush = new SolidBrush(_addonBackColor))
                    {
                        g.FillRectangle(addonBrush, suffixRect);
                    }
                    using (Pen divPen = new Pen(_borderColor, 1f))
                    {
                        g.DrawLine(divPen, suffixRect.Left, suffixRect.Top, suffixRect.Left, suffixRect.Bottom);
                    }
                    TextRenderer.DrawText(g, _suffixText, Font, suffixRect, _addonForeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                g.ResetClip();

                Color currentBorder = _isInputFocused ? _focusBorderColor : _borderColor;
                using (Pen borderPen = new Pen(currentBorder, 1f))
                {
                    g.DrawPath(borderPen, mainPath);
                }
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
