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
    public partial class frmCmdLineExec : Form
    {
        Hashtable cmdNode = new Hashtable();
        string msiFile = string.Empty;
        ArrayList mstFile = new ArrayList();
        string mspFile = string.Empty;
        string exeFile = string.Empty;
        Exception exResults = new Exception();
        string repoMediaPath = string.Empty;
        string vbsFile = string.Empty;
        TreeNode oNode = new TreeNode();
        public string pgtReturnMsg { get; set; }

        public frmCmdLineExec(string AppInstallType)
        {
            InitializeComponent();
            this.Text = AppInstallType;
            this.Text += " " + clsMain.PackageName;
            //if (!string.IsNullOrEmpty(AppInstallType))
            //{

            //    txtNativeMediaPath.Enabled = true;
            //    gpbCmdlineRepository.Enabled = true;
            //    rdbVendorMediaRepo.Checked = true;
            //    // rdbProdMediaRepo.Checked = true;
            //    lblNativeinstallPath.Text = AppInstallType;
            //}
        }
        private void frmCmdLineExec_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            ArrayList FolderList = new ArrayList();
            ArrayList FileList = new ArrayList();
            trvALL_CLE.Nodes.Clear();
        }
        
        #region Form Methods
        private void EnumChildItems(TreeNode oParent)
        {
            DirectoryInfo oFS = new DirectoryInfo(oParent.FullPath);

            try
            {
                foreach (DirectoryInfo oDir in oFS.GetDirectories())
                {
                    TreeNode oNode = new TreeNode();
                    oNode.Text = oDir.Name;
                    oNode.ImageIndex = 0;
                    oNode.SelectedImageIndex = 0;
                    oParent.Nodes.Add(oNode);
                    EnumChildItems(oNode);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot list folders of " + oParent.FullPath + ":" + ex.Message);
            }
            try
            {
                foreach (FileInfo oFile in oFS.GetFiles())
                {
                    TreeNode oNode = new TreeNode();
                    oNode.Text = oFile.Name;
                    oNode.ImageIndex = 2;
                    oNode.SelectedImageIndex = 2;
                    oParent.Nodes.Add(oNode);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot list files in " + oParent.FullPath + ":" + ex.Message);
            }
        }
        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            foreach (TreeNode oNode in treeNode.Nodes)
            {
                oNode.Checked = treeNode.Checked;
            }
        }
        private void ClearNodes()
        {
            //foreach (TreeNode node in oNode.Nodes)
            //{
            //    node.Remove();
            //}
            oNode.Nodes.Clear();
            oNode.Remove();
        }
        #endregion

        #region Button Controls
        private void btnCancel_Click(object sender, EventArgs e)
        {
            clsMain.Bail(2);
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            clsMain.btnBackUsed = true;
            this.Close();
        }
        private void btnCmdlineExecute_Click(object sender, EventArgs e)
        {
            tssCmdLIneStatus.Text = "Installation in process....";
            this.Refresh();
            string ErrDebugMsg = string.Empty;
            foreach (DictionaryEntry fileName in cmdNode)
            {
                try
                {
                    if (fileName.Key.ToString().ToLower().Contains(".msi"))
                    {
                        this.Enabled = false;
                        //this.Hide();
                        //clsExtProc.RunApp("msiexec", "msiexec.exe", txtCmdLineString.Text.Replace("msiexec.exe ", ""), true);
                        ErrDebugMsg = "Execute MSI Return Error";
                        clsExtProc.RunApp("msiexec", "msiexec.exe", txtCmdLineString.Text.Replace("msiexec.exe ", ""), true);
                        if (!rdbProdMediaRepo.Checked)
                        {
                            ErrDebugMsg = "GTB XML Return Error";
                            clsMain.UpdateGtbCapInfoXml("VendorMedia", (rdbVendorMediaRepo.Checked ? "VendorMediaRepo" : "NativeMsiRepo"));
                        }
                        pgtReturnMsg = string.Empty;
                    }
                    else if (fileName.Key.ToString().ToLower().Contains(".exe"))
                    {
                        this.Enabled = false;
                        //this.Hide();
                        ErrDebugMsg = "Execute EXE Return Error";
                        clsExtProc.RunApp(fileName.Key.ToString(), exeFile, txtCmdLineString.Text.Replace(exeFile, "").Trim(), true);
                        if (!rdbProdMediaRepo.Checked)
                        {
                            ErrDebugMsg = "GTB XML Return Error";
                            clsMain.UpdateGtbCapInfoXml("VendorMedia", (rdbVendorMediaRepo.Checked ? "VendorMediaRepo" : "NativeMsiRepo"));
                        }
                        pgtReturnMsg = string.Empty;
                    }
                    else if (fileName.Key.ToString().ToLower().Contains(".cmd"))
                    {
                        this.Enabled = false;
                        //this.Hide();
                        ErrDebugMsg = "Execute EXE Return Error";
                        clsExtProc.RunApp(fileName.Key.ToString(), exeFile, txtCmdLineString.Text.Replace(exeFile, "").Trim(), true);
                        if (!rdbProdMediaRepo.Checked)
                        {
                            ErrDebugMsg = "GTB XML Return Error";
                            clsMain.UpdateGtbCapInfoXml("VendorMedia", (rdbVendorMediaRepo.Checked ? "VendorMediaRepo" : "NativeMsiRepo"));
                        }
                        pgtReturnMsg = string.Empty;
                    }
                    else if (fileName.Key.ToString().ToLower().Contains(".vbs"))
                    {
                        this.Enabled = false;
                        //this.Hide();
                        ErrDebugMsg = "Execute EXE Return Error";
                        clsExtProc.RunApp("cscript", "cscript.exe", @"""" + txtCmdLineString.Text.Replace("cscript", "").Trim() + @"""", true);
                        if (!rdbProdMediaRepo.Checked)
                        {
                            ErrDebugMsg = "GTB XML Return Error";
                            clsMain.UpdateGtbCapInfoXml("VendorMedia", (rdbVendorMediaRepo.Checked ? "VendorMediaRepo" : "NativeMsiRepo"));
                        }
                        pgtReturnMsg = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.StackTrace, ex.Message + "\r\n\r\n DebugErrMsg: " + ErrDebugMsg, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pgtReturnMsg = ex.Message;
                    tssCmdLIneStatus.Text = "....";
                }
            }
            if (rdbProdMediaRepo.Checked)
            {
                txtNativeMediaPath.Text = string.Empty;
                btnBack.Text = "Done";
                this.Enabled = true;
                gpbCmdLine.Enabled = false;
                btnCmdlineExecute.Enabled = false;
                cmdNode.Clear();
                ClearNodes();
                txtCmdLineString.Text = string.Empty;
                tssCmdLIneStatus.Text = string.Empty;
                rdbDefault.Checked = true;
            }
            else
                this.Close();
        }
        #endregion

        #region Event Controls
        private void frmCmdLineExec_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall && clsMain.btnBackUsed == false)
                e.Cancel = true;
        }
        private void lstALL_CLE_AfterCheck(object sender, TreeViewEventArgs e)
        {
            tssCmdLIneStatus.Text = "Building executable string....";
            this.Refresh();
            if (e.Node.Text.ToUpper().Contains(".MSI"))
                if (e.Node.Checked && !cmdNode.Contains(e.Node.Text))
                {
                    //if (exeFile != string.Empty)
                    //{
                    //    TreeNode[] oNode = lstALL_CLE.Find(exeFile, true);
                    //}

                    cmdNode.Add(e.Node.Text, e.Node.Parent.Text);
                    msiFile = e.Node.FullPath;
                }
                else if (cmdNode.Contains(e.Node.Text) && !e.Node.Checked)
                {
                    cmdNode.Remove(e.Node.Text);
                    msiFile = "";
                }
            if (e.Node.Text.ToUpper().Contains(".MST"))
                if (e.Node.Checked && !cmdNode.Contains(e.Node.Text))
                {
                    cmdNode.Add(e.Node.Text, e.Node.Parent.Text);
                    mstFile.Add(e.Node.FullPath);
                }
                else if (cmdNode.Contains(e.Node.Text) && !e.Node.Checked)
                {
                    cmdNode.Remove(e.Node.Text);
                    mstFile.Remove(e.Node.FullPath);
                }
            if (e.Node.Text.ToUpper().Contains(".EXE"))
                if (e.Node.Checked && !cmdNode.Contains(e.Node.Text))
                {
                    cmdNode.Add(e.Node.Text, e.Node.Parent.Text);
                    exeFile = e.Node.FullPath;
                }
                else if (cmdNode.Contains(e.Node.Text) && !e.Node.Checked)
                {
                    cmdNode.Remove(e.Node.Text);
                    exeFile = "";
                }
            if (e.Node.Text.ToUpper().Contains(".CMD"))
                if (e.Node.Checked && !cmdNode.Contains(e.Node.Text))
                {
                    cmdNode.Add(e.Node.Text, e.Node.Parent.Text);
                    exeFile = e.Node.FullPath;
                }
                else if (cmdNode.Contains(e.Node.Text) && !e.Node.Checked)
                {
                    cmdNode.Remove(e.Node.Text);
                    exeFile = "";
                }
            if (e.Node.Text.ToUpper().Contains(".VBS"))
                if (e.Node.Checked && !cmdNode.Contains(e.Node.Text))
                {
                    cmdNode.Add(e.Node.Text, e.Node.Parent.Text);
                    vbsFile = e.Node.FullPath;
                }
                else if (cmdNode.Contains(e.Node.Text) && !e.Node.Checked)
                {
                    cmdNode.Remove(e.Node.Text);
                    exeFile = "";
                }
            if (e.Node.Text.ToUpper().Contains(".MSP"))
                if (e.Node.Checked && !cmdNode.Contains(e.Node.Text))
                {
                    cmdNode.Add(e.Node.Text, e.Node.Parent.Text);
                    mspFile = e.Node.FullPath;
                }
                else if (cmdNode.Contains(e.Node.Text) && !e.Node.Checked)
                {
                    cmdNode.Remove(e.Node.Text);
                    mstFile.Remove(e.Node.FullPath);
                }

            if (mstFile.Count != 0 & mstFile.Count == 1 & msiFile != string.Empty & exeFile == string.Empty)
            {
                txtCmdLineString.Text = @"msiexec.exe /i """ + msiFile.ToString() + @""" TRANSFORMS=""" + mstFile[0] + @""" /qb";
                btnCmdlineExecute.Enabled = true;
            }
            else if (mstFile.Count > 1 & msiFile != string.Empty & exeFile == string.Empty)
            {
                txtCmdLineString.Text = @"msiexec.exe /i """ + msiFile.ToString() + @""" /t" + mstFile[0] + @""" /qb";
                btnCmdlineExecute.Enabled = true;
            }
            else if (msiFile != string.Empty & exeFile == string.Empty)
            {
                txtCmdLineString.Text = @"msiexec.exe /i """ + msiFile.ToString() + @""" /qb";
                btnCmdlineExecute.Enabled = true;
            }
            else if (vbsFile != string.Empty & mspFile != string.Empty & mstFile.Count == 0 & msiFile == string.Empty)
            {
                txtCmdLineString.Text = @"cscript """ + vbsFile + @""" """ + mspFile + @"""";
                btnCmdlineExecute.Enabled = true;
            }
            else if (vbsFile != string.Empty & mspFile == string.Empty & mstFile.Count == 0 & msiFile == string.Empty)
            {
                txtCmdLineString.Text = "cscript " + vbsFile;
                btnCmdlineExecute.Enabled = true;
            }
            else if (exeFile != string.Empty & mstFile.Count == 0 & msiFile == string.Empty)
            {
                txtCmdLineString.Text = exeFile;
                btnCmdlineExecute.Enabled = true;
            }
            else
            {
                txtCmdLineString.Text = string.Empty;
                btnCmdlineExecute.Enabled = false;
            }
        }
        private void txtNativeMediaPath_TextChanged(object sender, EventArgs e)
        {

        }
        private void rdbVendorMediaRepo_CheckedChanged(object sender, EventArgs e)
        {
            ClearNodes();
            tssCmdLIneStatus.Text = "Searching Media Directory, please wait....";
            tssCmdLIneStatus.ForeColor = Color.Red;
            this.Refresh();
            if (rdbVendorMediaRepo.Checked)
            {
                txtNativeMediaPath.Enabled = false;
                gpbCmdLine.Enabled = true;
                repoMediaPath = clsMain.VendorMediaDir;
                ClearNodes();
                txtCmdLineString.Text = string.Empty;

                try
                {
                    trvALL_CLE.BeginUpdate();
                    oNode.ImageIndex = 0;
                    //Closed Folder
                    oNode.SelectedImageIndex = 0;
                    //
                    oNode.Text = clsMain.VendorMediaDir.Remove(clsMain.VendorMediaDir.Length - 1);
                    trvALL_CLE.Nodes.Add(oNode);
                    EnumChildItems(oNode);
                    oNode.Expand();
                    trvALL_CLE.EndUpdate();
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Cannot create initial node: " + ex.Message);
                }
                tssCmdLIneStatus.Text = "Search Completed, select your media...";
                tssCmdLIneStatus.ForeColor = Color.Green;
                this.Refresh();
            }
        }
        private void rdbDevMediaRepo_CheckedChanged(object sender, EventArgs e)
        {
            ClearNodes();
            tssCmdLIneStatus.Text = "Searching Media Directory, please wait....";
            tssCmdLIneStatus.ForeColor = Color.Red;
            this.Refresh();
            if (rdbDevMediaRepo.Checked)
            {
                txtNativeMediaPath.Enabled = false;
                gpbCmdLine.Enabled = true;
                string NativePkgName = clsMain.PackageName.Contains("TA") ? clsMain.PackageName.Remove(clsMain.PackageName.Length - 3) : clsMain.PackageName;
                //repoMediaPath = clsMain.NativeRepoDir + NativePkgName;
                repoMediaPath = clsMain.DevMediaRepoDir;
                if (!Directory.Exists(repoMediaPath))
                {
                    MessageBox.Show("The search for [" + repoMediaPath + "] does not exist.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    pgtReturnMsg = "Folder does not exist.";
                    this.Close();
                }
                else
                {
                    ClearNodes();
                    txtCmdLineString.Text = string.Empty;
                    // tssCmdLIneStatus.Text = "Installing Source....";
                    try
                    {
                        trvALL_CLE.BeginUpdate();
                        oNode.ImageIndex = 0;
                        //Closed Folder
                        oNode.SelectedImageIndex = 0;
                        //
                        oNode.Text = repoMediaPath;
                        trvALL_CLE.Nodes.Add(oNode);
                        EnumChildItems(oNode);
                        oNode.Expand();
                        trvALL_CLE.EndUpdate();
                    }
                    catch (Exception ex)
                    {
                        throw new ApplicationException("Cannot create initial node: " + ex.Message);
                    }
                    tssCmdLIneStatus.Text = "Search Completed, select your media...";
                    tssCmdLIneStatus.ForeColor = Color.Green;
                    this.Refresh();
                }
            }
        }
        private void rdbProdMediaRepo_CheckedChanged(object sender, EventArgs e)
        {
            ClearNodes();
            tssCmdLIneStatus.Text = "Searching Media Directory, please wait....";
            tssCmdLIneStatus.ForeColor = Color.Red;
            this.Refresh();
            if (rdbProdMediaRepo.Checked)
            {
                txtNativeMediaPath.Enabled = false;
                gpbCmdLine.Enabled = true;
                string NativePkgName = clsMain.PackageName.Contains("TA") ? clsMain.PackageName.Remove(clsMain.PackageName.Length - 3) : clsMain.PackageName;
                //repoMediaPath = clsMain.NativeRepoDir + NativePkgName;
                repoMediaPath = clsMain.ProdMediaRepoDir;
                if (!Directory.Exists(repoMediaPath))
                {
                    MessageBox.Show("The search for [" + repoMediaPath + "] does not exist.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    pgtReturnMsg = "Folder does not exist.";
                    this.Close();
                }
                else
                {
                    ClearNodes();
                    txtCmdLineString.Text = string.Empty;
                    // tssCmdLIneStatus.Text = "Installing Source....";
                    try
                    {
                        trvALL_CLE.BeginUpdate();
                        oNode.ImageIndex = 0;
                        //Closed Folder
                        oNode.SelectedImageIndex = 0;
                        //
                        oNode.Text = repoMediaPath;
                        trvALL_CLE.Nodes.Add(oNode);
                        EnumChildItems(oNode);
                        oNode.Expand();
                        trvALL_CLE.EndUpdate();
                    }
                    catch (Exception ex)
                    {
                        throw new ApplicationException("Cannot create initial node: " + ex.Message);
                    }
                    tssCmdLIneStatus.Text = "Search Completed, select your media...";
                    tssCmdLIneStatus.ForeColor = Color.Green;
                    this.Refresh();
                }
            }
        }
        #endregion

    }
}
