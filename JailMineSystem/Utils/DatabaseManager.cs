using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JailMineSystem.Utils
{
    /// <summary>
    /// 数据库管理器，负责处理数据库连接和基本操作
    /// </summary>
    public class DatabaseManager
    {
        private static DatabaseManager? _instance;
        private static readonly object _lock = new object();
        private SQLiteConnection? _connection;
        private int _currentPrisonId;
        private SQLiteTransaction? _currentTransaction;

        private DatabaseManager() { }

        /// <summary>
        /// 获取数据库管理器实例（单例模式）
        /// </summary>
        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new DatabaseManager();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// 当前连接的监狱ID
        /// </summary>
        public int CurrentPrisonId => _currentPrisonId;

        /// <summary>
        /// 初始化数据库连接
        /// </summary>
        /// <param name="prisonId">监狱ID</param>
        /// <returns>是否成功</returns>
        public bool InitializeDatabase(int prisonId)
        {
            try
            {
                CloseConnection();

                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(dbPath))
                {
                    Directory.CreateDirectory(dbPath);
                }

                string dbFile = Path.Combine(dbPath, "prison_1.db");
                bool isNewDb = !File.Exists(dbFile);

                string connectionString = $"Data Source={dbFile};Version=3;Cache=Shared;Pooling=True;Max Pool Size=100";
                _connection = new SQLiteConnection(connectionString);
                _connection.Open();
                _currentPrisonId = prisonId;

                if (isNewDb)
                {
                    CreateTables();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化数据库失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CloseConnection();
                return false;
            }
        }

        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        public void CloseConnection()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

        /// <summary>
        /// 创建数据库表
        /// </summary>
        private void CreateTables()
        {
            if (_connection == null) return;

            // 创建管理员表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS administrators (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    username TEXT NOT NULL,
                    password TEXT NOT NULL,
                    prison_id INTEGER NOT NULL,
                    is_super_admin INTEGER DEFAULT 0,
                    create_time DATETIME NOT NULL,
                    last_login_time DATETIME
                );");

            // 创建监狱表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS prisons (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL,
                    address TEXT NOT NULL,
                    capacity INTEGER NOT NULL,
                    create_time DATETIME NOT NULL,
                    update_time DATETIME
                );");

            // 创建犯人表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS prisoners (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    number TEXT NOT NULL,
                    name TEXT NOT NULL,
                    prison_id INTEGER NOT NULL,
                    score INTEGER NOT NULL DEFAULT 0,
                    create_time DATETIME NOT NULL,
                    update_time DATETIME
                );");

            // 创建民警表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS staffs (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    staff_number TEXT NOT NULL,
                    name TEXT NOT NULL,
                    prison_id INTEGER NOT NULL,
                    create_time DATETIME NOT NULL,
                    update_time DATETIME
                );");

            // 创建娱乐项目表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS entertainment_items (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL,
                    required_score INTEGER NOT NULL,
                    prison_id INTEGER NOT NULL,
                    create_time DATETIME NOT NULL,
                    update_time DATETIME
                );");

            // 创建积分变更日志表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS score_logs (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    prisoner_id INTEGER NOT NULL,
                    staff_id INTEGER NOT NULL,
                    before_score INTEGER NOT NULL,
                    after_score INTEGER NOT NULL,
                    change_score INTEGER NOT NULL,
                    reason TEXT NOT NULL,
                    operate_time DATETIME NOT NULL
                );");

            // 创建消费记录表
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS consume_logs (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    prisoner_id INTEGER NOT NULL,
                    entertainment_item_id INTEGER NOT NULL,
                    staff_id INTEGER NOT NULL,
                    consume_score INTEGER NOT NULL,
                    before_score INTEGER NOT NULL,
                    after_score INTEGER NOT NULL,
                    consume_time DATETIME NOT NULL
                );");

            // 初始化测试数据
            InitializeTestData();
        }

        /// <summary>
        /// 开始一个新的事务
        /// </summary>
        /// <returns>事务对象</returns>
        public SQLiteTransaction BeginTransaction()
        {
            if (_connection == null)
            {
                throw new InvalidOperationException("数据库连接未初始化");
            }
            _currentTransaction = _connection.BeginTransaction();
            return _currentTransaction;
        }

        /// <summary>
        /// 执行非查询SQL语句
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数</param>
        /// <returns>影响的行数</returns>
        public int ExecuteNonQuery(string sql, Dictionary<string, object>? parameters = null)
        {
            return ExecuteNonQuery(sql, parameters, null);
        }

        /// <summary>
        /// 执行非查询SQL语句（支持事务）
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数</param>
        /// <param name="transaction">事务对象</param>
        /// <returns>影响的行数</returns>
        public int ExecuteNonQuery(string sql, Dictionary<string, object>? parameters, SQLiteTransaction? transaction)
        {
            if (_connection == null) return 0;

            using var command = new SQLiteCommand(sql, _connection);
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }
            }
            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// 执行查询SQL语句，返回第一行第一列的值
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数</param>
        /// <returns>查询结果</returns>
        public object? ExecuteScalar(string sql, Dictionary<string, object>? parameters = null)
        {
            if (_connection == null) return null;

            using var command = new SQLiteCommand(sql, _connection);
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }
            }
            return command.ExecuteScalar();
        }

        /// <summary>
        /// 执行查询SQL语句，返回DataTable
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数</param>
        /// <returns>查询结果</returns>
        public DataTable? ExecuteQuery(string sql, Dictionary<string, object>? parameters = null)
        {
            return ExecuteQuery(sql, parameters, null);
        }

        /// <summary>
        /// 执行查询SQL语句，返回DataTable（支持事务）
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数</param>
        /// <param name="transaction">事务对象</param>
        /// <returns>查询结果</returns>
        public DataTable? ExecuteQuery(string sql, Dictionary<string, object>? parameters, SQLiteTransaction? transaction)
        {
            if (_connection == null) return null;

            using var command = new SQLiteCommand(sql, _connection);
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }
            }

            using var adapter = new SQLiteDataAdapter(command);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }



        /// <summary>
        /// 获取新的数据库连接实例
        /// </summary>
        /// <returns>数据库连接实例</returns>
        public SQLiteConnection? GetConnection()
        {
            if (_connection == null)
            {
                return null;
            }

            try
            {
                string connectionString = _connection.ConnectionString;
                var newConnection = new SQLiteConnection(connectionString);
                newConnection.Open();
                return newConnection;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 初始化测试数据
        /// </summary>
        private void InitializeTestData()
        {
            // 添加管理员数据
            ExecuteNonQuery(@"
                INSERT INTO administrators (username, password, prison_id, is_super_admin, create_time)
                VALUES 
                ('admin', 'admin', @prisonId, 1, datetime('now')),
                ('user', 'user', @prisonId, 0, datetime('now'));",
                new Dictionary<string, object> { { "@prisonId", _currentPrisonId } });

            // 添加工作人员数据
            ExecuteNonQuery(@"
                INSERT INTO staffs (staff_number, name, prison_id, create_time, update_time)
                VALUES 
                ('S001', '张警官', @prisonId, datetime('now'), datetime('now')),
                ('S002', '李警官', @prisonId, datetime('now'), datetime('now')),
                ('S003', '王警官', @prisonId, datetime('now'), datetime('now'));",
                new Dictionary<string, object> { { "@prisonId", _currentPrisonId } });

            // 添加犯人数据
            ExecuteNonQuery(@"
                INSERT INTO prisoners (number, name, prison_id, score, create_time, update_time)
                VALUES 
                ('P001', '张三', @prisonId, 100, datetime('now'), datetime('now')),
                ('P002', '李四', @prisonId, 50, datetime('now'), datetime('now')),
                ('P003', '王五', @prisonId, 75, datetime('now'), datetime('now'));",
                new Dictionary<string, object> { { "@prisonId", _currentPrisonId } });

            // 添加娱乐项目数据
            ExecuteNonQuery(@"
                INSERT INTO entertainment_items (name, required_score, prison_id, create_time, update_time)
                VALUES 
                ('看电视', 10, @prisonId, datetime('now'), datetime('now')),
                ('打篮球', 20, @prisonId, datetime('now'), datetime('now')),
                ('读书', 5, @prisonId, datetime('now'), datetime('now'));",
                new Dictionary<string, object> { { "@prisonId", _currentPrisonId } });

            // 添加积分变更记录
            ExecuteNonQuery(@"
                INSERT INTO score_logs (prisoner_id, staff_id, before_score, after_score, change_score, reason, operate_time)
                SELECT 
                    p.id,
                    s.id,
                    0,
                    p.score,
                    p.score,
                    '初始积分',
                    datetime('now')
                FROM prisoners p
                CROSS JOIN staffs s
                WHERE p.prison_id = @prisonId
                LIMIT 1;",
                new Dictionary<string, object> { { "@prisonId", _currentPrisonId } });
        }
    }
}
