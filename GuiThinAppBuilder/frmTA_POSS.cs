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
    public partial class frmTA_POSS : Form
    {
        DialogResult pgtResult = new DialogResult();

        public frmTA_POSS()
        {
            InitializeComponent();
            this.Text = "ThinApp Caputre:";
            sstpTASSSLabel.Text = "ThinApp Status:";
            lblProjectName.Text = clsMain.PackageName;
            txtLastCapVerUsed.Text = clsMain.ThinAppCapVer;
            clsMain.GetThinAppSettings();

            //Set default for Directroy isolation Mode
            foreach (DictionaryEntry item in clsMain.ThinAppPkgIni)
            {
                if (item.Key.ToString().ToUpper() == "DIRECTORYISOLATIONMODE")
                {
                    ckbTA_DirectoryIsolationMode.Checked = true;
                }
            }
        }

        private void frmTA_POSS_Load(object sender, EventArgs e)
        {
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);

            #region populate ThinAppVer ListView
            clsMain.ThinAppVerDirs = new Hashtable();
            ltvTaCapSelectVer.View = View.Details;
            ltvTaCapSelectVer.Columns.Add("Version(s) Available", 260, HorizontalAlignment.Left);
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
                ltvTaCapSelectVer.Items.Add(x);
            }
            //ltvTaCapSelectVer_ColumnClick(
            ltvTaCapSelectVer.Sorting = SortOrder.Descending;
            #endregion
        }

        #region Button Controls
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ltvTaCapSelectVer.Clear();
            clsMain.btnBackUsed = true;
            this.Close();
        }
        private void btnTA_BuildStart_Click(object sender, EventArgs e)
        {
            DialogResult result = new DialogResult();

            //string taSnapShotExeDrvLtr = clsFileSys.MapAvailableDrive("ThinAppDir", clsMain.ThinAppToolDir + clsMain.ThinAppUsedVer, false);

            if (clsMain.DebugMode)
                MessageBox.Show("ThinApp Capture Dir: " + clsMain.ThinAppCaptureDir);

            string taCaptureDrvLtr = clsFileSys.MapAvailableDrive("ThinAppCaptureDir", clsMain.ThinAppCaptureDir, false);

            #region Post-Scan Method
            if (File.Exists(taCaptureDrvLtr + clsMain.ThinAppPreScanFile))
            {
                try
                {
                    if (File.Exists(taCaptureDrvLtr + clsMain.ThinAppPostScanFile))
                    {
                        result = MessageBox.Show("Do you want to use the existing post-scan file? \r\n\r\n"
                            + " *If you select 'No', the current post-scan file will be regenerated.",
                            "PostScan Exists:", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No)
                        {
                            clsFileSys.DeleteFile(clsMain.ThinAppCaptureDir + "Post.snapshot");
                            //clsFileSys.DeleteFilesbyExt(clsMain.ThinAppCaptureDir, "snapshot");
                            this.Enabled = false;
                            sstpTASSSLabel.Text = "ThinApp Satus: Creating Post-Snapshot...";
                            this.Refresh();
                            clsExtProc.RunApp("Snapshot", clsMain.ThinAppSnapShotExe, clsMain.ThinAppPostScanFilePath, true);
                            sstpTASSSLabel.Text = "ThinApp Satus: Post-Snapshot Completed...";
                            this.Refresh();
                        }
                    }
                    else
                    {
                        this.Enabled = false;
                        sstpTASSSLabel.Text = "ThinApp Satus: Creating Post-Snapshot...";
                        this.Refresh();
                        clsExtProc.RunApp("Snapshot", clsMain.ThinAppSnapShotExe, clsMain.ThinAppPostScanFilePath, true);
                        sstpTASSSLabel.Text = "ThinApp Satus: Post-Snapshot Completed...";
                        this.Refresh();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            else
                MessageBox.Show("You are missing the pre-scan file [" + clsMain.ThinAppPreScanFilePath + "]. \r\n\r\n You must run 'Pre-Scan System' step first.",
                    "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            #endregion
            #region CreateCaptureIni
            try
            {
                //sstpTASSSLabel.Text = "Mapping the First Available Drive Letter....";
                //this.Refresh();
                string taPreScanFilePath = taCaptureDrvLtr + clsMain.ThinAppPreScanFile;
                string taPostScanFilePath = taCaptureDrvLtr + clsMain.ThinAppPostScanFile;
                string taCaptureIniFilePath = taCaptureDrvLtr + clsMain.ThinAppCaptureIniFile;
                string taSuggestedIniFilePath = taCaptureDrvLtr + clsMain.ThinAppSuggestedIniFile;

                if (File.Exists(taCaptureIniFilePath))
                    pgtResult = MessageBox.Show("Do you want to re-create the capture.ini file?", "Captured.ini Exists:",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (pgtResult == DialogResult.Yes)
                {
                    #region ThinApp Project.ini File Backup
                    if (File.Exists(taCaptureIniFilePath))
                    {
                        clsFileSys.BackupFile(taCaptureDrvLtr, clsMain.ThinAppCaptureIniFile);
                        //clsFileSys.DeleteFile(taCaptureIniFilePath);
                    }
                    if (File.Exists(taSuggestedIniFilePath))
                    {
                        clsFileSys.BackupFile(taCaptureDrvLtr, clsMain.ThinAppSuggestedIniFile);
                        //clsFileSys.DeleteFile(taSuggestedIniFilePath);
                    }
                    #endregion
                }
                #region Create Capture.ini File
                if (pgtResult == DialogResult.Yes | pgtResult == DialogResult.None)
                {
                    if (ckbTA_VirtIE6EntryPoint.Checked)
                    {
                        clsExtProc.RunApp("snapshot", clsMain.ThinAppSnapShotExe, @"""" + taPreScanFilePath
                            + @""" -SuggestProject """ + taPostScanFilePath + @""" """ + taCaptureIniFilePath
                            + @""" -IESelection 2", true);
                    }
                    else
                    {
                        //clsExtProc.RunApp("snapshot", taSnapShotExeDrvLtr + "snapshot.exe", @"""" + taPreScanFilePath
                        //    + @""" -SuggestProject """ + taPostScanFilePath + @""" """ + taCaptureIniFilePath + @"""", true);
                        //sstpTASSSLabel.Text = "Captured.ini Created...";
                        //this.Refresh();
                        clsExtProc.RunApp("snapshot", clsMain.ThinAppSnapShotExe, @"""" + taPreScanFilePath
                            + @""" -SuggestProject """ + taPostScanFilePath + @""" """ + taCaptureIniFilePath + @"""", true);
                        sstpTASSSLabel.Text = "Captured.ini Created...";
                        this.Refresh();

                    }
                }
                #endregion
                #region Create Suggested.ini File
                clsCfgINI.IniFile(taCaptureIniFilePath);
                var Sections = clsCfgINI.GetSections();
                clsCfgINI.WriteIniFile(taSuggestedIniFilePath);

                if (ckbTA_VirtIE6EntryPoint.Checked)
                {
                    foreach (string section in Sections)
                    {
                        if (section.Contains("}.dat"))
                        {
                            clsFileSys.ModifyLineInFile("{.dat]", "[" + clsMain.PackageName + ".dat]",
                                taCaptureIniFilePath, taSuggestedIniFilePath);
                        }
                    }
                }
                else
                {
                    Sections = clsCfgINI.GetSections();
                    foreach (string section in Sections)
                    {
                        if (section.Contains("VirtIE6.exe"))
                            clsCfgINI.DeleteSection("VirtIE6.exe");
                        if (section.Contains(".dat"))
                        {
                            clsFileSys.ModifyLineInFile(".dat]", "[" + clsMain.PackageName + ".dat]",
                                taCaptureIniFilePath, taSuggestedIniFilePath);
                        }
                    }
                }
                #endregion
                #region Modify Suggested.ini
                frmTA_CreateModifiedIni frmModifiedIni = new frmTA_CreateModifiedIni(ckbTA_DirectoryIsolationMode.Checked,
                    ckbTA_VirtIE6EntryPoint.Checked);
                this.Hide();
                frmModifiedIni.ShowDialog();
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                clsFileSys.DisconnectDrive(taCaptureDrvLtr, true, false);
                this.Close();
            }
            #endregion
        }
        #endregion

        #region Event Controls
        private void frmTA_POSS_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall  && clsMain.btnBackUsed == false)
                e.Cancel = true;
        }
        private void ltvTaCapSelectVer_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (ltvTaCapSelectVer.CheckedItems.Count != 0 && !(ltvTaCapSelectVer.CheckedItems.Count > 1))
            {
                btnTA_BuildStart.Enabled = true;
                for (int i = 0; i <= ltvTaCapSelectVer.CheckedItems.Count - 1; i++)
                {
                    clsMain.ThinAppUsedVer = ltvTaCapSelectVer.CheckedItems[i].Text.StartsWith("*")
                        ? ltvTaCapSelectVer.CheckedItems[i].Text.TrimStart('*')
                        : ltvTaCapSelectVer.CheckedItems[i].Text;
                }
            }
            else
                btnTA_BuildStart.Enabled = false;
        }
        private void ltvTaCapSelectVer_ItemCheck(object sender, ItemCheckEventArgs e)
        {

        }
        private void ltvTaCapSelectVer_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            ItemComparer sorter = ltvTaCapSelectVer.ListViewItemSorter as ItemComparer;
            if (sorter == null)
            {
                sorter = new ItemComparer(e.Column);
                sorter.Order = SortOrder.Ascending;
                ltvTaCapSelectVer.ListViewItemSorter = sorter;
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
            ltvTaCapSelectVer.Sort();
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
