using DAL.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    void Commit();
    void RollBack();
}
