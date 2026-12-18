using DAL.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Комит операции
    /// </summary>
    void Commit();
    /// <summary>
    /// Откат операции
    /// </summary>
    void RollBack();
}
