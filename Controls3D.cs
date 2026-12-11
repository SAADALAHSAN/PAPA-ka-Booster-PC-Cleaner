using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PapaKaBooster {

    /// <summary>
    /// Industrial Matte-Carbon, Sandblasted Anodized Titanium & International Action-Orange Design System.
    /// Grounded in Dieter Rams ("Less, but better") and Auteur Motion Physics (QuarticEaseOut, GPU transforms only).
    /// </summary>
    public static class UI3DFactory {
        // Matte Obsidian & Graphite Elevation Scale
        public static Color BgChassis = Color.FromArgb(255, 11, 11, 13);        // #0B0B0D
        public static Color BgSidebar = Color.FromArgb(255, 14, 14, 17);        // #0E0E11
        public static Color SurfaceCardTop = Color.FromArgb(255, 22, 23, 27);   // #16171B
        public static Color SurfaceCardBot = Color.FromArgb(255, 17, 18, 21);   // #111215
        public static Color WellTop = Color.FromArgb(255, 8, 8, 10);            // #08080A
        public static Color WellBottom = Color.FromArgb(255, 12, 12, 15);       // #0C0C0F

        // Hairlines & Machined Borders
        public static Color BorderTopLit = Color.FromArgb(255, 44, 46, 54);     // #2C2E36
        public static Color BorderSubtle = Color.FromArgb(255, 29, 30, 36);     // #1D1E24
        public static Color DividerLine = Color.FromArgb(255, 26, 27, 32);      // #1A1B20

        // Committed Focal Accent (<=10% of surface): International Action Orange (#FF5A1F)
        public static Color AccentOrange = Color.FromArgb(255, 255, 90, 31);    // #FF5A1F
        public static Color AccentOrangeDeep = Color.FromArgb(255, 210, 60, 8); // #D23C08
        public static Color AccentOrangeWall = Color.FromArgb(255, 112, 28, 4); // #701C04

        // Restrained Switch ON State: Brushed Titanium Chalk (#EAECEF) with Obsidian Knob
        public static Color TitaniumTrackOn = Color.FromArgb(255, 234, 236, 240);
        public static Color TitaniumTrackOff = Color.FromArgb(255, 10, 10, 13);
        public static Color KnobOn = Color.FromArgb(255, 12, 12, 15);
        public static Color KnobOff = Color.FromArgb(255, 108, 111, 122);

        // Gunmetal Keycaps
        public static Color GunmetalTop = Color.FromArgb(255, 36, 38, 45);      // #24262D
        public static Color GunmetalBot = Color.FromArgb(255, 24, 25, 30);      // #18191E
        public static Color GunmetalWall = Color.FromArgb(255, 9, 9, 12);       // #09090C

        // Semantic Status Indicators
        public static Color StatusOptimal = Color.FromArgb(255, 52, 211, 153);
        public static Color StatusWarn = Color.FromArgb(255, 251, 191, 36);
        public static Color StatusCritical = Color.FromArgb(255, 248, 113, 113);

        // Typography Ink (Contrast >= 4.5:1 verified)
        public static Color InkPrimary = Color.FromArgb(255, 244, 244, 246);    // #F4F4F6
        public static Color InkSecondary = Color.FromArgb(255, 168, 170, 180);  // #A8AAB4
        public static Color InkMuted = Color.FromArgb(255, 120, 122, 133);      // #787A85

        public static FontFamily FontSans = new FontFamily("Segoe UI");
        public static FontFamily FontMono = new FontFamily("Cascadia Mono, Consolas");

        // Shared Motion Curves (EaseIn is strictly banned per motion.md)
        public static readonly QuarticEase EaseOutQuart = CreateFrozenQuart(EasingMode.EaseOut);
        public static readonly QuarticEase EaseInOutQuart = CreateFrozenQuart(EasingMode.EaseInOut);

        private static ImageBrush cachedAnodizedGrainBrush = null;

        private static QuarticEase CreateFrozenQuart(EasingMode mode) {
            QuarticEase e = new QuarticEase { EasingMode = mode };
            e.Freeze();
            return e;
        }

        /// <summary>
        /// Generates a static 64x64 procedural sandblasted anodized-aluminum micro-grain brush (2.6% alpha).
        /// Frozen once in memory — zero per-frame GPU shader cost, eliminates flat vector emptiness.
        /// </summary>
        public static ImageBrush GetAnodizedGrainBrush() {
            if (cachedAnodizedGrainBrush != null) return cachedAnodizedGrainBrush;
            int size = 64;
            byte[] pixels = new byte[size * size * 4];
            int seed = 1337;
            for (int i = 0; i < size * size; i++) {
                seed = (seed * 1103515245 + 12345) & 0x7fffffff;
                bool lightSpeck = ((seed >> 16) & 1) == 0;
                byte val = lightSpeck ? (byte)255 : (byte)0;
                byte alpha = (byte)(4 + ((seed >> 8) % 6)); // ~2.5% subtle grain
                int idx = i * 4;
                pixels[idx] = val;
                pixels[idx + 1] = val;
                pixels[idx + 2] = val;
                pixels[idx + 3] = alpha;
            }
            BitmapSource bmp = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, null, pixels, size * 4);
            bmp.Freeze();

            ImageBrush ib = new ImageBrush(bmp) {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, 64, 64),
                ViewportUnits = BrushMappingMode.Absolute,
                Stretch = Stretch.None
            };
            ib.Freeze();
            cachedAnodizedGrainBrush = ib;
            return ib;
        }

        public static LinearGradientBrush MakeVerticalGradient(Color top, Color bottom) {
            LinearGradientBrush b = new LinearGradientBrush(top, bottom, new Point(0, 0), new Point(0, 1));
            b.Freeze();
            return b;
        }

        public static Viewbox MakeVectorIcon(string pathData, Color strokeColor, double size, bool filled) {
            Path p = new Path { Data = Geometry.Parse(pathData) };
            if (filled) {
                p.Fill = new SolidColorBrush(strokeColor);
            } else {
                p.Stroke = new SolidColorBrush(strokeColor);
                p.StrokeThickness = 1.5;
                p.StrokeStartLineCap = PenLineCap.Round;
                p.StrokeEndLineCap = PenLineCap.Round;
                p.StrokeLineJoin = PenLineJoin.Round;
            }

            Canvas c = new Canvas { Width = 16, Height = 16 };
            c.Children.Add(p);

            return new Viewbox {
                Width = size,
                Height = size,
                Stretch = Stretch.Uniform,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = c
            };
        }

        // Crisp 1.5px Geometric Vector Icon Paths (16x16 grid)
        public const string IconBolt = "M 9.2,1.2 L 3.2,9.0 L 7.8,9.0 L 6.8,14.8 L 12.8,7.0 L 8.2,7.0 Z";
        public const string IconSliders = "M 2,4 L 14,4 M 2,8 L 14,8 M 2,12 L 14,12 M 5,2.2 L 5,5.8 M 11,6.2 L 11,9.8 M 7,10.2 L 7,13.8";
        public const string IconTrash = "M 2.5,4.2 L 13.5,4.2 M 6,4.2 L 6,2.5 L 10,2.5 L 10,4.2 M 4.2,4.2 L 4.8,13.5 L 11.2,13.5 L 11.8,4.2 M 6.8,7 L 6.8,11.2 M 9.2,7 L 9.2,11.2";
        public const string IconHud = "M 2,5.5 L 2,2 L 5.5,2 M 10.5,2 L 14,2 L 14,5.5 M 14,10.5 L 14,14 L 10.5,14 M 5.5,14 L 2,14 L 2,10.5 M 5.5,8 L 10.5,8 M 8,5.5 L 8,10.5";
        public const string IconRefresh = "M 13.2,8 A 5.2,5.2 0 1,1 11.6,4.2 M 13.2,2.2 L 13.2,5.2 L 10.2,5.2";
        public const string IconMin = "M 3.5,8 L 12.5,8";
        public const string IconClose = "M 4.2,4.2 L 11.8,11.8 M 11.8,4.2 L 4.2,11.8";
        public const string IconCheck = "M 3.0,8.5 L 6.5,12.0 L 13.2,4.2";

        public static Border CreateMachinedPanel(UIElement child, Thickness padding, double cornerRadius) {
            Border outer = new Border {
                CornerRadius = new CornerRadius(cornerRadius),
                BorderThickness = new Thickness(1),
                BorderBrush = MakeVerticalGradient(BorderTopLit, BorderSubtle),
                Background = MakeVerticalGradient(SurfaceCardTop, SurfaceCardBot),
                Effect = new DropShadowEffect {
                    Color = Colors.Black,
                    BlurRadius = 12,
                    ShadowDepth = 4,
                    Direction = 270,
                    Opacity = 0.42
                }
            };

            Grid wrap = new Grid();
            Border topSpecular = new Border {
                Height = 1,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(cornerRadius, 0, cornerRadius, 0),
                Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                IsHitTestVisible = false
            };

            Border content = new Border { Padding = padding, Child = child };
            wrap.Children.Add(content);
            wrap.Children.Add(topSpecular);
            outer.Child = wrap;
            return outer;
        }

        public static Border CreateRecessedWell(UIElement child, Thickness padding, double cornerRadius) {
            return new Border {
                CornerRadius = new CornerRadius(cornerRadius),
                BorderThickness = new Thickness(1),
                BorderBrush = MakeVerticalGradient(Color.FromArgb(255, 4, 4, 6), Color.FromArgb(255, 34, 36, 43)),
                Background = MakeVerticalGradient(WellTop, WellBottom),
                Padding = padding,
                Child = child
            };
        }

        public static TextBlock CreateSectionLabel(string text) {
            return new TextBlock {
                Text = text.ToUpperInvariant(),
                FontFamily = FontMono,
                FontSize = 9.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(InkMuted),
                Margin = new Thickness(0, 0, 0, 6)
            };
        }

        public static Border CreateHairline() {
            return new Border {
                Height = 1,
                Background = new SolidColorBrush(DividerLine),
                Margin = new Thickness(0, 1, 0, 1)
            };
        }
    }

    /// <summary>
    /// Tactile 3D Machined Hardware Trigger Keycap with unified 120ms EaseOutQuart squash + press travel + active shimmer sweep.
    /// </summary>
    public class Button3D : Border {
        private Border keycapFace;
        private TranslateTransform faceTranslate;
        private ScaleTransform faceScale;
        private Border shimmerBand;
        private TranslateTransform shimmerTranslate;
        private TextBlock lblMain;
        private TextBlock lblBadge;

        private bool isPressed = false;
        private bool isBusy = false;
        private bool isPrimaryAccent;
        private string defaultTitle;
        private Color topCol;
        private Color botCol;

        public event EventHandler Clicked;

        public Button3D(string title, string rightBadgeText, string svgIconPath, bool primaryOrange, double height) {
            this.defaultTitle = title;
            this.isPrimaryAccent = primaryOrange;
            this.Height = height;
            this.Cursor = Cursors.Hand;
            this.SnapsToDevicePixels = true;

            this.CornerRadius = new CornerRadius(10);
            this.Padding = new Thickness(2);
            this.Background = new SolidColorBrush(Color.FromArgb(255, 5, 5, 7));
            this.BorderThickness = new Thickness(1);
            this.BorderBrush = new SolidColorBrush(Color.FromArgb(255, 28, 30, 36));

            topCol = primaryOrange ? UI3DFactory.AccentOrange : UI3DFactory.GunmetalTop;
            botCol = primaryOrange ? UI3DFactory.AccentOrangeDeep : UI3DFactory.GunmetalBot;
            Color wallCol = primaryOrange ? UI3DFactory.AccentOrangeWall : UI3DFactory.GunmetalWall;

            double stemDepth = 3.5;
            Grid socketGrid = new Grid();

            Border stemWall = new Border {
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(0, stemDepth, 0, 0),
                Background = new SolidColorBrush(wallCol)
            };

            keycapFace = new Border {
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(0, 0, 0, stemDepth),
                Background = UI3DFactory.MakeVerticalGradient(topCol, botCol),
                BorderThickness = new Thickness(1),
                BorderBrush = UI3DFactory.MakeVerticalGradient(
                    Color.FromArgb(primaryOrange ? (byte)135 : (byte)55, 255, 255, 255),
                    Color.FromArgb(15, 255, 255, 255)),
                RenderTransformOrigin = new Point(0.5, 0.5),
                ClipToBounds = true
            };

            TransformGroup tg = new TransformGroup();
            faceScale = new ScaleTransform(1.0, 1.0);
            faceTranslate = new TranslateTransform(0, 0);
            tg.Children.Add(faceScale);
            tg.Children.Add(faceTranslate);
            keycapFace.RenderTransform = tg;

            Grid faceOverlayGrid = new Grid();

            // Subtle sweeping light band shown only during active optimization
            shimmerBand = new Border {
                Width = 90,
                HorizontalAlignment = HorizontalAlignment.Left,
                Visibility = Visibility.Collapsed,
                IsHitTestVisible = false,
                Background = new LinearGradientBrush(
                    new GradientStopCollection {
                        new GradientStop(Color.FromArgb(0, 255, 255, 255), 0.0),
                        new GradientStop(Color.FromArgb(55, 255, 255, 255), 0.5),
                        new GradientStop(Color.FromArgb(0, 255, 255, 255), 1.0)
                    },
                    new Point(0, 0), new Point(1, 0))
            };
            shimmerTranslate = new TranslateTransform(-100, 0);
            shimmerBand.RenderTransform = shimmerTranslate;
            faceOverlayGrid.Children.Add(shimmerBand);

            Grid contentGrid = new Grid {
                Margin = new Thickness(primaryOrange ? 12 : 7, 0, primaryOrange ? 12 : 7, 0)
            };
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel leftRow = new StackPanel {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = string.IsNullOrEmpty(rightBadgeText) ? HorizontalAlignment.Center : HorizontalAlignment.Left
            };

            if (!string.IsNullOrEmpty(svgIconPath)) {
                Viewbox icon = UI3DFactory.MakeVectorIcon(
                    svgIconPath,
                    primaryOrange ? Colors.White : UI3DFactory.InkSecondary,
                    primaryOrange ? 14 : 13,
                    primaryOrange);
                icon.Margin = new Thickness(0, 0, 6, 0);
                leftRow.Children.Add(icon);
            }

            lblMain = new TextBlock {
                Text = title,
                FontFamily = UI3DFactory.FontSans,
                FontSize = primaryOrange ? 12.5 : 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(primaryOrange ? Colors.White : UI3DFactory.InkPrimary),
                VerticalAlignment = VerticalAlignment.Center
            };
            leftRow.Children.Add(lblMain);
            Grid.SetColumn(leftRow, 0);
            contentGrid.Children.Add(leftRow);

            if (!string.IsNullOrEmpty(rightBadgeText)) {
                lblBadge = new TextBlock {
                    Text = rightBadgeText,
                    FontFamily = UI3DFactory.FontMono,
                    FontSize = 9.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255))
                };
                Border keyTag = new Border {
                    CornerRadius = new CornerRadius(4),
                    Padding = new Thickness(6, 2, 6, 2),
                    Background = new SolidColorBrush(Color.FromArgb(52, 0, 0, 0)),
                    BorderThickness = new Thickness(1),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255)),
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = lblBadge
                };
                Grid.SetColumn(keyTag, 1);
                contentGrid.Children.Add(keyTag);
            }

            faceOverlayGrid.Children.Add(contentGrid);
            keycapFace.Child = faceOverlayGrid;
            socketGrid.Children.Add(stemWall);
            socketGrid.Children.Add(keycapFace);
            this.Child = socketGrid;

            this.MouseEnter += OnEnter;
            this.MouseLeave += OnLeave;
            this.MouseLeftButtonDown += OnDown;
            this.MouseLeftButtonUp += OnUp;
        }

        public void SetBadgeText(string badge) {
            if (lblBadge != null) lblBadge.Text = badge;
        }

        public void SetBusy(bool busy, string busyLabel) {
            isBusy = busy;
            this.Cursor = busy ? Cursors.Wait : Cursors.Hand;
            if (busy) {
                if (!string.IsNullOrEmpty(busyLabel)) lblMain.Text = busyLabel;
                AnimateState(2.2, 0.99, 120);
                StartShimmer();
            } else {
                StopShimmer();
                lblMain.Text = defaultTitle;
                AnimateState(0.0, 1.0, 120);
            }
        }

        private void StartShimmer() {
            if (!isPrimaryAccent) return;
            shimmerBand.Visibility = Visibility.Visible;
            DoubleAnimation sweep = new DoubleAnimation(-100, 260, TimeSpan.FromMilliseconds(650)) {
                RepeatBehavior = RepeatBehavior.Forever
            };
            shimmerTranslate.BeginAnimation(TranslateTransform.XProperty, sweep);
        }

        private void StopShimmer() {
            shimmerTranslate.BeginAnimation(TranslateTransform.XProperty, null);
            shimmerBand.Visibility = Visibility.Collapsed;
        }

        private void OnEnter(object sender, MouseEventArgs e) {
            if (isBusy) return;
            Color hoverTop = isPrimaryAccent
                ? Color.FromArgb(255, 255, 108, 54)
                : Color.FromArgb(255, 48, 51, 60);
            keycapFace.Background = UI3DFactory.MakeVerticalGradient(hoverTop, botCol);
        }

        private void OnLeave(object sender, MouseEventArgs e) {
            isPressed = false;
            if (isBusy) return;
            keycapFace.Background = UI3DFactory.MakeVerticalGradient(topCol, botCol);
            AnimateState(0.0, 1.0, 120);
        }

        private void OnDown(object sender, MouseButtonEventArgs e) {
            if (isBusy) return;
            isPressed = true;
            // Identical 120ms EaseOutQuart tactile press across primary & secondary buttons (motion.md rule)
            AnimateState(2.8, 0.98, 120);
        }

        private void OnUp(object sender, MouseButtonEventArgs e) {
            if (isBusy) return;
            if (isPressed) {
                isPressed = false;
                AnimateState(0.0, 1.0, 120);
                if (Clicked != null) Clicked(this, EventArgs.Empty);
            }
        }

        private void AnimateState(double targetY, double targetScale, int ms) {
            Duration dur = new Duration(TimeSpan.FromMilliseconds(ms));
            DoubleAnimation ay = new DoubleAnimation(targetY, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation ax = new DoubleAnimation(targetScale, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            faceTranslate.BeginAnimation(TranslateTransform.YProperty, ay);
            faceScale.BeginAnimation(ScaleTransform.ScaleXProperty, ax);
            faceScale.BeginAnimation(ScaleTransform.ScaleYProperty, ax);
        }
    }

    /// <summary>
    /// Restrained Brushed-Titanium Toggle Row with 120ms hover micro-surface, ColorAnimation track transition,
    /// and 140ms EaseOutQuart knob glide (keeps Action Orange reserved for focal peaks).
    /// </summary>
    public class ToggleSwitch3D : Border {
        private SolidColorBrush rowHoverBrush;
        private SolidColorBrush trackBgBrush;
        private SolidColorBrush knobBrush;
        private Border trackBorder;
        private Border knobBorder;
        private TranslateTransform knobTranslate;
        private ScaleTransform knobScale;
        private bool _isChecked;

        public event EventHandler Toggled;

        public bool IsChecked {
            get { return _isChecked; }
            set {
                if (_isChecked != value) {
                    _isChecked = value;
                    UpdateVisuals(true);
                }
            }
        }

        public ToggleSwitch3D(string title, string subtitle, bool initialChecked) {
            this._isChecked = initialChecked;
            this.CornerRadius = new CornerRadius(6);
            this.Padding = new Thickness(6, 4.5, 6, 4.5);
            this.Margin = new Thickness(-6, 0, -6, 0);
            this.Cursor = Cursors.Hand;

            rowHoverBrush = new SolidColorBrush(Color.FromArgb(0, 255, 255, 255));
            this.Background = rowHoverBrush;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel textCol = new StackPanel {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };

            textCol.Children.Add(new TextBlock {
                Text = title,
                FontFamily = UI3DFactory.FontSans,
                FontSize = 11.5,
                FontWeight = FontWeights.Medium,
                Foreground = new SolidColorBrush(UI3DFactory.InkPrimary)
            });

            if (!string.IsNullOrEmpty(subtitle)) {
                textCol.Children.Add(new TextBlock {
                    Text = subtitle,
                    FontFamily = UI3DFactory.FontSans,
                    FontSize = 9.5,
                    Foreground = new SolidColorBrush(UI3DFactory.InkMuted),
                    Margin = new Thickness(0, 1, 0, 0)
                });
            }

            Grid.SetColumn(textCol, 0);
            grid.Children.Add(textCol);

            // Machined Pill Trench (36 x 19)
            Grid switchHost = new Grid {
                Width = 36,
                Height = 19,
                VerticalAlignment = VerticalAlignment.Center
            };

            trackBgBrush = new SolidColorBrush(_isChecked ? UI3DFactory.TitaniumTrackOn : UI3DFactory.TitaniumTrackOff);
            trackBorder = new Border {
                CornerRadius = new CornerRadius(9.5),
                BorderThickness = new Thickness(1),
                Background = trackBgBrush
            };

            knobBrush = new SolidColorBrush(_isChecked ? UI3DFactory.KnobOn : UI3DFactory.KnobOff);
            knobBorder = new Border {
                Width = 13,
                Height = 13,
                CornerRadius = new CornerRadius(6.5),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(3, 0, 0, 0),
                Background = knobBrush,
                RenderTransformOrigin = new Point(0.5, 0.5)
            };

            TransformGroup ktg = new TransformGroup();
            knobScale = new ScaleTransform(1.0, 1.0);
            knobTranslate = new TranslateTransform(_isChecked ? 17.0 : 0.0, 0);
            ktg.Children.Add(knobScale);
            ktg.Children.Add(knobTranslate);
            knobBorder.RenderTransform = ktg;

            switchHost.Children.Add(trackBorder);
            switchHost.Children.Add(knobBorder);

            Grid.SetColumn(switchHost, 1);
            grid.Children.Add(switchHost);
            this.Child = grid;

            UpdateVisuals(false);

            this.MouseEnter += delegate {
                ColorAnimation ca = new ColorAnimation(Color.FromArgb(11, 255, 255, 255), TimeSpan.FromMilliseconds(120));
                rowHoverBrush.BeginAnimation(SolidColorBrush.ColorProperty, ca);
            };
            this.MouseLeave += delegate {
                ColorAnimation ca = new ColorAnimation(Color.FromArgb(0, 255, 255, 255), TimeSpan.FromMilliseconds(120));
                rowHoverBrush.BeginAnimation(SolidColorBrush.ColorProperty, ca);
                AnimateKnobScale(1.0, 100);
            };
            this.MouseLeftButtonDown += delegate {
                AnimateKnobScale(0.90, 90);
            };
            this.MouseLeftButtonUp += delegate {
                AnimateKnobScale(1.0, 120);
                _isChecked = !_isChecked;
                UpdateVisuals(true);
                if (Toggled != null) Toggled(this, EventArgs.Empty);
            };
        }

        private void AnimateKnobScale(double s, int ms) {
            DoubleAnimation da = new DoubleAnimation(s, TimeSpan.FromMilliseconds(ms)) { EasingFunction = UI3DFactory.EaseOutQuart };
            knobScale.BeginAnimation(ScaleTransform.ScaleXProperty, da);
            knobScale.BeginAnimation(ScaleTransform.ScaleYProperty, da);
        }

        private void UpdateVisuals(bool animate) {
            Color targetTrack = _isChecked ? UI3DFactory.TitaniumTrackOn : UI3DFactory.TitaniumTrackOff;
            Color targetKnob = _isChecked ? UI3DFactory.KnobOn : UI3DFactory.KnobOff;
            trackBorder.BorderBrush = new SolidColorBrush(_isChecked
                ? Color.FromArgb(255, 255, 255, 255)
                : Color.FromArgb(255, 42, 44, 52));

            double targetX = _isChecked ? 17.0 : 0.0;
            if (animate) {
                Duration dur = new Duration(TimeSpan.FromMilliseconds(145));
                DoubleAnimation slide = new DoubleAnimation(targetX, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
                ColorAnimation trkAnim = new ColorAnimation(targetTrack, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
                ColorAnimation knbAnim = new ColorAnimation(targetKnob, dur) { EasingFunction = UI3DFactory.EaseOutQuart };

                knobTranslate.BeginAnimation(TranslateTransform.XProperty, slide);
                trackBgBrush.BeginAnimation(SolidColorBrush.ColorProperty, trkAnim);
                knobBrush.BeginAnimation(SolidColorBrush.ColorProperty, knbAnim);
            } else {
                knobTranslate.X = targetX;
                trackBgBrush.Color = targetTrack;
                knobBrush.Color = targetKnob;
            }
        }
    }

    /// <summary>
    /// Precision Machined Stepper Control (< 15 MIN >) with directional 120ms slide-fade tick micro-animation.
    /// </summary>
    public class OptionStepper3D : Border {
        private string[] options;
        private int selectedIndex;
        private TextBlock lblDisplay;
        private TranslateTransform textSlide;

        public event EventHandler SelectionChanged;

        public int SelectedIndex {
            get { return selectedIndex; }
            set {
                if (options != null && options.Length > 0) {
                    selectedIndex = Math.Max(0, Math.Min(options.Length - 1, value));
                    lblDisplay.Text = options[selectedIndex];
                }
            }
        }

        public OptionStepper3D(string[] items, int initialIndex, double lcdWidth) {
            this.options = items;
            this.selectedIndex = Math.Max(0, Math.Min(items.Length - 1, initialIndex));
            this.CornerRadius = new CornerRadius(7);
            this.Background = new SolidColorBrush(Color.FromArgb(255, 9, 9, 12));
            this.BorderThickness = new Thickness(1);
            this.BorderBrush = new SolidColorBrush(UI3DFactory.BorderSubtle);
            this.Padding = new Thickness(2);
            this.HorizontalAlignment = HorizontalAlignment.Left;

            StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };

            Border btnPrev = MakeStepButton("‹");
            btnPrev.MouseLeftButtonUp += delegate { Step(-1); };

            textSlide = new TranslateTransform(0, 0);
            lblDisplay = new TextBlock {
                Text = options[selectedIndex],
                FontFamily = UI3DFactory.FontMono,
                FontSize = 10.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(UI3DFactory.InkPrimary),
                Width = lcdWidth,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransform = textSlide
            };
            Border textClickZone = new Border {
                Background = Brushes.Transparent,
                ClipToBounds = true,
                Cursor = Cursors.Hand,
                Child = lblDisplay
            };
            textClickZone.MouseLeftButtonUp += delegate { Step(1); };

            Border btnNext = MakeStepButton("›");
            btnNext.MouseLeftButtonUp += delegate { Step(1); };

            row.Children.Add(btnPrev);
            row.Children.Add(textClickZone);
            row.Children.Add(btnNext);
            this.Child = row;
        }

        private void Step(int dir) {
            selectedIndex = (selectedIndex + dir + options.Length) % options.Length;
            lblDisplay.Text = options[selectedIndex];

            Duration dur = new Duration(TimeSpan.FromMilliseconds(125));
            DoubleAnimation slide = new DoubleAnimation(dir > 0 ? 7.0 : -7.0, 0.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation fade = new DoubleAnimation(0.25, 1.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            textSlide.BeginAnimation(TranslateTransform.XProperty, slide);
            lblDisplay.BeginAnimation(UIElement.OpacityProperty, fade);

            if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
        }

        private Border MakeStepButton(string glyph) {
            Border b = new Border {
                Width = 22,
                Height = 20,
                CornerRadius = new CornerRadius(5),
                Background = UI3DFactory.MakeVerticalGradient(UI3DFactory.GunmetalTop, UI3DFactory.GunmetalBot),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                Cursor = Cursors.Hand,
                Child = new TextBlock {
                    Text = glyph,
                    FontFamily = UI3DFactory.FontSans,
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, -2, 0, 0)
                }
            };
            b.MouseEnter += delegate { b.BorderBrush = new SolidColorBrush(Color.FromArgb(95, 255, 255, 255)); };
            b.MouseLeave += delegate { b.BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)); };
            return b;
        }
    }

    /// <summary>
    /// Studio-Lit DirectX Viewport3D Brushed Dark-Titanium & Molten-Tungsten 3-Axis Gyroscopic Core
    /// with Mouse Parallax + Expanding Shockwave Pulse Ring on Boost!
    /// </summary>
    public class Reactor3DControl : Grid {
        private Viewport3D viewport;
        private PerspectiveCamera camera;
        private AxisAngleRotation3D coreRotY;
        private AxisAngleRotation3D coreRotX;
        private AxisAngleRotation3D cageRot;
        private AxisAngleRotation3D innerGimbalRot;
        private AxisAngleRotation3D midGimbalRot;
        private AxisAngleRotation3D outerOrangeRot;

        private EmissiveMaterial coreEmissive;
        private PointLight innerTungstenLight;
        private Ellipse shockwaveRing;
        private ScaleTransform shockwaveScale;

        private DispatcherTimer animTimer;
        private double aCore = 0;
        private double aInner = 0;
        private double aMid = 0;
        private double aOuter = 0;
        private double targetParallaxX = 0;
        private double targetParallaxY = 0.25;
        private double currentParallaxX = 0;
        private double currentParallaxY = 0.25;
        private double spinVelocity = 1.0;
        private bool isTurbo = false;

        public Reactor3DControl() {
            this.Height = 196;
            this.Background = Brushes.Transparent;
            this.ClipToBounds = true;

            Ellipse studioGlow = new Ellipse {
                Width = 186,
                Height = 186,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            RadialGradientBrush spot = new RadialGradientBrush();
            spot.GradientStops.Add(new GradientStop(Color.FromArgb(42, 255, 90, 31), 0.0));
            spot.GradientStops.Add(new GradientStop(Color.FromArgb(18, 180, 190, 210), 0.45));
            spot.GradientStops.Add(new GradientStop(Color.FromArgb(0, 14, 14, 17), 1.0));
            studioGlow.Fill = spot;
            this.Children.Add(studioGlow);

            // Shockwave Pulse Ring (fires on Boost!)
            shockwaveScale = new ScaleTransform(0.75, 0.75);
            shockwaveRing = new Ellipse {
                Width = 176,
                Height = 176,
                Stroke = new SolidColorBrush(UI3DFactory.AccentOrange),
                StrokeThickness = 1.8,
                Opacity = 0.0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = shockwaveScale,
                IsHitTestVisible = false
            };
            this.Children.Add(shockwaveRing);

            // Precision 60-Tick Watchmaker Bezel
            Canvas dialCanvas = new Canvas {
                Width = 188,
                Height = 188,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            dialCanvas.Children.Add(new Ellipse {
                Width = 188,
                Height = 188,
                Stroke = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)),
                StrokeThickness = 1
            });

            for (int i = 0; i < 60; i++) {
                bool major = (i % 5 == 0);
                double ang = (i * 6.0) * Math.PI / 180.0;
                double rOuter = 91.0;
                double rInner = major ? 85.5 : 88.2;
                dialCanvas.Children.Add(new Line {
                    X1 = 94.0 + rInner * Math.Cos(ang),
                    Y1 = 94.0 + rInner * Math.Sin(ang),
                    X2 = 94.0 + rOuter * Math.Cos(ang),
                    Y2 = 94.0 + rOuter * Math.Sin(ang),
                    Stroke = new SolidColorBrush(major ? Color.FromArgb(65, 255, 255, 255) : Color.FromArgb(24, 255, 255, 255)),
                    StrokeThickness = major ? 1.1 : 0.8
                });
            }
            this.Children.Add(dialCanvas);

            viewport = new Viewport3D { IsHitTestVisible = false };
            camera = new PerspectiveCamera {
                Position = new Point3D(0, 0.25, 5.75),
                LookDirection = new Vector3D(0, -0.04, -1.0),
                UpDirection = new Vector3D(0, 1, 0),
                FieldOfView = 38
            };
            viewport.Camera = camera;

            Model3DGroup scene = new Model3DGroup();
            scene.Children.Add(new AmbientLight(Color.FromArgb(255, 28, 30, 35)));
            scene.Children.Add(new DirectionalLight(Color.FromArgb(255, 245, 248, 255), new Vector3D(-0.75, -1.1, -0.65)));
            scene.Children.Add(new DirectionalLight(Color.FromArgb(255, 255, 115, 55), new Vector3D(0.95, 0.55, -0.25)));
            scene.Children.Add(new DirectionalLight(Color.FromArgb(255, 110, 120, 140), new Vector3D(0.1, 1.0, -0.8)));

            innerTungstenLight = new PointLight(UI3DFactory.AccentOrange, new Point3D(0, 0, 1.2)) { Range = 5.5 };
            scene.Children.Add(innerTungstenLight);

            MeshGeometry3D coreMesh = BuildGeodesicBipyramid(0.68, 0.96, 10);
            MaterialGroup coreMat = new MaterialGroup();
            coreMat.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromArgb(255, 30, 32, 38))));
            coreEmissive = new EmissiveMaterial(new SolidColorBrush(Color.FromArgb(255, 68, 20, 6)));
            coreMat.Children.Add(coreEmissive);
            coreMat.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 115.0));

            GeometryModel3D coreModel = new GeometryModel3D(coreMesh, coreMat) { BackMaterial = coreMat };
            Transform3DGroup coreXf = new Transform3DGroup();
            coreRotX = new AxisAngleRotation3D(new Vector3D(1, 0, 0.2), 16);
            coreRotY = new AxisAngleRotation3D(new Vector3D(0, 1, 0), 0);
            coreXf.Children.Add(new RotateTransform3D(coreRotX));
            coreXf.Children.Add(new RotateTransform3D(coreRotY));
            coreModel.Transform = coreXf;
            scene.Children.Add(coreModel);

            MeshGeometry3D innerRingMesh = BuildMachinedRing(1.06, 1.20, 0.11, 28);
            MaterialGroup titaniumMat = new MaterialGroup();
            titaniumMat.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromArgb(255, 118, 124, 136))));
            titaniumMat.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 130.0));

            GeometryModel3D innerModel = new GeometryModel3D(innerRingMesh, titaniumMat) { BackMaterial = titaniumMat };
            Transform3DGroup innerXf = new Transform3DGroup();
            innerGimbalRot = new AxisAngleRotation3D(new Vector3D(0, 1, 0.12), 0);
            innerXf.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), 62)));
            innerXf.Children.Add(new RotateTransform3D(innerGimbalRot));
            innerModel.Transform = innerXf;
            scene.Children.Add(innerModel);

            MeshGeometry3D midRingMesh = BuildMachinedRing(1.36, 1.54, 0.13, 32);
            MaterialGroup graphiteMat = new MaterialGroup();
            graphiteMat.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromArgb(255, 38, 40, 46))));
            graphiteMat.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(255, 200, 206, 220)), 95.0));

            GeometryModel3D midModel = new GeometryModel3D(midRingMesh, graphiteMat) { BackMaterial = graphiteMat };
            Transform3DGroup midXf = new Transform3DGroup();
            midGimbalRot = new AxisAngleRotation3D(new Vector3D(0.2, 1, 0), 0);
            midXf.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0.35), -54)));
            midXf.Children.Add(new RotateTransform3D(midGimbalRot));
            midModel.Transform = midXf;
            scene.Children.Add(midModel);

            MeshGeometry3D outerOrangeMesh = BuildMachinedRing(1.68, 1.735, 0.035, 36);
            MaterialGroup orangeMat = new MaterialGroup();
            orangeMat.Children.Add(new DiffuseMaterial(new SolidColorBrush(UI3DFactory.AccentOrange)));
            orangeMat.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromArgb(255, 165, 48, 10))));
            orangeMat.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 90.0));

            GeometryModel3D outerModel = new GeometryModel3D(outerOrangeMesh, orangeMat) { BackMaterial = orangeMat };
            Transform3DGroup outerXf = new Transform3DGroup();
            cageRot = new AxisAngleRotation3D(new Vector3D(1, 0.2, -0.3), 28);
            outerOrangeRot = new AxisAngleRotation3D(new Vector3D(0, 1, 0.4), 0);
            outerXf.Children.Add(new RotateTransform3D(cageRot));
            outerXf.Children.Add(new RotateTransform3D(outerOrangeRot));
            outerModel.Transform = outerXf;
            scene.Children.Add(outerModel);

            viewport.Children.Add(new ModelVisual3D { Content = scene });
            this.Children.Add(viewport);

            this.MouseMove += delegate(object s, MouseEventArgs e) {
                Point pt = e.GetPosition(this);
                double nx = (pt.X / Math.Max(1.0, this.ActualWidth)) - 0.5;
                double ny = (pt.Y / Math.Max(1.0, this.ActualHeight)) - 0.5;
                targetParallaxX = nx * 1.15;
                targetParallaxY = 0.25 - ny * 0.95;
            };
            this.MouseLeave += delegate {
                targetParallaxX = 0;
                targetParallaxY = 0.25;
            };

            animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(28) };
            animTimer.Tick += OnAnimTick;
            animTimer.Start();
        }

        /// <summary>
        /// Fires a subtle expanding shockwave pulse ring (justified 520ms feedback wave on Boost).
        /// </summary>
        public void TriggerShockwavePulse() {
            Duration dur = new Duration(TimeSpan.FromMilliseconds(520));
            DoubleAnimation scaleAnim = new DoubleAnimation(0.68, 1.24, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation fadeAnim = new DoubleAnimation(0.75, 0.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            shockwaveScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            shockwaveScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
            shockwaveRing.BeginAnimation(UIElement.OpacityProperty, fadeAnim);
        }

        public void SetRenderingActive(bool active) {
            if (active && !animTimer.IsEnabled) animTimer.Start();
            else if (!active && animTimer.IsEnabled) animTimer.Stop();
        }

        public void UpdateCoreState(uint ramLoad, bool boosting) {
            if (boosting && !isTurbo) {
                TriggerShockwavePulse();
            }
            isTurbo = boosting;
            if (boosting) {
                coreEmissive.Brush = new SolidColorBrush(Color.FromArgb(255, 235, 82, 20));
                innerTungstenLight.Color = Color.FromArgb(255, 255, 130, 60);
            } else if (ramLoad >= 82) {
                coreEmissive.Brush = new SolidColorBrush(Color.FromArgb(255, 145, 32, 22));
                innerTungstenLight.Color = UI3DFactory.StatusCritical;
            } else {
                coreEmissive.Brush = new SolidColorBrush(Color.FromArgb(255, 62, 20, 6));
                innerTungstenLight.Color = UI3DFactory.AccentOrange;
            }
        }

        private void OnAnimTick(object sender, EventArgs e) {
            // Smooth angular momentum ramp up & ramp down (no abrupt speed snap!)
            double targetVel = isTurbo ? 6.5 : 1.0;
            spinVelocity += (targetVel - spinVelocity) * 0.12;

            aCore = (aCore + 0.92 * spinVelocity) % 360.0;
            aInner = (aInner + 0.72 * spinVelocity) % 360.0;
            aMid = (aMid - 0.52 * spinVelocity + 360.0) % 360.0;
            aOuter = (aOuter + 1.10 * spinVelocity) % 360.0;

            coreRotY.Angle = aCore;
            innerGimbalRot.Angle = aInner;
            midGimbalRot.Angle = aMid;
            outerOrangeRot.Angle = aOuter;

            currentParallaxX += (targetParallaxX - currentParallaxX) * 0.14;
            currentParallaxY += (targetParallaxY - currentParallaxY) * 0.14;
            camera.Position = new Point3D(currentParallaxX, currentParallaxY, 5.75);
            camera.LookDirection = new Vector3D(-currentParallaxX * 0.18, -currentParallaxY * 0.16, -1.0);
        }

        private static void AddTri(MeshGeometry3D m, Point3D p0, Point3D p1, Point3D p2) {
            int idx = m.Positions.Count;
            m.Positions.Add(p0);
            m.Positions.Add(p1);
            m.Positions.Add(p2);
            m.TriangleIndices.Add(idx);
            m.TriangleIndices.Add(idx + 1);
            m.TriangleIndices.Add(idx + 2);
        }

        private static MeshGeometry3D BuildGeodesicBipyramid(double r, double halfH, int sides) {
            MeshGeometry3D m = new MeshGeometry3D();
            Point3D top = new Point3D(0, halfH, 0);
            Point3D bot = new Point3D(0, -halfH, 0);
            double band = halfH * 0.28;

            for (int i = 0; i < sides; i++) {
                double a0 = (2.0 * Math.PI * i) / sides;
                double a1 = (2.0 * Math.PI * (i + 1)) / sides;
                double aMid = (2.0 * Math.PI * (i + 0.5)) / sides;

                Point3D u0 = new Point3D(r * Math.Cos(a0), band, r * Math.Sin(a0));
                Point3D u1 = new Point3D(r * Math.Cos(a1), band, r * Math.Sin(a1));
                Point3D l0 = new Point3D(r * Math.Cos(aMid), -band, r * Math.Sin(aMid));
                Point3D lPrev = new Point3D(r * Math.Cos((2.0 * Math.PI * (i - 0.5)) / sides), -band, r * Math.Sin((2.0 * Math.PI * (i - 0.5)) / sides));

                AddTri(m, top, u1, u0);
                AddTri(m, u0, u1, l0);
                AddTri(m, u0, l0, lPrev);
                AddTri(m, bot, lPrev, l0);
            }
            m.Freeze();
            return m;
        }

        private static MeshGeometry3D BuildMachinedRing(double innerR, double outerR, double halfThick, int segs) {
            MeshGeometry3D m = new MeshGeometry3D();
            for (int i = 0; i < segs; i++) {
                double a0 = (2.0 * Math.PI * i) / segs;
                double a1 = (2.0 * Math.PI * (i + 1)) / segs;
                double c0 = Math.Cos(a0), s0 = Math.Sin(a0);
                double c1 = Math.Cos(a1), s1 = Math.Sin(a1);

                Point3D it0 = new Point3D(innerR * c0, halfThick, innerR * s0);
                Point3D it1 = new Point3D(innerR * c1, halfThick, innerR * s1);
                Point3D ot0 = new Point3D(outerR * c0, halfThick, outerR * s0);
                Point3D ot1 = new Point3D(outerR * c1, halfThick, outerR * s1);

                Point3D ib0 = new Point3D(innerR * c0, -halfThick, innerR * s0);
                Point3D ib1 = new Point3D(innerR * c1, -halfThick, innerR * s1);
                Point3D ob0 = new Point3D(outerR * c0, -halfThick, outerR * s0);
                Point3D ob1 = new Point3D(outerR * c1, -halfThick, outerR * s1);

                AddTri(m, it0, ot1, ot0);
                AddTri(m, it0, it1, ot1);
                AddTri(m, ib0, ob0, ob1);
                AddTri(m, ib0, ob1, ib1);
                AddTri(m, ot0, ot1, ob1);
                AddTri(m, ot0, ob1, ob0);
                AddTri(m, it0, ib1, it1);
                AddTri(m, it0, ib0, ib1);
            }
            m.Freeze();
            return m;
        }
    }
}
