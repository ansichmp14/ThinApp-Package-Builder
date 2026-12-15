using IWshRuntimeLibrary;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuiThinAppBuilder
{
    public partial class frmTA_BuildPkg : Form
    {
        public frmTA_BuildPkg(string BuildType)
        {
            InitializeComponent();
            this.Text = "ThinApp Package Builder:";
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            clsMain.GetThinAppSettings();
            clsMain.ThinAppBuildType = BuildType;
            if (BuildType == "TAHZ")
            {
                ckbTA_EnableHorizon.Enabled = false;
                ckbTA_EnablePermittedGroups.Enabled = false;
                txtTA_HorizonURL.Visible = false;

            }
        }

        private void frmTA_BuildPkg_Load(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(clsMain.WrkSpcSourceDir + "Package.ini"))
                clsCfgINI.IniFile(clsMain.WrkSpcSourceDir + "Package.ini", false);
            txtTA_CaptureVer.Text = clsCfgINI.GetKey("BuildOptions", "CapturedUsingVersion");
            txtTA_BuildVer.Text = clsCfgINI.GetKey("BuildOptions", "UsedBuildVersion");

            //Set default for Package INI entries
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "COMPRESSION")
                {
                    clsMain.CompressionType = item.Value.ToString().ToUpper();
                    if (clsMain.CompressionType == "FAST")
                        ckbTA_Compression.Checked = true;
                    else
                        ckbTA_Compression.Checked = false;
                }
                if (item.Key.ToString().ToUpper() == "MSIFILENAME")
                    ckbTA_BuildMSI.Checked = true;
                if (item.Key.ToString().ToUpper() == "MSICOMPESSIONTYPE")
                {
                    clsMain.MSICompressionType = item.Value.ToString().ToUpper();
                    if (clsMain.MSICompressionType == "FAST")
                        ckbTA_MSICompression.Checked = true;
                    else
                        ckbTA_MSICompression.Checked = false;
                }
                if (item.Key.ToString().ToUpper() == "APPID")
                {
                    clsMain.AppGUID = clsMain.GetGenGUID().ToUpper();
                    string iniAppGUID = clsCfgINI.GetKey("BuildOptions", "AppID");
                    if (iniAppGUID.ToUpper() == "GENGUID" || iniAppGUID.ToUpper() == "GENID")
                        clsCfgINI.SetKey("BuildOptions", "AppID", clsMain.AppGUID, false);
                    else
                        if (!iniAppGUID.Contains("{"))
                        clsMain.AppGUID = "{" + iniAppGUID + "}";
                    else
                        clsMain.AppGUID = iniAppGUID;
                    ckbTA_EnableHorizon.Checked = true;
                }
                if (item.Key.ToString().ToUpper() == "HORIZONORGURL")
                {
                    clsMain.HorizonOrgUrl = item.Value.ToString();
                    if (!string.IsNullOrEmpty(clsMain.HorizonOrgUrl))
                        txtTA_HorizonURL.Text = clsMain.HorizonOrgUrl;
                }
                if (item.Key.ToString().ToUpper() == "WOW64")
                {
                    if (item.Value.ToString().ToUpper() == "1")
                        ckbTA_EnableWow64.Checked = true;
                    else
                        ckbTA_EnableWow64.Checked = false;
                }
                if (item.Key.ToString().ToUpper() == "MSISTREAMING")
                {
                    if (item.Value.ToString().ToUpper() == "1")
                        ckbTA_MSIStream.Checked = true;
                    else
                        ckbTA_MSIStream.Checked = false;
                }
                if (item.Key.ToString().ToUpper() == "PERMITTEDGROUPS")
                {
                    if (!string.IsNullOrEmpty(item.Value.ToString()))
                    {
                        ckbTA_EnablePermittedGroups.Checked = true;
                        txtTA_PermittedGroups.Text = item.Value.ToString();
                    }
                    else
                    {
                        ckbTA_EnablePermittedGroups.Checked = false;
                        txtTA_PermittedGroups.Text = "<Enter AD Groups>";
                    }
                }
            }

            #region populate ThinAppVer ListView
            clsMain.ThinAppVerDirs = new Hashtable();
            ltvTA_BuildSelectVer.Clear();
            ltvTA_BuildSelectVer.View = View.Details;
            ltvTA_BuildSelectVer.Columns.Add("Version(s) Available", 260, HorizontalAlignment.Left);
            foreach (DirectoryInfo ThinAppVerDir in new DirectoryInfo(clsMain.ThinAppToolDir).GetDirectories())
            {
                if (!(ThinAppVerDir.Name.ToUpper().Contains("_THINREG") || ThinAppVerDir.Name.ToUpper().Contains("_PROD")))
                {
                    clsMain.ThinAppVerDirs.Add(ThinAppVerDir.Name, ThinAppVerDir.FullName);
                }
            }

            foreach (DictionaryEntry ThinAppDir in clsMain.ThinAppVerDirs)
            {
                ListViewItem x = new ListViewItem();
                if (ThinAppDir.Key.ToString().ToUpper().Contains("ALPHA-") || ThinAppDir.Key.ToString().ToUpper().Contains("RC-"))
                {
                    x.Text = ThinAppDir.Key.ToString();
                    x.ForeColor = Color.Red;
                }
                else if (ThinAppDir.Key.ToString().ToUpper().Contains("BETA-"))
                {
                    x.Text = ThinAppDir.Key.ToString();
                    x.ForeColor = Color.Blue;
                }
                else if (ThinAppDir.Key.ToString().ToUpper().Contains("AR-"))
                {
                    x.Text = "*" + ThinAppDir.Key.ToString();
                    x.ForeColor = Color.DarkGray;
                }
                else
                {
                    x.Text = ThinAppDir.Key.ToString();
                    x.ForeColor = Color.Green;
                }
                ltvTA_BuildSelectVer.Items.Add(x);
            }
            ltvTA_BuildSelectVer.Sorting = SortOrder.Descending;
            #endregion

        }
        #region Button Controls
        private void btnTA_Cancel_Click(object sender, EventArgs e)
        {
            clsMain.btnBackUsed = true;
            this.Close();
        }
        private void btnTA_Build_Click(object sender, EventArgs e)
        {
            clsMain.WrkSpcSourceDrvLtr = clsFileSys.MapAvailableDrive("ThinAppSource", clsMain.WrkSpcSourceDir, false);
            string taTargetDir = clsMain.WrkSpcSourceDrvLtr + @"bin\";

            //Check for .\AppLink directory in Bin directory
            if (!Directory.Exists(taTargetDir + @"AppLinks\"))
                clsFileSys.CreateDirectory(taTargetDir + "AppLinks");

            if (clsMain.DebugMode)
                MessageBox.Show("TA TargetDir: " + taTargetDir);

            #region Check for VBS file being used
            if (System.IO.File.Exists(clsMain.ThinAppScriptName))
            {
                clsFileSys.BackupFile(clsMain.WrkSpcSourceDir, clsMain.ThinAppScriptName);
                #region Write VBS file Option changes
                if (ckbTA_CtxRmvSbOnExit.Checked)
                    clsFileSys.ModifyLineInFile(@"RemoveSandBoxOnExit\s\d", "RemoveSandBoxOnExit 0", clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName,
                        clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName);
                else
                    clsFileSys.ModifyLineInFile(@"RemoveSandBoxOnExit\s\d", "RemoveSandBoxOnExit 1", clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName,
                        clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName);
                if (ckbTA_AddForcedVirtloadPath.Checked)
                    clsFileSys.ModifyLineInFile(@"AddForcedVirtualLoadPath", @"AddForcedVirtualLoadPath """ + txtTA_AddForcedVirtloadPath.Text + @"""",
                        clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName, clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName);
                else
                    clsFileSys.ModifyLineInFile(@"AddForcedVirtualLoadPath", @"AddForcedVirtualLoadPath" + @"""Place Network root UNC here""",
                        clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName, clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName);
                #endregion
            }
            #endregion
            #region Make Package.ini option changes
            bool IniChange = false;
            if (System.IO.File.Exists(clsMain.ThinAppPkgIniFile))
            {
                //Set CompressionType
                //string CompressionType = clsCfgINI.GetKey("Compression", "CompressionType");
                if (ckbTA_Compression.Checked)
                    clsCfgINI.SetKey("Compression", "CompressionType", "Fast");
                else
                    clsCfgINI.SetKey("Compression", "CompressionType", "None");
                IniChange = true;

                //Set MSICompressionType
                if (ckbTA_MSICompression.Checked)
                {
                    string MSICompressionType = clsCfgINI.GetKey("Compression", "MSICompressionType");
                    clsCfgINI.SetKey("BuildOptions", "MSICompressionType", "Fast");
                }
                else
                    clsCfgINI.SetKey("BuildOptions", "MSICompressionType", "None");
                IniChange = true;

                //Enable/Disable MSI Compile Build
                if (ckbTA_BuildMSI.Checked)
                {
                    string MsiFileNameValue = clsCfgINI.GetKeyName("BuildOptions", "MSIFilename");
                    if (MsiFileNameValue.StartsWith(";"))
                        clsCfgINI.UnCommentKey("BuildOptions", "MSIFilename");
                    IniChange = true;
                }
                //Enable/Disable Horizon Build
                if (ckbTA_EnableHorizon.Checked)
                {
                    //string AppIDValue = clsCfgINI.GetKeyName("BuildOptions", "AppID");
                    //if (AppIDValue.StartsWith(";"))
                    //{
                    //    clsCfgINI.UnCommentKey("BuildOptions", "AppID");
                    //    clsCfgINI.SetKey("BuildOptions", "AppID", clsMain.AppGUID, false);
                    //}
                    //else
                    clsCfgINI.SetKey("BuildOptions", "AppID", clsMain.AppGUID, false);
                    string NotificationDllsValue = clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls");
                    if (NotificationDllsValue.StartsWith(";"))
                        clsCfgINI.UnCommentKey("BuildOptions", "NotificationDlls");
                    string HorizonOrgUrlValue = clsCfgINI.GetKeyName("BuildOptions", "HorizonOrgUrl");
                    if (HorizonOrgUrlValue.StartsWith(";") && !string.IsNullOrEmpty(clsMain.HorizonOrgUrl))
                        clsCfgINI.UnCommentKey("BuildOptions", "HorizonOrgUrl");
                    //else if (string.IsNullOrEmpty(clsMain.HorizonOrgUrl))
                    //    clsCfgINI.SetKey("BuildOptions", "HorizonOrgUrl", clsMain.HorizonOrgUrl, true);

                    IniChange = true;
                }
                if (ckbTA_EnablePermittedGroups.Checked)
                {
                    clsCfgINI.SetKey("BuildOptions", "PermittedGroups", txtTA_PermittedGroups.Text, false);
                    //string adPremittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PremittedGroups");
                    //if (adPremittedGroups.StartsWith(";"))
                    //    clsCfgINI.UnCommentKey("BuildOptions", "PremittedGroups");
                }
                else
                {
                    string adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                    if (!adPermittedGroups.Contains(";"))
                        clsCfgINI.SetKey("BuildOptions", "PermittedGroups", txtTA_PermittedGroups.Text, true);
                }
            }

            if (IniChange == true)
                clsFileSys.BackupFile(clsMain.WrkSpcSourceDrvLtr, "Package.ini");
            clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
            #endregion
            #region ThinApp Build Executables
            try
            {
                if (clsMain.DebugMode)
                    MessageBox.Show("Selected ThinApp Version Path :" + clsMain.ThinAppVregToolExe);
                string adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                string NotificationDllsValue = clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls");

                switch (clsMain.ThinAppBuildType)
                {
                    case "TAO":
                        adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                        NotificationDllsValue = clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls");
                        if (!adPermittedGroups.Contains(";"))
                            clsCfgINI.SetKey("BuildOptions", "PermittedGroups", txtTA_PermittedGroups.Text, true);
                        if (!NotificationDllsValue.StartsWith(";"))
                            clsCfgINI.SetKey("BuildOptions", "NotificationDlls", "HorizonPlugin.dll", true);
                        clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
                        clsMain.TA_Build(taTargetDir);
                        break;
                    case "HZO":
                        adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                        //NotificationDllsValue = clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls");
                        if (!adPermittedGroups.Contains(";"))
                            clsCfgINI.UnCommentKey("BuildOptions", "PermittedGroups");
                        clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
                        clsMain.TA_Build(taTargetDir);
                        break;
                    case "TAHZ":
                        //Build for ThinApp
                        adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                        NotificationDllsValue = clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls");
                        if (adPermittedGroups.Contains(";"))
                            clsCfgINI.UnCommentKey("BuildOptions", "PermittedGroups");
                        if (!NotificationDllsValue.StartsWith(";"))
                            clsCfgINI.SetKey("BuildOptions", "NotificationDlls", "HorizonPlugin.dll", true);
                        clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
                        clsMain.TA_Build(taTargetDir);
                        clsMain.HorizonEnabled = false;
                        clsMain.MoveToInstallDir(clsMain.ThinAppBinDir);
                        //Build for Horizon
                        adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                        NotificationDllsValue = clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls");
                        if (NotificationDllsValue.StartsWith(";"))
                            clsCfgINI.UnCommentKey("BuildOptions", "NotificationDlls");
                        clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
                        clsMain.TA_Build(taTargetDir);
                        clsMain.HorizonEnabled = true;
                        clsMain.MoveToInstallDir(clsMain.ThinAppBinDir);

                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ThinApp Error:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clsMain.ThinAppBinDirMove = false;
            }
            finally
            {
                clsFileSys.DisconnectDrive(clsMain.WrkSpcSourceDrvLtr, true, false);
                ckbTA_EnableHorizon.Enabled = true;
                ckbTA_EnablePermittedGroups.Enabled = true;
                txtTA_HorizonURL.Visible = true;
                this.Close();
            }
            #endregion
        }
        #endregion

        #region Event Controls
        private void frmTA_BuildPkg_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall && clsMain.btnBackUsed == false)
                e.Cancel = true;
        }
        private void ltvTA_BuildSelectVer_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (ltvTA_BuildSelectVer.CheckedItems.Count != 0 && !(ltvTA_BuildSelectVer.CheckedItems.Count > 1))
            {
                btnTA_Build.Enabled = true;
                for (int i = 0; i <= ltvTA_BuildSelectVer.CheckedItems.Count - 1; i++)
                {
                    clsMain.ThinAppUsedVer = ltvTA_BuildSelectVer.CheckedItems[i].Text.StartsWith("*")
                        ? ltvTA_BuildSelectVer.CheckedItems[i].Text.TrimStart('*')
                        : ltvTA_BuildSelectVer.CheckedItems[i].Text;
                }
            }
            else
                btnTA_Build.Enabled = false;
        }
        private void ltvTA_BuildSelectVer_ItemCheck(object sender, ItemCheckEventArgs e)
        {

        }
        private void ltvTA_BuildSelectVer_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            ItemComparer sorter = ltvTA_BuildSelectVer.ListViewItemSorter as ItemComparer;
            if (sorter == null)
            {
                sorter = new ItemComparer(e.Column);
                sorter.Order = SortOrder.Ascending;
                ltvTA_BuildSelectVer.ListViewItemSorter = sorter;
            }
            // if clicked column is already the column that is being sorted
            if (e.Column == sorter.Column)
            {
                // Reverse the current sort direction
                if (sorter.Order == SortOrder.Ascending)
                    sorter.Order = SortOrder.Descending;
                else
                    sorter.Order = SortOrder.Ascending;
            }
            else
            {
                // Set the column number that is to be sorted; default to ascending.
                sorter.Column = e.Column;
                sorter.Order = SortOrder.Ascending;
            }
            ltvTA_BuildSelectVer.Sort();
        }
        private void ckbTA_VirtualComputerName_CheckedChanged(object sender, EventArgs e)
        {
            //Set VirtualComputerName
            string VirtualComputerNameKeyName = clsCfgINI.GetKeyName("BuildOptions", "VirtualComputerName");
            string VirtualComputerNameKeyValue = clsCfgINI.GetKey("BuildOptions", "VirtualComputerName");
            if (ckbTA_VirtualComputerName.Checked == true)
            {
                if (VirtualComputerNameKeyName.StartsWith(";"))
                    clsCfgINI.UnCommentKey("BuildOptions", "VirtualComputerName");
            }
            else
                if (!VirtualComputerNameKeyName.StartsWith(";"))
                clsCfgINI.SetKey("BuildOptions", "VirtualComputerName", VirtualComputerNameKeyValue, true);
        }
        private void ckbTA_EnableHorizon_CheckedChanged(object sender, EventArgs e)
        {
            if (clsMain.ThinAppBuildType == "HZO" || clsMain.ThinAppBuildType == "TAHZ")
            {
                if (ckbTA_EnableHorizon.Checked == true && !string.IsNullOrEmpty(clsMain.HorizonOrgUrl))
                {
                    clsCfgINI.SetKey("BuildOptions", "InventoryName", clsMain.ThinAppInventoryName);
                    clsCfgINI.UnCommentKey("BuildOptions", "HorizonOrgUrl");
                    if (txtTA_HorizonURL.Text != clsMain.HorizonOrgUrl)
                        txtTA_HorizonURL.Text = clsMain.HorizonOrgUrl;
                    else if (string.IsNullOrEmpty(clsMain.HorizonOrgUrl))
                        txtTA_HorizonURL.Text = "<Enter HorizonOrgURL>";
                    txtTA_HorizonURL.Enabled = true;
                    clsMain.HorizonEnabled = true;
                }
                else if (ckbTA_EnableHorizon.Checked == true && string.IsNullOrEmpty(clsMain.HorizonOrgUrl))
                {
                    clsCfgINI.SetKey("BuildOptions", "InventoryName", clsMain.ThinAppInventoryName);
                    clsCfgINI.SetKey("BuildOptions", "HorizonOrgUrl", clsMain.HorizonOrgUrl, true);
                    txtTA_HorizonURL.Enabled = true;
                    txtTA_HorizonURL.Text = "";
                    clsMain.HorizonEnabled = true;
                }
                else
                {
                    clsCfgINI.SetKey("BuildOptions", "InventoryName", clsMain.ThinAppInventoryName);
                    //clsCfgINI.SetKey("BuildOptions", "AppID", "genid", true);
                    clsCfgINI.SetKey("BuildOptions", "NotificationDlls", "HorizonPlugin.dll", true);
                    //clsCfgINI.SetKey("BuildOptions", "HorizonOrgUrl", clsMain.HorizonOrgUrl, true);
                    txtTA_HorizonURL.Enabled = false;
                    txtTA_HorizonURL.Text = "<Enter HorizonOrgURL>";
                    clsMain.HorizonEnabled = false;
                }
            }
            else
            {
                clsMain.HorizonEnabled = false;
                ckbTA_EnableHorizon.Checked = false;
            }
        }
        private void ckbTA_ReLink_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbTA_ReLink.Checked == true)
            {    //Make sure keys are always set
                clsCfgINI.SetKey("Isolation", "DirectoryIsolationMode", "WriteCopy", false);
                clsCfgINI.SetKey("BuildOptions", "MSIFilename", clsMain.PackageName + ".msi", false);
                clsCfgINI.SetKey("BuildOptions", "MSIManufacturer", clsMain.VendorName, false);
                //add check for MSIProductVersion is Commented
                clsCfgINI.SetKey("BuildOptions", "MSIDefaultInstallAllUsers", "1", false);
                clsCfgINI.SetKey("BuildOptions", "MSIRequireElevatedPrivileges", "1", false);
                clsCfgINI.SetKey("BuildOptions", "MSIInstallDirectory", @"ThinApps\" + clsMain.PackageName, false);
                clsCfgINI.SetKey("BuildOptions", "MSIUseCabs", "1", true);
                clsCfgINI.SetKey("BuildOptions", "UsedBuildVersion", clsMain.ThinAppUsedVer, "CapturedUsingVersion", "", false);
                clsCfgINI.SetKey("BuildOptions", "------------ Horizon Parameters --------------", "", "OutDir", "", true);
                clsCfgINI.SetKey("BuildOptions", "AppID", "genid", "", "------------ Horizon Parameters --------------", true);
                clsCfgINI.SetKey("BuildOptions", "NotificationDlls", "HorizonPlugin.dll", "AppID", "", true);
                clsCfgINI.SetKey("BuildOptions", "HorizonOrgUrl", "https://huskyenergy.horizonmanager.com", "NotificationDlls", "", true);
                clsCfgINI.SetKey("BuildOptions", "SandboxName", clsMain.PackageName, false);
                clsCfgINI.SetKey("BuildOptions", "InventoryName", clsMain.VendorName + " " + clsMain.AppName + " " + clsMain.AppVersion + " " + clsMain.BldVersion, false);

                //try
                //{
                //    string pkgini = clsMain.WrkSpcSourceDir + "Package.ini";
                //    if (File.Exists(pkgini))
                //    {
                //        clsFileSys.BackupFile(clsMain.WrkSpcSourceDir, "Package.ini");
                //        clsCfgINI.WriteIniFile(clsMain.WrkSpcSourceDrvLtr + "Package.ini");
                //    }
                //    pgtExtProc.RunApp("NotePad++", clsMain.PITSUToolsShare + @"NotePadPlusPlus\NotePad++.exe", pkgini, true);
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show(ex.Message, "ERROR:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}

            }
        }
        private void ckbTA_EnablePremittedGroups_CheckedChanged(object sender, EventArgs e)
        {
            if (clsMain.ThinAppBuildType == "HZO" || clsMain.ThinAppBuildType == "TAHZ")
            {
                if (ckbTA_EnablePermittedGroups.Checked == true)
                {
                    //if (clsMain.UserDomain.ToUpper() == clsMain.DomainName)
                    //{
                    string adPermittedGroups = clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups");
                    if (adPermittedGroups.StartsWith(";"))
                        clsCfgINI.UnCommentKey("BuildOptions", "PermittedGroups");
                    //}
                    //else
                    //    ckbTA_EnablePermittedGroups.Checked = false;
                }
                else
                    clsCfgINI.SetKey("BuildOptions", "PermittedGroups", txtTA_PermittedGroups.Text, true);
            }
            else
            {
                ckbTA_EnablePermittedGroups.Checked = false;
                clsCfgINI.SetKey("BuildOptions", "PermittedGroups", txtTA_PermittedGroups.Text, true);
            }
        }
        private void ckbTA_EnableSandBoxPath_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbTA_EnableSandBoxPath.Checked == true)
            {

            }
        }
        #endregion

        public class ItemComparer : IComparer
        {
            //column used for comparison
            public int Column { get; set; }
            //Order of sorting
            public SortOrder Order { get; set; }
            public ItemComparer(int colIndex)
            {
                Column = colIndex;
                Order = SortOrder.None;
            }
            public int Compare(object a, object b)
            {
                int result;
                ListViewItem itemA = a as ListViewItem;
                ListViewItem itemB = b as ListViewItem;
                if (itemA == null && itemB == null)
                    result = 0;
                else if (itemA == null)
                    result = -1;
                else if (itemB == null)
                    result = 1;
                if (itemA == itemB)
                    result = 0;
                //alphabetic comparison
                result = String.Compare(itemA.SubItems[Column].Text, itemB.SubItems[Column].Text);
                // if sort order is descending.
                if (Order == SortOrder.Descending)
                    // Invert the value returned by Compare.
                    result *= -1;
                return result;
            }
        }

    }
}
