using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.Dapper;

public interface IDapperContextProvider
{
    IDbConnection Connection { get; }
    IDbTransaction Transaction { get; }
}
