using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface IDemoPage
    {
        Task StartSimulationAsync(System.Threading.CancellationToken cancellationToken);
    }
}
