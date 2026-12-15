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
using System.Xml.Linq;

namespace GuiThinAppBuilder
{
    public partial class frmTA_Main : Form
    {
        DialogResult result = new DialogResult();
        frmTA_PRSS frmTAPRSS = new frmTA_PRSS();
        frmTA_BuildPkg frmBuild = new frmTA_BuildPkg("");
        string gtbToolsProcName;
        string gtbToolsProcExec;
        string gtbToolsExePath;
        string gtbToolsCmdArgs;
        string gtbToolsWaitforExit;

        public frmTA_Main()
        {
            InitializeComponent();
            this.Text = "ThinApp Builder Steps:";
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            lblTA_ProjectName.Text = clsMain.PackageName;
            clsMain.GetPkgStructureDir();
            if (File.Exists(clsMain.WrkSpcSourceDir + "Package.ini"))
                clsCfgINI.IniFile(clsMain.WrkSpcSourceDir + "Package.ini", false);
        }
        private void frmTA_Main_Load(object sender, EventArgs e)
        {
            //Get Package INI entries.
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "SANDBOXPATH")
                {
                    if (item.Value.ToString().Contains("%AppData%"))
                        clsMain.SandboxPath = clsMain.AppData + item.Value.ToString().Remove(0, (item.Value.ToString().LastIndexOf("%") + 1));
                    else if (item.Value.ToString().ToUpper() == "%SANDBOX_LOC%")
                        clsMain.SandboxPath = clsMain.Sandbox_Loc;
                    else if (string.IsNullOrEmpty(item.Value.ToString()))
                        clsMain.SandboxPath = string.Empty;
                    else
                        clsMain.SandboxPath = item.Value.ToString();
                }
            }
            DateTime date = new DateTime();
            if (File.Exists(clsMain.GTBTOOLSShare + @"BGinfo\BGinfo.exe") && File.Exists(clsMain.GTBTOOLSShare + @"BGinfo\BGinfo.exe"))
                if (clsMain.ComputerName.ToUpper().Contains(clsMain.vmHostPrefex) && File.Exists(clsMain.GTBTOOLSShare + @"BGinfo\BGinfo.exe") && File.Exists(clsMain.GTBTOOLSShare + @"BGinfo\BGinfo.exe"))
                    clsExtProc.RunApp("BGinfo", clsMain.GTBTOOLSShare + @"BGinfo\BGinfo.exe", clsMain.GTBTOOLSShare + @"BGinfo\ThinApp.bgi /timer:0 /NOLICPROMPT",
                        false, System.Diagnostics.ProcessWindowStyle.Hidden);

