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
    public partial class frmTA_PRSS : Form
    {

        public frmTA_PRSS()
        {
            InitializeComponent();
            this.Text = "ThinApp Pre-Snapshot:";
            this.MinimumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            this.MaximumSize = new System.Drawing.Size(this.Size.Width, this.Size.Height);
            lblProjectName.Text = clsMain.PackageName;
            txtLastCapVerUsed.Text = clsMain.ThinAppCapVer;
        }

        private void frmTA_PRSS_Load(object sender, EventArgs e)
        {
            #region populate ThinAppVer ListView
            clsMain.ThinAppVerDirs = new Hashtable();
            ltvTaCapSelectVer.View = View.Details;
            ltvTaCapSelectVer.MultiSelect = false;
            ltvTaCapSelectVer.Columns.Add("Version(s) Available", 260, HorizontalAlignment.Left);
            foreach (DirectoryInfo ThinAppVerDir in new DirectoryInfo(clsMain.ThinAppToolDir).GetDirectories())
            {
                if (!(ThinAppVerDir.Name.ToUpper().Contains("_THINREG") || ThinAppVerDir.Name.ToUpper().Contains("_PROD")))
                    clsMain.ThinAppVerDirs.Add(ThinAppVerDir.Name, ThinAppVerDir.FullName);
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
            clsMain.exitErrCode = 2;
            clsMain.btnBackUsed = true;
            this.Close();
        }
        private void btnTA_BuildStart_Click(object sender, EventArgs e)
        {
            DialogResult result = new DialogResult();

            try
            {
                if (File.Exists(clsMain.ThinAppPreScanFilePath))
                {
                    result = MessageBox.Show("If you continue, all Scans will be reset!! \r\n\r\n Do you want to continue?",
                        "PreScan SnapShot:", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                        clsFileSys.DeleteFilesbyExt(clsMain.ThinAppCaptureDir, "snapshot");
                }
                this.Enabled = false;
                clsExtProc.RunApp("Snapshot", clsMain.ThinAppSnapShotExe, clsMain.ThinAppPreScanFilePath, true);
            }
            catch (Exception ex)
            {
                clsMain.exitErrCode = 1;
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Close();
            }

        }
        #endregion

        #region Event Controls
        private void frmTA_PRSS_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.ApplicationExitCall && clsMain.btnBackUsed == false)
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
