using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GuiThinAppBuilder
{
    class clsCfgINI
    {
            /// <summary>
            /// Example of using the OrderedDictionary
            /// http://msdn.microsoft.com/en-us/library/system.collections.specialized.ordereddictionary(v=VS.90).aspx
            /// </summary>
            public static OrderedDictionary Sections = new OrderedDictionary();
            public static string CommentChar = ";";

            public static void IniFile(string FileName, bool CreateIfNotExist = true)
            {
                //ReadFile(FileName, CreateIfNotExist)
                // verify that the file exists
                if (!File.Exists(FileName))
                {
                    //if it does not exist, check to see if we should create it
                    if (CreateIfNotExist)
                    {
                        try
                        {
                            FileStream FS = System.IO.File.Create(FileName);
                            //Create INI file
                            FS.Close();
                        }
                        catch (Exception ex)
                        {
                            throw (ex);
                        }
                    }
                }

                Sections.Clear();
                // Clear Hashtable

                try
                {
                    StreamReader SR = new StreamReader(FileName);
                    string CurrentSection = "HeaderComments";
                    string SectionContent = string.Empty;
                    string ThisLine = SR.ReadLine();

                    do
                    {
                        ThisLine = ThisLine.Replace("#25drive_C#25", "%drive_C%");
                        if (ThisLine.StartsWith("[") & ThisLine.EndsWith("]") & !ThisLine.StartsWith(";"))
                        {
                            AddSection(CurrentSection, SectionContent);
                            SectionContent = null;
                            CurrentSection = RemoveBrackets(ThisLine);
                        }
                        else if (string.IsNullOrEmpty(ThisLine))
                        {
                            if (string.IsNullOrEmpty(SectionContent))
                                SectionContent = Environment.NewLine;
                            else
                                SectionContent = SectionContent + Environment.NewLine;
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(SectionContent))
                                SectionContent = ThisLine + Environment.NewLine;
                            else
                                SectionContent = SectionContent + ThisLine + Environment.NewLine;
                        }
                        ThisLine = SR.ReadLine();
                    } while (!(ThisLine == null));

                    AddSection(CurrentSection, SectionContent);

                    SR.Close();
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }

            public static bool AddSection(string SectionName, string KeyValue, string SectionPlacement = "")
            {
                if (!Sections.Contains(SectionName))
                {
                    if (string.IsNullOrEmpty(SectionPlacement))
                    {
                        Sections.Add(SectionName, KeyValue);
                    }
                    else
                    {
                        ICollection keyCollection = Sections.Keys;
                        Sections.Insert(GetKeyIndex(SectionPlacement, keyCollection, Sections.Count) + 1, SectionName, KeyValue + "\r\n\r\n");
                    }
                }
                else
                {
                    return false;
                }
                return true;
            }

            public static void SetKey(string SectionName, string KeyName, string KeyValue, bool CommentKey = false)
            {
                //Create Section, if does not exist
                if (!Sections.Contains(SectionName))
                    Sections.Add(SectionName, "");
                if (KeyName.Contains(@"\"))
                    KeyName = KeyName.Replace(@"\", "\\");
                //KeyValue = KeyValue.Replace("#25drive_c#25", "%drive_c%");
                if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + KeyName + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                {
                    if (CommentKey)
                    {
                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else
                    {
                        //                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*", KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                }
                else
                {
                    if (CommentKey)
                    {
                        Sections[SectionName] = Sections[SectionName].ToString() + ";" + KeyName + "=" + KeyValue + "\r\n";
                    }
                    else
                    {
                        Sections[SectionName] = Sections[SectionName].ToString() + KeyName + "=" + KeyValue + "\r\n";
                    }
                }
            }

            public static void SetKey(string SectionName, string KeyName, string KeyValue, string AfterKey, bool CommentKey = false)
            {
                if (KeyName.Contains(@"\"))
                    KeyName = KeyName.Replace(@"\", @"\\");
                //KeyValue = KeyValue.Replace("#25drive_c#25", "%drive_c%");
                if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + KeyName + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                {
                    if (CommentKey)
                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    else
                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                }
                else if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + AfterKey + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                {
                    if (CommentKey)
                        if (KeyValue == "")
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + "\r\n;" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + "\r\n;" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    else
                        if (KeyValue == "")
                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    else
                        Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                }
                else
                    Sections[SectionName] = Sections[SectionName].ToString() + KeyName + "=" + KeyValue + "\r\n";
            }

            public static void SetKey(string SectionName, string KeyName, string KeyValue, string AfterKey, string AfterComment, bool CommentKey = false)
            {
                if (KeyName.Contains(@"\"))
                    KeyName = KeyName.Replace(@"\", @"\\");
                //KeyValue = KeyValue.Replace("#25drive_c#25", "%drive_c%");
                if (AfterKey != "" && AfterComment == "")
                {
                    if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + KeyName + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                    {
                        if (CommentKey)
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + AfterKey + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                    {
                        if (CommentKey)
                            if (KeyValue == "")
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + ";" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                            else
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            if (KeyValue == "")
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + AfterComment + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                    {
                        if (CommentKey)
                            if (KeyValue == "")
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + ";" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                            else
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            if (KeyValue == "")
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else
                        Sections[SectionName] = Sections[SectionName].ToString() + KeyName + "=" + KeyValue + "\r\n";
                }
                else if (AfterKey == "" && AfterComment != "")
                {
                    if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + KeyName + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                    {
                        if (CommentKey)
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), ";?" + KeyName + "=.*\r\n", KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + AfterComment + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                    {
                        if (CommentKey)
                            if (KeyValue == "")
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(\r\n;?" + AfterComment + "=.*\r\n)", "$1" + ";" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                            else
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(\r\n;?" + AfterComment + "=.*\r\n)", "$1" + ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            if (KeyValue == "")
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(\r\n;?" + AfterComment + "=.*\r\n)", "$1" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(\r\n;?" + AfterComment + "=.*\r\n)", "$1" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + AfterComment + "*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                    {
                        if (CommentKey)
                            if (KeyValue == "")
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterComment + "=.*\r\n)", "$1" + ";" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                            else
                                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterComment + "*\r\n)", "$1" + ";" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            if (KeyValue == "")
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        else
                            Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "(;?" + AfterKey + "=.*\r\n)", "$1" + KeyName + "=" + KeyValue + "\r\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    }
                    else
                        Sections[SectionName] = Sections[SectionName].ToString() + KeyName + "=" + KeyValue + "\r\n";
                }
            }

            public static Array GetSections()
            {
                ArrayList SectionList = new ArrayList();
                foreach (var key in Sections.Keys)
                {
                    SectionList.Add(key);
                    //Debug.Print(key.ToString)
                }
                return SectionList.ToArray();
            }

            public static Hashtable GetKeys(string SectionName)
            {
                MatchCollection regxValue = default(MatchCollection);
                string[] Key;
                Hashtable Keys = new Hashtable();

                regxValue = Regex.Matches(Sections[SectionName].ToString(), "^\\w.*=.*", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                for (int i = 0; i <= regxValue.Count - 1; i++)
                {
                    Key = regxValue[i].Value.Trim().Split('=');
                    if (!Keys.ContainsKey(Key[0]))
                        Keys.Add(Key[0], Key[1]);
                    //            Keys.Add(Key(0), Key(1))
                }

                return Keys;
            }

            public static string GetKey(string SectionName, string Key)
            {
                string msgReturn = string.Empty;
                string Value = "";
                try
                {
                    Value = Regex.Match(Sections[SectionName].ToString(), "^.*" + Key + "=.*", RegexOptions.Multiline | RegexOptions.IgnoreCase).Value.ToString().Trim();
                }
                catch (Exception ex)
                {
                    msgReturn = SectionName + "--" + Key + Environment.NewLine + ex;
                }
                if (Value.IndexOf("=") != -1)
                {
                    msgReturn = Value.Substring(Value.IndexOf("=") + 1);
                }
                return msgReturn;
            }
            public static string GetKeyName(string SectionName, string Key)
            {
                string msgReturn = string.Empty;
                string Value = "";
                try
                {
                    Value = Regex.Match(Sections[SectionName].ToString(), "^.*" + Key + "=.*", RegexOptions.Multiline | RegexOptions.IgnoreCase).Value.ToString().Trim();
                }
                catch (Exception ex)
                {
                    msgReturn = SectionName + "--" + Key + Environment.NewLine + ex;
                }
                if (Value.IndexOf("=") != -1)
                {
                    msgReturn = Value.Substring(0, Value.IndexOf("="));
                }
                return msgReturn;
            }

            public static void DeleteSection(string SectionName)
            {
                Sections.Remove(SectionName);
            }

            public static void DeleteKey(string SectionName, string KeyName)
            {
                if (KeyName.Contains(@"\"))
                    KeyName = KeyName.Replace(@"\", @"\\");
                Sections[SectionName] = Regex.Replace(Sections[SectionName].ToString(), "^" + KeyName + "=.*\\s", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            }

            public static void UnCommentKey(string SectionName, string KeyName)
            {
                Hashtable Keys = new Hashtable();
                string[] Key;
                if (KeyName.Contains(@"\"))
                    KeyName = KeyName.Replace(@"\", @"\\");
                if (Regex.IsMatch(Sections[SectionName].ToString(), ";?" + KeyName + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                {
                    MatchCollection regxValue = Regex.Matches(Sections[SectionName].ToString(), "^;\\w.*=.*", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                    for (int i = 0; i <= regxValue.Count - 1; i++)
                    {
                        Key = regxValue[i].Value.ToString().Split('=');
                        if (!Keys.ContainsKey(Key[0]))
                            Keys.Add(Key[0], Key[1]);
                        //            Keys.Add(Key(0), Key(1))
                    }
                    for (int i = 0; i <= regxValue.Count - 1; i++)
                    {
                        Key = regxValue[i].Value.Trim().Split('=');
                        if (Key[0].TrimStart(';') == KeyName)
                            SetKey(SectionName, KeyName, Key[1]);
                    }
                }
            }

            public static void CommentKey(string SectionName, string KeyName)
            {
                Hashtable Keys = new Hashtable();
                string[] Key;
                if (KeyName.Contains(@"\"))
                    KeyName = KeyName.Replace(@"\", @"\\");
                if (Regex.IsMatch(Sections[SectionName].ToString(), KeyName + "=.*", RegexOptions.IgnoreCase | RegexOptions.Multiline))
                {
                    MatchCollection regxValue = Regex.Matches(Sections[SectionName].ToString(), "^\\w.*=.*", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                    for (int i = 0; i <= regxValue.Count - 1; i++)
                    {
                        Key = regxValue[i].Value.ToString().Split('=');
                        if (!Keys.ContainsKey(Key[0]))
                            Keys.Add(Key[0], Key[1]);
                        //            Keys.Add(Key(0), Key(1))
                    }
                    for (int i = 0; i <= regxValue.Count - 1; i++)
                    {
                        Key = regxValue[i].Value.Trim().Split('=');
                        if (Key[0] == KeyName)
                            SetKey(SectionName, ";" + KeyName, Key[1]);
                    }
                }
            }

            private static string RemoveBrackets(string Value)
            {
                char[] charsToTrim = { '[', ']' };

                Value = Value.TrimStart(charsToTrim);
                Value = Value.TrimEnd(charsToTrim);
                return Value;
            }

            private static int GetKeyIndex(string SectionName, ICollection KeyCollection, int DictonarySize)
            {
                int iCnt;
                string[] Keys = new string[DictonarySize + 1];
                KeyCollection.CopyTo(Keys, 0);
                for (iCnt = 0; iCnt <= DictonarySize - 1; iCnt++)
                {
                    if (SectionName == Keys[iCnt])
                        return iCnt;
                }
                return iCnt;
            }

            public static void WriteIniFile(string FileName)
            {
                if (System.IO.File.Exists(FileName))
                    System.IO.File.Delete(FileName);
                StreamWriter oStreamWriter = new StreamWriter(FileName);

                foreach (DictionaryEntry section in Sections)
                {
                    //if (section.Key.ToString() != "HeaderComments" || section.Key.ToString() != "HorizonComments")
                    if (section.Key.ToString() != "HeaderComments")
                        oStreamWriter.Write("[" + section.Key.ToString() + "]\r\n" + section.Value);
                    else
                        oStreamWriter.Write(section.Value);
                }
                oStreamWriter.Close();
            }
        }
    }
