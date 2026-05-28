using Oracle.ManagedDataAccess.Client;
using System.Data;

// ═══════════════════════════════════════════════════════════════════════════
//  ORACLE DATABASE HELPER  –  Parlour Management System
// ═══════════════════════════════════════════════════════════════════════════
//
//  Connection target: Oracle XE 21c  (localhost:1521/XE)
//  Schema user      : PARLOUR  /  Parlour123
//
//  To change credentials, update ConnectionString below.
// ═══════════════════════════════════════════════════════════════════════════

namespace ParlourManagementSystem.Data
{
    public static class OracleDbHelper
    {
        // ── Connection String ────────────────────────────────────────────────
        // Format: Data Source=//HOST:PORT/SERVICE;User Id=USER;Password=PASS;
        private static readonly string ConnectionString =
            "Data Source=//localhost:1521/XE;User Id=PARLOUR;Password=Parlour123;";

        // ════════════════════════════════════════════════════════════════════
        //  TestConnection  –  verify the DB is reachable on startup
        // ════════════════════════════════════════════════════════════════════
        public static bool TestConnection()
        {
            try
            {
                using var conn = new OracleConnection(ConnectionString);
                conn.Open();
                return conn.State == ConnectionState.Open;
            }
            catch { return false; }
        }

        // ════════════════════════════════════════════════════════════════════
        //  ExecuteQuery  –  run a SELECT; returns a filled DataTable
        // ════════════════════════════════════════════════════════════════════
        public static DataTable ExecuteQuery(string sql,
            params (string Name, object? Value)[] parameters)
        {
            using var conn = new OracleConnection(ConnectionString);
            conn.Open();
            using var cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            foreach (var (name, val) in parameters)
                cmd.Parameters.Add(name, val ?? DBNull.Value);
            using var da = new OracleDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // ════════════════════════════════════════════════════════════════════
        //  ExecuteNonQuery  –  run INSERT / UPDATE / DELETE; returns rows affected
        // ════════════════════════════════════════════════════════════════════
        public static int ExecuteNonQuery(string sql,
            params (string Name, object? Value)[] parameters)
        {
            using var conn = new OracleConnection(ConnectionString);
            conn.Open();
            using var cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            foreach (var (name, val) in parameters)
                cmd.Parameters.Add(name, val ?? DBNull.Value);
            return cmd.ExecuteNonQuery();
        }

        // ════════════════════════════════════════════════════════════════════
        //  ExecuteScalar  –  return a single value (e.g. COUNT, SUM)
        // ════════════════════════════════════════════════════════════════════
        public static object? ExecuteScalar(string sql,
            params (string Name, object? Value)[] parameters)
        {
            using var conn = new OracleConnection(ConnectionString);
            conn.Open();
            using var cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            foreach (var (name, val) in parameters)
                cmd.Parameters.Add(name, val ?? DBNull.Value);
            return cmd.ExecuteScalar();
        }

        // ════════════════════════════════════════════════════════════════════
        //  PRE-WRITTEN SQL QUERIES
        // ════════════════════════════════════════════════════════════════════
        public static class Queries
        {
            // ── Customers ───────────────────────────────────────────────────
            public const string GetAllCustomers =
                "SELECT CUSTOMER_ID, NAME, PHONE, GENDER FROM CUSTOMERS ORDER BY NAME";

            public const string InsertCustomer =
                "INSERT INTO CUSTOMERS (NAME, PHONE, GENDER) VALUES (:name, :phone, :gender)";

            public const string UpdateCustomer =
                "UPDATE CUSTOMERS SET NAME=:name, PHONE=:phone, GENDER=:gender " +
                "WHERE CUSTOMER_ID=:id";

            public const string DeleteCustomer =
                "DELETE FROM CUSTOMERS WHERE CUSTOMER_ID=:id";

            public const string CountCustomers =
                "SELECT COUNT(*) FROM CUSTOMERS";

            // ── Services ────────────────────────────────────────────────────
            public const string GetAllServices =
                "SELECT SERVICE_ID, SERVICE_NAME, PRICE FROM SERVICES ORDER BY SERVICE_NAME";

            public const string InsertService =
                "INSERT INTO SERVICES (SERVICE_NAME, PRICE) VALUES (:name, :price)";

            public const string UpdateService =
                "UPDATE SERVICES SET SERVICE_NAME=:name, PRICE=:price WHERE SERVICE_ID=:id";

            public const string DeleteService =
                "DELETE FROM SERVICES WHERE SERVICE_ID=:id";

            public const string CountServices =
                "SELECT COUNT(*) FROM SERVICES";

            // ── Appointments ────────────────────────────────────────────────
            public const string GetAllAppointments =
                "SELECT A.APPOINTMENT_ID, C.NAME AS CUSTOMER_NAME, " +
                "       S.SERVICE_NAME, A.APPT_DATE " +
                "FROM   APPOINTMENTS A " +
                "JOIN   CUSTOMERS C ON A.CUSTOMER_ID = C.CUSTOMER_ID " +
                "JOIN   SERVICES  S ON A.SERVICE_ID  = S.SERVICE_ID " +
                "ORDER  BY A.APPT_DATE DESC";

            public const string GetTodayAppointments =
                "SELECT C.NAME AS CUSTOMER_NAME, S.SERVICE_NAME, " +
                "       TO_CHAR(A.APPT_DATE,'DD-Mon-YYYY') AS APPT_DATE " +
                "FROM   APPOINTMENTS A " +
                "JOIN   CUSTOMERS C ON A.CUSTOMER_ID = C.CUSTOMER_ID " +
                "JOIN   SERVICES  S ON A.SERVICE_ID  = S.SERVICE_ID " +
                "WHERE  TRUNC(A.APPT_DATE) = TRUNC(SYSDATE)";

            public const string InsertAppointment =
                "INSERT INTO APPOINTMENTS (CUSTOMER_ID, SERVICE_ID, APPT_DATE) " +
                "VALUES (:custId, :svcId, :date)";

            public const string UpdateAppointment =
                "UPDATE APPOINTMENTS SET CUSTOMER_ID=:custId, SERVICE_ID=:svcId, " +
                "APPT_DATE=:date WHERE APPOINTMENT_ID=:id";

            public const string DeleteAppointment =
                "DELETE FROM APPOINTMENTS WHERE APPOINTMENT_ID=:id";

            public const string CountAppointments =
                "SELECT COUNT(*) FROM APPOINTMENTS";

            // ── Billing ─────────────────────────────────────────────────────
            public const string GetAllBills =
                "SELECT B.BILL_ID, C.NAME AS CUSTOMER_NAME, S.SERVICE_NAME, " +
                "       B.AMOUNT, TO_CHAR(B.BILL_DATE,'DD-Mon-YYYY') AS BILL_DATE " +
                "FROM   BILLING B " +
                "JOIN   CUSTOMERS C ON B.CUSTOMER_ID = C.CUSTOMER_ID " +
                "JOIN   SERVICES  S ON B.SERVICE_ID  = S.SERVICE_ID " +
                "ORDER  BY B.BILL_DATE DESC";

            public const string InsertBill =
                "INSERT INTO BILLING (CUSTOMER_ID, SERVICE_ID, AMOUNT, BILL_DATE) " +
                "VALUES (:custId, :svcId, :amount, :date)";

            public const string DeleteBill =
                "DELETE FROM BILLING WHERE BILL_ID=:id";

            public const string GetTotalRevenue =
                "SELECT NVL(SUM(AMOUNT), 0) FROM BILLING";

            // ── Login ───────────────────────────────────────────────────────
            public const string AuthenticateUser =
                "SELECT COUNT(*) FROM APP_USERS " +
                "WHERE USERNAME=:u AND PASSWORD=:p";

            // ── Lookup helpers for ComboBoxes ────────────────────────────────
            public const string GetCustomerNames =
                "SELECT CUSTOMER_ID, NAME FROM CUSTOMERS ORDER BY NAME";

            public const string GetServiceNames =
                "SELECT SERVICE_ID, SERVICE_NAME FROM SERVICES ORDER BY SERVICE_NAME";
        }
    }
}
