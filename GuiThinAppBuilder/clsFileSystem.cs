using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualBasic.FileIO;
using System.Management;
using IWshRuntimeLibrary;
using System.Runtime.InteropServices;

namespace GuiThinAppBuilder
{
    class clsFileSys
    {
        #region Logging
        public static void logWriter(string logFilePath, string logFileName, string logMessage)
        {
            string logPath = logFilePath + logFileName;
            VerifyDir(logPath.Substring(0, logPath.LastIndexOf("\\")));

            using (StreamWriter logWriter = new StreamWriter(logPath, true))
            {
                logWriter.WriteLine(logMessage);
            }
        }
        public static void logWriter(string logFilePath, string logFileName, DateTime dateNow, string logTitle, string logMessage)
        {
            string logPath = logFilePath + logFileName;
            VerifyDir(logPath.Substring(0, logPath.LastIndexOf("\\")));

            using (StreamWriter logWriter = new StreamWriter(logPath, true))
            {
                logWriter.WriteLine(dateNow + " | " + logTitle + " | " + logMessage);
            }
        }
        public static int stackLineNum()
        {
            StackTrace stack = new StackTrace(true);
            return stack.GetFrame(0).GetFileLineNumber();
        }
        #endregion

        #region File Methods
        public static void CreateFile(string SourceFile)
        {
            Exception exResults = new Exception();
            try
            {
                System.IO.File.Create(SourceFile);
            }
            catch (IOException ex)
            {
                throw (ex);
            }
        }
        public static void CopyFile(string SourceFile, string DestinationFile)
        {
            VerifyDir(DestinationFile.Substring(0, DestinationFile.LastIndexOf("\\")));
            try
            {
                FileSystem.CopyFile(SourceFile, DestinationFile, UIOption.AllDialogs, UICancelOption.ThrowException);
            }
            catch (FileNotFoundException ex)
            {
                throw (ex);
            }
        }
        public static void CopyFile(string SourceFile, string DestinationFile, bool fileOverWrite)
        {
            VerifyDir(DestinationFile.Substring(0, DestinationFile.LastIndexOf("\\")));
            try
            {
                FileSystem.CopyFile(SourceFile, DestinationFile, fileOverWrite);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void CopyFiles(string SourcePath, string DestinationPath, string FileExtenson)
        {
            VerifyDir(DestinationPath.Substring(0, DestinationPath.LastIndexOf("\\")));
            try
            {
                string[] files = clsFileSys.GetDirectoryFiles(SourcePath, FileExtenson);
                foreach (string SourceFile in files)
                {
                    string DestinationFile = Path.Combine(SourcePath, Path.GetFileName(SourceFile));
                    FileSystem.CopyFile(SourceFile, DestinationFile);
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void CopyFiles(string SourcePath, string DestinationPath, string FileExtenson, bool fileOverWrite)
        {
            VerifyDir(DestinationPath.Substring(0, DestinationPath.LastIndexOf("\\")));
            try
            {
                string[] files = clsFileSys.GetDirectoryFiles(SourcePath, FileExtenson);
                foreach (string SourceFile in files)
                {
                    string DestinationFile = Path.Combine(DestinationPath, Path.GetFileName(SourceFile));
                    FileSystem.CopyFile(SourceFile, DestinationFile, fileOverWrite);
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void MoveFile(string SourceFile, string DestinationFile)
        {
            try
            {
                FileSystem.MoveFile(SourceFile, DestinationFile, true);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void DeleteFile(string SourceFile)
        {
            try
            {
                if (FileSystem.FileExists(SourceFile))
                {
                    FileSystem.DeleteFile(SourceFile, UIOption.OnlyErrorDialogs, RecycleOption.DeletePermanently);
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static DateTime GetFileDate(string SourceFile)
        {
            try
            {
                FileInfo info = new FileInfo(SourceFile);
                return info.CreationTime;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static FileVersionInfo GetFileVersionInfo(string SourceDir, string FileName)
        {
            try
            {

                return FileVersionInfo.GetVersionInfo(Path.Combine(SourceDir, FileName));
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static FileComparison CompareDataFiles(string SourceFile, string DestinationFile)
        {
            int SourceFileByte;
            int DestFileByte;
            FileStream fsSourceFile;
            FileStream fsDestinationFile;
            FileComparison retValue = FileComparison.Error;

            // Determine if the same file was referenced two times.
            // Do both files exist?
            if (!FileSystem.FileExists(SourceFile))
                throw new Exception("The following file does not exist:\r\n\r\n" + SourceFile);
            else if (!FileSystem.FileExists(DestinationFile))
                throw new Exception("The following file does not exist:\r\n\r\n" + DestinationFile);
            else
            {

                // Open the two files.
                fsSourceFile = new FileStream(SourceFile, FileMode.Open);
                fsDestinationFile = new FileStream(DestinationFile, FileMode.Open);

                // Check the file sizes. If they are not the same, the files 
                // are not the same.
                if (fsSourceFile.Length != fsDestinationFile.Length)
                {
                    if (fsSourceFile.Length < fsDestinationFile.Length)
                        retValue = FileComparison.Older;
                    else
                        retValue = FileComparison.Newer;
                }

                // Read and compare a byte from each file until either a
                // non-matching set of bytes is found or until the end of
                // SourceFile is reached.
                do
                {
                    // Read one byte from each file.
                    SourceFileByte = fsSourceFile.ReadByte();
                    DestFileByte = fsDestinationFile.ReadByte();
                }
                while ((SourceFileByte == DestFileByte) && (SourceFileByte != -1));

                // Close the files.
                fsSourceFile.Close();
                fsDestinationFile.Close();

                // Return the success of the comparison. "SourceFileByte" is 
                // equal to "DestFileByte" at this point only if the files are 
                // the same.
                if ((SourceFileByte - DestFileByte) == 0)
                    retValue = FileComparison.Same;

            }
            return retValue;
        }
        public static FileComparison CompareFileVersions(string SourceFile, string DestinationFile)
        {
            //http://codeidol.com/csharp/csharpckbk2/Filesystem-I-O/Comparing-Version-Information-of-Two-Executable-Modules/
            FileComparison retValue = FileComparison.Error;
            // Do both files exist?
            if (!FileSystem.FileExists(SourceFile))
                throw new Exception();
            else if (!FileSystem.FileExists(DestinationFile))
                throw new Exception();
            else
            {
                // Get the version information.
                FileVersionInfo file1Version = FileVersionInfo.GetVersionInfo(SourceFile);
                FileVersionInfo file2Version = FileVersionInfo.GetVersionInfo(DestinationFile);

                // Check major.
                if (file1Version.FileMajorPart > file2Version.FileMajorPart)
                    retValue = FileComparison.Newer;
                else if (file1Version.FileMajorPart < file2Version.FileMajorPart)
                    retValue = FileComparison.Older;
                else // Major version is equal, check next…
                {
                    // Check minor.
                    if (file1Version.FileMinorPart > file2Version.FileMinorPart)
                        retValue = FileComparison.Newer;
                    else if (file1Version.FileMinorPart < file2Version.FileMinorPart)
                        retValue = FileComparison.Older;
                    else // Minor version is equal, check next…
                    {
                        // Check build.
                        if (file1Version.FileBuildPart > file2Version.FileBuildPart)
                            retValue = FileComparison.Newer;
                        else if (file1Version.FileBuildPart < file2Version.FileBuildPart)
                            retValue = FileComparison.Older;
                        else // Build version is equal, check next…
                        {
                            // Check private.
                            if (file1Version.FilePrivatePart > file2Version.FilePrivatePart)
                                retValue = FileComparison.Newer;
                            else if (file1Version.FilePrivatePart < file2Version.FilePrivatePart)
                                retValue = FileComparison.Older;
                            else
                                retValue = FileComparison.Same;
                        }
                    }
                }
            }
            return retValue;
        }
        public static void BackupFile(string FilePath, string FileName, int BackupNumber = 1)
        {
            //string sFileExt = "";
            DirectoryInfo SourceDir = new DirectoryInfo(FilePath);
            string ext = Path.GetExtension(FilePath + FileName).TrimStart('.');

            int fileCount = SourceDir.GetFiles(FileName + "*").Length;
            CopyFile((FilePath.EndsWith(@"\") ? FilePath : FilePath + @"\") + FileName,
                (FilePath.EndsWith(@"\") ? FilePath : FilePath + @"\") + FileName + fileCount);
        }
        public static void ModifyLineInFile(string StringPattern, string StrReplacement,
            string SourceFile, string DestinationFile)
        {
            if (System.IO.File.Exists(SourceFile))
            {
                StreamReader sr = new StreamReader(SourceFile);
                string filetext = sr.ReadToEnd();
                sr.Close();

                string[] Lines = Regex.Split(filetext, "\r\n");

                FileStream oFileStream = new FileStream(DestinationFile, FileMode.Create);
                StreamWriter oStreamWriter = new StreamWriter(oFileStream);
                foreach (string line in Lines)
                {
                    string Newline = string.Empty;
                    if (line.Contains(StringPattern))
                    {
                        Newline = StringPattern.Replace(StringPattern, StrReplacement);
                        oStreamWriter.WriteLine(Newline);
                    }
                    else
                    {
                        oStreamWriter.WriteLine(line);
                    }
                }
                oStreamWriter.Close();
                oFileStream.Close();
            }
        }

        #endregion

        #region Directory Methods
        public static string[] GetDirectoryFiles(string SourceDir, string FileExtension)
        {
            try
            {
                return Directory.GetFiles(SourceDir, "*." + FileExtension);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void CopyDirectory(string SourceFile, string DestinationFile)
        {

            VerifyDir(DestinationFile.Substring(0, DestinationFile.LastIndexOf("\\")));
            try
            {

                FileSystem.CopyDirectory(SourceFile, DestinationFile, UIOption.AllDialogs, UICancelOption.ThrowException);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void CreateDirectory(string DestinationPath)
        {
            VerifyDir(DestinationPath.Substring(0, DestinationPath.LastIndexOf("\\")));
            if (!Directory.Exists(DestinationPath)) FileSystem.CreateDirectory(DestinationPath);
        }
        public static void EmptyDirectory(DirectoryInfo ParentDir, bool DeleteParentDir = false)
        {
            try
            {
                foreach (FileInfo file in ParentDir.GetFiles()) file.Delete();
                foreach (DirectoryInfo subDir in ParentDir.GetDirectories()) Directory.Delete(subDir.FullName, true);
                if (DeleteParentDir == true) Directory.Delete(ParentDir.FullName);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static Boolean CheckDirectoryPath(string DestinationPath)
        {
            return FileSystem.DirectoryExists(DestinationPath);

        }
        public static Boolean CheckDirectoryEmpty(string ParentDir)
        {
            string[] dirs = Directory.GetDirectories(ParentDir);
            string[] files = Directory.GetFiles(ParentDir);
            if (dirs.Length == 0 && files.Length == 0)
                return true;
            else
                return false;
        }
        public static string GetLatestDirectory(string ParentDir)
        {
            ///<summary>
            ///http://stackoverflow.com/questions/2560876/c-sharp-search-for-subdirectory-not-for-files
            ///</summary>
            DirectoryInfo subDir = new DirectoryInfo(ParentDir);
            String strResult = string.Empty;
            try
            {
                DirectoryInfo[] diArr = subDir.GetDirectories();
                if (diArr.Count() > 0)
                {
                    subDir.GetDirectories().OrderByDescending(d => d.LastWriteTimeUtc).First();
                    strResult = subDir.Name;
                }
                else
                    strResult = "NA";
            }
            catch (DirectoryNotFoundException DirEx)
            {
                throw (DirEx);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return strResult;
        }
        public static void DeleteFilesbyExt(string SourceFolder, string ExtPattern)
        {
            DirectoryInfo Dir = new DirectoryInfo(SourceFolder);
            string[] Files = Directory.GetFiles(Dir.FullName);
            ExtPattern = ExtPattern.StartsWith(".") ? ExtPattern : "." + ExtPattern;
            try
            {
                foreach (string tFile in Files)
                {
                    if (tFile.ToUpper().EndsWith(ExtPattern.ToUpper()))
                        FileSystem.DeleteFile(tFile, UIOption.OnlyErrorDialogs, RecycleOption.DeletePermanently);
                }
            }
            catch (ApplicationException ex)
            {
                throw (ex);
            }
        }
        public static void VerifyDir(string sPath)
        {
            if (!System.IO.Directory.Exists(sPath))
            {
                VerifyDir(sPath.Substring(0, sPath.LastIndexOf("\\")));
                FileSystem.CreateDirectory(sPath);
            }
        }
        #endregion

        public static string GetAvailableDriveLetter()
        {
            string DrvLtr = string.Empty;
            DriveInfo[] myDrives = DriveInfo.GetDrives();
            string strAlpha = "ZYXWVUTSRQPONMLKJIHGFEBDA";
            for (int intAlpha = 0; intAlpha <= strAlpha.Length; intAlpha++)
            {
                bool boolDriveExists = false;
                string functionReturnValue = strAlpha.Substring(intAlpha, 1) + ":";
                foreach (DriveInfo d in myDrives)
                {
                    if (d.Name == Convert.ToString(functionReturnValue + "\\"))
                    {
                        boolDriveExists = true;
                    }
                }
                if (boolDriveExists == false)
                {
                    DrvLtr = Convert.ToString(functionReturnValue);
                    break;
                }
            }
            return DrvLtr;
        }
        private static string GetUNCPath(string path)
        {
            if (path.StartsWith(@"\\")) return path;

            ManagementObject mo = new ManagementObject();
            mo.Path = new ManagementPath(string.Format("Win32_LogicalDisk='{0}'", path));

            //DriveType 4 = Network Drive
            if (Convert.ToUInt32(mo["DriveType"]) == 4) return Convert.ToString(mo["ProviderName"]);
            else return path;
        }
        public static DriveInfo[] systemDrives()
        {
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            return allDrives;
        }
        public static bool MapDrive(string driveLetter, string networkPath, bool isPersistent)
        {
            // Create a new shell object.
            WshNetwork networkShell = new WshNetwork();
            try
            {
                // Disconnect the drive first, forcing a permanent change.
                DisconnectDrive(driveLetter, true, true);
                // Map the drive to the path.
                networkShell.MapNetworkDrive(driveLetter, networkPath, Convert.ToBoolean(isPersistent));
            }
            catch (Exception ex)
            {

                throw (ex);
            }
            finally
            {
                if ((networkShell != null))
                {
                    Marshal.ReleaseComObject(networkShell);
                    networkShell = null;
                }
            }

            return true;

        }
        public static string MapAvailableDrive(string labelName, string netPath, bool Persistent)
        {
            // Create a new shell object.
            WshNetwork networkShell = new WshNetwork();
            string DrvLtr = string.Empty;
            bool myDrvExists = false;

            try
            {
                //Check for already mapped network drive
                DriveInfo[] myDrives = systemDrives();

                foreach (DriveInfo d in myDrives)
                {
                    if (d.DriveType == DriveType.Network)
                    {
                        DirectoryInfo dir = d.RootDirectory;
                        string path = GetUNCPath(dir.FullName.Substring(0, 2));
                        if (path.Equals(netPath.TrimEnd('\\')))
                        {
                            myDrvExists = true;
                            DrvLtr = d.Name;
                        }
                    }
                }
                // Map the drive to the path.
                if (!myDrvExists)
                {
                    DrvLtr = GetAvailableDriveLetter();
                    if (!Directory.Exists(netPath.TrimEnd('\\')))
                        CreateDirectory(netPath.TrimEnd('\\'));
                    networkShell.MapNetworkDrive(DrvLtr, netPath.EndsWith(@"\")
                        ? netPath.TrimEnd('\\') : netPath, Convert.ToBoolean(Persistent));
                    //SetVolumeLabel(DrvLtr, labelName);
                }
            }
            catch (Exception ex)
            {

                throw (ex);
            }
            finally
            {
                if ((networkShell != null))
                {
                    Marshal.ReleaseComObject(networkShell);
                    networkShell = null;
                }
            }

            return DrvLtr.EndsWith(@"\") ? DrvLtr : DrvLtr + @"\";

        }
        public static void DisconnectDrive(string DrvLtr, bool Force, bool Persistent)
        {
            // Create a new shell object.
            WshNetwork networkShell = new WshNetwork();
            if (System.IO.Directory.Exists(DrvLtr))
            {
                try
                {
                    networkShell.RemoveNetworkDrive(DrvLtr.EndsWith(@"\") ? DrvLtr.TrimEnd('\\')
                        : DrvLtr, Convert.ToBoolean(Force), Convert.ToBoolean(Persistent));
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                finally
                {
                    if ((networkShell != null))
                    {
                        Marshal.ReleaseComObject(networkShell);
                        networkShell = null;
                    }
                }
            }
        }
        private static void SetVolumeLabel(string DrvLtr, string LabelName)
        {
            DriveInfo[] myDrives = systemDrives();

            foreach (DriveInfo drv in myDrives)
            {
                if (drv.Name.Contains(DrvLtr))
                    drv.VolumeLabel = LabelName;
            }
        }
        public enum FileComparison
        {
            Same = 0,
            Newer = 1, // File1 is newer than File2
            Older = 2, // File1 is older than File2
            Error = 3
        }
    }
}
