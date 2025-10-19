using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;

namespace Project.Core.Data
{
    public class DbContext : IDisposable
    {
        private static DbContext _instance;

        private readonly DbProviderFactory _dbFactory;
        private readonly string _connectionString;
        public readonly DbConnection _connection;
        private DbDataAdapter _adapter;
        private DbCommand _command;
        private DbParameter _parameter;
        private int _commandTimeOut;

        public int CommandTimeOut
        {
            set { _commandTimeOut = value; }
        }

        public DbContext(string connectionString, string providerName)
        {
            _dbFactory = DbProviderFactories.GetFactory(providerName);
            _connectionString = connectionString;
            _connection = _dbFactory.CreateConnection();
            if (_connection != null) _connection.ConnectionString = _connectionString;
        }

        public DbContext GetInstance(string connectionString, string providerName = "System.Data.SqlClient")
        {
            //if (_instance == null)
            //{
            //    _instance = new DbContext(connectionString, providerName);
            //}
            //return _instance;
            //return _instance ?? (_instance = new DbContext(connectionString, providerName));

            return _instance = new DbContext(connectionString, providerName);
        }

        public void Open()
        {

            if (_connection.State == ConnectionState.Broken || _connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public void Close()
        {
            if (_connection.State == ConnectionState.Broken || _connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
        }

        public DataTable GetDataTable(string sqlQuery)
        {
            var dataTable = new DataTable();

            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.CommandText = sqlQuery;
                _command.CommandTimeout = _commandTimeOut;
                _command.Connection = _connection;
                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }

            if (_adapter != null) _adapter.Fill(dataTable);

            return dataTable;
        }

        public DataTable GetDataTable(string sqlQuery, Parameter inputParameter)
        {
            var dataTable = new DataTable();

            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.CommandText = sqlQuery;

                _parameter = _dbFactory.CreateParameter();
                if (_parameter != null)
                {
                    _parameter.DbType = inputParameter.Type;
                    _parameter.Value = inputParameter.Value;
                    _parameter.ParameterName = inputParameter.Name;
                    _command.Parameters.Add(_parameter);
                }

                _command.CommandTimeout = _commandTimeOut;
                _command.Connection = _connection;
                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }


            if (_adapter != null) _adapter.Fill(dataTable);

            return dataTable;
        }

        public DataTable GetDataTable(string sqlQuery, List<Parameter> inputParameters)
        {
            var dataTable = new DataTable();

            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.CommandText = sqlQuery;

                foreach (var t in inputParameters)
                {
                    _parameter = _dbFactory.CreateParameter();
                    if (_parameter != null)
                    {
                        _parameter.DbType = t.Type;
                        _parameter.Value = t.Value;
                        _parameter.ParameterName = t.Name;
                        _command.Parameters.Add(_parameter);
                    }
                }

                _command.CommandTimeout = _commandTimeOut;
                _command.Connection = _connection;
                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }


            if (_adapter != null) _adapter.Fill(dataTable);

            return dataTable;
        }

        public DataTable GetData(string procedureName, List<Parameter> inputParameters)
        {
            var dataTable = new DataTable();
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.StoredProcedure;
                _command.CommandText = procedureName;
                _command.Connection = _connection;
                _command.CommandTimeout = _commandTimeOut;

                foreach (var t in inputParameters)
                {
                    _parameter = _dbFactory.CreateParameter();
                    if (_parameter != null)
                    {
                        _parameter.DbType = t.Type;
                        _parameter.Value = t.Value;
                        _parameter.ParameterName = t.Name;
                        _command.Parameters.Add(_parameter);
                    }
                }

                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }
            if (_adapter != null) _adapter.Fill(dataTable);

            return dataTable;
        }

        public DataSet GetDataDataSet(string storedProcedure)
        {
            var sqlConnectionStringBuilder = new SqlConnectionStringBuilder(_connectionString);

            var inputParameter = new Parameter();
            inputParameter.Name = "@dbname";
            inputParameter.Type = DbType.String;
            inputParameter.Value = sqlConnectionStringBuilder.InitialCatalog;


            var dataSet = new DataSet();

            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.StoredProcedure;
                _command.CommandText = storedProcedure;

                _parameter = _dbFactory.CreateParameter();
                if (_parameter != null)
                {
                    _parameter.DbType = inputParameter.Type;
                    _parameter.Value = inputParameter.Value;
                    _parameter.ParameterName = inputParameter.Name;
                    _command.Parameters.Add(_parameter);
                }

                _command.CommandTimeout = _commandTimeOut;
                _command.Connection = _connection;
                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }


            if (_adapter != null) _adapter.Fill(dataSet);

