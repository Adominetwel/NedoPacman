using DAL.EntityFramework;
using DAL.Repository;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using DAL.Dapper;
namespace DAL.UnitOfWork;

public class BaseUnitOfWork : IUnitOfWork, IDapperContextProvider, IEfContextProvider
{
    private readonly string _connectionString;
    private IDbConnection _connection;
    private IDbTransaction _transaction;
    private ApplicationContext _context;
    private bool _disposed;
    public BaseUnitOfWork(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }
    IDbConnection IDapperContextProvider.Connection
    {
        get
        {
            EnsureTransactionStarted();
            return _connection;
        }
    }
    IDbTransaction IDapperContextProvider.Transaction
    {
        get
        {
            EnsureTransactionStarted();
            return _transaction;
        }
    }
    ApplicationContext IEfContextProvider.Context => _context ??= new ApplicationContext(_connectionString);
    private void EnsureTransactionStarted()
    {
        if (_connection == null)
        {
            _connection = new NpgsqlConnection(_connectionString);
            _connection.Open();
        }
        if (_transaction == null)
        {
            _transaction = _connection.BeginTransaction();
        }
    }

    public void Commit()
    {
        try
        {
            _context?.SaveChanges();
            _transaction?.Commit();
        }
        catch
        {
            RollBack();
            throw;
        }
        finally
        {
            ClearTransaction();
        }
    }
    private void ClearTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }
    public void Dispose()
    {
        if (_disposed) return;
        ClearTransaction();
        _connection?.Close();
        _connection?.Dispose();
        _context?.Dispose();
        _disposed = true;
    }

    public void RollBack()
    {
        try
        {
            _transaction?.Rollback();
        }
        finally
        {
            ClearTransaction();
        }
    }
}
