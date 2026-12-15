using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;
using System.DirectoryServices.AccountManagement;
using GuiThinAppBuilder.ADMethods;

namespace GuiThinAppBuilder
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                clsMain.btnBackUsed = false;
                #region Populate Varaibales
                #region Check for CmdArgs
                if (args.Length == 0)
                {
                    MessageBox.Show("You cannot launch " + Application.ProductName +
                        " without CommandLine Arguments!", Application.ProductName + "!");
                    clsMain.Bail(1);
                }
                else
                {
                    foreach (string cmdArg in args)
                    {
                        #region Cmd-/MODE
                        if (cmdArg.ToUpper().Contains("/MODE"))
                        {
                            string[] dataValue = cmdArg.Split('=');
                            clsMain.Mode = dataValue[1].ToUpper();
                        }
                        #endregion
                        #region Cmd-SERVERNAME
                        else if (cmdArg.ToUpper().Contains("/SERVERNAME"))
                        {
                            string[] dataValue = cmdArg.Split('=');
                            if (dataValue[1].ToUpper().Contains(@"%COMPUTERNAME%"))
                                dataValue[1] = dataValue[1].Replace(@"%COMPUTERNAME%", Environment.GetEnvironmentVariable("COMPUTERNAME"));
                            clsMain.ServerName = dataValue[1].Trim().StartsWith(@"\\")
                                ? (dataValue[1].Trim().EndsWith(@"\") ? dataValue[1].Trim() : dataValue[1].Trim() + @"\")
                                : (dataValue[1].Trim().EndsWith(@"\") ? @"\\" + dataValue[1].Trim() : @"\\" + dataValue[1].Trim() + @"\");
                        }
                        #endregion
                        #region Cmd-/TASKUSER
                        else if (cmdArg.ToUpper().Contains("/TASKUSER="))
                        {
                            string[] dataValue = cmdArg.Split('=');
                            clsMain.TaskUser = dataValue[1].ToUpper().TrimEnd();
                        }
                        #endregion
                        #region Cmd-/DEBUG
                        else if (cmdArg.ToUpper().Contains("/DEBUG"))
                        {
                            string[] dataValue = cmdArg.Split('=');
                            clsMain.DebugMode = Convert.ToBoolean(dataValue[1]);
                        }
                        #endregion
                    }
                    if (clsMain.DebugMode)
                        MessageBox.Show("Cmd Switches \r\n\r\n /Debug = " + clsMain.DebugMode.ToString()
                            + "\r\n /Auto = " + clsMain.Auto.ToString()
                            + "\r\n /Tool = " + clsMain.Tool.ToString()
                            + "\r\n /Mode = " + clsMain.Mode
                            + "\r\n /ServerName = " + clsMain.ServerName
                            + "\r\n /TaskUser = " + clsMain.TaskUser,
                            "DebugMsg - CmdArgs:",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                    clsMain.GetShares();
                    clsMain.GetDirectories();
                    Application.Run(new frmMain());

                    #endregion
                    #region CmdArg Debug Message
                    //For Debug use only
                    if (clsMain.DebugMode)
                    {
                        string cmdArgs = string.Empty;
                        for (int i = 0; i < args.Length; i++)
                            cmdArgs += args[i] + "\r\n";
                        MessageBox.Show(cmdArgs, "WPS Task Commandline Args", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //For Debug use only
                    #endregion
                    #endregion
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Application.ProductName + " Error:", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                clsMain.exitErrCode = 1;
            }
            finally
            {
                clsMain.Bail(clsMain.exitErrCode);
            }
        }
    }

    public class clsMain
    {
        #region Disable Close Button
        private const int MF_BYPOSITION = 0x400;
        private const int MF_REMOVE = 0x1000;
        private const int MF_DISABLED = 0x2;
        [DllImport("user32.Dll")]
        public static extern IntPtr RemoveMenu(int hMenu, int nPosition, long wFlags);
        [DllImport("User32.Dll")]
        public static extern IntPtr GetSystemMenu(int hWnd, bool bRevert);
        [DllImport("User32.Dll")]
        public static extern IntPtr GetMenuItemCount(int hMenu);
        [DllImport("User32.Dll")]
        public static extern IntPtr DrawMenuBar(int hwnd);
        #endregion

        #region -Cyrpto Variables 
        public static string SecretKey { get { return "gtbPackaging"; } }
        public static bool EncryptOnly { get; set; }
        public static string EncrypUserPS { get; set; }
        #endregion

        #region -Private Variables
        private static string m_VendorName = string.Empty;
        #endregion

        #region Testing Only Variables
        public static string testVendorName = "DonHo";
        public static string testAppName = "NotePadPlusPlus";
        public static string testAppVersion = "6.9.2";
        public static int testBuildVer = 1;
        public static string testCustBuildVer = "00TA0";

        #endregion

        #region -Public Variables
        public static string GTBAPPVER
        {
            get { return Assembly.GetExecutingAssembly().GetName().Version.ToString(); }
        }
        public static Boolean btnBackUsed { get; set; }
        public static int exitErrCode { get; set; }
        public static string gtbCfgXml { get { return "gtbConfig.xml"; } }
        public static string gtbTaCaptureInfoXml { get { return "gtbTaCaptureInfo.xml"; } }
        public static string LogFileName = "GuiThinAppBuiler.log";
        public static string ComputerName { get { return Environment.GetEnvironmentVariable("COMPUTERNAME").ToString(); } }
        public static string UserID { get { return Environment.GetEnvironmentVariable("USERNAME").ToString(); } }
        public static string AppData { get { return Environment.GetEnvironmentVariable("APPDATA").ToString(); } }
        public static string DomainName { get; set; }
        public static bool Auto { get; set; }
        public static string Mode { get; set; }
        public static string Tool { get; set; }
        public static int CaptureState { get; set; }
        public static string ServerName { get; set; }
        public static string gtbTask { get; set; }
        public static Boolean ThinApp { get; set; }
        public static Boolean DebugMode { get; set; }
        public static string TaskUser { get; set; }
        public static string PkgType { get; set; }
        public static string VendorName
        {
            get
            {
                return m_VendorName;
            }
            set
            {
                m_VendorName = value == string.Empty ? "NA" : value;
            }
        }
        public static string AppName { get; set; }
        public static string AppVersion { get; set; }
        public static string BldVersion { get; set; }
        public static string ProjectName { get; set; }
        public static string PackageName { get; set; }
        public static string AppFolderName { get; set; }
        public static int PkgstructureID { get; set; }
        public static string GTBTOOLSShare { get; set; }
        public static string ProjectsShare { get; set; }
        public static string VendorMediaDirName
        {
            get
            {
                return VendorName + "_" + AppName + "_" + AppVersion;
            }
        }
        public static string VendorMediaShare { get; set; }
        public static string VendorMediaDropOffShare { get; set; }
        public static string QC_PackageShare { get; set; }
        public static string QA_PackageShare { get; set; }
        public static string Prod_PackageShare { get; set; }
        public static string DevProd_PackageShare { get; set; }
        public static string NativeRepoDir { get; set; }
        public static Hashtable subDirectoryList { get; set; }
        public static int ProjectFileNameLength { get; set; }
        #region -External Tools
        public static Dictionary<int, string> extPkgToolBtnName { get; set; }
        public static Dictionary<string, string> extPkgTool1 { get; set; }
        public static Dictionary<string, string> extPkgTool2 { get; set; }
        public static Dictionary<string, string> extPkgTool3 { get; set; }
        public static Dictionary<string, string> extPkgTool4 { get; set; }
        public static Dictionary<string, string> extPkgTool5 { get; set; }
        public static Dictionary<string, string> extPkgTool6 { get; set; }
        public static Dictionary<string, string> extPkgTool7 { get; set; }
        public static Dictionary<string, string> extPkgTool8 { get; set; }
        #endregion
        #endregion

        #region MSI Variables
        public static DataTable MsiProperties { get; set; }
        public static string MSiFileName { get; set; }
        public static string ProductCode { get; set; }
        public static string ProductName { get; set; }
        public static string Manufacturer { get; set; }
        public static string ProductVersion { get; set; }
        public static string UpgradeCode { get; set; }
        public static string MsiLogPath
        {
            get
            {
                return @"$LOGS$\";
            }
        }
        public static string MsiLogFile
        {
            get
            {
                return MsiLogPath + PackageName + @".log";
            }
        }

        #endregion

        #region AD Settings Properties
        public static string pfxFileName { get; set; }
        public static string signToolExe { get; set; }
        public static string signURL { get; set; }
        public static string signPW { get; set; }
        #endregion

        #region Client information
        public static string ClientName { get; set; }
        public static string ClientUserID { get; set; }
        public static string ClientPassword { get; set; }
        public static string ClientProjectShare { get; set; }
        public static string ClientVendorMediaShare { get; set; }
        public static string ClientQCShare { get; set; }
        public static string ClientQAShare { get; set; }
        public static string ClientUATShare { get; set; }
        public static string ClientProdShare { get; set; }
        public static Hashtable ClientList { get; set; }
        #endregion

        #region ThinApp Properties
        public static string ThinAppBuildType { get; set; }
        public static Hashtable ThinAppPkgIni { get; set; }
        public static bool ThinAppBinDirMove { get; set; }
        public static string ThinAppPkgIniFile { get { return WrkSpcSourceDir + "Package.ini"; } }
        public static string ThinAppUsedVer { get; set; }
        public static string ThinAppScriptBkName { get { return clsMain.AppName + clsMain.AppVersion + ".vbk"; } }
        public static string ThinAppScriptName { get { return clsMain.AppName + clsMain.AppVersion + ".vbs"; } }
        public static string ThinAppSnapShotExe
        {
            get
            {
                return ThinAppToolDir + (ThinAppUsedVer.EndsWith(@"\")
                    ? ThinAppUsedVer : ThinAppUsedVer + @"\") + "snapshot.exe";
            }
        }
        public static string ThinAppVregToolExe
        {
            get
            {
                return ThinAppToolDir + (ThinAppUsedVer.EndsWith(@"\")
                    ? ThinAppUsedVer : ThinAppUsedVer + @"\") + "vregtool.exe";
            }
        }
        public static string ThinAppVfToolExe
        {
            get
            {
                return ThinAppToolDir + (ThinAppUsedVer.EndsWith(@"\")
                    ? ThinAppUsedVer : ThinAppUsedVer + @"\") + "vftool.exe";
            }
        }
        public static string ThinAppTlinkToolExe
        {
            get
            {
                return ThinAppToolDir + (ThinAppUsedVer.EndsWith(@"\")
                    ? ThinAppUsedVer : ThinAppUsedVer + @"\") + "tlink.exe";
            }
        }
        public static string ThinAppCaptureDir { get { return WorkSpaceDir + @"Capture\"; } }
        public static string ThinAppToolDir { get; set; }
        public static Hashtable ThinAppVerDirs { get; set; }
        public static string ThinAppCapVer
        {
            get
            {
                if (File.Exists(ThinAppCaptureIniFilePath))
                {

                    clsCfgINI.IniFile(ThinAppCaptureIniFilePath);
                    return clsCfgINI.GetKey("BuildOptions", "CapturedUsingVersion");
                }
                else { return "First Capture"; }
            }
        }
        public static string ThinAppBinDir { get { return WrkSpcSourceDir + @"Bin\"; } }
        public static List<string> ThinAppDelMacroDir { get; set; }
        public static string ThinAppPreScanFile { get { return "PreScan.snapshot"; } }
        public static string ThinAppPostScanFile { get { return "PostScan.snapshot"; } }
        public static string ThinAppPreScanFilePath { get { return @"""" + ThinAppCaptureDir + "PreScan.snapshot" + @""""; } }
        public static string ThinAppBinDatFilePath { get { return @"""" + ThinAppBinDir + PackageName + ".dat" + @""""; } }
        public static string ThinAppThinAppDatFilePath { get { return @"""" + InstallThinAppDir + PackageName + ".dat" + @""""; } }
        public static string ThinAppPostScanFilePath { get { return @"""" + ThinAppCaptureDir + "PostScan.snapshot" + @""""; } }
        public static string ThinAppCaptureIniFile { get { return "Captured.ini"; } }
        public static string ThinAppSuggestedIniFile { get { return "Suggested.ini"; } }
        public static string ThinAppModifiedIniFile { get { return "Modified.ini"; } }
        public static string ThinAppCaptureIniFilePath { get { return @"""" + ThinAppCaptureDir + "Captured.ini" + @""""; } }
        public static string ThinAppSuggestedIniFilePath { get { return @"""" + ThinAppCaptureDir + "Suggested.ini" + @""""; } }
        public static string ThinAppModifiedIniFilePath { get { return @"""" + ThinAppCaptureDir + "Modified.ini" + @""""; } }
        public static string ThinAppInventoryName
        {
            get
            {
                if (PkgstructureID != 0)
                    return VendorName + " " + AppFolderName + " " + AppVersion;
                else
                    return VendorName + " " + AppName + " " + AppVersion;
            }
        }
        #endregion

        #region ThinApp Package.ini Properties
        public static string CompressionType { get; set; }
        public static string MSICompressionType { get; set; }
        public static string SandboxPath { get; set; }
        public static string HorizonOrgUrl { get; set; }
        public static string AppGUID { get; set; }
        public static bool HorizonEnabled { get; set; }
        public static string Sandbox_Loc { get { return Environment.GetEnvironmentVariable("SANDBOX_LOC").ToString(); } }
        #endregion

        #region Pkg Structure Directories
        public static string tSubDir1 { get; set; }
        public static string tSubDir2 { get; set; }
        public static string tSubDir3 { get; set; }
        public static string tSubDir4 { get; set; }
        public static string tSubDir5 { get; set; }
        #endregion

        #region Package Directories
        public static string TempDir { get { return Environment.GetEnvironmentVariable("TEMP").ToString(); } }
        public static string WinDir { get { return Environment.GetEnvironmentVariable("WINDIR").ToString(); } }
        public static string VendorDir
        {
            get
            {
                return ProjectsShare + (VendorName == "NA" ? "" : VendorName + @"\");
            }
        }
        public static string ProjectDir
        {
            get
            {
                if (PkgstructureID == 0)
                    return VendorDir + PackageName + @"\";
                else
                {
                    return ProjectsShare + tSubDir1 + tSubDir2 + tSubDir3 + tSubDir4 + tSubDir5;
                }
            }
        }
        public static string InstallDir
        {
            get
            {
                return ProjectDir + PackageName + "\\";
            }
        }
        public static string InstallThinAppDir
        {
            get
            {
                return ProjectDir + PackageName + @"\ThinApp\";
            }
        }
        public static string InstallDataDir
        {
            get
            {
                return InstallDir + @"Data\";
            }
        }
        public static string VendorMediaDir
        {
            get
            {
                if (PkgstructureID == 0)
                    return (VendorMediaShare.EndsWith(@"\") ? VendorMediaShare : VendorMediaShare + @"\")
                    + (VendorName == "NA" ? "" : VendorName + @"\") + VendorMediaDirName + @"\";
                else
                    return VendorMediaShare + PkgDirStructurePath;
            }
        }
        public static string DevMediaRepoDir { get; set; }
        public static string ProdMediaRepoDir { get; set; }
        public static string WorkSpaceDir
        {
            get
            {
                return ProjectDir + "_Workspace\\";
            }
        }
        public static string WrkSpcLogDir
        {
            get
            {
                return ProjectDir + @"_Workspace\Logs\";
            }
        }
        public static string WrkSpcArchDir
        {
            get
            {
                return WorkSpaceDir + @"_Archive\";
            }
        }
        public static string WrkSpcScriptsDir
        {
            get
            {
                return WrkSpcScriptsDir + @"Scripts\";
            }
        }
        public static string WrkSpcSourceDir
        {
            get
            {
                return WorkSpaceDir + @"Source\";
            }
        }
        public static string WrkSpcSourceDrvLtr { get; set; }
        public static string WrkSpcMsiPackageDir
        {
            get
            {
                return WorkSpaceDir + @"MSI_Package\";
            }
        }
        public static string WrkSpcAppVPackageDir
        {
            get
            {
                return WorkSpaceDir + @"AppV_Package\";
            }
        }
        public static string DocumentationDir
        {
            get
            {
                return ProjectDir + @"_Documentation\";
            }
        }
        public static string QualityTestingReportsDir
        {
            get
            {
                return DocumentationDir + @"QualityTestingReports\";
            }
        }
        public static string InstallVideoDir
        {
            get
            {
                return DocumentationDir + @"InstallVideo\";
            }
        }
        public static string SnapShotDir
        {
            get
            {
                return DocumentationDir + "SnapShot\\";
            }
        }
        public static string PkgIssueDir
        {
            get
            {
                return DocumentationDir + "Pkg-Issues\\";
            }
        }
        public static string VendorMediaDropOff { get; set; }
        public static string ProjectLogDir
        {
            get
            { return WorkSpaceDir + "Logs\\"; }
        }
        public static string TemplateDir { get { return GTBTOOLSShare + "_Current_Templates\\"; } }
        public static string QC_ProjectDir
        {
            get
            {
                if (PkgstructureID == 0)
                    return QC_PackageShare + VendorName + @"\" + PackageName + @"\";
                else
                    return QC_PackageShare + PkgDirStructurePath;
            }
        }
        public static string QC_DocumentDir
        {
            get
            {
                return QC_ProjectDir + @"QC_Documents\";
            }
        }
        public static string QA_ProjectDir
        {
            get
            {
                if (PkgstructureID == 0)
                    return QA_PackageShare + VendorName + @"\" + PackageName + @"\";
                else
                    return QA_PackageShare + PkgDirStructurePath;
            }
        }
        public static string Prod_ProjectDir
        {
            get
            {
                if (PkgstructureID == 0)
                    return Prod_PackageShare + VendorName + @"\" + PackageName + @"\";
                else
                    return Prod_PackageShare + PkgDirStructurePath;
            }
        }
        public static string DevProd_PackagesDir
        {
            get
            {
                if (PkgstructureID == 0)
                    return DevProd_PackageShare + VendorName + @"\" + PackageName + @"\";
                else
                    return DevProd_PackageShare + PkgDirStructurePath;
            }
        }
        public static string gtbWorkingDirectory { get { return Application.StartupPath + @"\"; } }
        public static string PkgDirStructurePath { get; set; }
        #endregion

        #region GTB XML data Properties
        public static Hashtable TaskHeaderList { get; set; }
        public static DataTable xmlInstCmdLines { get; set; }
        public static DataTable xmlUnstCmdLines { get; set; }
        #endregion

        #region VMware VM Properties
        public static string vmHostPrefex { get; set; }
        #endregion

        #region xml Methods
        public static void GetDomain()
        {
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            DomainName = xmlDoc.Root.Element("Domain").Value.ToString();
        }
        public static void GetPkgStructureDir()
        {
            //PkgstructureID = 1;
            if (PkgstructureID != 0)
            {
                XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
                foreach (XElement Options in xmlDoc.Root.Elements("PkgDirStructure"))
                {
                    foreach (XElement optID in Options.Elements())
                    {
                        if (optID.Attribute("ID").Value == Convert.ToString(PkgstructureID))
                        {
                            switch (optID.Attribute("SubDirID").Value)
                            {
                                case "1":
                                    tSubDir1 = optID.Value.ToUpper().Replace("[VENDORNAME]", clsMain.VendorName + @"\").ToString();
                                    break;
                                case "2":
                                    tSubDir2 = optID.Value.ToUpper().Replace("[APPNAME]", clsMain.AppName + @"\").ToString();
                                    break;
                                case "3":
                                    tSubDir3 = optID.Value.ToUpper().Replace("[APPVERSION]", clsMain.AppVersion + @"\").ToString();
                                    break;
                                case "4":
                                    tSubDir4 = optID.Value.ToUpper().Replace("[BUILDVERSION]", clsMain.BldVersion + @"\").ToString();
                                    break;
                                //case "5":
                                //    tSubDir4 = optID.Value.ToUpper().Replace("[CUSTBUILDVERSION]", clsMain.CustBldVersion + @"\").ToString();
                                //    break;
                            }
                        }
                    }
                }
                PkgDirStructurePath = tSubDir1 + tSubDir2 + tSubDir3 + tSubDir4 + tSubDir5;
            }
            else
            {
                PkgDirStructurePath = ProjectsShare;
            }
        }
        public static void GetShares()
        {
            if (clsMain.DebugMode)
                MessageBox.Show(Application.StartupPath + "\\gtbConfig.xml",
                    "DebugMsg[Programs628] - gtbConfig.xml Path: ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            #region -Gather ClientName & Service Account for use
            GetServiceAccounts();
            foreach (DictionaryEntry Client in ClientList)
            {
                if (VendorName == Client.Key.ToString())
                {
                    ClientName = Client.Key.ToString();
                    string[] clientValue = Client.Value.ToString().Split(' ');
                    ClientUserID = clientValue[0];
                    ClientPassword = clientValue[1];
                }
            }
            #endregion
            #region -Gather Data from XML
            //Loads gtbConfig.xml file data
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            // Collect data from the Mode provided from the cmdline
            foreach (XElement modeType in xmlDoc.Root.Elements("Mode"))
            {
                if (modeType.Attribute("Name").Value == Mode)
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show(modeType.Attribute("Name").Value + " = " + Mode,
                            "DebugMsg[clsMain770] - XML Mode Value = gtbMode: ",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //Get the Server name from XML
                    ServerName = modeType.Element("ServerName").Value.StartsWith("\\\\") ?
                        modeType.Element("ServerName").Value :
                        "\\\\" + modeType.Element("ServerName").Value;
                    ServerName = ServerName.EndsWith("\\") ?
                        ServerName : ServerName + "\\";
                    //Populate the shares from XML
                    foreach (XElement shareName in modeType.Element("Shares").Elements("Share"))
                    {
                        if (clsMain.DebugMode)
                            MessageBox.Show("ShareName = " + shareName.Attribute("Name").Value.ToUpper(),
                                "DebugMsg[clsMain785] - XML ShareName Value: ",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        switch (shareName.Attribute("Name").Value.ToUpper())
                        {
                            case "GTBTOOLS":
                                GTBTOOLSShare = shareName.Value.EndsWith("\\") ? ServerName +
                                    shareName.Value : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(GTBTOOLSShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(GTBTOOLSShare);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(GTBTOOLSShare + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(GTBTOOLSShare, "DebugMsg[clsMain823] - GTB-Tool Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "PROJECTS":
                                if (VendorName == ClientName)
                                    ProjectsShare = ServerName.EndsWith(@"\") ? ServerName + @"_PJClients\"
                                        : ServerName + @"\_PJClients\";
                                else
                                    ProjectsShare = shareName.Value.EndsWith("\\") ? ServerName + shareName.Value
                                        : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(ProjectsShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(ProjectsShare);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(ProjectsShare + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(ProjectsShare, "DebugMsg[clsMain826] - Projects Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "VENDORMEDIA":
                                if (VendorName == ClientName)
                                    VendorMediaShare = ServerName.EndsWith(@"\") ? ServerName + @"_VMClients\"
                                        : ServerName + @"\_VMClients\";
                                else
                                    VendorMediaShare = shareName.Value.EndsWith("\\") ? ServerName + shareName.Value
                                        : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(VendorMediaShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(VendorMediaShare);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(VendorMediaShare + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(VendorMediaShare, "DebugMsg[clsMain839] - VendorMedia Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "QC_PACKAGES":
                                if (VendorName == ClientName)
                                    QC_PackageShare = ServerName.EndsWith(@"\") ? ServerName + @"_QCClients\"
                                        : ServerName + @"\_QCClients\";
                                else
                                    QC_PackageShare = shareName.Value.EndsWith("\\") ? ServerName +
                                    shareName.Value : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(QC_PackageShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(QC_PackageShare);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(QC_PackageShare + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(QC_PackageShare, "DebugMsg[clsMain852] - QC_Packages Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "QA_PACKAGES":
                                if (VendorName == ClientName)
                                    QA_PackageShare = ServerName.EndsWith(@"\") ? ServerName + @"_QAClients\"
                                        : ServerName + @"\_QAClients\";
                                else
                                    QA_PackageShare = shareName.Value.EndsWith("\\") ? ServerName +
                                    shareName.Value : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(QA_PackageShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(QA_PackageShare);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(QA_PackageShare + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(QA_PackageShare, "DebugMsg[clsMain865] - QA_Packages Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "PROD_PACKAGES":
                                if (VendorName == ClientName)
                                    Prod_PackageShare = ServerName.EndsWith(@"\") ? ServerName + @"_ProdClients\"
                                        : ServerName + @"\_ProdClients\";
                                else
                                    Prod_PackageShare = shareName.Value.EndsWith("\\") ? ServerName +
                                    shareName.Value : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(Prod_PackageShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(Prod_PackageShare);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(Prod_PackageShare + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(Prod_PackageShare, "DebugMsg[clsMain891] - Prod_Packages Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "DEVPROD_PACKAGES":
                                if (VendorName == ClientName)
                                    DevProd_PackageShare = ServerName.EndsWith(@"\") ? ServerName + @"_ProdClients\"
                                        : ServerName + @"\_ProdClients\";
                                else
                                    DevProd_PackageShare = shareName.Value.EndsWith("\\") ? ServerName +
                                    shareName.Value : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(DevProd_PackageShare))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(DevProd_PackageShare);
                                    }
                                    catch (DirectoryNotFoundException ex)
                                    {
                                        //throw new Exception(DevProd_PackageShare + "; Does not exsit");
                                        throw ex;
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(DevProd_PackageShare, "DebugMsg[clsMain904] - DevProd_Packages Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                            case "VENDORMEDIADROPOFF":
                                if (VendorName == ClientName)
                                    VendorMediaDropOff = ServerName.EndsWith(@"\") ? ServerName + @"_VMClients\"
                                        : ServerName + @"\_VMClients\";
                                else
                                    VendorMediaDropOff = shareName.Value.EndsWith("\\") ? ServerName + shareName.Value
                                        : ServerName + shareName.Value + "\\";
                                if (!Directory.Exists(VendorMediaDropOff))
                                {
                                    try
                                    {
                                        clsFileSys.CreateDirectory(VendorMediaDropOff);
                                    }
                                    catch (Exception)
                                    {
                                        throw new Exception(VendorMediaDropOff + "; Does not exsit");
                                    }
                                }
                                if (clsMain.DebugMode)
                                    MessageBox.Show(VendorMediaDropOff, "DebugMsg[clsMain947] - VendorMediaDrop-Off Share: ",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                break;
                        }
                    }
                }
            }
            #endregion
        }
        public static void GetDirectories()
        {
            Hashtable DirectoryList = new Hashtable();
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement Directory in xmlDoc.Root.Elements("Directories").Elements("Directory"))
            {
                DirectoryList.Add(Directory.Value, Directory.Attribute("ParentDir").Value);
            }
            subDirectoryList = DirectoryList;
        }
        public static void GetExternalTools()
        {
            extPkgToolBtnName = new Dictionary<int, string>();
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement tool in xmlDoc.Root.Elements("GTB_Tools").Elements("Tool"))
            {
                int progBtnId;
                string progBtnName;
                string progProcName;
                string progProcExec;
                string progExePath;
                string progCmdArgs;
                string progWaitforExit;

                progBtnId = Convert.ToInt32(tool.Attribute("BtnId").Value);
                progBtnName = tool.Attribute("BtnName").Value.ToString() != "" ?
                    "[" + progBtnId + "] " + tool.Attribute("BtnName").Value.ToString() :
                    "[" + progBtnId + "] Modify gtbConfg.XML";
                progProcName = tool.Attribute("ProcName").Value.ToString();
                progProcExec = tool.Attribute("ProcExec").Value.ToString();
                progExePath = tool.Value.Contains("[%") && tool.Value.Contains("%]") ?
                    GetMacroValue(tool.Value) : tool.Value.Contains("[$") && tool.Value.Contains("$]") ?
                    GetMacroValue(tool.Value) : tool.Value;
                progCmdArgs = tool.Attribute("CmdArgs").Value;
                progWaitforExit = tool.Attribute("WaitforExit").Value;

                if (progProcName != "" && progExePath != "")
                {
                    switch (progBtnId)
                    {
                        case 1:
                            extPkgTool1 = new Dictionary<string, string>();
                            extPkgTool1.Add("ProcName",progProcName);
                            extPkgTool1.Add("ProcExec", progProcExec);
                            extPkgTool1.Add("ExePath", progExePath);
                            extPkgTool1.Add("CmdArgs", progCmdArgs);
                            extPkgTool1.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 2:
                            extPkgTool2 = new Dictionary<string, string>();
                            extPkgTool2.Add("ProcName", progProcName);
                            extPkgTool2.Add("ProcExec", progProcExec);
                            extPkgTool2.Add("ExePath", progExePath);
                            extPkgTool2.Add("CmdArgs", progCmdArgs);
                            extPkgTool2.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 3:
                            extPkgTool3 = new Dictionary<string, string>();
                            extPkgTool3.Add("ProcName", progProcName);
                            extPkgTool3.Add("ProcExec", progProcExec);
                            extPkgTool3.Add("ExePath", progExePath);
                            extPkgTool3.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 4:
                            extPkgTool4 = new Dictionary<string, string>();
                            extPkgTool4.Add("ProcName", progProcName);
                            extPkgTool4.Add("ProcExec", progProcExec);
                            extPkgTool4.Add("ExePath", progExePath);
                            extPkgTool4.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 5:
                            extPkgTool5 = new Dictionary<string, string>();
                            extPkgTool5.Add("ProcName", progProcName);
                            extPkgTool5.Add("ProcExec", progProcExec);
                            extPkgTool5.Add("ExePath", progExePath);
                            extPkgTool5.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 6:
                            extPkgTool6 = new Dictionary<string, string>();
                            extPkgTool6.Add("ProcName", progProcName);
                            extPkgTool6.Add("ProcExec", progProcExec);
                            extPkgTool6.Add("ExePath", progExePath);
                            extPkgTool6.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 7:
                            extPkgTool7 = new Dictionary<string, string>();
                            extPkgTool7.Add("ProcName", progProcName);
                            extPkgTool7.Add("ProcExec", progProcExec);
                            extPkgTool7.Add("ExePath", progExePath);
                            extPkgTool7.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        case 8:
                            extPkgTool8 = new Dictionary<string, string>();
                            extPkgTool8.Add("ProcName", progProcName);
                            extPkgTool8.Add("ProcExec", progProcExec);
                            extPkgTool8.Add("ExePath", progExePath);
                            extPkgTool8.Add("WaitforExit", progWaitforExit);
                            extPkgToolBtnName.Add(progBtnId, progBtnName);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("The value in <Tool BtnName=" + tool.Attribute("BtnName").Value.ToString() +
                                    ">, does not match 'VideoCapture' \r\n" + "Look in your gtbConfig.xml file to fix the issue.",
                                    "WPS External Tools:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    progBtnName = "[" + progBtnId + "] <Wrong in gtbConfg.XML>";
                }
            }
        }
        public static void SetTaskHeaders()
        {
            Hashtable lstHeaders = new Hashtable();
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement header in xmlDoc.Root.Elements("TaskHeaders").Elements(Tool).Elements("Header"))
            {
                lstHeaders.Add(header.Value, header.Attribute("Owner").Value);
            }
            TaskHeaderList = lstHeaders;
        }
        public static void GetXmlInstCmdLines()
        {
            DataTable lstStrings = new DataTable();
            lstStrings.Columns.Add("InstallType", typeof(string));
            lstStrings.Columns.Add("InstallExec", typeof(string));
            lstStrings.Columns.Add("Parameter", typeof(string));

            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement cmdLines in xmlDoc.Root.Elements("XMLEditor").Elements("CmdNewLineStrings").Elements("InstCmdNewLine"))
            {
                lstStrings.Rows.Add(cmdLines.Attribute("Name").Value, cmdLines.Attribute("Exe").Value, cmdLines.Value.ToString());
            }
            xmlInstCmdLines = lstStrings;
        }
        public static void GetXmlUnstCmdLines()
        {
            DataTable lstStrings = new DataTable();
            lstStrings.Columns.Add("InstallType", typeof(string));
            lstStrings.Columns.Add("InstallExec", typeof(string));
            lstStrings.Columns.Add("Parameter", typeof(string));

            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement cmdLines in xmlDoc.Root.Elements("XMLEditor").Elements("CmdNewLineStrings").Elements("UnstCmdNewLine"))
            {
                lstStrings.Rows.Add(cmdLines.Attribute("Name").Value, cmdLines.Attribute("Exe").Value, cmdLines.Value);
            }
            xmlUnstCmdLines = lstStrings;
        }
        public static string GetXmlToolTip(string TaskTag, string ControlName)
        {
            string ToolTipMsg = string.Empty;
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement elToolTip in xmlDoc.Root.Elements("ControlToolTips").Elements("ToolTips"))
            {
                if (elToolTip.Attribute("Task").Value == gtbTask)
                {
                    foreach (XElement ttControl in elToolTip.Elements())
                    {
                        if (ttControl.Name == ControlName)
                        {
                            ToolTipMsg = ttControl.Value;
                        }
                    }
                    if (ToolTipMsg == "") ToolTipMsg = "No ToolTips available";
                }
            }
            return ToolTipMsg;
        }
        public static string CreateGtbXml(string xmlFilePath, string xmlFileName ="")
        {
            string pgtReturnMsg = string.Empty;
            if (!File.Exists(xmlFilePath))
            {
                //For Debug use only
                if (clsMain.DebugMode)
                    MessageBox.Show(xmlFilePath + " will be created...", "Debug Message:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //For Debug use only
                XDocument xmlDoc = new XDocument(
                    new XDeclaration("1.0", "utf-8", "yes"),
                    new XComment(xmlFileName + " XML File for " + ProjectName),
                    new XElement("ROOT"));
                xmlDoc.Save(xmlFilePath);
                pgtReturnMsg = "XML File Created";
            }
            else
            {
                pgtReturnMsg = "XML File Already Exists";
            }
            return pgtReturnMsg;
        }
        public static string UpdateGtbCapInfoXml(string elName, string attValue)
        {
            string pgtReturnMsg = string.Empty;
            if (!File.Exists(ThinAppCaptureDir + gtbTaCaptureInfoXml))
                CreateGtbXml(ThinAppCaptureDir + gtbTaCaptureInfoXml, gtbTaCaptureInfoXml);
            XDocument xmlDoc = XDocument.Load(ThinAppCaptureDir + gtbTaCaptureInfoXml);
            XElement el = xmlDoc.Root.Element(elName);
            if (el != null)
                el.Value = DateTime.Now.ToString("MMMM dd, yyyy");
            else
            {
                XElement elNew = xmlDoc.Root;
                elNew.Add(new XElement(elName,
                    new XAttribute("Name", attValue), DateTime.Now));
            }
            xmlDoc.Save(ThinAppCaptureDir + gtbTaCaptureInfoXml);
            return pgtReturnMsg;
        }
        public static DateTime GetGtbCapInfoXmlelement(string elName)
        {
            DateTime elValue;
            XDocument xmlDoc = XDocument.Load(ThinAppCaptureDir + gtbTaCaptureInfoXml);
            XElement el = xmlDoc.Root.Element(elName);
                elValue = Convert.ToDateTime(el.Value);

            return elValue;
        }

        #region ThinApp XML Methods
        public static void GetThinAppSettings()
        {
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + @"\gtbConfig.xml");
            ThinAppPkgIni = new Hashtable();
            ThinAppDelMacroDir = new List<string>();
            string taValue = string.Empty;

            //Gets all the packagie.ini 
            foreach (XElement el in xmlDoc.Root.Element("ThinAppTool").Element("TA_PackageIniSettings").Descendants("TA_PkgIniKeyDef"))
            {
                if (el.Value.Contains("[%"))
                    taValue = GetMacroValue(el.Value);
                else
                    taValue = el.Value;
                ThinAppPkgIni.Add(el.Attribute("Key").Value, taValue);
            }
            foreach (XElement el in xmlDoc.Root.Element("ThinAppTool").Element("TA_PackageIniSettings").Descendants("TA_DelMacroDir"))
            {
                ThinAppDelMacroDir.Add(@"%" + el.Attribute("Dir").Value + @"%");
            }
        }
        public static string GetMacroValue(string gtbMacroValue)
        {
            string[] envMacro;
            int macroStart = gtbMacroValue.IndexOf('[');
            int macroEnd = gtbMacroValue.LastIndexOf(']');
            string macroValue = gtbMacroValue.Substring(macroStart, macroEnd - macroStart + 1);

            switch (macroValue.ToUpper())
            {
                case "[$PACKAGENAMENOTA$]":
                    macroValue = gtbMacroValue.Replace(macroValue, (clsMain.PackageName.Contains("TA")
                        ? clsMain.PackageName.Remove(clsMain.PackageName.IndexOf("TA"))
                        : clsMain.PackageName));
                    break;
                case "[$GTBTOOLS$]":
                    envMacro = gtbMacroValue.Split(']');
                    macroValue = GTBTOOLSShare.EndsWith("\\") ? GTBTOOLSShare + envMacro[1] : GTBTOOLSShare + "\\" + envMacro[1];
                    break;
                default: //System Environment Variable Collection [%MacroName%]
                    macroStart = gtbMacroValue.IndexOf('[') + 2;
                    macroEnd = gtbMacroValue.LastIndexOf(']') - 2;
                    envMacro = gtbMacroValue.Split(']');
                    macroValue = Environment.GetEnvironmentVariable(gtbMacroValue.Substring(macroStart, macroEnd - macroStart + 1)) +
                        (envMacro[1].StartsWith("\\") ? envMacro[1] : "\\" + envMacro[1]);
                    break;
            }

            return macroValue;
        }
        #endregion

        public static void GetServiceAccounts()
        {
            Hashtable lstClients = new Hashtable();
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement client in xmlDoc.Root.Elements("ServiceAccounts").Elements("Service"))
            {
                lstClients.Add(client.Attribute("Client").Value, client.Attribute("UserID").Value + " " + client.Value);
            }
            ClientList = lstClients;
        }
        public static void GetADSettings()
        {
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            foreach (XElement elData in xmlDoc.Root.Elements("AD_Settings"))
            {
                ADMethodsAccountManagement.sDomain = elData.Element("DomainName").Value;
                ADMethodsAccountManagement.sDefaultRootOU =
                signToolExe = GTBTOOLSShare + @"SignTool\" + elData.Attribute("ExeFile").Value;
                pfxFileName = elData.Attribute("PfxFile").Value;
                signPW = elData.Attribute("PW").Value;
                signURL = elData.Value;
            }
        }
        public static void GetPrjFileNamelength()
        {
            XDocument xmlDoc = XDocument.Load(Application.StartupPath + "\\gtbConfig.xml");
            var el = xmlDoc.Root.Element("ProjectFileNameLength").Value;
            ProjectFileNameLength = Convert.ToInt32(el);

        }
        #endregion

        #region ThinApp Build Executables
        public static void MoveToInstallDir(string fromDirectory)
        {
            //DateTime date = new DateTime();
            // if (!clsFileSys.CheckDirectoryEmpty(clsMain.InstallHorizonDir) && !clsFileSys.CheckDirectoryEmpty(clsMain.InstallThinAppDir))

            if (!clsFileSys.CheckDirectoryEmpty(fromDirectory))
            {
                DirectoryInfo BinDir = new DirectoryInfo(fromDirectory);
                foreach (FileInfo ofile in BinDir.GetFiles())
                {
                    if (!ofile.Name.ToLower().EndsWith(".tvr"))
                        if (clsMain.HorizonEnabled == true)
                            clsFileSys.MoveFile(ofile.FullName, clsMain.InstallDir + @"Horizon\" + ofile.Name);
                        else
                            clsFileSys.MoveFile(ofile.FullName, clsMain.InstallDir + @"ThinApp\" + ofile.Name);
                    if (clsFileSys.CheckDirectoryEmpty(clsMain.ThinAppBinDir))
                        clsFileSys.EmptyDirectory(BinDir, false);
                }
            }
            else
                MessageBox.Show("Directroy is Empty!", "ThinAppBinDir - File Check:", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }
        public static void TA_Build(string taTargetDir)
        {
            try
            {
                //if (clsMain.DebugMode)
                //    MessageBox.Show("Selected ThinApp Version Path :" + clsMain.ThinAppVregToolExe);

                DirectoryInfo binDir = new DirectoryInfo(taTargetDir);
                clsFileSys.EmptyDirectory(binDir);
                clsExtProc.RunApp("vregtool", clsMain.ThinAppVregToolExe, taTargetDir + "Package.ro.tvr "
                    + "ImportDir " + clsMain.WrkSpcSourceDrvLtr, true);
                clsExtProc.RunApp("vftool", clsMain.ThinAppVfToolExe, taTargetDir + "Package.ro.tvr "
                    + "ImportDir " + clsMain.WrkSpcSourceDrvLtr, true);
                clsExtProc.RunApp("tlink", clsMain.ThinAppTlinkToolExe, clsMain.WrkSpcSourceDrvLtr + "Package.ini "
                    + "-OutDir " + taTargetDir, true);
                //Delete temp files after build has completed
                clsFileSys.DeleteFilesbyExt(taTargetDir, "tvr");
                clsFileSys.DeleteFilesbyExt(taTargetDir, "thfd");
                clsCfgINI.SetKey("BuildOptions", "UsedBuildVersion", clsMain.ThinAppUsedVer.Substring(clsMain.ThinAppUsedVer.IndexOf("v")));
                clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
                clsMain.ThinAppBinDirMove = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ThinApp Error:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clsMain.ThinAppBinDirMove = false;
            }
            finally
            {
                //clsFileSys.DisconnectDrive(clsMain.WrkSpcSourceDrvLtr, true, false);
                //this.Close();
            }
        }
        #endregion

        public static string GetGenGUID()
        {
            return "{" + Guid.NewGuid().ToString() + "}";
        }
        public static string pgtRegEx(string sPackageName)
        {
            var MyMatches = default(MatchCollection);
            var MyRegex = new Regex("[^A-Za-z0-9._]");
            //var MatchSuccess = default(Match);
            var sFoundChar = "";

            MyMatches = MyRegex.Matches(sPackageName);
            //Search for all the chars in the string
            foreach (var MatchSuccess in MyMatches)
            {
                if (MatchSuccess.ToString() == " ")
                {
                    sFoundChar = "[WhiteSpace(s)]" + MatchSuccess;
                }
                else
                {
                    sFoundChar = sFoundChar + " " + MatchSuccess;
                }
            }

            return sFoundChar;
        }
        public static void Bail(int exitCode)
        {
            Application.Exit();
        }

    }
    public class clsExtProc //Processes
    {
        static Process oProc = new Process();

        public static void killProcess(string procName)
        {
            try
            {
                Process[] proc = Process.GetProcessesByName(procName);
                foreach (Process pName in proc)
                {
                    pName.Kill();
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }
        private static Boolean CheckRunningProcesses(string procName)
        {
            int procCount;
            try
            {
                int procStatus = Process.GetProcessesByName(procName).GetUpperBound(0) + 1;
                switch (procName.ToUpper())
                {
                    case "MSIEXEC":
                        procCount = 1;
                        break;
                    default:
                        procCount = 0;
                        break;
                }
                if (procStatus > procCount)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }
        public static void RunApp(string procName, string srcPath, string cmdLine = "", Boolean waitForExit = true,
            ProcessWindowStyle procWindowStyle = ProcessWindowStyle.Normal)
        {
            string ErrExitCode = string.Empty;
            procName = procName.Replace(".exe", "");
            oProc.StartInfo.FileName = srcPath;
            oProc.StartInfo.Arguments = cmdLine;
            oProc.StartInfo.WindowStyle = procWindowStyle;
            //oProc.StartInfo.WorkingDirectory = appExe.Substring(0, appExe.LastIndexOf('\\') +1);
            oProc.StartInfo.CreateNoWindow = false;
            try
            {
                oProc.Start();
                //oProc.WaitForInputIdle();
                //oProc.WaitForExit();
                //if (!oProc.HasExited)
                //    System.Threading.Thread.Sleep(250);
                //else
                if (waitForExit == true)
                {
                    Boolean procStatus = CheckRunningProcesses(procName);
                    do
                    {
                        procStatus = CheckRunningProcesses(procName);
                        System.Threading.Thread.Sleep(250);
                    }
                    while (procStatus == true);
                    if (oProc.ExitCode != 0)
                    {
                        throw new Exception(String.Format("Process '{0} {1}' ExitCode was {2}", procName, cmdLine, oProc.ExitCode + "\r\n\r\n"));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrExitCode = ex.Message;
                throw new Exception(String.Format("Process '{0} {1}' ExitCode was {2}", procName, cmdLine, oProc.ExitCode + "\r\n\r\n"));
            }
            finally
            {
                oProc.Close();
            }
        }
        public static void RunApp(string procName, string wrkDirectory, string appExe, string cmdLine = "", Boolean waitForExit = true,
            ProcessWindowStyle procWindowStyle = ProcessWindowStyle.Normal)
        {
            procName = procName.Replace(".exe", "");
            oProc.StartInfo.FileName = wrkDirectory + appExe;
            oProc.StartInfo.Arguments = cmdLine;
            oProc.StartInfo.WindowStyle = procWindowStyle;
            oProc.StartInfo.WorkingDirectory = wrkDirectory;
            oProc.StartInfo.CreateNoWindow = false;
            try
            {
                oProc.Start();
                if (waitForExit == true)
                {
                    Boolean procStatus = CheckRunningProcesses(procName);
                    do
                    {
                        procStatus = CheckRunningProcesses(procName);
                        System.Threading.Thread.Sleep(250);
                    }
                    while (procStatus == true);
                    if (oProc.ExitCode != 0)
                    {
                        throw new Exception(String.Format("Process '{0} {1}' ExitCode was {2}", procName, cmdLine, oProc.ExitCode));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message);
            }
            finally
            {
                oProc.Close();
            }
        }
        public static void RunExplorer(string sExplorerPath)
        {
            Process.Start(new ProcessStartInfo("explorer.exe", sExplorerPath));
        }
        public static int vmRun(string vmRunPath, string cmdLine = "")
        {
            int vmRunExitCode = 0;
            bool waitForExit = true;
            string procName = "vmrun";
            oProc.StartInfo.FileName = vmRunPath;
            oProc.StartInfo.Arguments = cmdLine;
            oProc.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
            oProc.StartInfo.CreateNoWindow = false;

            oProc.Start();
            if (waitForExit == true)
            {
                Boolean procStatus = CheckRunningProcesses(procName);
                do
                {
                    procStatus = CheckRunningProcesses(procName);
                    System.Threading.Thread.Sleep(1000);
                }
                while (procStatus == true);
                if (oProc.ExitCode != 0)
                {
                    vmRunExitCode = oProc.ExitCode;
                }
            }
            oProc.Close();

            return vmRunExitCode;
        }
    }
    namespace ADMethods
    {
        /// <summary>
        /// http://www.codeproject.com/Articles/90142/Everything-in-Active-Directory-via-C-NET-3-5-Using
        /// </summary>
        public class ADMethodsAccountManagement
        {
            #region Variables

            public static string sDomain { get; set; }
            public static string sDefaultOU = "OU=Test Users,OU=Test,DC=test,DC=com";
            public static string sDefaultRootOU = "DC=test,DC=com";
            public static string sServiceUser = @"ServiceUser";
            public static string sServicePassword = "ServicePassword";

            #endregion
            #region Get AD Group SID
            //public string GetADGroupSID(string DomainName, string ADGroupName)
            //{
            //    // set up domain context
            //    PrincipalContext ctx = new PrincipalContext(ContextType.Domain);
            //    // find your group - by group name, group DN, SAM Account Name - whatever you like! 
            //    // This is **NOT** limited to just SAM AccountName!
            //    GroupPrincipal group = GroupPrincipal.FindByIdentity(ctx, ADGroupName);

            //    if (group != null)
            //    {
            //        // this gives you the variable of type "SecurityIdentifier" to be used in your 
            //        // call to "IsInRole" ....
            //        SecurityIdentifier groupSid = group.Sid;
            //        string groupSidSDDL = groupSid.Value;
            //    }
            //}

            #endregion
            #region Validate Methods

            /// <summary>
            /// Validates the username and password of a given user
            /// </summary>
            /// <param name="sUserName">The username to validate</param>
            /// <param name="sPassword">The password of the username to validate</param>
            /// <returns>Returns True of user is valid</returns>
            public bool ValidateCredentials(string sUserName, string sPassword)
            {
                PrincipalContext oPrincipalContext = GetPrincipalContext();
                return oPrincipalContext.ValidateCredentials(sUserName, sPassword);
            }

            /// <summary>
            /// Checks if the User Account is Expired
            /// </summary>
            /// <param name="sUserName">The username to check</param>
            /// <returns>Returns true if Expired</returns>
            public bool IsUserExpired(string sUserName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                if (oUserPrincipal.AccountExpirationDate != null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }

            /// <summary>
            /// Checks if user exists on AD
            /// </summary>
            /// <param name="sUserName">The username to check</param>
            /// <returns>Returns true if username Exists</returns>
            public bool IsUserExisiting(string sUserName)
            {
                if (GetUser(sUserName) == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }

            /// <summary>
            /// Checks if user account is locked
            /// </summary>
            /// <param name="sUserName">The username to check</param>
            /// <returns>Returns true of Account is locked</returns>
            public bool IsAccountLocked(string sUserName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                return oUserPrincipal.IsAccountLockedOut();
            }
            #endregion

            #region Search Methods

            /// <summary>
            /// Gets a certain user on Active Directory
            /// </summary>
            /// <param name="sUserName">The username to get</param>
            /// <returns>Returns the UserPrincipal Object</returns>
            public UserPrincipal GetUser(string sUserName)
            {
                PrincipalContext oPrincipalContext = GetPrincipalContext();

                UserPrincipal oUserPrincipal =
                   UserPrincipal.FindByIdentity(oPrincipalContext, sUserName);
                return oUserPrincipal;
            }

            /// <summary>
            /// Gets a certain group on Active Directory
            /// </summary>
            /// <param name="sGroupName">The group to get</param>
            /// <returns>Returns the GroupPrincipal Object</returns>
            public GroupPrincipal GetGroup(string sGroupName)
            {
                PrincipalContext oPrincipalContext = GetPrincipalContext();

                GroupPrincipal oGroupPrincipal =
                   GroupPrincipal.FindByIdentity(oPrincipalContext, sGroupName);
                return oGroupPrincipal;
            }

            #endregion

            #region User Account Methods

            /// <summary>
            /// Sets the user password
            /// </summary>
            /// <param name="sUserName">The username to set</param>
            /// <param name="sNewPassword">The new password to use</param>
            /// <param name="sMessage">Any output messages</param>
            public void SetUserPassword(string sUserName, string sNewPassword, out string sMessage)
            {
                try
                {
                    UserPrincipal oUserPrincipal = GetUser(sUserName);
                    oUserPrincipal.SetPassword(sNewPassword);
                    sMessage = "";
                }
                catch (Exception ex)
                {
                    sMessage = ex.Message;
                }
            }

            /// <summary>
            /// Enables a disabled user account
            /// </summary>
            /// <param name="sUserName">The username to enable</param>
            public void EnableUserAccount(string sUserName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                oUserPrincipal.Enabled = true;
                oUserPrincipal.Save();
            }

            /// <summary>
            /// Force disabling of a user account
            /// </summary>
            /// <param name="sUserName">The username to disable</param>
            public void DisableUserAccount(string sUserName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                oUserPrincipal.Enabled = false;
                oUserPrincipal.Save();
            }

            /// <summary>
            /// Force expire password of a user
            /// </summary>
            /// <param name="sUserName">The username to expire the password</param>
            public void ExpireUserPassword(string sUserName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                oUserPrincipal.ExpirePasswordNow();
                oUserPrincipal.Save();
            }

            /// <summary>
            /// Unlocks a locked user account
            /// </summary>
            /// <param name="sUserName">The username to unlock</param>
            public void UnlockUserAccount(string sUserName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                oUserPrincipal.UnlockAccount();
                oUserPrincipal.Save();
            }

            /// <summary>
            /// Creates a new user on Active Directory
            /// </summary>
            /// <param name="sOU">The OU location you want to save your user</param>
            /// <param name="sUserName">The username of the new user</param>
            /// <param name="sPassword">The password of the new user</param>
            /// <param name="sGivenName">The given name of the new user</param>
            /// <param name="sSurname">The surname of the new user</param>
            /// <returns>returns the UserPrincipal object</returns>
            public UserPrincipal CreateNewUser(string sOU,
               string sUserName, string sPassword, string sGivenName, string sSurname)
            {
                if (!IsUserExisiting(sUserName))
                {
                    PrincipalContext oPrincipalContext = GetPrincipalContext(sOU);

                    UserPrincipal oUserPrincipal = new UserPrincipal
                       (oPrincipalContext, sUserName, sPassword, true /*Enabled or not*/);

                    //User Log on Name
                    oUserPrincipal.UserPrincipalName = sUserName;
                    oUserPrincipal.GivenName = sGivenName;
                    oUserPrincipal.Surname = sSurname;
                    oUserPrincipal.Save();

                    return oUserPrincipal;
                }
                else
                {
                    return GetUser(sUserName);
                }
            }

            /// <summary>
            /// Deletes a user in Active Directory
            /// </summary>
            /// <param name="sUserName">The username you want to delete</param>
            /// <returns>Returns true if successfully deleted</returns>
            public bool DeleteUser(string sUserName)
            {
                try
                {
                    UserPrincipal oUserPrincipal = GetUser(sUserName);

                    oUserPrincipal.Delete();
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            #endregion

            #region Group Methods

            /// <summary>
            /// Creates a new group in Active Directory
            /// </summary>
            /// <param name="sOU">The OU location you want to save your new Group</param>
            /// <param name="sGroupName">The name of the new group</param>
            /// <param name="sDescription">The description of the new group</param>
            /// <param name="oGroupScope">The scope of the new group</param>
            /// <param name="bSecurityGroup">True is you want this group 
            /// to be a security group, false if you want this as a distribution group</param>
            /// <returns>Returns the GroupPrincipal object</returns>
            public GroupPrincipal CreateNewGroup(string sOU, string sGroupName,
               string sDescription, GroupScope oGroupScope, bool bSecurityGroup)
            {
                PrincipalContext oPrincipalContext = GetPrincipalContext(sOU);

                GroupPrincipal oGroupPrincipal = new GroupPrincipal(oPrincipalContext, sGroupName);
                oGroupPrincipal.Description = sDescription;
                oGroupPrincipal.GroupScope = oGroupScope;
                oGroupPrincipal.IsSecurityGroup = bSecurityGroup;
                oGroupPrincipal.Save();

                return oGroupPrincipal;
            }

            /// <summary>
            /// Adds the user for a given group
            /// </summary>
            /// <param name="sUserName">The user you want to add to a group</param>
            /// <param name="sGroupName">The group you want the user to be added in</param>
            /// <returns>Returns true if successful</returns>
            public bool AddUserToGroup(string sUserName, string sGroupName)
            {
                try
                {
                    UserPrincipal oUserPrincipal = GetUser(sUserName);
                    GroupPrincipal oGroupPrincipal = GetGroup(sGroupName);
                    if (oUserPrincipal == null || oGroupPrincipal == null)
                    {
                        if (!IsUserGroupMember(sUserName, sGroupName))
                        {
                            oGroupPrincipal.Members.Add(oUserPrincipal);
                            oGroupPrincipal.Save();
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            /// <summary>
            /// Removes user from a given group
            /// </summary>
            /// <param name="sUserName">The user you want to remove from a group</param>
            /// <param name="sGroupName">The group you want the user to be removed from</param>
            /// <returns>Returns true if successful</returns>
            public bool RemoveUserFromGroup(string sUserName, string sGroupName)
            {
                try
                {
                    UserPrincipal oUserPrincipal = GetUser(sUserName);
                    GroupPrincipal oGroupPrincipal = GetGroup(sGroupName);
                    if (oUserPrincipal == null || oGroupPrincipal == null)
                    {
                        if (IsUserGroupMember(sUserName, sGroupName))
                        {
                            oGroupPrincipal.Members.Remove(oUserPrincipal);
                            oGroupPrincipal.Save();
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            /// <summary>
            /// Checks if user is a member of a given group
            /// </summary>
            /// <param name="sUserName">The user you want to validate</param>
            /// <param name="sGroupName">The group you want to check the 
            /// membership of the user</param>
            /// <returns>Returns true if user is a group member</returns>
            public bool IsUserGroupMember(string sUserName, string sGroupName)
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                GroupPrincipal oGroupPrincipal = GetGroup(sGroupName);

                if (oUserPrincipal == null || oGroupPrincipal == null)
                {
                    return oGroupPrincipal.Members.Contains(oUserPrincipal);
                }
                else
                {
                    return false;
                }
            }

            /// <summary>
            /// Gets a list of the users group memberships
            /// </summary>
            /// <param name="sUserName">The user you want to get the group memberships</param>
            /// <returns>Returns an arraylist of group memberships</returns>
            public ArrayList GetUserGroups(string sUserName)
            {
                ArrayList myItems = new ArrayList();
                UserPrincipal oUserPrincipal = GetUser(sUserName);

                PrincipalSearchResult<Principal> oPrincipalSearchResult = oUserPrincipal.GetGroups();

                foreach (Principal oResult in oPrincipalSearchResult)
                {
                    myItems.Add(oResult.Name);
                }
                return myItems;
            }

            /// <summary>
            /// Gets a list of the users authorization groups
            /// </summary>
            /// <param name="sUserName">The user you want to get authorization groups</param>
            /// <returns>Returns an arraylist of group authorization memberships</returns>
            public ArrayList GetUserAuthorizationGroups(string sUserName)
            {
                ArrayList myItems = new ArrayList();
                UserPrincipal oUserPrincipal = GetUser(sUserName);

                PrincipalSearchResult<Principal> oPrincipalSearchResult =
                           oUserPrincipal.GetAuthorizationGroups();

                foreach (Principal oResult in oPrincipalSearchResult)
                {
                    myItems.Add(oResult.Name);
                }
                return myItems;
            }

            #endregion

            #region Helper Methods

            /// <summary>
            /// Gets the base principal context
            /// </summary>
            /// <returns>Returns the PrincipalContext object</returns>
            public PrincipalContext GetPrincipalContext()
            {
                PrincipalContext oPrincipalContext = new PrincipalContext
                   (ContextType.Domain, sDomain, sDefaultOU, ContextOptions.SimpleBind,
                   sServiceUser, sServicePassword);
                return oPrincipalContext;
            }

            /// <summary>
            /// Gets the principal context on specified OU
            /// </summary>
            /// <param name="sOU">The OU you want your Principal Context to run on</param>
            /// <returns>Returns the PrincipalContext object</returns>
            public PrincipalContext GetPrincipalContext(string sOU)
            {
                PrincipalContext oPrincipalContext =
                   new PrincipalContext(ContextType.Domain, sDomain, sOU,
                   ContextOptions.SimpleBind, sServiceUser, sServicePassword);
                return oPrincipalContext;
            }

            #endregion
        }
    }
}
