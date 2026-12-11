using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace PapaKaBooster {

    public class MiniHudWindow : Window {
        private Border pillContainer;
        private ScaleTransform pillScale;
        private TextBlock lblFps;
        private TextBlock lblRam;
        private TextBlock lblCpu;
        private TextBlock lblTimer;
        private TextBlock lblProcs;

        public event EventHandler BoostRequested;

        public MiniHudWindow() {
            this.Title = "PAPA HUD";
            this.Width = 452;
            this.Height = 48;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.Topmost = true;
            this.ShowInTaskbar = false;
            this.ResizeMode = ResizeMode.NoResize;
            this.UseLayoutRounding = true;
            this.SnapsToDevicePixels = true;

            double screenW = SystemParameters.PrimaryScreenWidth;
            this.Left = Math.Max(20, screenW - 476);
            this.Top = 18;

            pillScale = new ScaleTransform(1.0, 1.0);
            pillContainer = new Border {
                Margin = new Thickness(5),
                CornerRadius = new CornerRadius(19),
                BorderThickness = new Thickness(1),
                BorderBrush = UI3DFactory.MakeVerticalGradient(UI3DFactory.BorderTopLit, UI3DFactory.BorderSubtle),
                Background = new SolidColorBrush(Color.FromArgb(242, 12, 12, 15)),
                Padding = new Thickness(14, 0, 8, 0),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = pillScale,
                Effect = new DropShadowEffect {
                    Color = Colors.Black,
                    BlurRadius = 14,
                    ShadowDepth = 4,
                    Opacity = 0.78
                }
            };
            pillContainer.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                if (e.ButtonState == MouseButtonState.Pressed) {
                    try { this.DragMove(); } catch {}
                }
            };

            Grid row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel metrics = new StackPanel {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            metrics.Children.Add(new Ellipse {
                Width = 6,
                Height = 6,
                Fill = new SolidColorBrush(UI3DFactory.AccentOrange),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            });

            lblFps = MakeStat("-- FPS", UI3DFactory.StatusOptimal);
            lblRam = MakeStat("RAM --%", UI3DFactory.InkPrimary);
            lblCpu = MakeStat("CPU --%", UI3DFactory.InkSecondary);
            lblTimer = MakeStat("0.5ms", UI3DFactory.InkSecondary);
            lblProcs = MakeStat("--P", UI3DFactory.InkMuted);

            metrics.Children.Add(lblFps);
            metrics.Children.Add(MakeDot());
            metrics.Children.Add(lblRam);
            metrics.Children.Add(MakeDot());
            metrics.Children.Add(lblCpu);
            metrics.Children.Add(MakeDot());
            metrics.Children.Add(lblTimer);
            metrics.Children.Add(MakeDot());
            metrics.Children.Add(lblProcs);

            Grid.SetColumn(metrics, 0);
            row.Children.Add(metrics);

            ScaleTransform boostScale = new ScaleTransform(1.0, 1.0);
            Border btnBoost = new Border {
                Width = 26,
                Height = 26,
                CornerRadius = new CornerRadius(13),
                Margin = new Thickness(6, 0, 4, 0),
                Background = UI3DFactory.MakeVerticalGradient(UI3DFactory.AccentOrange, UI3DFactory.AccentOrangeDeep),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(110, 255, 255, 255)),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = boostScale,
                Cursor = Cursors.Hand,
                ToolTip = "Boost System",
                Child = UI3DFactory.MakeVectorIcon(UI3DFactory.IconBolt, Colors.White, 12, true)
            };
            btnBoost.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                DoubleAnimation tap = new DoubleAnimation(0.88, 1.0, TimeSpan.FromMilliseconds(140)) { EasingFunction = UI3DFactory.EaseOutQuart };
                boostScale.BeginAnimation(ScaleTransform.ScaleXProperty, tap);
                boostScale.BeginAnimation(ScaleTransform.ScaleYProperty, tap);
                if (BoostRequested != null) BoostRequested(this, EventArgs.Empty);
            };
            Grid.SetColumn(btnBoost, 1);
            row.Children.Add(btnBoost);

            Border btnHide = new Border {
                Width = 24,
                Height = 24,
                CornerRadius = new CornerRadius(12),
                Background = Brushes.Transparent,
                Cursor = Cursors.Hand,
                ToolTip = "Hide HUD",
                Child = UI3DFactory.MakeVectorIcon(UI3DFactory.IconClose, UI3DFactory.InkMuted, 10, false)
            };
            btnHide.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                this.Hide();
            };
            Grid.SetColumn(btnHide, 2);
            row.Children.Add(btnHide);

            pillContainer.Child = row;
            this.Content = pillContainer;
        }

        public void ShowAnimated() {
            this.Show();
            Duration dur = new Duration(TimeSpan.FromMilliseconds(180));
            DoubleAnimation fade = new DoubleAnimation(0.0, 1.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation sc = new DoubleAnimation(0.95, 1.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            pillContainer.BeginAnimation(UIElement.OpacityProperty, fade);
            pillScale.BeginAnimation(ScaleTransform.ScaleXProperty, sc);
            pillScale.BeginAnimation(ScaleTransform.ScaleYProperty, sc);
        }

        public void UpdateMetrics(int fps, uint ramPct, int cpuPct, double timerMs, int procs) {
            if (fps < 0) {
                lblFps.Text = "-- FPS";
                lblFps.Foreground = new SolidColorBrush(UI3DFactory.InkMuted);
            } else {
                lblFps.Text = string.Format("{0} FPS", fps);
                Color fpsCol = fps >= 55 ? UI3DFactory.StatusOptimal : (fps >= 30 ? UI3DFactory.InkPrimary : (fps > 0 ? UI3DFactory.StatusCritical : UI3DFactory.InkMuted));
                lblFps.Foreground = new SolidColorBrush(fpsCol);
            }
            lblRam.Text = string.Format("RAM {0}%", ramPct);
            lblRam.Foreground = new SolidColorBrush(ramPct >= 82 ? UI3DFactory.StatusCritical : UI3DFactory.InkPrimary);
            lblCpu.Text = string.Format("CPU {0}%", cpuPct);
            lblTimer.Text = string.Format("{0:F1}ms", timerMs);
            lblProcs.Text = string.Format("{0}P", procs);
        }

        private TextBlock MakeStat(string text, Color c) {
            return new TextBlock {
                Text = text,
                FontFamily = UI3DFactory.FontMono,
                FontSize = 10.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(c),
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private TextBlock MakeDot() {
            return new TextBlock {
                Text = "  /  ",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 9.5,
                Foreground = new SolidColorBrush(Color.FromArgb(255, 52, 54, 62)),
                VerticalAlignment = VerticalAlignment.Center
            };
        }
    }
}
