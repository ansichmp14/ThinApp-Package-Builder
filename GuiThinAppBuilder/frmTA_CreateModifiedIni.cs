using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuiThinAppBuilder
{
    public partial class frmTA_CreateModifiedIni : Form
    {
        Array Sections;
        DialogResult pgtResult = new DialogResult();
        //int pgtReturnErr;
        string[] ViewColStr = new string[2];
        string taSuggestedIniFilePath = string.Empty;
        string taModifiedIniFilePath = string.Empty;
        string taCaptureDrvLtr = string.Empty;
        string taSrcDrvLtr = string.Empty;
        static bool DirectoyIsolationMode = false;
        static bool VirtIE6EntryPoint = false;

        public frmTA_CreateModifiedIni(bool DirIsolationMode, bool VirtIE6EntryPointUsed)
        {
            InitializeComponent();
            DirectoyIsolationMode = DirIsolationMode;
            VirtIE6EntryPoint = VirtIE6EntryPointUsed;
            ltvUserEntryPoints.View = View.Details;
            ltvUserEntryPoints.Width += clsMain.ProjectFileNameLength;
            ltvUserEntryPoints.Columns.Add("Sections", 180 + clsMain.ProjectFileNameLength, HorizontalAlignment.Left);
            ltvUserEntryPoints.Columns.Add("Executable_Path", ltvUserEntryPoints.Size.Width - 10, HorizontalAlignment.Left);
        }
        private void frmTA_CreateModifiedIni_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new System.Drawing.Size(this.Size.Width + clsMain.ProjectFileNameLength, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width + clsMain.ProjectFileNameLength, this.Size.Height);

            taCaptureDrvLtr = clsFileSys.MapAvailableDrive("ThinAppCaptureDir", clsMain.ThinAppCaptureDir, false);
            taSrcDrvLtr = clsFileSys.MapAvailableDrive("WrkSpcSourceDir", clsMain.WrkSpcSourceDir, false);
            taSuggestedIniFilePath = taCaptureDrvLtr + clsMain.ThinAppSuggestedIniFile;
            taModifiedIniFilePath = taCaptureDrvLtr + clsMain.ThinAppModifiedIniFile;

            //ThinApp Suite Settings
            if (clsMain.DebugMode)
                MessageBox.Show("Suggested.ini Path: " + taSuggestedIniFilePath + "/r/n Modified.ini Path: " + taModifiedIniFilePath, "DebugMsg - TA Suite Settings:", MessageBoxButtons.OK, MessageBoxIcon.Information);


            clsCfgINI.IniFile(taSuggestedIniFilePath);
            Sections = clsCfgINI.GetSections();
            foreach (string Section in Sections)
            {
                if (Section.ToLower().Contains(".exe") | Section.ToLower().Contains(".dat")
                    & !(Section.ToLower().Contains("HeaderComments")))
                {
                    ViewColStr[0] = Section;
                    ViewColStr[1] = clsCfgINI.GetKey(Section, "Source");
                    ListViewItem x = new ListViewItem(ViewColStr);
                    if (Section.ToLower().Contains("cmd.exe") | Section.ToLower().Contains("regedit.exe")
                        | Section.ToLower().Contains("iexplore.exe"))
                    {
                        x.Text = Section;
                        x.ForeColor = Color.DarkRed;
                        x.Checked = true;
                    }
                    else if (Section.ToLower().Contains("virtie6.exe"))
                    {
                        x.Text = Section;
                        x.ForeColor = Color.DarkGreen;
                        x.Checked = true;
                    }
                    else if (Section.ToLower().Contains(".dat"))
                    {
                        x.Text = Section;
                        x.ForeColor = Color.SlateGray;
                        x.Checked = true;
                    }
                    else if (clsCfgINI.GetKey(Section, "shortcuts") == string.Empty)
                    {
                        x.Text = Section;
                        x.ForeColor = Color.DarkBlue;
                    }
                    else
                    {
                        x.Text = Section;
                        x.ForeColor = Color.DarkGreen;
                        x.Checked = true;
                    }
                    ltvUserEntryPoints.Items.Add(x);
                }
            }
        }

        #region Button Controls
        private void btnTAOption_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnTAOption_OK_Click(object sender, EventArgs e)
        {
            string BuildOptionsSec = "BuildOptions";
            string DatShortcutName = string.Empty;
            string SectionName = string.Empty;
            //clsMain.GetPkgStructureDir();

            ///
            /// You must put the Keys in the order that they are placed in the INI file.
            ///
            #region [Compression] Section Modification
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "COMPRESSION")
                {
                    clsCfgINI.SetKey("Compression", "CompressionType", item.Value.ToString(), false);
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = Compression / " + " Key = CompressionType / Value = " + item.Value.ToString(), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            #endregion
            #region [Isolation] Section Modification
            if (DirectoyIsolationMode)
            {
                if (clsMain.DebugMode)
                    MessageBox.Show("Secetion = Isolation / " + " Key = DirectoryIsolationMode / Value = WriteCopy", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clsCfgINI.SetKey("Isolation", "DirectoryIsolationMode", "WriteCopy");
            }
            else
            {
                if (clsMain.DebugMode)
                    MessageBox.Show("Secetion = Isolation / " + " Key = DirectoryIsolationMode / Value = Merged", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clsCfgINI.SetKey("Isolation", "DirectoryIsolationMode", "Merged");
            }
            #endregion
            #region [BuildOptions] Section Modification
            //-------- MSI Parameters ----------
            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIFilename / Value = " + clsMain.PackageName + ".msi", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "MSIFilename", clsMain.PackageName + ".msi", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIManufacturer / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIManufacturer");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIManufacturer / Value = " + clsMain.VendorName, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "MSIManufacturer", clsMain.VendorName);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIProductVersion / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIProductVersion");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIDefaultInstallAllUsers / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIDefaultInstallAllUsers");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / Key = MSIRequireElevatedPrivileges / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIRequireElevatedPrivileges");

            if (clsMain.PkgstructureID != 0)
            {
                if (clsMain.DebugMode)
                    MessageBox.Show("Secetion = " + BuildOptionsSec + " / Key = MSIInstallDirectory / Value = ThinApps\\" + clsMain.PkgDirStructurePath.TrimEnd('\\'), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clsCfgINI.SetKey(BuildOptionsSec, "MSIInstallDirectory", @"ThinApps\" + clsMain.PkgDirStructurePath.TrimEnd('\\'), true);
            }
            else
            {
                if (clsMain.DebugMode)
                    MessageBox.Show("Secetion = " + BuildOptionsSec + " / Key = MSIInstallDirectory / Value = ThinApps\\" + clsMain.PackageName, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clsCfgINI.SetKey(BuildOptionsSec, "MSIInstallDirectory", @"ThinApps\" + clsMain.PackageName, true);
            }

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIInstallDirectory / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIInstallDirectory");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIUpgradeCode / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIUpgradeCode");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSICompressionType / Value = None", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "MSICompressionType", "None", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSICompressionType / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSICompressionType");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIStreaming / Value = 1", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "MSIStreaming", "1", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIStreaming / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIStreaming");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = MSIArpProductIcon / UnCommentKey", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.UnCommentKey(BuildOptionsSec, "MSIArpProductIcon");

            //-------- Horizon Parameters ----------

            clsCfgINI.SetKey(BuildOptionsSec, "AppID", "GenGUID", "", "OutDir", false);
            clsCfgINI.SetKey(BuildOptionsSec, "VersionID", "1", "AppID", "", false);
            clsCfgINI.SetKey(BuildOptionsSec, "NotificationDlls", "HorizonPlugin.dll", "VersionID", "", true);
            clsCfgINI.SetKey(BuildOptionsSec, "------------ Horizon Parameters --------------", "", "OutDir", true);

            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "HORIZONORGURL")
                {
                    clsCfgINI.SetKey(BuildOptionsSec, "HorizonOrgUrl", item.Value.ToString(), "NotificationDlls", "", true);
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = BuildOptions / " + " Key = HorizonOrgUrl / Value = " + item.Value.ToString(), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            //-------- AppSync Parameters ----------
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "APPSYNCWARNINGMESSAGE")
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = AppSyncWarningMessage / Value = " + item.Value.ToString(), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clsCfgINI.SetKey(BuildOptionsSec, "AppSyncWarningMessage", item.Value.ToString(), "AppSyncWarningMessage", true);
                }
            }
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "APPSYNCEXPIREMESSAGE")
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = AppSyncExpireMessage / Value = " + item.Value.ToString(), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clsCfgINI.SetKey(BuildOptionsSec, "AppSyncExpireMessage", item.Value.ToString(), "AppSyncExpireMessage", true);
                }
            }

            //-------- Parameters used only during Setup Capture  ----------
            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = UsedBuildVersion / Value = 0.0", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "UsedBuildVersion", "0.0", "CapturedUsingVersion");

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = SuggestedName / Value = " + clsMain.PackageName, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "SuggestedName", clsMain.PackageName);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = OriginalSnapshot / Value = " + clsMain.ThinAppPreScanFilePath, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "OriginalSnapshot", clsMain.ThinAppPreScanFilePath);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = DestinationSnapshot / Value = " + clsMain.ThinAppPostScanFilePath, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "DestinationSnapshot", clsMain.ThinAppPostScanFilePath);
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "ACCESSDENIEDMSG")
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = AccessDeniedMsg / Value = " + item.Value.ToString(), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clsCfgINI.SetKey(BuildOptionsSec, "AccessDeniedMsg", item.Value.ToString(), "AccessDeniedMsg", false);
                }
            }

            //-------- General Purpose Parameters  ----------
            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = SandboxName / Value = " + clsMain.PackageName, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "SandboxName", clsMain.PackageName);
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "SANDBOXPATH")
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = SandboxPath / Value = " + item.Value.ToString(), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clsCfgINI.SetKey(BuildOptionsSec, "SandboxPath", item.Value.ToString(), "SandboxName", false);
                }
            }
            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = InventoryName / Value = " + clsMain.ThinAppInventoryName, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "InventoryName", clsMain.ThinAppInventoryName);
            #region Premitted Groups
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "PERMITTEDGROUPS")
                {
                    if (clsMain.DebugMode)
                    {
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = PermittedGroups / Value = " + (item.Value.ToString().Contains("[$PackageNameNoTA$]")
                           ? item.Value.ToString().Replace("[$PackageNameNoTA$]", clsMain.PackageName.Substring(0, clsMain.PackageName.LastIndexOf("TA")))
                           : item.Value.ToString()), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    clsCfgINI.SetKey(BuildOptionsSec, "PermittedGroups", item.Value.ToString().Contains("[$PackageNameNoTA$]")
                        ? item.Value.ToString().Replace("[$PackageNameNoTA$]",
                        clsMain.PackageName.Substring(0, clsMain.PackageName.LastIndexOf("TA")))
                        : item.Value.ToString(), true);
                }
            }
            #endregion
            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = LogPath / Value = " + clsMain.WrkSpcLogDir, "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "LogPath", clsMain.WrkSpcLogDir, "UsedBuildVersion", false);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = VirtualizeExternalOutOfProcessCOM / Value = 0", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "VirtualizeExternalOutOfProcessCOM", "0", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = NetRelaunch / Value = 0", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "NetRelaunch", "0", "VirtualizeExternalOutOfProcessCOM", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = UACRequestedPrivilegesLevel / Value = RequireAdministrator", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "UACRequestedPrivilegesLevel", "RequireAdministrator", "NetRelaunch", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = UACRequestedPrivilegesUiAccess / Value = False", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "UACRequestedPrivilegesUiAccess", "False", "UACRequestedPrivilegesLevel", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = ExternalCOMObjects / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "ExternalCOMObjects", "", "UACRequestedPrivilegesUiAccess", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = ExternalDLLs / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "ExternalDLLs", "", "ExternalCOMObjects", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = ForcedVirtualLoadPaths / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "ForcedVirtualLoadPaths", "", "ExternalDLLs", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = SandboxCOMObjects / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "SandboxCOMObjects", "", "ForcedVirtualLoadPaths", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = AllowExternalKernelModeServices / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "AllowExternalKernelModeServices", "", "SandboxCOMObjects", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = AllowExternalProcessModifications / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "AllowExternalProcessModifications", "", "AllowExternalKernelModeServices", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = AllowUnsupportedExternalChildProcesses / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "AllowUnsupportedExternalChildProcesses", "", "AllowExternalProcessModifications", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = ChildProcessEnvironmentDefault / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "ChildProcessEnvironmentDefault", "", "AllowUnsupportedExternalChildProcesses", true);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = ChildProcessEnvironmentExceptions / Value = ", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "ChildProcessEnvironmentExceptions", "", "ChildProcessEnvironmentDefault", true);

            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "OPTIONALAPPLINKS")
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = OptionalAppLinks / Value = " + (item.Value.ToString().ToUpper().Contains("[PROD_PACKAGES]")
                        ? item.Value.ToString().Replace("[PROD_PACKAGES]", clsMain.DevProd_PackagesDir) : item.Value.ToString()), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clsCfgINI.SetKey(BuildOptionsSec, "OptionalAppLinks", item.Value.ToString().ToUpper().Contains("[PROD_PACKAGES]")
                        ? item.Value.ToString().Replace("[PROD_PACKAGES]", clsMain.DevProd_PackagesDir) : item.Value.ToString(), true);
                }
            }
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "REQUIREDAPPLINKS")
                {
                    if (clsMain.DebugMode)
                        MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = RequiredAppLinks / Value = " + (item.Value.ToString().ToUpper().Contains("[PROD_PACKAGES]")
                        ? item.Value.ToString().Replace("[PROD_PACKAGES]", clsMain.DevProd_PackagesDir) : item.Value.ToString()), "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clsCfgINI.SetKey(BuildOptionsSec, "RequiredAppLinks", item.Value.ToString().ToUpper().Contains("[PROD_PACKAGES]")
                        ? item.Value.ToString().Replace("[PROD_PACKAGES]", clsMain.DevProd_PackagesDir) : item.Value.ToString(), true);
                }
            }
            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = Wow64 / Value = 0", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "Wow64", "0", false);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = QualityReportingEnabled / Value = 0", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "QualityReportingEnabled", "0", false);

            if (clsMain.DebugMode)
                MessageBox.Show("Secetion = " + BuildOptionsSec + " / " + " Key = RuntimeEULA / Value = 0", "DebugMsg - clsCfgINI SetKey:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsCfgINI.SetKey(BuildOptionsSec, "RuntimeEULA", "0", "QualityReportingEnabled", true);
            #endregion
            #region [Application Shortcut] Section Modification
            for (int i = 0; i < ltvUserEntryPoints.Items.Count; i++)
            {
                SectionName = ltvUserEntryPoints.Items[i].Text;
                if (SectionName.EndsWith(".dat") & ltvUserEntryPoints.Items[i].Checked)
                {
                    clsCfgINI.SetKey(SectionName, "Disabled", "0");
                    DatShortcutName = SectionName;
                }
                else
                {
                    //Removes non-user shortcut executables
                    if (!ltvUserEntryPoints.Items[i].Checked)
                        clsCfgINI.DeleteSection(SectionName);
                    //Removes DataContainer key and points all shortcut keys to the Dat shortcut, if used.
                    if (SectionName.EndsWith(".exe") & DatShortcutName != "" & ltvUserEntryPoints.Items[i].Checked)
                    {
                        string ReadonlyData = clsCfgINI.GetKey(SectionName, "ReadOnlyData");
                        string ShortcutKey = clsCfgINI.GetKey(SectionName, "Shortcut");
                        if (ReadonlyData != "")
                            clsCfgINI.DeleteKey(SectionName, "ReadOnlyData");
                        if (ShortcutKey == "" || ShortcutKey.EndsWith(".exe") || ShortcutKey.EndsWith(".dat"))
                            clsCfgINI.SetKey(SectionName, "Shortcut", DatShortcutName, "Source", false);
                    }
                    switch (SectionName.ToLower())
                    {
                        case "cmd.exe":
                        case "regedit.exe":
                        case "iexplore.exe":
                            //clsCfgINI.SetKey(BuildOptionsSec, "PermittedGroups", @"");
                            //Not using this parameter in production
                            clsCfgINI.SetKey(SectionName, "Disabled", "0");
                            break;
                        case "virtie6.exe":
                            if (!VirtIE6EntryPoint)
                                clsCfgINI.DeleteSection("VirtIE6.exe");
                            break;
                    }
                }
            }
            //Save Changes to ModifiedProjectini file
            if (File.Exists(taModifiedIniFilePath))
            {
                clsFileSys.BackupFile(taCaptureDrvLtr, clsMain.ThinAppModifiedIniFile);
                clsFileSys.DeleteFile(taModifiedIniFilePath);
            }
            clsCfgINI.WriteIniFile(taModifiedIniFilePath);

            #endregion
            #region Generate ThinApp Source
            if (File.Exists(taModifiedIniFilePath))
            {
                if (File.Exists(taSrcDrvLtr + @"\Build.bat") | File.Exists(taSrcDrvLtr + @"\Package.ini"))
                {
                    pgtResult = MessageBox.Show("Delete current source files?", "Deleting Source:",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (pgtResult == DialogResult.Yes)
                        clsFileSys.EmptyDirectory(new DirectoryInfo(clsMain.WrkSpcSourceDir), false);
                }
                try
                {
                    this.Hide();
                    clsExtProc.RunApp("snapshot", clsMain.ThinAppSnapShotExe, taModifiedIniFilePath + " -GenerateProject " + taSrcDrvLtr, true);
                    if (!Directory.Exists(taSrcDrvLtr + "bin"))
                        clsFileSys.CreateDirectory(taSrcDrvLtr + "bin");
                    if (File.Exists(taSrcDrvLtr + clsMain.ThinAppScriptBkName))
                    {
                        string[] vbsFiles = clsFileSys.GetDirectoryFiles(taSrcDrvLtr, "vbs*");
                        foreach (string vbsFile in vbsFiles)
                        {
                            clsFileSys.BackupFile(taSrcDrvLtr, clsMain.ThinAppScriptBkName);
                        }
                    }
                    else
                        clsFileSys.CopyFile(clsMain.TemplateDir + "ThinAppScript.vbs", taSrcDrvLtr + clsMain.ThinAppScriptBkName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "ERROR:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Modified.Ini File is missing", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            #endregion
            clsFileSys.DisconnectDrive(taSrcDrvLtr, true, false);
            this.Close();
        }
        #endregion

        #region Events
        private void frmTA_CreateModifiedIni_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall)
                e.Cancel = true;
        }
        #endregion
    }
}
