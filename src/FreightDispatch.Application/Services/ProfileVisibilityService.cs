using FreightDispatch.Application.DTOs;
using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Application.Services;

public class ProfileVisibilityService
{
    public LoadDetailDto ApplyVisibility(LoadDetailDto dto, ProfileType profile)
    {
        if (profile != ProfileType.ADMIN && profile == ProfileType.DRIVER_ONLY)
        {
            dto.DispatcherFee = null;
            dto.NetAmount = null;
            dto.OwnerBalance = null;
            dto.CompanyCommission = null;
            dto.BusinessModel = null;
            dto.StructuralDebits = null;
        }

        return dto;
    }
}
