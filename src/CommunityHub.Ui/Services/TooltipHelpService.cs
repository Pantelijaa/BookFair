using System;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.Services
{
    /// <summary>
    /// Singleton servis koji čuva da li je "tooltip pomoć" uključena
    /// (Ekran 25 wireframe-a). Po default-u je uključena, kako je
    /// prikazano u wireframe naslovu "Prikaz sa uključenim tooltip pomoći".
    /// </summary>
    public class TooltipHelpService : ITooltipHelpService
    {
        private bool _isEnabled = true;

        public bool IsEnabled => _isEnabled;

        public event EventHandler? Changed;

        public void Toggle()
        {
            _isEnabled = !_isEnabled;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
