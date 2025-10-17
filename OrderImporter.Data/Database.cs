using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IntegraBOImporter.Data
{
    public class Database:IDisposable
    {
        private string _ConnectionString;

        public string ConnectionString
        {
            get { return _ConnectionString; }
        }

        private Logger _log;
        public Logger Log
        {
            get { return _log; }
        }

        private SqlConnection _DbIntegra;

        private bool _isTransaction = false;
        public bool isTransaction
        {
            get { return _isTransaction; }
            set { _isTransaction = false; }
        }

        private SqlTransaction _Transaction;

        public SqlTransaction Transaction
        {
            get { return _Transaction; }
        }

        private bool _canCommitTransaction = false;

        private int _errorCount = 0;

        public Database(string ConnectionString, Logger log, bool transaction = false) 
        { 
            _ConnectionString = ConnectionString;
            _log = log;
            _isTransaction = transaction;
            if(_isTransaction)
            {
                BeginTransaction();
                //_log.Debug("data.database.sqlconnection.transaction.01");
                //_DbIntegra = new SqlConnection(_ConnectionString);
                //_DbIntegra.Open();
                //_Transaction = _DbIntegra.BeginTransaction();
            }
            
        }

        public Database(string ConnectionString, bool transaction = false)
        {
            _ConnectionString = ConnectionString;
            _isTransaction = transaction;
            if (_isTransaction)
            {
                BeginTransaction();
                //_log.Debug("data.database.sqlconnection.transaction.01");
                //_DbIntegra = new SqlConnection(_ConnectionString);
                //_DbIntegra.Open();
                //_Transaction = _DbIntegra.BeginTransaction();
            }

        }

        public void BeginTransaction()
        {
            _isTransaction = true;
            //_ConnectionString += string.Format(";Application Name={0}", "transaction");
            _DbIntegra = new SqlConnection(_ConnectionString);
            _DbIntegra.Open();
            _Transaction = _DbIntegra.BeginTransaction();
        }

        public object ExecuteScalar(string command)
        {
            object result = new object();
            SqlCommand cmd;
            try
            {
                if (_isTransaction)
                {
                    cmd = new SqlCommand(command, _DbIntegra, _Transaction);
                    using (cmd)
                    {
                        result = cmd.ExecuteScalar();
                    }
                }
                else
                {

                    cmd = new SqlCommand(command, _DbIntegra);
                    using (cmd)
                    {
                        result = cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorCount++;
            }

            return result;
        }
        public object ExecuteScalar(string command, List<SqlParameter> parameters)
        {
            object result = new object();
            SqlCommand cmd;
            try
            {
                if (_isTransaction)
                {
                    cmd = new SqlCommand(command, _DbIntegra, _Transaction);
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        result = cmd.ExecuteScalar();
                    }
                }
                else
                {
                    _DbIntegra = new SqlConnection(_ConnectionString);
                    _DbIntegra.Open();
                    cmd = new SqlCommand(command, _DbIntegra);
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        result = cmd.ExecuteScalar();
                    }
                }
                _canCommitTransaction = true;
            }
            catch (Exception ex)
            {
                //_log.Error("data.executescalar2.exception.01 " + command);
                _canCommitTransaction = false;
                _errorCount++;
            }

            return result;

        }

        public object ExecuteScalarStoredProcedure(string spname, List<SqlParameter> parameters)
        {
            object result = new object();
            SqlCommand cmd;
            try
            {
                if (_isTransaction)
                {
                    //_log.Debug("data.executescalar1.tran.01");
                    cmd = new SqlCommand(spname, _DbIntegra, _Transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        result = cmd.ExecuteScalar();
                    }
                }
                else
                {
                    //_log.Debug("data.executescalar1.01");
                    _DbIntegra = new SqlConnection(_ConnectionString);
                    _DbIntegra.Open();
                    cmd = new SqlCommand(spname, _DbIntegra);
                    cmd.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        result = cmd.ExecuteScalar();
                    }
                }
                _canCommitTransaction = true;
            }
            catch (Exception ex)
            {
                //_log.Error("data.executescalarstoredprocedure.exception.01 " + ex.Message);
                _canCommitTransaction = false;
                _errorCount++;
            }

            return result;
        }

        public SqlCommand ExecuteNonQuery(string command, List<SqlParameter> parameters)
        {
            SqlCommand cmd = null;
            try
            {
                if (_isTransaction)
                {
                    //_log.Debug("data.executenonquery.tran.01");
                    cmd = new SqlCommand(command, _DbIntegra, _Transaction);
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _canCommitTransaction = true;
                }
                else
                {
                    _DbIntegra = new SqlConnection(_ConnectionString);
                    _DbIntegra.Open();
                    //_log.Debug("data.executenonquery.01");
                    cmd = new SqlCommand(command, _DbIntegra);
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                //_log.Error("data.executenonquery.exception.01 " + ex.Message);
                _canCommitTransaction = false;
                _errorCount++;
            }

            return cmd;
        }

        public SqlCommand ExecuteNonQueryStoredProcedure(string spname, List<SqlParameter> parameters)
        {
            SqlCommand cmd = null;
            try
            {
                if (_isTransaction)
                {
                    //_log.Debug("data.executenonquerystoredprocedure.tran.01");
                    cmd = new SqlCommand(spname, _DbIntegra, _Transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _canCommitTransaction = true;
                }
                else
                {
                    _DbIntegra = new SqlConnection(_ConnectionString);
                    _DbIntegra.Open();
                    //_log.Debug("data.executenonquerystoredprocedure.01");
                    cmd = new SqlCommand(spname, _DbIntegra);
                    cmd.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmd.Parameters.Add(parameter);
                    }
                    using (cmd)
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                //_log.Error("data.executenonquerystoredprocedure.exception.01 " + spname + " " + ex.Message);
                _canCommitTransaction = false;
                _errorCount++;
            }

            return cmd;
        }

        public SqlDataReader ExecuteReader(string command, List<SqlParameter> parameters)
        {
            //_log.Debug("data.executereader2.01");
            SqlDataReader result = null;
            _DbIntegra = new SqlConnection(_ConnectionString);
            _DbIntegra.Open();
            SqlCommand cmd = new SqlCommand(command, _DbIntegra);

            foreach (SqlParameter parameter in parameters)
            {
                cmd.Parameters.Add(parameter);
            }

            try
            {
                using (cmd)
                {
                    result = cmd.ExecuteReader();
                }
            }
            catch (Exception ex)
            {
                //_log.Error("data.executereader2.exception.01 " + ex.Message);
            }

            return result;
        }

        //public SqlDataReader ExecuteReader(string command, List<SqlParameter> parameters)
        //{
        //    _log.Debug("data.executereader2.01");
        //    _DbIntegra = new SqlConnection(_ConnectionString);
        //    _DbIntegra.Open();
        //    SqlCommand cmd = new SqlCommand(command, _DbIntegra);

        //    foreach (SqlParameter parameter in parameters)
        //    {
        //        cmd.Parameters.Add(parameter);
        //    }
        //    SqlDataReader result = null;
        //    try
        //    {
        //        using (cmd)
        //        {
        //            result = cmd.ExecuteReader();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.Error("data.executereader2.exception.01 " + ex.Message);
        //    }
        //    finally
        //    {
        //        if (!_isTransaction)
        //        {
        //            //_DbIntegra.Dispose();
        //        }
        //    }

        //    return result;
        //}

        public bool Commit()
        {
            bool success = false;
            if (_canCommitTransaction && _errorCount == 0)
            {
                try
                {
                    //_log.Debug("data.commit.01");
                    _Transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    success = false;
                    //_log.Error("data.commit.exception.01 " + ex.Message);
                    _Transaction.Rollback();
                }
                finally
                {
                    _isTransaction = false;
                    _DbIntegra.Dispose();
                }
            }
            else
            {
                try
                {
                    //_log.Debug("data.commit.rollback.01");
                    success = false;
                    _Transaction.Rollback();
                }
                catch (Exception ex)
                {
                    //_log.Error("data.commit.rollback.exception.01 " + ex.Message);
                    success = false;
                    if (_Transaction != null)
                    {
                        _Transaction.Rollback();
                    }
                }
                finally
                {
                    _isTransaction = false;
                    //_DbIntegra.Close();
                    _DbIntegra.Dispose();
                    //_DbIntegra = null;
                }

            }

            return success;
        }

        public void ErrorOccured()
        {
            _errorCount++;
        }

        public void Dispose()
        {
            if (!_isTransaction)
            {
                _DbIntegra.Dispose();
            }
        }
    }
}
