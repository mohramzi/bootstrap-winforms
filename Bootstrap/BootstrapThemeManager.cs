using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Bootstrap
{
    /// <summary>
    /// Pilihan tema global untuk seluruh kontrol Bootstrap.
    /// </summary>
    public enum BootstrapThemeMode
    {
        Light,
        Dark
    }

    /// <summary>
    /// Komponen non-visual untuk mengelola tema (Light/Dark Mode) dan palet warna secara terpusat ke seluruh Form dan kontrol Bootstrap.
    /// </summary>
    [ToolboxItem(true)]
    [Description("Mengatur tema Light/Dark Mode dan palet warna Bootstrap secara global ke seluruh Form dan kontrol.")]
    public class BootstrapThemeManager : Component
    {
        private static BootstrapThemeMode _globalTheme = BootstrapThemeMode.Light;
        private static Color _globalPrimaryColor = Color.FromArgb(13, 110, 253); // #0d6efd

        private static readonly List<WeakReference<BootstrapThemeManager>> _instances = new List<WeakReference<BootstrapThemeManager>>();

        private ContainerControl _containerControl;
        private BootstrapThemeMode _theme = _globalTheme;
        private Color _primaryColor = _globalPrimaryColor;
        private bool _applyToAllOpenForms = true;

        /// <summary>
        /// Terjadi ketika tema atau warna utama berubah.
        /// </summary>
        public static event EventHandler GlobalThemeChanged;

        public BootstrapThemeManager()
        {
            RegisterInstance(this);
        }

        public BootstrapThemeManager(IContainer container)
        {
            container?.Add(this);
            RegisterInstance(this);
        }

        private static void RegisterInstance(BootstrapThemeManager manager)
        {
            lock (_instances)
            {
                _instances.RemoveAll(wr => !wr.TryGetTarget(out _));
                _instances.Add(new WeakReference<BootstrapThemeManager>(manager));
            }
        }

        #region Properties

        [Category("Bootstrap Theme")]
        [Description("Form atau ContainerControl target tempat tema akan diterapkan.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ContainerControl ContainerControl
        {
            get => _containerControl;
            set
            {
                _containerControl = value;
                if (_containerControl != null)
                {
                    ApplyTheme(_containerControl);
                }
            }
        }

        [Category("Bootstrap Theme")]
        [Description("Mode tema aktif (Light atau Dark).")]
        [DefaultValue(BootstrapThemeMode.Light)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public BootstrapThemeMode Theme
        {
            get => _theme;
            set
            {
                if (_theme == value && _globalTheme == value) return;
                _theme = value;
                _globalTheme = value;
                BroadcastThemeChange();
            }
        }

        [Category("Bootstrap Theme")]
        [Description("Warna utama (Primary) yang akan disinkronkan ke seluruh kontrol Bootstrap.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PrimaryColor
        {
            get => _primaryColor;
            set
            {
                if (_primaryColor == value && _globalPrimaryColor == value) return;
                _primaryColor = value;
                _globalPrimaryColor = value;
                BroadcastThemeChange();
            }
        }

        [Category("Bootstrap Theme")]
        [Description("Jika true, perubahan tema otomatis diterapkan ke seluruh Form yang sedang terbuka.")]
        [DefaultValue(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ApplyToAllOpenForms
        {
            get => _applyToAllOpenForms;
            set => _applyToAllOpenForms = value;
        }

        public override ISite Site
        {
            get => base.Site;
            set
            {
                base.Site = value;
                if (value == null) return;

                if (value.GetService(typeof(System.ComponentModel.Design.IDesignerHost)) is System.ComponentModel.Design.IDesignerHost host)
                {
                    if (host.RootComponent is ContainerControl rootContainer)
                    {
                        ContainerControl = rootContainer;
                    }
                }
            }
        }

        #endregion

        #region Static Helpers (Global Access)

        public static BootstrapThemeMode CurrentTheme
        {
            get => _globalTheme;
            set
            {
                _globalTheme = value;
                BroadcastThemeChange();
            }
        }

        public static Color CurrentPrimaryColor
        {
            get => _globalPrimaryColor;
            set
            {
                _globalPrimaryColor = value;
                BroadcastThemeChange();
            }
        }

        public static void ToggleTheme()
        {
            CurrentTheme = _globalTheme == BootstrapThemeMode.Light
                ? BootstrapThemeMode.Dark
                : BootstrapThemeMode.Light;
        }

        private static void BroadcastThemeChange()
        {
            lock (_instances)
            {
                foreach (var wr in _instances)
                {
                    if (wr.TryGetTarget(out var manager))
                    {
                        manager._theme = _globalTheme;
                        manager._primaryColor = _globalPrimaryColor;
                        if (manager.ContainerControl != null)
                        {
                            manager.ApplyTheme(manager.ContainerControl);
                        }
                    }
                }
            }

            if (Application.OpenForms != null)
            {
                foreach (Form form in Application.OpenForms)
                {
                    ApplyThemeToControlTree(form, _globalTheme, _globalPrimaryColor);
                }
            }

            GlobalThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        #endregion

        #region Theme Engine

        /// <summary>
        /// Menerapkan tema saat ini ke Form atau Control beserta seluruh turunannya.
        /// </summary>
        public void ApplyTheme(Control target)
        {
            if (target == null) return;
            ApplyThemeToControlTree(target, _theme, _primaryColor);
        }

        /// <summary>
        /// Menerapkan tema secara rekursif ke seluruh kontrol menggunakan deteksi properti cerdas.
        /// </summary>
        public static void ApplyThemeToControlTree(Control root, BootstrapThemeMode mode, Color primaryColor)
        {
            if (root == null || root.IsDisposed) return;

            bool isDark = mode == BootstrapThemeMode.Dark;

            // Palet standar Bootstrap 5 Light & Dark
            Color pageBg = isDark ? Color.FromArgb(33, 37, 41) : Color.FromArgb(248, 249, 250);       // #212529 vs #f8f9fa
            Color surfaceBg = isDark ? Color.FromArgb(43, 48, 53) : Color.White;                      // #2b3035 vs #ffffff
            Color subtleBg = isDark ? Color.FromArgb(52, 58, 64) : Color.FromArgb(233, 236, 239);     // #343a40 vs #e9ecef
            Color textColor = isDark ? Color.FromArgb(248, 249, 250) : Color.FromArgb(33, 37, 41);    // #f8f9fa vs #212529
            Color mutedText = isDark ? Color.FromArgb(173, 181, 189) : Color.FromArgb(108, 117, 125); // #adb5bd vs #6c757d
            Color borderColor = isDark ? Color.FromArgb(73, 80, 87) : Color.FromArgb(222, 226, 230);  // #495057 vs #dee2e6

            ApplySingleControl(root, isDark, primaryColor, pageBg, surfaceBg, subtleBg, textColor, mutedText, borderColor);

            foreach (Control child in root.Controls)
            {
                ApplyThemeToControlTree(child, mode, primaryColor);
            }
        }

        private static void ApplySingleControl(
            Control ctrl,
            bool isDark,
            Color primaryColor,
            Color pageBg,
            Color surfaceBg,
            Color subtleBg,
            Color textColor,
            Color mutedText,
            Color borderColor)
        {
            Type type = ctrl.GetType();
            string typeName = type.Name;

            // 1. Jika kontrol memiliki properti DarkMode (seperti BootstrapSidebar)
            SetPropertyIfExists(ctrl, "DarkMode", isDark);

            // 2. Sinkronisasi warna aksen utama (PrimaryColor / ActiveColor / CheckedColor)
            SetPropertyIfExists(ctrl, "PrimaryColor", primaryColor);
            SetPropertyIfExists(ctrl, "ActiveColor", primaryColor);
            SetPropertyIfExists(ctrl, "CheckedColor", primaryColor);
            SetPropertyIfExists(ctrl, "FocusBorderColor", primaryColor);

            // 3. Sinkronisasi warna garis tepi (BorderColor)
            SetPropertyIfExists(ctrl, "BorderColor", borderColor);

            // 4. Penyesuaian berdasarkan jenis kontrol
            if (ctrl is Form)
            {
                ctrl.BackColor = pageBg;
                ctrl.ForeColor = textColor;
            }
            else if (typeName == "BootstrapCard" || typeName == "BootstrapTable" || typeName == "BootstrapListView" || typeName == "BootstrapTreeView")
            {
                ctrl.BackColor = surfaceBg;
                ctrl.ForeColor = textColor;
                SetPropertyIfExists(ctrl, "HeaderBackColor", subtleBg);
                SetPropertyIfExists(ctrl, "HeaderForeColor", textColor);
            }
            else if (typeName == "BootstrapTextBox" || typeName == "BootstrapIconTextBox" || typeName == "BootstrapSelect" ||
                     typeName == "BootstrapMultiSelect" || typeName == "BootstrapNumericUpDown" || typeName == "BootstrapDatePicker" ||
                     typeName == "BootstrapInputGroup")
            {
                ctrl.BackColor = surfaceBg;
                ctrl.ForeColor = textColor;
                SetPropertyIfExists(ctrl, "InputBackColor", surfaceBg);
                SetPropertyIfExists(ctrl, "InputForeColor", textColor);
                SetPropertyIfExists(ctrl, "AddonBackColor", subtleBg);
                SetPropertyIfExists(ctrl, "AddonForeColor", textColor);
                SetPropertyIfExists(ctrl, "PlaceholderColor", mutedText);
            }
            else if (typeName == "BootstrapPagination")
            {
                SetPropertyIfExists(ctrl, "PageBackColor", surfaceBg);
                SetPropertyIfExists(ctrl, "PageForeColor", primaryColor);
                SetPropertyIfExists(ctrl, "HoverBackColor", subtleBg);
                SetPropertyIfExists(ctrl, "DisabledForeColor", mutedText);
            }
            else if (typeName == "BootstrapToggleSwitch")
            {
                ctrl.ForeColor = textColor;
                SetPropertyIfExists(ctrl, "InactiveColor", isDark ? Color.FromArgb(73, 80, 87) : Color.FromArgb(206, 212, 218));
            }
            else if (typeName == "BootstrapLabel" || typeName == "BootstrapCheckBox" || typeName == "BootstrapRadio" || typeName == "BootstrapRating")
            {
                ctrl.ForeColor = textColor;
            }
            else if (ctrl is Panel || ctrl is GroupBox || ctrl is TabPage)
            {
                if (ctrl.BackColor != Color.Transparent)
                {
                    ctrl.BackColor = pageBg;
                }
                ctrl.ForeColor = textColor;
            }

            ctrl.Invalidate();
        }

        private static void SetPropertyIfExists(object target, string propertyName, object value)
        {
            PropertyInfo prop = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.CanWrite && prop.PropertyType.IsInstanceOfType(value))
            {
                try
                {
                    prop.SetValue(target, value, null);
                }
                catch
                {
                    // Abaikan jika kontrol menolak perubahan properti tertentu saat design-time
                }
            }
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                lock (_instances)
                {
                    _instances.RemoveAll(wr => !wr.TryGetTarget(out var target) || target == this);
                }
            }
            base.Dispose(disposing);
        }
    }
}
