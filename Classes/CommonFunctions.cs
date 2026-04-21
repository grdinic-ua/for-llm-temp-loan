using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using TempLoan.Data;

namespace TempLoad.Classes
{
    public class CommonFunctions
    {
        public static void LoginLogic(string appConfigLocalVariableKeyName, string defaultValueForLocalUse, string appConfigRedirectUrlKeyName, string appName, bool setCookieToSession)
        {
            if (System.Configuration.ConfigurationManager.AppSettings[appConfigLocalVariableKeyName] == "Y")
            {
                FormsAuthentication.SetAuthCookie(defaultValueForLocalUse, false);
                if (setCookieToSession)
                {
                    SetSession(FormsAuthentication.FormsCookieName, defaultValueForLocalUse);
                }
                FormsAuthentication.RedirectFromLoginPage(FormsAuthentication.FormsCookieName, false);
            }
            else
            {
                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    HttpContext.Current.Response.Redirect(FormsAuthentication.DefaultUrl);
                }
                else
                {
                    EMSG.ApplicationBlocks.WebAuthResponse WAR = EMSG.ApplicationBlocks.WebAuthOperations.ValidateTicket(HttpContext.Current.Request, HttpContext.Current.Response, System.Configuration.ConfigurationManager.AppSettings[appConfigRedirectUrlKeyName], appName);
                    SetSession(FormsAuthentication.FormsCookieName, WAR.NetID);
                    FormsAuthentication.RedirectFromLoginPage(WAR.NetID, false);
                }
            }
        }
        public static string GetCookie(string VariableName)
        {
            VariableName = VariableName.ToLower().Trim();
            if (HttpContext.Current.Request.Cookies[VariableName] == null)
                return "";
            else
            {
                return HttpContext.Current.Request.Cookies[VariableName].Value;
            }
        }
        public static string GetCookie(string VariableName, string DefaultValue)
        {
            VariableName = VariableName.ToLower().Trim();
            if (HttpContext.Current.Request.Cookies[VariableName] == null)
                return DefaultValue;
            else
            {
                return HttpContext.Current.Request.Cookies[VariableName].Value;
            }
        }
        public static void SetCookie(string VariableName, string NewValue)
        {
            VariableName = VariableName.ToLower().Trim();
            HttpContext.Current.Response.Cookies[VariableName].Value = NewValue;
            HttpContext.Current.Response.Cookies[VariableName].Expires = DateTime.Now.AddMinutes(60);
        }
        public static string GetSession(string VariableName)
        {
            VariableName = VariableName.ToLower().Trim();
            if (HttpContext.Current.Session[VariableName] == null)
            {
                HttpContext.Current.Session.Add(VariableName, "");
                return "";
            }
            else
            {
                return HttpContext.Current.Session[VariableName].ToString();
            }
        }
        public static string GetSessionOrNull(string VariableName)
        {
            if (GetSession(VariableName).Length > 0)
            {
                return HttpContext.Current.Session[VariableName].ToString();
            }
            else
            {
                return null;
            }
        }
        public static string GetSession(string VariableName, string DefaultValue)
        {
            VariableName = VariableName.ToLower().Trim();
            if (HttpContext.Current.Session[VariableName] == null)
            {
                HttpContext.Current.Session.Add(VariableName, DefaultValue);
                return DefaultValue;
            }
            else
            {
                return HttpContext.Current.Session[VariableName].ToString();
            }
        }
        public static void SetSession(string VariableName, string NewValue)
        {
            VariableName = VariableName.ToLower().Trim();
            HttpContext.Current.Session.Add(VariableName, NewValue);
        }
        public static string GetRequestFormString(string VariableName)
        {
            VariableName = VariableName.ToLower().Trim();
            if (HttpContext.Current.Request.Form[VariableName] == null)
            {
                return "";
            }
            else
            {
                return HttpContext.Current.Request.Form[VariableName].ToString();
            }
        }
        public static string GetRequestQueryString(string VariableName)
        {
            if (HttpContext.Current.Request.QueryString[VariableName] == null)
            {
                return "";
            }
            else
            {
                return HttpContext.Current.Request.QueryString[VariableName].ToString();
            }
        }
        public static TempLoanUser GetTempLoanUser()
        {
            TempLoanDB db = new TempLoanDB();
            return db.spGetUserRights(HttpContext.Current.User.Identity.Name).ExecuteTypedList<TempLoanUser>().FirstOrDefault();
        }
        public static TempLoanUser GetTempLoanUser(string netid)
        {
            TempLoanDB db = new TempLoanDB();
            return db.spGetUserRights(netid).ExecuteTypedList<TempLoanUser>().FirstOrDefault();
        }
        public enum UserRoles
        {
            Admin = 0,
            Approver = 1,
            Bursar = 2,
            User = 3
        }
        public enum FormStatus
        {
            Approved = 1,
            Pending = 2,
            Accepted = 3,
            Denied = 4,
            Delete = 5
        }
    }
}


