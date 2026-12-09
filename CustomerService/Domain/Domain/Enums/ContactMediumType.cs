using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum ContactMediumType
    {
        Email=1,
        MobilePhone=2,
        HomePhone=3
    }
    public enum BillingAccountStatus
    {
        Active=1,//aktif
        Inactive =2,//pasif
        Suspended = 3//askıya alınmış
    }
}