            return dataSet;
        }

        public DataSet GetDataSet(string sqlQuery, List<Parameter> inputParameters)
        {
            var dataSet = new DataSet();

            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.CommandText = sqlQuery;

                foreach (var t in inputParameters)
                {
                    _parameter = _dbFactory.CreateParameter();
                    if (_parameter != null)
                    {
                        _parameter.DbType = t.Type;
                        _parameter.Value = t.Value;
                        _parameter.ParameterName = t.Name;
                        _command.Parameters.Add(_parameter);
                    }
                }

                _command.CommandTimeout = _commandTimeOut;
                _command.Connection = _connection;
                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }


            if (_adapter != null) _adapter.Fill(dataSet);

            return dataSet;
        }

        public DataTable GetData(string procedureName)
        {
            var dataTable = new DataTable();
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.StoredProcedure;
                _command.CommandText = procedureName;
                _command.Connection = _connection;
                _command.CommandTimeout = _commandTimeOut;

                _adapter = _dbFactory.CreateDataAdapter();
                if (_adapter != null) _adapter.SelectCommand = _command;
            }
            if (_adapter != null) _adapter.Fill(dataTable);

            return dataTable;
        }

        /// <summary>
        /// Execute Store Procedure Including Only Input Paremeters
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="inputParameters"></param>
        /// <returns></returns>
        public int ExecuteStoreProcedure(string procedureName, List<Parameter> inputParameters)
        {
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.StoredProcedure;
                _command.CommandText = procedureName;
                _command.Connection = _connection;
                _command.CommandTimeout = _commandTimeOut;

                foreach (var t in inputParameters)
                {
                    _parameter = _dbFactory.CreateParameter();
                    if (_parameter != null)
                    {
                        _parameter.DbType = t.Type;
                        _parameter.Value = t.Value;
                        _parameter.ParameterName = t.Name;
                        _parameter.Direction = ParameterDirection.Input;
                        _command.Parameters.Add(_parameter);
                    }
                }

                var affectedRows = _command.ExecuteNonQuery();

                return affectedRows;
            }
            return 0;
        }

        /// <summary>
        /// Execute store procedure including DataTable as parameter.
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="UdTName"></param>
        /// <param name="_dataTable"></param>
        /// <returns></returns>
        public int ExecuteStoreProcedureWithUDT(string procedureName, string UdTName, DataTable _dataTable)
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }

            SqlCommand cmdProc = new SqlCommand(procedureName,conn);

                cmdProc.CommandType = CommandType.StoredProcedure;

                cmdProc.Parameters.AddWithValue(UdTName, _dataTable);
                cmdProc.ExecuteNonQuery();
                conn.Close();
            return 1;
        }

        public DataTable GetDataWithUDT(string procedureName,string UdTName,DataTable _dataTable)
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }

            SqlCommand cmdProc = new SqlCommand(procedureName, conn);

            cmdProc.CommandType = CommandType.StoredProcedure;

            cmdProc.Parameters.AddWithValue(UdTName, _dataTable);
            SqlDataAdapter da = new SqlDataAdapter(cmdProc);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();


            //var dataTable = new DataTable();
            //_command = new OdbcCommand();
            //_command = _dbFactory.CreateCommand();
            //if (_command != null)
            //{
            //    _command.CommandType = CommandType.StoredProcedure;
            //    _command.CommandText = procedureName;
            //    _command.Connection = _connection;
            //    _command.CommandTimeout = _commandTimeOut;

            //    _adapter = _dbFactory.CreateDataAdapter();
            //    if (_adapter != null) _adapter.SelectCommand = _command;
            //}
            //if (_adapter != null) _adapter.Fill(dataTable);

            return dt;
        }
        /// <summary>
        /// Execute Store Procedure Including Both Input & Output Paremeters
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="inputParameters"></param>
        /// <param name="outputParameters"></param>
        /// <returns></returns>
        public int ExecuteStoreProcedure(string procedureName, List<Parameter> inputParameters, ref List<Parameter> outputParameters)
        {
            var affectedRows = 0;
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.StoredProcedure;
                _command.CommandText = procedureName;
                _command.Connection = _connection;
                _command.CommandTimeout = _commandTimeOut;

                foreach (var t in inputParameters)
                {
                    _parameter = _dbFactory.CreateParameter();
                    if (_parameter != null)
                    {
                        _parameter.DbType = t.Type;
                        _parameter.Value = t.Value;
                        _parameter.ParameterName = t.Name;
                        _parameter.Direction = ParameterDirection.Input;
                        _command.Parameters.Add(_parameter);
                    }
                }

                foreach (var t in outputParameters)
                {
                    if (t.Type == DbType.String)
                    {
                        _parameter = _dbFactory.CreateParameter();
                        if (_parameter != null)
                        {
                            _parameter.DbType = t.Type;
                            _parameter.Value = t.Value;
                            _parameter.ParameterName = t.Name;
                            _parameter.Direction = ParameterDirection.Output;
                            _parameter.Size = 500;
                            _command.Parameters.Add(_parameter);
                        }
                    }
                    else
                    {
                        _parameter = _dbFactory.CreateParameter();
                        if (_parameter != null)
                        {
                            _parameter.DbType = t.Type;
                            _parameter.Value = t.Value;
                            _parameter.ParameterName = t.Name;
                            _parameter.Direction = ParameterDirection.Output;
                            _command.Parameters.Add(_parameter);
                        }
                    }
                }

                affectedRows = _command.ExecuteNonQuery();

                foreach (var v in outputParameters)
                {
                    v.Value = _command.Parameters[v.Name].Value;
                }


            }
            return affectedRows;
        }

        #region Execute Query

        public DateTime DateExecuteScalar(string sqlQuery)
        {
            DateTime dtmReturn;

            using (var sqlCon = new SqlConnection(_connectionString))
            {
                sqlCon.Open();
                using (var scm = new SqlCommand(sqlQuery, sqlCon))
                {
                    dtmReturn = Convert.ToDateTime(scm.ExecuteScalar());
                }
                sqlCon.Close();
            }

            return dtmReturn;
        }

        public DateTime DatabaseBackupExecuteScalar(string sqlQuery)
        {
            var sqlConnectionStringBuilder = new SqlConnectionStringBuilder(_connectionString);

            DateTime dtmReturn;

            using (var sqlCon = new SqlConnection(_connectionString))
            {
                sqlCon.Open();
                using (var scm = new SqlCommand(sqlQuery + sqlConnectionStringBuilder.InitialCatalog, sqlCon))
                {
                    dtmReturn = Convert.ToDateTime(scm.ExecuteScalar());
                }
                sqlCon.Close();
            }

            return dtmReturn;
        }

        public int ExecuteQuery(string sqlQuery)
        {
            var affectedRows = 0;
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.CommandText = sqlQuery;
                _command.Connection = _connection;
                _command.CommandTimeout = _commandTimeOut;

                affectedRows = _command.ExecuteNonQuery();


            }
            return affectedRows;
        }

        public int ExecuteQuery(string sqlQuery, List<Parameter> inputParameters)
        {
            var affectedRows = 0;
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.Connection = _connection;
                _command.CommandText = sqlQuery;
                _command.CommandTimeout = _commandTimeOut;

                foreach (Parameter t in inputParameters)
                {
                    _parameter = _dbFactory.CreateParameter();
                    if (_parameter != null)
                    {
                        _parameter.DbType = t.Type;
                        _parameter.Value = t.Value;
                        _parameter.ParameterName = t.Name;
                        _command.Parameters.Add(_parameter);
                    }
                }

                affectedRows = _command.ExecuteNonQuery();
            }
            return affectedRows;
        }

        public int ExecuteQuery(string sqlQuery, Parameter inputParameter)
        {
            var affectedRows = 0;
            _command = new OdbcCommand();
            _command = _dbFactory.CreateCommand();
            if (_command != null)
            {
                _command.CommandType = CommandType.Text;
                _command.Connection = _connection;
                _command.CommandText = sqlQuery;
                _command.CommandTimeout = _commandTimeOut;

                _parameter = _dbFactory.CreateParameter();
                if (_parameter != null)
                {
                    _parameter.DbType = inputParameter.Type;
                    _parameter.Value = inputParameter.Value;
                    _parameter.ParameterName = inputParameter.Name;
                    _command.Parameters.Add(_parameter);
                }

                affectedRows = _command.ExecuteNonQuery();


            }
            return affectedRows;
        }

        #endregion


        #region Get Single String

        public string GetSingleString(string sqlQuery)
        {
            DataTable dataTable = GetDataTable(sqlQuery);
            return dataTable.Rows.Count > 0 ? Convert.ToString(dataTable.Rows[0][0]) : null;
        }

        public string GetSingleString(string sqlQuery, Parameter inputParameter)
        {
            DataTable dataTable = GetDataTable(sqlQuery,inputParameter);
            return dataTable.Rows.Count > 0 ? Convert.ToString(dataTable.Rows[0][0]) : null;
        }

        public string GetSingleString(string sqlQuery, List<Parameter> inputParameters)
        {
            DataTable dataTable = GetDataTable(sqlQuery,inputParameters);
            return dataTable.Rows.Count > 0 ? Convert.ToString(dataTable.Rows[0][0]) : null;
        }

        #endregion

        #region Get Single Decimal

        public decimal GetDecimalString(string sqlQuery)
        {
            DataTable dataTable = GetDataTable(sqlQuery);
            return dataTable.Rows.Count > 0 ? Convert.ToDecimal(dataTable.Rows[0][0]) : 0;
        }

        public decimal GetDecimalString(string sqlQuery, Parameter inputParameter)
        {
            DataTable dataTable = GetDataTable(sqlQuery, inputParameter);
            return dataTable.Rows.Count > 0 ? Convert.ToDecimal(dataTable.Rows[0][0]) : 0;
        }

        public decimal GetDecimalString(string sqlQuery, List<Parameter> inputParameters)
        {
            DataTable dataTable = GetDataTable(sqlQuery, inputParameters);
            return dataTable.Rows.Count > 0 ? Convert.ToDecimal(dataTable.Rows[0][0]) : 0;
        }

        #endregion


        private bool _disposed;
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _connection.Dispose();
                    _command.Dispose();
                    _adapter.Dispose();
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}