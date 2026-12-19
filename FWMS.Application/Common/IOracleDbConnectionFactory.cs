using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FWMS.Application.Common
{
    public interface IOracleDbConnectionFactory
    {
        DbConnection CreateConnection();
    }
}
