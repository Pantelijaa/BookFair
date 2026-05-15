using System.Windows.Controls;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface ISwipeGestureService
    {
        void AttachToFrame(Frame frame, Action<int> onSwipeHorizontal);
    }
}
