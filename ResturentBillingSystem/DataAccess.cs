using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFADBG
{
    public class DataAccess
    {
        private SqlConnection sqlcon;
        public SqlConnection Sqlcon
        {
            get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;
        public SqlCommand Sqlcom
        {
            get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sda;
        public SqlDataAdapter Sda
        {
            get { return this.sda; }
            set { this.sda = value; }
        }

        private DataSet ds;
        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }

        //internal DataTable dt;

        public DataAccess()
        {
            try
            {
                string conn = ConfigurationManager.ConnectionStrings["RestaurantDBConnectionString"]?.ConnectionString;
                if (string.IsNullOrEmpty(conn))
                {
                    // fallback to a sensible default (Windows Auth on local SQLEXPRESS)
                    conn = @"Data Source=.\SQLEXPRESS;Initial Catalog=Resturent;Integrated Security=True";
                }
                this.Sqlcon = new SqlConnection(conn);
                // do not eagerly open; open when needed to avoid startup failures
            }
            catch (Exception ex)
            {
                // ensure caller sees meaningful error but do not crash VS designer
                System.Diagnostics.Trace.TraceError("DataAccess ctor error: " + ex.Message);
                this.Sqlcon = null;
            }
        }

        private void QueryText(string query)
        {
            this.Sqlcom = new SqlCommand(query, this.Sqlcon);
        }

        public DataSet ExecuteQuery(string sql)
        {
            try
            {
                if (this.Sqlcon == null)
                    throw new InvalidOperationException("Database connection is not initialized.");

                if (this.Sqlcon.State != ConnectionState.Open)
                    this.Sqlcon.Open();

                this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
                this.Sda = new SqlDataAdapter(this.Sqlcom);
                this.Ds = new DataSet();
                this.Sda.Fill(this.Ds);
                return Ds;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ExecuteQuery error: " + ex.Message);
                return new DataSet();
            }
            finally
            {
                try { if (this.Sqlcon != null && this.Sqlcon.State == ConnectionState.Open) this.Sqlcon.Close(); } catch { }
            }
        }

        public DataTable ExecuteQueryTable(string sql)
        {
            try
            {
                var ds = this.ExecuteQuery(sql);
                if (ds != null && ds.Tables.Count > 0) return ds.Tables[0];
                return new DataTable();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ExecuteQueryTable error: " + ex.Message);
                return new DataTable();
            }
        }

        public int ExecuteDMLQuery(string sql)
        {
            try
            {
                if (this.Sqlcon == null)
                    throw new InvalidOperationException("Database connection is not initialized.");

                if (this.Sqlcon.State != ConnectionState.Open)
                    this.Sqlcon.Open();

                this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
                int u = this.Sqlcom.ExecuteNonQuery();
                return u;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ExecuteDMLQuery error: " + ex.Message);
                return -1;
            }
            finally
            {
                try { if (this.Sqlcon != null && this.Sqlcon.State == ConnectionState.Open) this.Sqlcon.Close(); } catch { }
            }
        }

        // Parameterized DML helper
        public int ExecuteDMLQuery(string sql, System.Collections.Generic.Dictionary<string, object> parameters)
        {
            using (var cmd = new SqlCommand(sql, this.Sqlcon))
            {
                if (parameters != null)
                {
                    foreach (var kv in parameters)
                    {
                        cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
                    }
                }

                return cmd.ExecuteNonQuery();
            }
        }
    }

}
