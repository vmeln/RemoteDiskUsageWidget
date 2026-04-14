using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace RemoteDiskWidget.Views
{
    public partial class CircularGauge : UserControl
    {
        public CircularGauge()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty PercentageProperty =
            DependencyProperty.Register("Percentage", typeof(double), typeof(CircularGauge), new PropertyMetadata(0.0, OnPercentageChanged));

        public double Percentage
        {
            get { return (double)GetValue(PercentageProperty); }
            set { SetValue(PercentageProperty, value); }
        }

        public static readonly DependencyProperty FreeSpaceTextProperty =
            DependencyProperty.Register("FreeSpaceText", typeof(string), typeof(CircularGauge), new PropertyMetadata(string.Empty, OnTextChanged));

        public string FreeSpaceText
        {
            get { return (string)GetValue(FreeSpaceTextProperty); }
            set { SetValue(FreeSpaceTextProperty, value); }
        }

        private static void OnPercentageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CircularGauge gauge)
            {
                gauge.PercentageText.Text = $"{gauge.Percentage:0.0}%";
                gauge.DrawGauge();
            }
        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CircularGauge gauge)
            {
                // Removed the SubText so the free gauge is hidden
                gauge.SubText.Visibility = Visibility.Collapsed;
            }
        }

        private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawGauge();
        }

        private void DrawGauge()
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width == 0 || height == 0) return;

            double radius = (Math.Min(width, height) / 2) - 10; // 10 is padding/StrokeThickness
            Point center = new Point(width / 2, height / 2);

            // Background circle
            BackgroundPath.Data = new EllipseGeometry(center, radius, radius);

            // Progress arc
            double percentage = Math.Max(0, Math.Min(100, Percentage));
            double angle = (percentage / 100.0) * 360;

            if (percentage >= 100)
            {
                ProgressPath.Data = new EllipseGeometry(center, radius, radius);
            }
            else if (percentage <= 0)
            {
                ProgressPath.Data = null;
            }
            else
            {
                ProgressPath.Data = CreateArcGeometry(center, radius, angle);
            }
        }

        private Geometry CreateArcGeometry(Point center, double radius, double angle)
        {
            double startAngle = -90; // Start at top
            double endAngle = startAngle + angle;

            Point startPoint = ComputeCartesianCoordinate(center, radius, startAngle);
            Point endPoint = ComputeCartesianCoordinate(center, radius, endAngle);

            bool isLargeArc = angle > 180.0;

            ArcSegment arcSegment = new ArcSegment(endPoint, new Size(radius, radius), 0, isLargeArc, SweepDirection.Clockwise, true);
            PathFigure pathFigure = new PathFigure(startPoint, new[] { arcSegment }, false);

            return new PathGeometry(new[] { pathFigure });
        }

        private Point ComputeCartesianCoordinate(Point center, double radius, double angle)
        {
            double radians = angle * Math.PI / 180.0;
            double x = center.X + radius * Math.Cos(radians);
            double y = center.Y + radius * Math.Sin(radians);
            return new Point(x, y);
        }
    }
}