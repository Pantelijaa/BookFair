using System;

namespace CommunityHub.Ui.Services.Interfaces
{
    /// <summary>
    /// Globalno stanje "tooltip pomoći" (Ekran 25 wireframe-a).
    /// Kada je uključeno, "?" oznake pored labela polja prikazuju
    /// kontekstualnu pomoć na hover. Kada je isključeno, oznake nestaju.
    /// </summary>
    public interface ITooltipHelpService
    {
        bool IsEnabled { get; }

        /// <summary>Okida se kad se stanje promeni, da bi se UI ažurirao.</summary>
        event EventHandler? Changed;

        void Toggle();
    }
}
