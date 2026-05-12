using CommunityHub.Ui.Services.Interfaces;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CommunityHub.Ui.Services
{
    public class SwipeGestureService : ISwipeGestureService
    {
        private Frame? _frame;
        private Action<int>? _onSwipeHorizontal;

        private const double SCROLL_SPEED_FACTOR = 0.005;
        private const double SCROLL_MINIMUM_VERTICAL_THRESHOLD = 10;
        private const double SCROLL_MINIMUM_HORIZONTAL_THRESHOLD = 50;

        private Point _dragStartPoint;
        private Point _lastMovePoint;
        private bool _isSwiping;
        private bool _hasDragged;
        private ScrollViewer? _currentScrollViewer;

        public void AttachToFrame(Frame frame, Action<int> onSwipeHorizontal)
        {
            _frame = frame;
            _onSwipeHorizontal = onSwipeHorizontal;

            _frame.PreviewMouseLeftButtonDown += OnPointerDown;
            _frame.PreviewMouseMove += OnPointerMove;
            _frame.PreviewMouseLeftButtonUp += OnPointerUp;
        }

        private void OnPointerDown(object sender, MouseButtonEventArgs e)
        {
            if (_frame == null) return;
            _isSwiping = true;
            _hasDragged = false;
            _dragStartPoint = e.GetPosition(_frame);
            _lastMovePoint = _dragStartPoint;
            _currentScrollViewer = null;
        }

        private void OnPointerMove(object sender, MouseEventArgs e)
        {
            if (!_isSwiping || e.LeftButton != MouseButtonState.Pressed || _frame == null) return;

            Point currentPoint = e.GetPosition(_frame);

            if (Math.Abs(currentPoint.X - _dragStartPoint.X) > SCROLL_MINIMUM_HORIZONTAL_THRESHOLD ||
                Math.Abs(currentPoint.Y - _dragStartPoint.Y) > SCROLL_MINIMUM_VERTICAL_THRESHOLD)
            {
                _hasDragged = true;
            }

            _currentScrollViewer ??= FindVisualChild<ScrollViewer>(_frame);


            double deltaY = _lastMovePoint.Y - currentPoint.Y;

            if (Math.Abs(deltaY) > SCROLL_MINIMUM_VERTICAL_THRESHOLD && _currentScrollViewer != null)
            {
                double amountToScroll = deltaY * SCROLL_SPEED_FACTOR;
                _currentScrollViewer.ScrollToVerticalOffset(_currentScrollViewer.VerticalOffset + amountToScroll);
                _lastMovePoint = currentPoint;
            }
        }

        
        private void OnPointerUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isSwiping || _frame == null) return;
            _isSwiping = false;

            Point endPoint = e.GetPosition(_frame);

            double totalSwipeX = _dragStartPoint.X - endPoint.X;
            double totalSwipeY = _dragStartPoint.Y - endPoint.Y;

            if (Math.Abs(totalSwipeX) > SCROLL_MINIMUM_HORIZONTAL_THRESHOLD && Math.Abs(totalSwipeX) > Math.Abs(totalSwipeY))
            {
                _onSwipeHorizontal?.Invoke(totalSwipeX > 0 ? 1 : -1);
            }
            if (_hasDragged)
            {
                e.Handled = true;
            }
        }


        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                    return typedChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}
