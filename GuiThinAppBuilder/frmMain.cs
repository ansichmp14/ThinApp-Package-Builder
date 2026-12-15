using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace GuiThinAppBuilder
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            rdbThinApp.Checked = true;
            clsMain.GetPrjFileNamelength();
            cboBuildVer.SelectedIndex = 0;
            lblProjectName.Text = string.Empty;
            txtCustBuildVer.Enabled = false;
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            //// Get and display the process elevation information (IsProcessElevated) 
            //// and integrity level (GetProcessIntegrityLevel). The information is not 
            //// available on operating systems prior to Windows Vista.
            //if (Environment.OSVersion.Version.Major >= 6)
            //{
            //    // Running Windows Vista or later (major version >= 6). 
            //    try
            //    {
            //        // Get and display the process elevation information.
            //        bool fIsElevated = IsProcessElevated();

            //        // Update the Self-elevate button to show the UAC shield icon on 
            //        // the UI if the process is not elevated.
            //        this.btnContinue.FlatStyle = FlatStyle.System;
            //        NativeMethods.SendMessage(btnContinue.Handle,
            //            NativeMethods.BCM_SETSHIELD, 0,
            //            fIsElevated ? IntPtr.Zero : (IntPtr)1);
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show (ex.Message, "An error occurred in IsProcessElevated",
            //            MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}

            this.Text += " (v" + clsMain.GTBAPPVER + ")";
        }

        #region Button Controls
        private void btnCancel_Click(object sender, EventArgs e)
        {
            clsMain.Bail(2);
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            DialogResult result = new DialogResult();
            fbdALL_Manual.Description = "Select Package Parent Directroy";
            fbdALL_Manual.ShowNewFolderButton = false;
            fbdALL_Manual.RootFolder = Environment.SpecialFolder.Desktop; // (clsMain.ProjectsShare);
            fbdALL_Manual.SelectedPath = clsMain.ProjectsShare;
            result = fbdALL_Manual.ShowDialog();
            if (result == DialogResult.OK)
                txtPackageNamePasted.Text = fbdALL_Manual.SelectedPath.Substring(fbdALL_Manual.SelectedPath.LastIndexOf('\\') + 1);
        }
        private void btnContinue_Click(object sender, EventArgs e)
        {
            #region -Elevate the process if it is not run as administrator.
            //if (!IsRunAsAdmin())
            //{
            //    // Launch itself as administrator
            //    ProcessStartInfo proc = new ProcessStartInfo();
            //    proc.UseShellExecute = true;
            //    proc.WorkingDirectory = Environment.CurrentDirectory;
            //    proc.FileName = Application.ExecutablePath;
            //    proc.Verb = "runas";

            //    //try
            //    //{
            //    //    Process.Start(proc);
            //    //}
            //    //catch
            //    //{
            //    //    // The user refused the elevation.
            //    //    // Do nothing and return directly ...
            //    //    return;
            //    //}

            //    //Application.Exit();  // Quit itself
            //}
            ////else
            ////{
            ////    MessageBox.Show("The process is running as administrator", "UAC");
            ////}
            #endregion

            DialogResult result = new DialogResult();

            clsMain.ThinAppToolDir = clsMain.GTBTOOLSShare + @"ThinApp\";
            if (clsMain.DebugMode)
                MessageBox.Show(clsMain.ThinAppToolDir, "DebugMsg - ThinAppDir: ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clsMain.VendorName = txtVendorName.Text.Length == 0 ? "NA" : txtVendorName.Text;
            clsMain.AppName = txtAppName.Text;
            clsMain.AppVersion = txtAppVersion.Text;
            clsMain.BldVersion = txtCustBuildVer.Text.Length == 0 ? cboBuildVer.SelectedItem.ToString() : txtCustBuildVer.Text;
            clsMain.ProjectName = lblProjectName.Text.Replace("_", " ");
            clsMain.PackageName = lblProjectName.Text;

            clsMain.TaskUser = "Coordinator"; //Set for single user process usage.
            if (clsMain.TaskUser.ToUpper() == "COORDINATOR" && (!Directory.Exists(clsMain.VendorMediaDir)))
            {
                result = MessageBox.Show(" Do you need to copy Vendor Source to Project VendorMedia share?",
                    "VendorMedia Copy:", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    frmPS_CVM frmCVM = new frmPS_CVM();
                    this.Hide();
                    frmCVM.ShowDialog();
                    this.Show();
                }
            }
            bool dirExists = Directory.Exists(clsMain.ProjectDir);
            if (dirExists)
                result = MessageBox.Show(clsMain.PackageName + " already exists! \r\n Do wnat to continue to use this location?",
                    "Directory Structure Exists:", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Directory.Exists(clsMain.ThinAppToolDir))
            {
                if (result == DialogResult.Yes | !(dirExists))
                {
                    this.Hide();
                    frmTA_Main frmTAMain = new frmTA_Main();
                    frmTAMain.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show(clsMain.ThinAppToolDir + " does not exists!",
                "Directory Structure Missing:", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                clsMain.Bail(1);
            }
            this.Show();
            this.Focus();
        }
        #endregion

        #region Event Control
        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall)
                e.Cancel = true;
        }
        private void rdbThinApp_CheckedChanged(object sender, EventArgs e)
        {
            clsMain.PkgType = "ThinApp";
            clsMain.ThinApp = true;
            lblBuildVerType.Text = "T";
            gpbProjectSettings.Enabled = true;
            ckbDebugMsg.Enabled = true;
        }
        private void txtPackageNamePasted_TextChanged(object sender, EventArgs e)
        {
            txtPackageNamePasted.Text = txtPackageNamePasted.Text.Trim();
            string bldTag = string.Empty;
            if (txtPackageNamePasted.Text.Length != 0)
            {
                string[] SplitPkgName = txtPackageNamePasted.Text.Split('_');
                if (SplitPkgName.GetLength(0) == 3)
                {
                    txtAppName.Text = SplitPkgName[0];
                    txtAppVersion.Text = SplitPkgName[1];
                    if (SplitPkgName[2].Contains("TA"))
                        txtCustBuildVer.Text = SplitPkgName[2];
                    else
                        txtCustBuildVer.Text = SplitPkgName[2] + "TA0";
                }
                if (SplitPkgName.GetLength(0) == 4)
                {
                    txtVendorName.Text = SplitPkgName[0];
                    txtAppName.Text = SplitPkgName[1];
                    txtAppVersion.Text = SplitPkgName[2];
                    if (!SplitPkgName[3].Contains("TA"))
                        txtCustBuildVer.Text = SplitPkgName[3];
                    else
                        txtCustBuildVer.Text = SplitPkgName[3] + "TA0";
                }

            }
        }
        private void ckbDebugMsg_CheckedChanged(object sender, EventArgs e)
        {
            //This is for Testing use ONLY!!!!
            if (ckbDebugMsg.Checked)
            {
                txtVendorName.Text = clsMain.testVendorName;
                txtAppName.Text = clsMain.testAppName;
                txtAppVersion.Text = clsMain.testAppVersion;
                cboBuildVer.SelectedIndex = clsMain.testBuildVer;
                //txtCustBuildVer.Text = clsMain.testCustBuildVer;
            }
        }
        private void txtVendorName_TextChanged(object sender, EventArgs e)
        {
            if (txtVendorName.Text.Length != 0)
            {
                lblVNCNT.Text = txtVendorName.Text.Length.ToString();
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtVendorName.Text : txtVendorName.Text + "_";
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? txtVendorName.Text.Length.ToString()
                    : (txtVendorName.Text.Length + 1).ToString();
            }
            else
            {
                lblVNCNT.Text = "0";
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtVendorName.Text : txtVendorName.Text + "_";
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? txtVendorName.Text.Length.ToString()
                    : (txtVendorName.Text.Length + 1).ToString();
                int cntProjectName = Convert.ToInt32(lblPNCNT.Text);
                if (cntProjectName > clsMain.ProjectFileNameLength)
                {
                    lblPNCNT.ForeColor = Color.Red;
                    lblProjectName.ForeColor = Color.Red;
                    lblPNCNT.Text = (Convert.ToInt32(lblPNCNT.Text) - clsMain.ProjectFileNameLength).ToString();
                    lblPNMsg.Visible = true;
                }
                else
                {
                    lblPNCNT.ForeColor = Color.Green;
                    lblProjectName.ForeColor = Color.Green;
                }
                if (cboBuildVer.SelectedItem.ToString() == string.Empty | lblPNCNT.ForeColor == Color.Red)
                    btnContinue.Enabled = false;
                else
                    btnContinue.Enabled = true;
            }
            if (txtAppName.Text.Length != 0)
            {
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + 1).ToString()
                    : (txtVendorName.Text.Length + txtAppName.Text.Length + 2).ToString();
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" : txtVendorName.Text + "_"
                    + txtAppName.Text + "_";
            }
            if (txtAppVersion.Text.Length != 0)
            {
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                    : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text + "_";
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length + 2).ToString()
                    : (txtVendorName.Text.Length + txtAppName.Text.Length + txtAppVersion.Text.Length + 3).ToString();
            }
            if (cboBuildVer.SelectedIndex != 0)
            {
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                    + lblBuildVerType.Text + cboBuildVer.SelectedItem : txtVendorName.Text + "_"
                    + txtAppName.Text + "_" + txtAppVersion.Text + "_" + lblBuildVerType.Text + cboBuildVer.SelectedItem;
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                    + cboBuildVer.SelectedItem.ToString().Length + 3).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                    + txtAppVersion.Text.Length + cboBuildVer.SelectedItem.ToString().Length + 4).ToString();
            }
        }
        private void txtAppName_TextChanged(object sender, EventArgs e)
        {
            if (txtAppName.Text.Length != 0)
            {
                string chrFound = clsMain.pgtRegEx(txtAppName.Text);
                if (chrFound == string.Empty)
                {
                    lblANCNT.Text = txtAppName.Text.Length.ToString();
                    lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" : txtVendorName.Text + "_"
                        + txtAppName.Text + "_";
                    lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + 1).ToString()
                        : (txtVendorName.Text.Length + txtAppName.Text.Length + 2).ToString();
                    txtAppVersion.Enabled = true;
                }
                else
                {
                    MessageBox.Show("You can not use Special Characters in the Packaging Name"
                       + "\r\n\r\n\t\t " + chrFound
                       + "\r\n\r\n Please change to the alpha work of the special character or leave out of the name.",
                       "PackageName ERROR:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // clsMain.Bail(1);
                }
            }
            else
            {
                txtAppVersion.Text = string.Empty;
                lblProjectName.Text = string.Empty;
                cboBuildVer.SelectedIndex = 0;
                lblANCNT.Text = "0";
                lblAVCNT.Text = "0";
                lblPNCNT.Text = "0";
                btnContinue.Enabled = false;
            }
            if (txtAppVersion.Text.Length != 0)
            {
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                    : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text + "_";
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length + 2).ToString()
                    : (txtVendorName.Text.Length + txtAppName.Text.Length + txtAppVersion.Text.Length + 3).ToString();
            }
            if (cboBuildVer.SelectedIndex != 0)
            {
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                    + lblBuildVerType.Text + cboBuildVer.SelectedItem : txtVendorName.Text + "_"
                    + txtAppName.Text + "_" + txtAppVersion.Text + "_" + lblBuildVerType.Text + cboBuildVer.SelectedItem;
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                    + cboBuildVer.SelectedItem.ToString().Length + 3).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                    + txtAppVersion.Text.Length + cboBuildVer.SelectedItem.ToString().Length + 4).ToString();
            }
        }
        private void txtAppVersion_TextChanged(object sender, EventArgs e)
        {
            if (txtAppVersion.Text.Length != 0)
            {
                lblAVCNT.Text = txtAppVersion.Text.Length.ToString();
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text + "_";
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length + 2).ToString()
                   : (txtVendorName.Text.Length + txtAppName.Text.Length + txtAppVersion.Text.Length + 3).ToString();
                cboBuildVer.Enabled = true;
                txtCustBuildVer.Enabled = true;
            }
            else
            {
                txtAppVersion.Text = string.Empty;
                cboBuildVer.SelectedIndex = 0;
                lblBVCNT.Text = "0";
            }
            if (cboBuildVer.SelectedIndex != 0)
            {
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                    + lblBuildVerType.Text + cboBuildVer.SelectedItem : txtVendorName.Text + "_"
                    + txtAppName.Text + "_" + txtAppVersion.Text + "_" + lblBuildVerType.Text + cboBuildVer.SelectedItem;
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                    + cboBuildVer.SelectedItem.ToString().Length + 3).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                    + txtAppVersion.Text.Length + cboBuildVer.SelectedItem.ToString().Length + 4).ToString();
            }
        }
        private void cboBuildVer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboBuildVer.SelectedIndex != 0)
            {
                lblBVCNT.Text = (cboBuildVer.SelectedItem.ToString().Length + 1).ToString();
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                     + lblBuildVerType.Text + cboBuildVer.SelectedItem : txtVendorName.Text + "_"
                     + txtAppName.Text + "_" + txtAppVersion.Text + "_" + lblBuildVerType.Text + cboBuildVer.SelectedItem;
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                   + cboBuildVer.SelectedItem.ToString().Length + 3).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                   + txtAppVersion.Text.Length + cboBuildVer.SelectedItem.ToString().Length + 4).ToString();
                txtCustBuildVer.Enabled = false;
            }
            else
            {
                lblBVCNT.Text = "0";
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text
                    + cboBuildVer.SelectedItem : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text;
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                   + 1).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                   + txtAppVersion.Text.Length + 2).ToString();
                txtCustBuildVer.Enabled = true;
            }
            int cntProjectName = Convert.ToInt32(lblPNCNT.Text);
            if (cntProjectName > clsMain.ProjectFileNameLength)
            {
                lblPNCNT.ForeColor = Color.Red;
                lblProjectName.ForeColor = Color.Red;
                lblPNCNT.Text = (Convert.ToInt32(lblPNCNT.Text) - clsMain.ProjectFileNameLength).ToString();
                lblPNMsg.Visible = true;
            }
            else
            {
                lblPNCNT.ForeColor = Color.Green;
                lblProjectName.ForeColor = Color.Green;
                lblPNMsg.Visible = false;
            }
            if (cboBuildVer.SelectedItem.ToString() == string.Empty | lblPNCNT.ForeColor == Color.Red)
                btnContinue.Enabled = false;
            else
                btnContinue.Enabled = true;
        }
        private void txtCustBuildVer_TextChanged(object sender, EventArgs e)
        {
            if (cboBuildVer.SelectedIndex == 0)
            {
                cboBuildVer.SelectedIndex = 0;
                cboBuildVer.Enabled = false;
                lblBVCNT.Text = "0";
                if (txtCustBuildVer.Text.Length != 0)
                {
                    lblCBVCNT.Text = (txtCustBuildVer.Text.Length).ToString();
                    lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                         + txtCustBuildVer.Text : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text + "_"
                         + txtCustBuildVer.Text;
                    lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                       + txtCustBuildVer.Text.Length + 2).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                       + txtAppVersion.Text.Length + txtCustBuildVer.Text.Length + 3).ToString();
                    btnContinue.Enabled = true;
                }
                else
                {
                    cboBuildVer.Enabled = true;
                    //txtCustBuildVer.Enabled = false;
                    lblCBVCNT.Text = "0";
                    lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text
                        : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text;
                    lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                       + 1).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                       + txtAppVersion.Text.Length + 2).ToString();
                    btnContinue.Enabled = false;
                }
            }
            else
            {
                lblProjectName.Text = txtVendorName.Text == string.Empty ? txtAppName.Text + "_" + txtAppVersion.Text + "_"
                     + txtCustBuildVer.Text : txtVendorName.Text + "_" + txtAppName.Text + "_" + txtAppVersion.Text + "_"
                     + txtCustBuildVer.Text;
                lblPNCNT.Text = txtVendorName.Text == string.Empty ? (txtAppName.Text.Length + txtAppVersion.Text.Length
                   + txtCustBuildVer.Text.Length + 2).ToString() : (txtVendorName.Text.Length + txtAppName.Text.Length
                   + txtAppVersion.Text.Length + txtCustBuildVer.Text.Length + 3).ToString();
                txtCustBuildVer.Text = string.Empty;
                lblCBVCNT.Text = "0";
                txtCustBuildVer.Enabled = false;
            }
            int cntProjectName = Convert.ToInt32(lblPNCNT.Text);
            if (cntProjectName > clsMain.ProjectFileNameLength)
            {
                lblPNCNT.ForeColor = Color.Red;
                lblProjectName.ForeColor = Color.Red;
                lblPNCNT.Text = (Convert.ToInt32(lblPNCNT.Text) - clsMain.ProjectFileNameLength).ToString();
                lblPNMsg.Visible = true;
            }
            else
            {
                lblPNCNT.ForeColor = Color.Green;
                lblProjectName.ForeColor = Color.Green;
                lblPNMsg.Visible = false;
            }
            if (txtCustBuildVer.Text == string.Empty | lblPNCNT.ForeColor == Color.Red)
                btnContinue.Enabled = false;
            else
                btnContinue.Enabled = true;
        }

        #endregion

        #region Helper Functions for Admin Privileges and Elevation Status

        /// <summary>
        /// The function checks whether the primary access token of the process belongs 
        /// to user account that is a member of the local Administrators group, even if 
        /// it currently is not elevated.
        /// </summary>
        /// <returns>
        /// Returns true if the primary access token of the process belongs to user 
        /// account that is a member of the local Administrators group. Returns false 
        /// if the token does not.
        /// </returns>
        /// <exception cref="System.ComponentModel.Win32Exception">
        /// When any native Windows API call fails, the function throws a Win32Exception 
        /// with the last error code.
        /// </exception>
        internal bool IsUserInAdminGroup()
        {
            bool fInAdminGroup = false;
            SafeTokenHandle hToken = null;
            SafeTokenHandle hTokenToCheck = null;
            IntPtr pElevationType = IntPtr.Zero;
            IntPtr pLinkedToken = IntPtr.Zero;
            int cbSize = 0;

            try
            {
                // Open the access token of the current process for query and duplicate.
                if (!NativeMethods.OpenProcessToken(Process.GetCurrentProcess().Handle,
                    NativeMethods.TOKEN_QUERY | NativeMethods.TOKEN_DUPLICATE, out hToken))
                {
                    throw new Win32Exception();
                }

                // Determine whether system is running Windows Vista or later operating 
                // systems (major version >= 6) because they support linked tokens, but 
                // previous versions (major version < 6) do not.
                if (Environment.OSVersion.Version.Major >= 6)
                {
                    // Running Windows Vista or later (major version >= 6). 
                    // Determine token type: limited, elevated, or default. 

                    // Allocate a buffer for the elevation type information.
                    cbSize = sizeof(TOKEN_ELEVATION_TYPE);
                    pElevationType = Marshal.AllocHGlobal(cbSize);
                    if (pElevationType == IntPtr.Zero)
                    {
                        throw new Win32Exception();
                    }

                    // Retrieve token elevation type information.
                    if (!NativeMethods.GetTokenInformation(hToken,
                        TOKEN_INFORMATION_CLASS.TokenElevationType, pElevationType,
                        cbSize, out cbSize))
                    {
                        throw new Win32Exception();
                    }

                    // Marshal the TOKEN_ELEVATION_TYPE enum from native to .NET.
                    TOKEN_ELEVATION_TYPE elevType = (TOKEN_ELEVATION_TYPE)
                        Marshal.ReadInt32(pElevationType);

                    // If limited, get the linked elevated token for further check.
                    if (elevType == TOKEN_ELEVATION_TYPE.TokenElevationTypeLimited)
                    {
                        // Allocate a buffer for the linked token.
                        cbSize = IntPtr.Size;
                        pLinkedToken = Marshal.AllocHGlobal(cbSize);
                        if (pLinkedToken == IntPtr.Zero)
                        {
                            throw new Win32Exception();
                        }

                        // Get the linked token.
                        if (!NativeMethods.GetTokenInformation(hToken,
                            TOKEN_INFORMATION_CLASS.TokenLinkedToken, pLinkedToken,
                            cbSize, out cbSize))
                        {
                            throw new Win32Exception();
                        }

                        // Marshal the linked token value from native to .NET.
                        IntPtr hLinkedToken = Marshal.ReadIntPtr(pLinkedToken);
                        hTokenToCheck = new SafeTokenHandle(hLinkedToken);
                    }
                }

                // CheckTokenMembership requires an impersonation token. If we just got 
                // a linked token, it already is an impersonation token.  If we did not 
                // get a linked token, duplicate the original into an impersonation 
                // token for CheckTokenMembership.
                if (hTokenToCheck == null)
                {
                    if (!NativeMethods.DuplicateToken(hToken,
                        SECURITY_IMPERSONATION_LEVEL.SecurityIdentification,
                        out hTokenToCheck))
                    {
                        throw new Win32Exception();
                    }
                }

                // Check if the token to be checked contains admin SID.
                WindowsIdentity id = new WindowsIdentity(hTokenToCheck.DangerousGetHandle());
                WindowsPrincipal principal = new WindowsPrincipal(id);
                fInAdminGroup = principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            finally
            {
                // Centralized cleanup for all allocated resources. 
                if (hToken != null)
                {
                    hToken.Close();
                    hToken = null;
                }
                if (hTokenToCheck != null)
                {
                    hTokenToCheck.Close();
                    hTokenToCheck = null;
                }
                if (pElevationType != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pElevationType);
                    pElevationType = IntPtr.Zero;
                }
                if (pLinkedToken != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pLinkedToken);
                    pLinkedToken = IntPtr.Zero;
                }
            }

            return fInAdminGroup;
        }


        /// <summary>
        /// The function checks whether the current process is run as administrator.
        /// In other words, it dictates whether the primary access token of the 
        /// process belongs to user account that is a member of the local 
        /// Administrators group and it is elevated.
        /// </summary>
        /// <returns>
        /// Returns true if the primary access token of the process belongs to user 
        /// account that is a member of the local Administrators group and it is 
        /// elevated. Returns false if the token does not.
        /// </returns>
        internal bool IsRunAsAdmin()
        {
            WindowsIdentity id = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(id);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }


        /// <summary>
        /// The function gets the elevation information of the current process. It 
        /// dictates whether the process is elevated or not. Token elevation is only 
        /// available on Windows Vista and newer operating systems, thus 
        /// IsProcessElevated throws a C++ exception if it is called on systems prior 
        /// to Windows Vista. It is not appropriate to use this function to determine 
        /// whether a process is run as administartor.
        /// </summary>
        /// <returns>
        /// Returns true if the process is elevated. Returns false if it is not.
        /// </returns>
        /// <exception cref="System.ComponentModel.Win32Exception">
        /// When any native Windows API call fails, the function throws a Win32Exception 
        /// with the last error code.
        /// </exception>
        /// <remarks>
        /// TOKEN_INFORMATION_CLASS provides TokenElevationType to check the elevation 
        /// type (TokenElevationTypeDefault / TokenElevationTypeLimited / 
        /// TokenElevationTypeFull) of the process. It is different from TokenElevation 
        /// in that, when UAC is turned off, elevation type always returns 
        /// TokenElevationTypeDefault even though the process is elevated (Integrity 
        /// Level == High). In other words, it is not safe to say if the process is 
        /// elevated based on elevation type. Instead, we should use TokenElevation. 
        /// </remarks>
        internal bool IsProcessElevated()
        {
            bool fIsElevated = false;
            SafeTokenHandle hToken = null;
            int cbTokenElevation = 0;
            IntPtr pTokenElevation = IntPtr.Zero;

            try
            {
                // Open the access token of the current process with TOKEN_QUERY.
                if (!NativeMethods.OpenProcessToken(Process.GetCurrentProcess().Handle,
                    NativeMethods.TOKEN_QUERY, out hToken))
                {
                    throw new Win32Exception();
                }

                // Allocate a buffer for the elevation information.
                cbTokenElevation = Marshal.SizeOf(typeof(TOKEN_ELEVATION));
                pTokenElevation = Marshal.AllocHGlobal(cbTokenElevation);
                if (pTokenElevation == IntPtr.Zero)
                {
                    throw new Win32Exception();
                }

                // Retrieve token elevation information.
                if (!NativeMethods.GetTokenInformation(hToken,
                    TOKEN_INFORMATION_CLASS.TokenElevation, pTokenElevation,
                    cbTokenElevation, out cbTokenElevation))
                {
                    // When the process is run on operating systems prior to Windows 
                    // Vista, GetTokenInformation returns false with the error code 
                    // ERROR_INVALID_PARAMETER because TokenElevation is not supported 
                    // on those operating systems.
                    throw new Win32Exception();
                }

                // Marshal the TOKEN_ELEVATION struct from native to .NET object.
                TOKEN_ELEVATION elevation = (TOKEN_ELEVATION)Marshal.PtrToStructure(
                    pTokenElevation, typeof(TOKEN_ELEVATION));

                // TOKEN_ELEVATION.TokenIsElevated is a non-zero value if the token 
                // has elevated privileges; otherwise, a zero value.
                fIsElevated = (elevation.TokenIsElevated != 0);
            }
            finally
            {
                // Centralized cleanup for all allocated resources. 
                if (hToken != null)
                {
                    hToken.Close();
                    hToken = null;
                }
                if (pTokenElevation != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pTokenElevation);
                    pTokenElevation = IntPtr.Zero;
                    cbTokenElevation = 0;
                }
            }

            return fIsElevated;
        }


        /// <summary>
        /// The function gets the integrity level of the current process. Integrity 
        /// level is only available on Windows Vista and newer operating systems, thus 
        /// GetProcessIntegrityLevel throws a C++ exception if it is called on systems 
        /// prior to Windows Vista.
        /// </summary>
        /// <returns>
        /// Returns the integrity level of the current process. It is usually one of 
        /// these values:
        /// 
        ///    SECURITY_MANDATORY_UNTRUSTED_RID - means untrusted level. It is used 
        ///    by processes started by the Anonymous group. Blocks most write access.
        ///    (SID: S-1-16-0x0)
        ///    
        ///    SECURITY_MANDATORY_LOW_RID - means low integrity level. It is used by
        ///    Protected Mode Internet Explorer. Blocks write acess to most objects 
        ///    (such as files and registry keys) on the system. (SID: S-1-16-0x1000)
        /// 
        ///    SECURITY_MANDATORY_MEDIUM_RID - means medium integrity level. It is 
        ///    used by normal applications being launched while UAC is enabled. 
        ///    (SID: S-1-16-0x2000)
        ///    
        ///    SECURITY_MANDATORY_HIGH_RID - means high integrity level. It is used 
        ///    by administrative applications launched through elevation when UAC is 
        ///    enabled, or normal applications if UAC is disabled and the user is an 
        ///    administrator. (SID: S-1-16-0x3000)
        ///    
        ///    SECURITY_MANDATORY_SYSTEM_RID - means system integrity level. It is 
        ///    used by services and other system-level applications (such as Wininit, 
        ///    Winlogon, Smss, etc.)  (SID: S-1-16-0x4000)
        /// 
        /// </returns>
        /// <exception cref="System.ComponentModel.Win32Exception">
        /// When any native Windows API call fails, the function throws a Win32Exception 
        /// with the last error code.
        /// </exception>
        internal int GetProcessIntegrityLevel()
        {
            int IL = -1;
            SafeTokenHandle hToken = null;
            int cbTokenIL = 0;
            IntPtr pTokenIL = IntPtr.Zero;

            try
            {
                // Open the access token of the current process with TOKEN_QUERY.
                if (!NativeMethods.OpenProcessToken(Process.GetCurrentProcess().Handle,
                    NativeMethods.TOKEN_QUERY, out hToken))
                {
                    throw new Win32Exception();
                }

                // Then we must query the size of the integrity level information 
                // associated with the token. Note that we expect GetTokenInformation 
                // to return false with the ERROR_INSUFFICIENT_BUFFER error code 
                // because we've given it a null buffer. On exit cbTokenIL will tell 
                // the size of the group information.
                if (!NativeMethods.GetTokenInformation(hToken,
                    TOKEN_INFORMATION_CLASS.TokenIntegrityLevel, IntPtr.Zero, 0,
                    out cbTokenIL))
                {
                    int error = Marshal.GetLastWin32Error();
                    if (error != NativeMethods.ERROR_INSUFFICIENT_BUFFER)
                    {
                        // When the process is run on operating systems prior to 
                        // Windows Vista, GetTokenInformation returns false with the 
                        // ERROR_INVALID_PARAMETER error code because 
                        // TokenIntegrityLevel is not supported on those OS's.
                        throw new Win32Exception(error);
                    }
                }

                // Now we allocate a buffer for the integrity level information.
                pTokenIL = Marshal.AllocHGlobal(cbTokenIL);
                if (pTokenIL == IntPtr.Zero)
                {
                    throw new Win32Exception();
                }

                // Now we ask for the integrity level information again. This may fail 
                // if an administrator has added this account to an additional group 
                // between our first call to GetTokenInformation and this one.
                if (!NativeMethods.GetTokenInformation(hToken,
                    TOKEN_INFORMATION_CLASS.TokenIntegrityLevel, pTokenIL, cbTokenIL,
                    out cbTokenIL))
                {
                    throw new Win32Exception();
                }

                // Marshal the TOKEN_MANDATORY_LABEL struct from native to .NET object.
                TOKEN_MANDATORY_LABEL tokenIL = (TOKEN_MANDATORY_LABEL)
                    Marshal.PtrToStructure(pTokenIL, typeof(TOKEN_MANDATORY_LABEL));

                // Integrity Level SIDs are in the form of S-1-16-0xXXXX. (e.g. 
                // S-1-16-0x1000 stands for low integrity level SID). There is one 
                // and only one subauthority.
                IntPtr pIL = NativeMethods.GetSidSubAuthority(tokenIL.Label.Sid, 0);
                IL = Marshal.ReadInt32(pIL);
            }
            finally
            {
                // Centralized cleanup for all allocated resources. 
                if (hToken != null)
                {
                    hToken.Close();
                    hToken = null;
                }
                if (pTokenIL != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pTokenIL);
                    pTokenIL = IntPtr.Zero;
                    cbTokenIL = 0;
                }
            }

            return IL;
        }

        #endregion

    }
}
