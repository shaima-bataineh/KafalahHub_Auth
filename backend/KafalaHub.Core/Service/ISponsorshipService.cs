using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Sponsorship;
using KafalaHub.Core.Enums;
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
        Task PauseOverdueSponsorshipsAsync();
        Task<List<SponsorshipRequestDto>> GetSponsorshipRequestsAsync();
        Task<List<SponsorSponsorshipDto>> GetSponsorshipsBySponsorIdAsync(int sponsorId, SponsorshipStatus? status);
        Task EndSponsorshipAsync(int userId, int sponsorshipId, bool isCaseOfficer);
    }
}
