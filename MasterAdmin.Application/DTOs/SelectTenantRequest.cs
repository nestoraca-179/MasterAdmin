using System;
using System.Collections.Generic;
using System.Text;

namespace MasterAdmin.Application.DTOs
{
    public record SelectTenantRequest(
        int TenantId
    );
}