            #region ExtPkgTools Configure
            clsMain.GetExternalTools();
            foreach (var btnId in clsMain.extPkgToolBtnName)
            {
                switch (btnId.Key)
                {
                    case 1:
                        btnTA_ExtPkgTools1.Text = btnId.Value.ToString();
                        break;
                    case 2:
                        btnTA_ExtPkgTools2.Text = btnId.Value.ToString();
                        break;
                    case 3:
                        btnTA_ExtPkgTools3.Text = btnId.Value.ToString();
                        break;
                    case 4:
                        btnTA_ExtPkgTools4.Text = btnId.Value.ToString();
                        break;
                    case 5:
                        btnTA_ExtPkgTools5.Text = btnId.Value.ToString();
                        break;
                    case 6:
                        btnTA_ExtPkgTools6.Text = btnId.Value.ToString();
                        break;
                    case 7:
                        btnTA_ExtPkgTools7.Text = btnId.Value.ToString();
                        break;
                    case 8:
                        btnTA_ExtPkgTools8.Text = btnId.Value.ToString();
                        break;
                    default:
                        break;
                }
            }
            #endregion
            #region Button Results
            //ThinApp Pre-Scan Result
            if (File.Exists(clsMain.ThinAppPreScanFilePath.Trim('"')))
            {
                date = clsFileSys.GetFileDate(clsMain.ThinAppPreScanFilePath.Trim('"'));
                if (date < DateTime.Today)
                    lblPRSS_Result.ForeColor = Color.Red;
                lblPRSS_Result.Text = "Completed - " + date;
            }
            //ThinApp VendorMedia Install
            if (Directory.Exists(clsMain.VendorMediaDir))
            {
                date = clsMain.GetGtbCapInfoXmlelement("VendorMedia");
                if (date < DateTime.Today)
                    lblIVM_Result.ForeColor = Color.Red;
                lblIVM_Result.Text = "Completed - " + date;
            }
            //ThinApp Post-Scan Result
            if (File.Exists(clsMain.ThinAppPostScanFilePath.Trim('"')))
            {
                date = clsFileSys.GetFileDate(clsMain.ThinAppPostScanFilePath.Trim('"'));
                if (date < DateTime.Today)
                    lblPOSS_Result.ForeColor = Color.Red;
                lblPOSS_Result.Text = "Completed - " + date;
            }
            //ThinApp QA_Dir Copy-To Result
            if (File.Exists(clsMain.QA_ProjectDir + @"ThinApp\" + clsMain.PackageName + ".dat"))
            {
                date = clsFileSys.GetFileDate(clsMain.QA_ProjectDir + @"ThinApp\" + clsMain.PackageName + ".dat");
                lblTA_CopyQAPackageDir.ForeColor = Color.CornflowerBlue;
                lblTA_CopyQAPackageDir.Text = "Copied - " + date;
            }

            #region ThinApp Build Buttons:
            lblTAB_Result.ForeColor = Color.CadetBlue;
            lblHZB_Result.ForeColor = Color.Blue;
            lblTAHB_Result.ForeColor = Color.CadetBlue;
            lblTHZB_Result.ForeColor = Color.Blue;
            lblTAHB_Result.Text = string.Empty;
            lblTHZB_Result.Text = string.Empty;

            if (File.Exists(clsMain.ThinAppThinAppDatFilePath.Trim('"')))
            {
                date = clsFileSys.GetFileDate(clsMain.ThinAppThinAppDatFilePath.Trim('"'));
                lblTAB_Result.Text = "Built - " + date;
                //lblTAHB_Result.Text = "Built - " + date;
            }
            #endregion
            #endregion
        }

        #region Button Controls
        private void btnTA_Back_Click(object sender, EventArgs e)
        {
            clsMain.btnBackUsed = true;
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            clsMain.Bail(2);
        }

        #region -Capturing Steps
        private void btnTA_PreScanSystem_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            result = MessageBox.Show(" Do you need to install pre-requisit(s)?",
                "Application Pre-Requisit Install:", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                frmCmdLineExec frmPreInstall = new frmCmdLineExec("Pre-Req VendorMedia Install(s) for");
                frmPreInstall.ShowDialog();
            }
            frmTAPRSS.ShowDialog();
            this.Enabled = true;
            this.Focus();
            if (clsMain.exitErrCode == 0 && File.Exists(clsMain.ThinAppPreScanFilePath.Trim('"')))
                lblPRSS_Result.Text = Convert.ToString(clsFileSys.GetFileDate(clsMain.ThinAppPreScanFilePath.Trim('"')));
            else if (clsMain.exitErrCode != 0 && !File.Exists(clsMain.ThinAppPreScanFilePath.Trim('"')))
            {
                clsMain.exitErrCode = 0;
                lblPRSS_Result.Text = "";
            }
        }
        private void btnTA_InstVendorMedia_Click(object sender, EventArgs e)
        {
            frmCmdLineExec frmCmdLineEx = new frmCmdLineExec("");
            this.Hide();

            if (clsMain.DebugMode)
                MessageBox.Show("Pre-scan Path: " + clsMain.ThinAppPreScanFilePath.Trim('"'));

            if (File.Exists(clsMain.ThinAppPreScanFilePath.Trim('"')))
            {

                frmCmdLineEx.ShowDialog();
                this.Show();
                if (frmCmdLineEx.pgtReturnMsg == string.Empty)
                {
                    if (File.Exists(clsMain.ThinAppCaptureDir + clsMain.gtbTaCaptureInfoXml))
                    {
                        XDocument xmlDoc = XDocument.Load(clsMain.ThinAppCaptureDir + clsMain.gtbTaCaptureInfoXml);
                        lblIVM_Result.Text = "Completed - " + Convert.ToDateTime(xmlDoc.Root.Element("VendorMedia").Value);
                    }
                }
            }
            else
            {
                MessageBox.Show("Pre-Scan does not exist, you must run 'Pre-Scan System' step before continuing.",
                    "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnTA_PostScanSystem_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            result = MessageBox.Show("Do you have any post installation files to execute?",
                "Application Post Install:", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                frmCmdLineExec frmPreInstall = new frmCmdLineExec("Post-Req AppName:");
                frmPreInstall.ShowDialog();
            }

            if (File.Exists(clsMain.ThinAppPreScanFilePath.Trim('"')))
            {
                frmTA_POSS frmTAPOSS = new frmTA_POSS();
                frmTAPOSS.ShowDialog();
                this.Enabled = true;
                if (File.Exists(clsMain.ThinAppModifiedIniFilePath.Trim('"')))
                    lblPOSS_Result.Text = "Completed - " + DateTime.Now;
            }
            else
            {
                if (!File.Exists(clsMain.ThinAppPreScanFilePath.Trim('"')))
                    MessageBox.Show("Pre-Scan file does not exist... \r\n\r\n You must run 'Pre-Scan System' step.",
                        "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Enabled = true;
            }
        }
        #endregion

        #region -Build Steps
        private void btnTA_Build_Click(object sender, EventArgs e)
        {
            if (!clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls").StartsWith(";"))
                clsCfgINI.SetKey("BuildOptions", "NotificationDlls", "HorizonPlugin.dll", true);
            frmTA_BuildPkg frmBuild = new frmTA_BuildPkg("TAO");
            frmBuild.ShowDialog();
            if (clsMain.DebugMode)
                MessageBox.Show("ThinAppBinDirMove: " + clsMain.ThinAppBinDirMove, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (clsMain.ThinAppBinDirMove == true)
                btnTA_MoveInstallDir.PerformClick();
            if (File.Exists(clsMain.ThinAppThinAppDatFilePath.Trim('"')))
            {
                lblTAB_Result.ForeColor = Color.CadetBlue;
                lblTAB_Result.Text = "Built - " + DateTime.Now;
                if (!string.IsNullOrEmpty(lblTAB_Result.Text))
                    lblTAHB_Result.Text = string.Empty;
            }
        }
        private void btnHZ_Build_Click(object sender, EventArgs e)
        {
            if (clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls").StartsWith(";"))
                clsCfgINI.UnCommentKey("BuildOptions", "NotificationDlls");
            if (!clsCfgINI.GetKeyName("BuildOptions", "PermittedGroups").StartsWith(";"))
                clsCfgINI.SetKey("BuildOptions", "PermittedGroups", "", true);
            frmTA_BuildPkg frmBuild = new frmTA_BuildPkg("HZO");
            frmBuild.ShowDialog();
            if (clsMain.DebugMode)
                MessageBox.Show("ThinAppBinDirMove" + clsMain.ThinAppBinDirMove, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (clsMain.ThinAppBinDirMove == true)
                btnTA_MoveInstallDir.PerformClick();
        }
        private void btnTAHZ_Build_Click(object sender, EventArgs e)
        {

            if (clsCfgINI.GetKeyName("BuildOptions", "NotificationDlls").StartsWith(";"))
                clsCfgINI.UnCommentKey("BuildOptions", "NotificationDlls");
            frmTA_BuildPkg frmBuild = new frmTA_BuildPkg("TAHZ");
            frmBuild.ShowDialog();
            if (clsMain.DebugMode)
                MessageBox.Show("ThinAppBinDirMove" + clsMain.ThinAppBinDirMove, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //if (clsMain.ThinAppBinDirMove == true)
            //    btnTA_MoveInstallDir.PerformClick();
        }
        private void btnTA_LaunchMSI_Click(object sender, EventArgs e)
        {
            if (File.Exists(clsMain.ThinAppBinDir + clsMain.MsiLogFile))
                clsExtProc.RunApp("msiexec", clsMain.ThinAppBinDir + clsMain.PackageName + ".msi", "/qb!", true);
            //else if (File.Exists(clsMain.Pa
        }
        #endregion

        #region -Modify Setting Steps
        private void btnTA_ModifyPkgIni_Click(object sender, EventArgs e)
        {
            int AppErrCode = 0;
            try
            {
                string pkgini = clsMain.WrkSpcSourceDir + "Package.ini";
                if (File.Exists(pkgini))
                {
                    clsFileSys.BackupFile(clsMain.WrkSpcSourceDir, "Package.ini");
                }
                if(File.Exists(clsMain.GTBTOOLSShare + @"StreamApps\NotePadPlusPlus\NotePad++.exe"))
                    clsExtProc.RunApp("NotePad++", clsMain.GTBTOOLSShare + @"StreamApps\NotePadPlusPlus\NotePad++.exe", pkgini, true);
                else
                    MessageBox.Show(clsMain.GTBTOOLSShare + @"StreamApps\NotePadPlusPlus\NotePad++.exe\r\n" +
                        "You must have a ThinApp version of NotePad++ to use this process.", "", MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppErrCode = 1;
            }
            if (AppErrCode == 0)
            {
                //lblMPI_Result.ForeColor = Color.Green;
                //lblMPI_Result.Text = DateTime.Now.ToString();

                if (File.Exists(clsMain.ThinAppCaptureDir + clsMain.gtbTaCaptureInfoXml))
                {
                    XDocument xmlDoc = XDocument.Load(clsMain.ThinAppCaptureDir + clsMain.gtbTaCaptureInfoXml);
                    lblMPI_Result.Text = "LastModified - " + Convert.ToDateTime(xmlDoc.Root.Element("PackageInI").Value);
                }
            }
            frmFocus();
        }
        private void btnTA_ModifyRegFiles_Click(object sender, EventArgs e)
        {
            frmFocus();
        }
        private void btnTA_ModifyVbsFile_Click(object sender, EventArgs e)
        {
            int AppErrCode = 0;
            bool vbsActivate = false;
            string taVBScriptBk = clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptBkName;
            string taVBScript = clsMain.WrkSpcSourceDir + clsMain.ThinAppScriptName;
            try
            {
                //Check for ThinAppScriptName if not exist, rename 
                if (File.Exists(taVBScriptBk) && !File.Exists(taVBScript))
                {
                    DialogResult result = MessageBox.Show("Do you want to activate the vbs file for this project?", "Activate VBScript",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        File.Move(taVBScriptBk, taVBScript);
                        vbsActivate = true;
                    }
                    else
                    {
                        if (File.Exists(taVBScript))
                            File.Move(taVBScriptBk, taVBScript);
                        vbsActivate = false;
                    }
                }
                else if (!File.Exists(taVBScriptBk) && File.Exists(taVBScript))
                    vbsActivate = true;
                else if (File.Exists(taVBScriptBk) && File.Exists(taVBScript))
                    vbsActivate = true;

                if (vbsActivate)
                {
                    if (File.Exists(clsMain.GTBTOOLSShare + @"StreamApps\vbsedit\vbsedit.exe"))
                        clsExtProc.RunApp("vbsedit", clsMain.GTBTOOLSShare + @"StreamApps\vbsedit\vbsedit.exe", taVBScript, true);
                    else
                    {
                        if (File.Exists(clsMain.GTBTOOLSShare + @"StreamApps\NotePadPlusPlus\NotePad++.exe"))
                            clsExtProc.RunApp("NotePad++", clsMain.GTBTOOLSShare + @"StreamApps\NotePadPlusPlus\NotePad++.exe", taVBScript, true);
                        else
                            MessageBox.Show("...\\StreamApps\\vbsedit\\vbsedit.exe\r\n" +
                                "...\\StreamApps\\NotePadPlusPlus\\NotePad++.exe\r\n" +
                                "You must have either 'www.vbsedit.com' or a ThinApp version of NotePad++ to use this process.", "",
                                MessageBoxButtons.OK);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppErrCode = 1;
            }
            if (AppErrCode == 0)
            {
                lblMVBS_Result.ForeColor = Color.Green;
                lblMVBS_Result.Text = DateTime.Now.ToString();
            }
            frmFocus();
        }
        #endregion

        #region -Open Directories
        private void btnTA_OpenProjectDir_Click(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.ProjectDir);
        }
        private void btnTA_OpenSourceDir_Click(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.WrkSpcSourceDir);
        }
        private void btnTA_OpenThinAppDir_Click(object sender, EventArgs e)
        {
            if (clsFileSys.CheckDirectoryEmpty(clsMain.InstallThinAppDir))
            {
                lblTAB_Result.Text = string.Empty;
                lblTAHB_Result.Text = string.Empty;
                MessageBox.Show("Directory Empty!.", "InstallThinAppDir::", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                clsExtProc.RunExplorer(clsMain.InstallThinAppDir);
        }
        private void btnTA_OpenSandBoxDir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(clsMain.SandboxPath))
                MessageBox.Show("No Sandbox directory was set for this project.", "SandboxPath:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                clsExtProc.RunExplorer(clsMain.SandboxPath);
        }
        private void btnTA_OpenCaptureDir_Click(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.ThinAppCaptureDir);
        }
        private void btnTA_OpenDocumentsDir_Click(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.DocumentationDir);
        }
        private void btnTA_OpenInstallerDir_Click_1(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.InstallDir);
        }
        private void btnTA_OpenQADir_Click(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.QA_ProjectDir);
        }
        private void btnTA_OpenProdDir_Click(object sender, EventArgs e)
        {
            clsExtProc.RunExplorer(clsMain.DevProd_PackagesDir);
        }
        #endregion

        #region -Launch Tools
        private void btnTA_ExtPkgTools1_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool1.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool1.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool1.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool1.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool1.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName , gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools2_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool2.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool2.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool2.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool2.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool2.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools3_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool3.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool3.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool3.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool3.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool3.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools4_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool4.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool4.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool4.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool4.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool4.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools5_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool5.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool5.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool5.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool5.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool5.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools6_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool6.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool6.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool6.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool6.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool6.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools7_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool7.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool7.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool7.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool7.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool7.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        private void btnTA_ExtPkgTools8_Click(object sender, EventArgs e)
        {
            clsMain.extPkgTool8.TryGetValue("CmdArgs", out gtbToolsCmdArgs);
            if (clsMain.extPkgTool8.TryGetValue("ProcName", out gtbToolsProcName) &&
                clsMain.extPkgTool8.TryGetValue("ProcExec", out gtbToolsProcExec) &&
                clsMain.extPkgTool8.TryGetValue("ExePath", out gtbToolsExePath) &&
                clsMain.extPkgTool8.TryGetValue("WaitforExit", out gtbToolsWaitforExit))
                clsExtProc.RunApp(gtbToolsProcName, gtbToolsExePath, gtbToolsProcExec,
                    gtbToolsCmdArgs, Convert.ToBoolean(gtbToolsWaitforExit));
            frmFocus();
        }
        #endregion

        #region -Move\Copy Media
        private void btnTA_MoveInstallDir_Click(object sender, EventArgs e)
        {
            if (!clsFileSys.CheckDirectoryEmpty(clsMain.ThinAppBinDir))
            {
                DirectoryInfo BinDir = new DirectoryInfo(clsMain.ThinAppBinDir);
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
        private void btnTA_CopyQADir_Click(object sender, EventArgs e)
        {

            clsFileSys.CopyDirectory(clsMain.InstallDir, clsMain.QA_ProjectDir);
            MessageBox.Show("Copy Complete...", "QA_Packages Dir Copy:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblTA_CopyQAPackageDir.ForeColor = Color.CornflowerBlue;

            if (File.Exists(clsMain.QA_ProjectDir + @"ThinApp\" + clsMain.PackageName + ".dat"))
            {
                lblTA_CopyQAPackageDir.Text = "Copied - " + clsFileSys.GetFileDate(clsMain.QA_ProjectDir + @"ThinApp\" + clsMain.PackageName + ".dat");
                //clsMain.UpdatePITSUXML("CopyQAPackageDir", "InstallMedia");
            }
        }
        private void btnTA_CopyDevProdDir_Click(object sender, EventArgs e)
        {

        }
        private void btnTA_CopyProdPackagesDir_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #endregion

        #region Event Controls
        private void frmTA_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall && clsMain.btnBackUsed == false)
                e.Cancel = true;
        }
        private void frmFocus()
        {
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            else
            {
                TopMost = true;
                Focus();
                BringToFront();
                TopMost = false;
            }
        }
        #endregion

    }
}
