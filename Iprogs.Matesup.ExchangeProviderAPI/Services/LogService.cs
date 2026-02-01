using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.IO;
using System.Text;
using System.Configuration;

using Iprogs.Matesup.ExchangeProviderAPI.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public static class LogService
    {
        private static bool LocalLogsEnabled
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["LocalLogsEnabled"].ToString());
                }
                catch
                {

                }

                return false;
            }
        }

        private static bool DBLogsEnabled
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["DBLogsEnabled"].ToString());
                }
                catch
                {

                }

                return false;
            }
        }

        private static bool ExtendedErrorLogsEnabled
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["ExtendedErrorLogsEnabled"].ToString());
                }
                catch
                {

                }

                return false;
            }
        }

        public static void WriteLog(string Message, string Category)
        {
            try
            {
                if (LocalLogsEnabled)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);
                    sb.Append(DateTime.UtcNow.ToString("yyyy-MM-dd hh:mm:ss.tttt"));
                    sb.Append(Environment.NewLine);
                    sb.Append(Category);
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);
                    sb.Append(Message);
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);

                    File.AppendAllText(System.Web.Hosting.HostingEnvironment.MapPath("~/Logs.txt"), sb.ToString());
                }

                if (DBLogsEnabled)
                {
                    using (var _dbContext = new MatesupEntities())
                    {
                        _dbContext.Logs.Add(new Logs()
                        {
                            Message = Message,
                            Category = Category,
                            CreatedOn = DateTime.UtcNow
                        });
                        _dbContext.SaveChanges();
                    }
                }
            }
            catch
            {

            }
        }

        public static void WriteErrorLog(string ErrorMessage, string Category)
        {
            try
            {
                if (LocalLogsEnabled)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);
                    sb.Append(DateTime.UtcNow.ToString("yyyy-MM-dd hh:mm:ss.tttt"));
                    sb.Append(Environment.NewLine);
                    sb.Append(Category);
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);
                    sb.Append(ErrorMessage);
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);

                    File.AppendAllText(System.Web.Hosting.HostingEnvironment.MapPath("~/ErrorLogs.txt"), sb.ToString());
                }

                if (DBLogsEnabled)
                {
                    using (var _dbContext = new MatesupEntities())
                    {
                        _dbContext.ErrorLogs.Add(new ErrorLogs()
                        {
                            ErrorMessage = ErrorMessage,
                            Category = Category,
                            StackTrace = null,
                            CreatedOn = DateTime.UtcNow
                        });
                        _dbContext.SaveChanges();
                    }
                }
            }
            catch
            {

            }
        }

        public static void WriteErrorLog(string Category, Exception error)
        {
            try
            {
                if (LocalLogsEnabled)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);
                    sb.Append(DateTime.UtcNow.ToString("yyyy-MM-dd hh:mm:ss.tttt"));
                    sb.Append(Environment.NewLine);
                    sb.Append(Category);
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    sb.Append(Environment.NewLine);
                    sb.Append(error.Message);
                    if (ExtendedErrorLogsEnabled && error.InnerException != null)
                    {
                        sb.Append(Environment.NewLine);
                        sb.Append(error.InnerException.Message);

                        if (error.InnerException.InnerException != null)
                        {
                            sb.Append(Environment.NewLine);
                            sb.Append(error.InnerException.InnerException.Message);
                        }
                    }
                    sb.Append(Environment.NewLine);
                    sb.Append("---------------------");
                    if (ExtendedErrorLogsEnabled)
                    {
                        sb.Append(Environment.NewLine);
                        sb.Append(error.StackTrace);
                        if (error.InnerException != null)
                        {
                            sb.Append(Environment.NewLine);
                            sb.Append(error.InnerException.StackTrace);

                            if (error.InnerException.InnerException != null)
                            {
                                sb.Append(Environment.NewLine);
                                sb.Append(error.InnerException.InnerException.StackTrace);
                            }
                        }
                    }
                    sb.Append(Environment.NewLine);

                    File.AppendAllText(System.Web.Hosting.HostingEnvironment.MapPath("~/ErrorLogs.txt"), sb.ToString());
                }

                if (DBLogsEnabled)
                {
                    using (var _dbContext = new MatesupEntities())
                    {
                        var errorMessage = error.Message;
                        string stackTrace = null;

                        if (ExtendedErrorLogsEnabled)
                        {
                            stackTrace = error.StackTrace;
                            if (error.InnerException != null)
                            {
                                errorMessage += "||||" + error.InnerException.Message;
                                stackTrace += "|||||" + error.InnerException.StackTrace;

                                if (error.InnerException.InnerException != null)
                                {
                                    errorMessage += "||||" + error.InnerException.InnerException.Message;
                                    stackTrace += "|||||" + error.InnerException.InnerException.StackTrace;
                                }
                            }
                        }

                        _dbContext.ErrorLogs.Add(new ErrorLogs()
                        {
                            ErrorMessage = errorMessage,
                            Category = Category,
                            StackTrace = stackTrace,
                            CreatedOn = DateTime.UtcNow
                        });
                        _dbContext.SaveChanges();
                    }
                }
            }
            catch
            {

            }
        }
    }
}