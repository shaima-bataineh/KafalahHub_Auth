using KafalaHub.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{

    public interface ISponsorshipService
    {
        Task CreateSponsorshipRequestAsync(int sponsorId,CreateSponsorshipRequestDto request);
        Task ApproveSponsorshipRequestAsync(int sponsorshipId);

        Task RejectSponsorshipRequestAsync(int sponsorshipId, string? reason);
    }
}
