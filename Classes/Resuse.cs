using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections.Specialized;
using TempLoad.Classes;

public class ReUse
{
    public static string startOfNameCharacter = "ʔ";
    public static string endOfNameCharacter = "ɶ";
    public static string endOfValueCharacter = "ʖ";
    public static string endOfValueArrayCharacter = "Ŏ";
    public static System.Collections.ArrayList GetEnrolledClasses()
    {
        List<string> ar = GetPersonValuesArrray("isMemberOf");
        System.Collections.ArrayList al = new System.Collections.ArrayList();

        foreach (string s in ar)
        {
            if (s.IndexOf("arizona.edu:courses:") > -1)
            {
                if (s.IndexOf(":learner") > -1)
                {
                    string resultString = s.Replace("arizona.edu:courses:", "").Replace(":learner", "");
                    al.Add(resultString);
                }
            }
        }
        return al;
    }
    public static bool IsThereMoreThanOneColon(string p)
    {
        int lengthOfOriginalString = p.Length;
        p = p.Replace(":", "");
        if ((lengthOfOriginalString - p.Length) > 1)
            return true;
        else
        {
            return false;
        }
    }
    public static void ParseClassToBookstoreFormat(ref string endString, ref string classString, string s, string classTerm)
    {
        classString = s;
        if (classString.IndexOf(classTerm) < 0)
        {
            return;
        }
        classString = classString.Replace(classTerm, "");
        classString = classString.Substring(0, 4) + " " + classString.Substring(4, 4) + " " + classString.Replace(classString.Substring(0, 4), "").Replace(classString.Substring(4, 4), "").Replace(":", "");
        classString = classString.Replace(":", "");
        endString = endString + classString + "::";
    }
    public static void ParseClassToBookstoreFormat(ref string endString, ref string classString, string s)
    {
        classString = s;
        classString = classString.Substring(0, 4) + " " + classString.Substring(4, 4) + " " + classString.Replace(classString.Substring(0, 4), "").Replace(classString.Substring(4, 4), "").Replace(":", "");
        classString = classString.Replace(":", "");
        endString = endString + classString + "::";
    }
    public static void SpitOutVariables()
    {
        int loop1, loop2;
        NameValueCollection coll;
        // Load ServerVariable collection into NameValueCollection object.
        coll = System.Web.HttpContext.Current.Request.ServerVariables;
        // Get names of all keys into a string array. 
        String[] arr1 = coll.AllKeys;
        for (loop1 = 0; loop1 < arr1.Length; loop1++)
        {
            System.Web.HttpContext.Current.Response.Write("Key: " + arr1[loop1] + "<br>");
            String[] arr2 = coll.GetValues(arr1[loop1]);
            for (loop2 = 0; loop2 < arr2.Length; loop2++)
            {
                System.Web.HttpContext.Current.Response.Write("Value " + loop2 + ": " + System.Web.HttpContext.Current.Server.HtmlEncode(arr2[loop2]) + "<br>");
            }
        }
    }
    public static System.Collections.ArrayList GetEnrolledClassesWithSectionsOnly()
    {
        List<string> ar = GetPersonValuesArrray("isMemberOf");
        System.Collections.ArrayList al = new System.Collections.ArrayList();
        foreach (string s in ar)
        {
            string resultString = "";
            if (s.IndexOf("arizona.edu:courses:") > -1)
            {
                if (s.IndexOf(":learner") > -1)
                {
                    resultString = s.Replace("arizona.edu:courses:", "").Replace(":learner", "");


                    if (IsThereMoreThanOneColon(resultString))
                    {
                        al.Add(resultString);
                    }
                }
            }
        }
        return al;
    }
    public static System.Collections.ArrayList GetEnrolledClassesWithSectionsOnlyForTerm(string term)
    {
        if (term.Length == 3)
            term = "2" + term;

        List<string> ar = GetPersonValuesArrray("isMemberOf");
        System.Collections.ArrayList al = new System.Collections.ArrayList();

        foreach (string s in ar)
        {
            string resultString = "";
            if (s.IndexOf("arizona.edu:courses:" + term) > -1)
            {
                if (s.IndexOf(":learner") > -1)
                {
                    resultString = s.Replace("arizona.edu:courses:" + term + ":1:", "").Replace(":learner", "");
                    //resultString = s.Replace(":1", "");


                    if (IsThereMoreThanOneColon(resultString))
                    {
                        int firstcolon = resultString.IndexOf(":", 0);
                        int secondcolon = resultString.IndexOf(":", firstcolon + 1);
                        if ((secondcolon - firstcolon) == 4)
                        {
                            string toReplace = resultString.Substring(firstcolon + 1, 3);
                            string replaceWith = toReplace + " ";
                            resultString = resultString.Replace(toReplace, replaceWith);
                        }
                        al.Add(resultString);
                    }
                }
            }
        }
        return al;
    }
    public static void SetPersonValuesToSessionString()
    {
        if (GetPersonValuesString().Length < 1)
        {
            CommonFunctions.SetSession("personvalues", GetValuesToSessionString());
        }
    }
    private static string GetValuesToSessionString()
    {
        EMSG.Eds.Person p = new EMSG.Eds.Person(System.Web.HttpContext.Current.User.Identity.Name, EMSG.Eds.PersonLookupType.NetId);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        foreach (EMSG.Eds.Attribute a in p.Attributes)
        {
            for (int i = 0; i < a.Values.Count; i++)
            {
                sb.Append(startOfNameCharacter);
                sb.Append(a.Name);
                sb.Append(endOfNameCharacter);
                sb.Append(a.Values[i].ToString());
                sb.Append(endOfValueCharacter);
            }
        }
        return sb.ToString();
    }
    public static string GetPersonValue(string p)
    {
        int start, start2, end;
        string endvalue = "";
        start = GetPersonValuesString().IndexOf(startOfNameCharacter + p + endOfNameCharacter);
        start2 = GetPersonValuesString().IndexOf(endOfNameCharacter, start);
        end = GetPersonValuesString().IndexOf(endOfValueCharacter, start2);
        if (end > start2)
            endvalue = CommonFunctions.GetSession("personvalues").Substring(start2 + 1, (end - start2 - 1));
        return endvalue;

    }
    public static string GetPersonValues(string p)
    {
        return GetPersonValues(p, 0);
    }
    public static string GetPersonValues(string p, int start)
    {
        int start2, end;
        string endvalue = "";
        start = GetPersonValuesString().IndexOf(startOfNameCharacter + p + endOfNameCharacter, start);
        if (start < 0)
            return "";
        start2 = GetPersonValuesString().IndexOf(endOfNameCharacter, start);
        end = GetPersonValuesString().IndexOf(endOfValueCharacter, start2);
        if (end > start2)
            endvalue = endvalue + CommonFunctions.GetSession("personvalues").Substring(start2 + 1, (end - start2 - 1)) + endOfValueArrayCharacter;
        endvalue = endvalue + GetPersonValues(p, end);
        return endvalue;
    }
    public static List<string> GetPersonValuesArrray(string p)
    {
        return GetPersonValuesArrray(p, 0);
    }
    public static List<string> GetPersonValuesArrray(string p, int start)
    {
        string resultstring = GetPersonValues(p, start);
        string[] arraystring = resultstring.Split(endOfValueArrayCharacter.ToCharArray()[0]);
        List<string> ar = arraystring.ToList<string>();
        return ar;
    }
    public static bool DoesValueExist(string p, int start)
    {
        if (GetPersonValuesString().IndexOf(p, start) > -1)
            return true;
        else
            return false;
    }
    public static string GetPersonValuesString()
    {
        return CommonFunctions.GetSession("personvalues");
    }
    public static bool IsValueFound(string nameOfAttribute, string valueOfAttribute)
    {
        bool isFound = false;
        int intStart = GetPersonValuesString().IndexOf("ʔ" + nameOfAttribute + "ɶ" + valueOfAttribute + "ʖ");
        if (intStart > -1)
            return true;
        return isFound;
    }
}


