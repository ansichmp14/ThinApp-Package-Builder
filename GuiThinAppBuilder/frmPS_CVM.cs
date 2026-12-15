using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace GuiThinAppBuilder
{
    /// <summary>
    /// FolderBrowserDialog Control
    /// http://www.dotnetperls.com/folderbrowserdialog
    /// OpenFileDialog Control
    /// http://www.dotnetperls.com/openfiledialog
    /// <summary>
    public partial class frmPS_CVM : Form
    {
        public frmPS_CVM()
        {
            InitializeComponent();
            clsMain.exitErrCode = 0;
        }
        private void frmPS_CVM_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            lblPS_CVM_PrjName.Text = clsMain.ProjectName;
            this.Text = "Copy Vendor Source";
        }

        #region Button Controls
        private void btnCancel_Click(object sender, EventArgs e)
        {
            clsMain.btnBackUsed = true;
            this.Close();
        }
        private void btnStartCopy_Click(object sender, EventArgs e)
        {
            string vsLocation = cboPS_CVM_VSLoc.Text.ToUpper();
            string[] files = { };
            this.Hide();
            //OpenFileBrowseDialog properties
            ofdPS_CVM.Title = "Browse Vendor Source File(s):";
            ofdPS_CVM.Multiselect = true;
            ofdPS_CVM.Filter = "All files (*.*)|*.*";
            ofdPS_CVM.FilterIndex = 2;
            ofdPS_CVM.RestoreDirectory = false;
            ofdPS_CVM.ShowHelp = false;
            //FolderBrowserDialog properties
            fbdPS_CVM.Description = "Select Vendor Source Directroy";
            fbdPS_CVM.RootFolder = Environment.SpecialFolder.MyComputer;
            fbdPS_CVM.ShowNewFolderButton = true;

            switch (vsLocation)
            {
                case "DVD/CD":
                    ofdPS_CVM.InitialDirectory = lstPS_CVM_RomDirves.SelectedItem.ToString();
                    fbdPS_CVM.SelectedPath = lstPS_CVM_RomDirves.SelectedItem.ToString();
                    break;
                case "MY COMPUTER":
                    ofdPS_CVM.InitialDirectory = Environment.SpecialFolder.MyComputer.ToString();
                    fbdPS_CVM.SelectedPath = fbdPS_CVM.RootFolder.ToString();
                    break;
                case "VENDORMEDIA DROP-OFF":
                    ofdPS_CVM.InitialDirectory = clsMain.VendorMediaDropOff;
                    fbdPS_CVM.SelectedPath = clsMain.VendorMediaDropOff;
                    break;
                case "PROJECTS SHARE":
                    ofdPS_CVM.InitialDirectory = clsMain.ProjectsShare;
                    fbdPS_CVM.SelectedPath = clsMain.ProjectsShare;
                    break;
                case "PROJECTDIR":
                    ofdPS_CVM.InitialDirectory = clsMain.ProjectDir;
                    fbdPS_CVM.SelectedPath = clsMain.ProjectDir;
                    break;
                default:
                    ofdPS_CVM.InitialDirectory = vsLocation;
                    fbdPS_CVM.SelectedPath = vsLocation;
                    break;
            }
            try
            {

                #region OpenFileDialog
                if (optPS_CVM_Files.Checked == true)
                {

                    DialogResult result = ofdPS_CVM.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        try
                        {
                            string tempFolder = Path.GetTempPath();
                            foreach (string fullFileNamePath in ofdPS_CVM.FileNames)
                            {
                                string fileName = fullFileNamePath.Substring(fullFileNamePath.LastIndexOf("\\") + 1);
                                if (chkPOCVM_Overwite.Checked == true)
                                    clsFileSys.CopyFile(fullFileNamePath, clsMain.VendorMediaDir + fileName);
                                else
                                    clsFileSys.CopyFile(fullFileNamePath, clsMain.VendorMediaDir + fileName);
                            }
                            //clsMain.Bail(0); //FOR TESTING ONLY
                        }
                        catch (SecurityException ex)
                        {
                            // The user lacks appropriate permissions to read files, discover paths, etc.
                            MessageBox.Show("Security error. Please contact your administrator for details.\n\n" +
                                "Error message: " + ex.Message + "\n\n" +
                                "Details (send to Support):\n\n" + ex.StackTrace);
                            clsFileSys.logWriter(clsMain.ProjectLogDir, clsMain.LogFileName, DateTime.Now, clsMain.gtbTask + " ERROR:", ex.Message);
                            clsMain.Bail(1);
                        }
                        catch (Exception ex)
                        {
                            //// Could not load the image - probably related to Windows file system permissions.
                            //MessageBox.Show("Cannot display the image: " + file.Substring(file.LastIndexOf('\\'))
                            //    + ". You may not have permission to read the file, or " +
                            //    "it may be corrupt.\n\nReported error: " + ex.Message);
                            clsFileSys.logWriter(clsMain.ProjectLogDir, clsMain.LogFileName, DateTime.Now, clsMain.gtbTask + " ERROR:", ex.Message);
                            clsMain.Bail(1);
                        }

                    }
                    else if (DialogResult == DialogResult.Cancel)
                    {
                        clsMain.Bail(1);
                    }
                }
                #endregion

                #region FolderBrowserDialog
                else if (optPS_CVM_Folders.Checked == true)
                {

                    DialogResult result = fbdPS_CVM.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        clsFileSys.CopyDirectory(fbdPS_CVM.SelectedPath.ToString(), clsMain.VendorMediaDir);
                        //clsMain.Bail(0); //FOR TESTING ONLY
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        clsMain.Bail(1);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                clsFileSys.logWriter(clsMain.ProjectLogDir, clsMain.LogFileName, DateTime.Now, clsMain.gtbTask + " ERROR:", ex.Message);
                clsMain.Bail(1);
            }
        }
        #endregion

        #region Event Controls
        private void frmPS_CVM_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall && clsMain.btnBackUsed == false)
                e.Cancel = true;
        }
        private void optPS_CVM_Folders_CheckedChanged(object sender, EventArgs e)
        {
            cboPS_CVM_VSLoc.Items.Clear();
            cboPS_CVM_VSLoc.Items.Add("<Select Option>");
            LoadVendorMediaList();
            grbPS_CVM_CDDriveSelect.Visible = false;
            cboPS_CVM_VSLoc.SelectedIndex = 0;
            cboPS_CVM_VSLoc.Enabled = true;
        }
        private void optPS_CVM_Files_CheckedChanged(object sender, EventArgs e)
        {
            cboPS_CVM_VSLoc.Items.Clear();
            cboPS_CVM_VSLoc.Items.Add("<Select Option>");
            LoadVendorMediaList();
            grbPS_CVM_CDDriveSelect.Visible = false;
            cboPS_CVM_VSLoc.SelectedIndex = 0;
            cboPS_CVM_VSLoc.Enabled = true;
        }
        private void lstPS_CVM_RomDirves_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnStartCopy.Enabled = true;
        }
        private void cboPS_CVM_VSLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string vsLocation = cboPS_CVM_VSLoc.Text;
            if (cboPS_CVM_VSLoc.Text.ToUpper().Contains("DVD/CD"))
            {
                DriveInfo[] allDrives = clsFileSys.systemDrives();
                lstPS_CVM_RomDirves.Items.Clear();
                btnStartCopy.Enabled = false;
                grbPS_CVM_CDDriveSelect.Visible = true;

                foreach (DriveInfo d in allDrives)
                {
                    if (d.DriveType.ToString() == "CDRom")
                    {
                        lstPS_CVM_RomDirves.Items.Add(d.Name);
                    }
                }
            }
            else if (cboPS_CVM_VSLoc.Text.Contains("<Select Option>"))
            {
                grbPS_CVM_CDDriveSelect.Visible = false;
                btnStartCopy.Enabled = false;
            }
            else if (cboPS_CVM_VSLoc.Text.ToUpper() == "<Select Option>" || cboPS_CVM_VSLoc.Text.ToUpper() == "DVD/CD")
            {
                grbPS_CVM_CDDriveSelect.Visible = false;
                btnStartCopy.Enabled = false;
            }
            else
            {
                grbPS_CVM_CDDriveSelect.Visible = false;
                btnStartCopy.Enabled = true;
            }

        }
        private void cboPS_CVM_VSLoc_MouseClick(object sender, MouseEventArgs e)
        {
            cboPS_CVM_VSLoc.DroppedDown = true;
        }
        #endregion

        #region Methods
        private void LoadVendorMediaList()
        {
            using (XmlTextReader reader = new XmlTextReader(Application.StartupPath
                + (clsMain.gtbCfgXml.StartsWith("\\") ? clsMain.gtbCfgXml : "\\" + clsMain.gtbCfgXml)))
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(reader);
                string tName = string.Empty;

                XmlNodeList nl = doc.SelectSingleNode("SystemInformation/VendorSourceOpt").ChildNodes;
                if (nl != null)
                {

                    foreach (XmlNode nd in nl)
                    {
                        tName = nd.InnerText;
                        //if (optPS_CVM_Files.Checked == true && nd.InnerText == "My Computer")
                        //    tName = "My Documents";
                        if (!nd.Name.Contains("comment"))
                        {
                            cboPS_CVM_VSLoc.Items.Add(tName);
                        }
                    }
                }
            }
        }
        #endregion

    }
}
