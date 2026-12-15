namespace GuiThinAppBuilder
{
    partial class frmPS_CVM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPS_CVM));
            this.ofdPS_CVM = new System.Windows.Forms.OpenFileDialog();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkPOCVM_Overwite = new System.Windows.Forms.CheckBox();
            this.cboPS_CVM_VSLoc = new System.Windows.Forms.ComboBox();
            this.lblPS_CVM_SelectVMLoc = new System.Windows.Forms.Label();
            this.lblPOCVM_Line = new System.Windows.Forms.Label();
            this.lstPS_CVM_RomDirves = new System.Windows.Forms.ListBox();
            this.fbdPS_CVM = new System.Windows.Forms.FolderBrowserDialog();
            this.grbPS_CVM_CDDriveSelect = new System.Windows.Forms.GroupBox();
            this.rdbBlank = new System.Windows.Forms.RadioButton();
            this.optPS_CVM_Files = new System.Windows.Forms.RadioButton();
            this.grbPS_CVM_BrowseOpt = new System.Windows.Forms.GroupBox();
            this.optPS_CVM_Folders = new System.Windows.Forms.RadioButton();
            this.lblPS_CVM_PrjName = new System.Windows.Forms.Label();
            this.lblPS_CVM2 = new System.Windows.Forms.Label();
            this.lblPS_CVM1 = new System.Windows.Forms.Label();
            this.btnStartCopy = new System.Windows.Forms.Button();
            this.grbPS_CVM_CDDriveSelect.SuspendLayout();
            this.grbPS_CVM_BrowseOpt.SuspendLayout();
            this.SuspendLayout();
            // 
            // ofdPS_CVM
            // 
            this.ofdPS_CVM.FileName = "openFileDialog1";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(165, 315);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(91, 23);
            this.btnCancel.TabIndex = 29;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // chkPOCVM_Overwite
            // 
            this.chkPOCVM_Overwite.AutoSize = true;
            this.chkPOCVM_Overwite.Checked = true;
            this.chkPOCVM_Overwite.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPOCVM_Overwite.Enabled = false;
            this.chkPOCVM_Overwite.Location = new System.Drawing.Point(20, 258);
            this.chkPOCVM_Overwite.Name = "chkPOCVM_Overwite";
            this.chkPOCVM_Overwite.Size = new System.Drawing.Size(197, 17);
            this.chkPOCVM_Overwite.TabIndex = 28;
            this.chkPOCVM_Overwite.Text = "Overwrite Project VendorMedia Files";
            this.chkPOCVM_Overwite.UseVisualStyleBackColor = true;
            this.chkPOCVM_Overwite.Visible = false;
            // 
            // cboPS_CVM_VSLoc
            // 
            this.cboPS_CVM_VSLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPS_CVM_VSLoc.Enabled = false;
            this.cboPS_CVM_VSLoc.FormattingEnabled = true;
            this.cboPS_CVM_VSLoc.Items.AddRange(new object[] {
            "<Select Option>"});
            this.cboPS_CVM_VSLoc.Location = new System.Drawing.Point(20, 231);
            this.cboPS_CVM_VSLoc.Name = "cboPS_CVM_VSLoc";
            this.cboPS_CVM_VSLoc.Size = new System.Drawing.Size(261, 21);
            this.cboPS_CVM_VSLoc.TabIndex = 27;
            this.cboPS_CVM_VSLoc.Text = "<Select Option>";
            this.cboPS_CVM_VSLoc.SelectedIndexChanged += new System.EventHandler(this.cboPS_CVM_VSLoc_SelectedIndexChanged);
            this.cboPS_CVM_VSLoc.MouseClick += new System.Windows.Forms.MouseEventHandler(this.cboPS_CVM_VSLoc_MouseClick);
            // 
            // lblPS_CVM_SelectVMLoc
            // 
            this.lblPS_CVM_SelectVMLoc.AutoSize = true;
            this.lblPS_CVM_SelectVMLoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPS_CVM_SelectVMLoc.Location = new System.Drawing.Point(17, 212);
            this.lblPS_CVM_SelectVMLoc.Name = "lblPS_CVM_SelectVMLoc";
            this.lblPS_CVM_SelectVMLoc.Size = new System.Drawing.Size(285, 15);
            this.lblPS_CVM_SelectVMLoc.TabIndex = 26;
            this.lblPS_CVM_SelectVMLoc.Text = "Select location where Vendor Source can be found:";
            // 
            // lblPOCVM_Line
            // 
            this.lblPOCVM_Line.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPOCVM_Line.AutoSize = true;
            this.lblPOCVM_Line.BackColor = System.Drawing.Color.Black;
            this.lblPOCVM_Line.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblPOCVM_Line.Location = new System.Drawing.Point(10, 202);
            this.lblPOCVM_Line.MaximumSize = new System.Drawing.Size(0, 4);
            this.lblPOCVM_Line.MinimumSize = new System.Drawing.Size(350, 0);
            this.lblPOCVM_Line.Name = "lblPOCVM_Line";
            this.lblPOCVM_Line.Size = new System.Drawing.Size(350, 4);
            this.lblPOCVM_Line.TabIndex = 25;
            // 
            // lstPS_CVM_RomDirves
            // 
            this.lstPS_CVM_RomDirves.FormattingEnabled = true;
            this.lstPS_CVM_RomDirves.Location = new System.Drawing.Point(7, 20);
            this.lstPS_CVM_RomDirves.Name = "lstPS_CVM_RomDirves";
            this.lstPS_CVM_RomDirves.Size = new System.Drawing.Size(143, 56);
            this.lstPS_CVM_RomDirves.TabIndex = 0;
            this.lstPS_CVM_RomDirves.SelectedIndexChanged += new System.EventHandler(this.lstPS_CVM_RomDirves_SelectedIndexChanged);
            // 
            // grbPS_CVM_CDDriveSelect
            // 
            this.grbPS_CVM_CDDriveSelect.Controls.Add(this.lstPS_CVM_RomDirves);
            this.grbPS_CVM_CDDriveSelect.Location = new System.Drawing.Point(189, 98);
            this.grbPS_CVM_CDDriveSelect.Name = "grbPS_CVM_CDDriveSelect";
            this.grbPS_CVM_CDDriveSelect.Size = new System.Drawing.Size(156, 92);
            this.grbPS_CVM_CDDriveSelect.TabIndex = 24;
            this.grbPS_CVM_CDDriveSelect.TabStop = false;
            this.grbPS_CVM_CDDriveSelect.Text = "CD/DVD Drive Select:";
            this.grbPS_CVM_CDDriveSelect.Visible = false;
            // 
            // rdbBlank
            // 
            this.rdbBlank.AutoCheck = false;
            this.rdbBlank.AutoSize = true;
            this.rdbBlank.Location = new System.Drawing.Point(45, 20);
            this.rdbBlank.Name = "rdbBlank";
            this.rdbBlank.Size = new System.Drawing.Size(65, 17);
            this.rdbBlank.TabIndex = 2;
            this.rdbBlank.TabStop = true;
            this.rdbBlank.Tag = "Folders";
            this.rdbBlank.Text = "Folder(s)";
            this.rdbBlank.UseVisualStyleBackColor = true;
            this.rdbBlank.Visible = false;
            // 
            // optPS_CVM_Files
            // 
            this.optPS_CVM_Files.AutoSize = true;
            this.optPS_CVM_Files.Location = new System.Drawing.Point(45, 59);
            this.optPS_CVM_Files.Name = "optPS_CVM_Files";
            this.optPS_CVM_Files.Size = new System.Drawing.Size(52, 17);
            this.optPS_CVM_Files.TabIndex = 1;
            this.optPS_CVM_Files.Tag = "Files";
            this.optPS_CVM_Files.Text = "File(s)";
            this.optPS_CVM_Files.UseVisualStyleBackColor = true;
            this.optPS_CVM_Files.CheckedChanged += new System.EventHandler(this.optPS_CVM_Files_CheckedChanged);
            // 
            // grbPS_CVM_BrowseOpt
            // 
            this.grbPS_CVM_BrowseOpt.Controls.Add(this.rdbBlank);
            this.grbPS_CVM_BrowseOpt.Controls.Add(this.optPS_CVM_Files);
            this.grbPS_CVM_BrowseOpt.Controls.Add(this.optPS_CVM_Folders);
            this.grbPS_CVM_BrowseOpt.Location = new System.Drawing.Point(27, 98);
            this.grbPS_CVM_BrowseOpt.Name = "grbPS_CVM_BrowseOpt";
            this.grbPS_CVM_BrowseOpt.Size = new System.Drawing.Size(156, 92);
            this.grbPS_CVM_BrowseOpt.TabIndex = 23;
            this.grbPS_CVM_BrowseOpt.TabStop = false;
            this.grbPS_CVM_BrowseOpt.Text = "Select Copy/Move Option:";
            // 
            // optPS_CVM_Folders
            // 
            this.optPS_CVM_Folders.AutoSize = true;
            this.optPS_CVM_Folders.Location = new System.Drawing.Point(45, 36);
            this.optPS_CVM_Folders.Name = "optPS_CVM_Folders";
            this.optPS_CVM_Folders.Size = new System.Drawing.Size(65, 17);
            this.optPS_CVM_Folders.TabIndex = 0;
            this.optPS_CVM_Folders.Tag = "Folders";
            this.optPS_CVM_Folders.Text = "Folder(s)";
            this.optPS_CVM_Folders.UseVisualStyleBackColor = true;
            this.optPS_CVM_Folders.CheckedChanged += new System.EventHandler(this.optPS_CVM_Folders_CheckedChanged);
            // 
            // lblPS_CVM_PrjName
            // 
            this.lblPS_CVM_PrjName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPS_CVM_PrjName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPS_CVM_PrjName.Location = new System.Drawing.Point(6, 58);
            this.lblPS_CVM_PrjName.Name = "lblPS_CVM_PrjName";
            this.lblPS_CVM_PrjName.Size = new System.Drawing.Size(358, 25);
            this.lblPS_CVM_PrjName.TabIndex = 22;
            this.lblPS_CVM_PrjName.Text = "<ProjectName>";
            this.lblPS_CVM_PrjName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPS_CVM2
            // 
            this.lblPS_CVM2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPS_CVM2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPS_CVM2.Location = new System.Drawing.Point(6, 33);
            this.lblPS_CVM2.MaximumSize = new System.Drawing.Size(358, 25);
            this.lblPS_CVM2.MinimumSize = new System.Drawing.Size(358, 25);
            this.lblPS_CVM2.Name = "lblPS_CVM2";
            this.lblPS_CVM2.Size = new System.Drawing.Size(358, 25);
            this.lblPS_CVM2.TabIndex = 21;
            this.lblPS_CVM2.Text = "FOR";
            this.lblPS_CVM2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPS_CVM1
            // 
            this.lblPS_CVM1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPS_CVM1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPS_CVM1.Location = new System.Drawing.Point(6, 8);
            this.lblPS_CVM1.Name = "lblPS_CVM1";
            this.lblPS_CVM1.Size = new System.Drawing.Size(358, 25);
            this.lblPS_CVM1.TabIndex = 20;
            this.lblPS_CVM1.Text = "Copy Vendor Source to Project Share:";
            this.lblPS_CVM1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStartCopy
            // 
            this.btnStartCopy.Enabled = false;
            this.btnStartCopy.Location = new System.Drawing.Point(262, 315);
            this.btnStartCopy.Name = "btnStartCopy";
            this.btnStartCopy.Size = new System.Drawing.Size(91, 23);
            this.btnStartCopy.TabIndex = 19;
            this.btnStartCopy.Text = "&Start Copy";
            this.btnStartCopy.UseVisualStyleBackColor = true;
            this.btnStartCopy.Click += new System.EventHandler(this.btnStartCopy_Click);
            // 
            // frmPS_CVM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 352);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.chkPOCVM_Overwite);
            this.Controls.Add(this.cboPS_CVM_VSLoc);
            this.Controls.Add(this.lblPS_CVM_SelectVMLoc);
            this.Controls.Add(this.lblPOCVM_Line);
            this.Controls.Add(this.grbPS_CVM_CDDriveSelect);
            this.Controls.Add(this.grbPS_CVM_BrowseOpt);
            this.Controls.Add(this.lblPS_CVM_PrjName);
            this.Controls.Add(this.lblPS_CVM2);
            this.Controls.Add(this.lblPS_CVM1);
            this.Controls.Add(this.btnStartCopy);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.Name = "frmPS_CVM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPS_CVM";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPS_CVM_FormClosing);
            this.Load += new System.EventHandler(this.frmPS_CVM_Load);
            this.grbPS_CVM_CDDriveSelect.ResumeLayout(false);
            this.grbPS_CVM_BrowseOpt.ResumeLayout(false);
            this.grbPS_CVM_BrowseOpt.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog ofdPS_CVM;
        private System.Windows.Forms.Button btnCancel;
        internal System.Windows.Forms.CheckBox chkPOCVM_Overwite;
        internal System.Windows.Forms.ComboBox cboPS_CVM_VSLoc;
        internal System.Windows.Forms.Label lblPS_CVM_SelectVMLoc;
        internal System.Windows.Forms.Label lblPOCVM_Line;
        internal System.Windows.Forms.ListBox lstPS_CVM_RomDirves;
        private System.Windows.Forms.FolderBrowserDialog fbdPS_CVM;
        internal System.Windows.Forms.GroupBox grbPS_CVM_CDDriveSelect;
        internal System.Windows.Forms.RadioButton rdbBlank;
        internal System.Windows.Forms.RadioButton optPS_CVM_Files;
        internal System.Windows.Forms.GroupBox grbPS_CVM_BrowseOpt;
        internal System.Windows.Forms.RadioButton optPS_CVM_Folders;
        internal System.Windows.Forms.Label lblPS_CVM_PrjName;
        internal System.Windows.Forms.Label lblPS_CVM2;
        internal System.Windows.Forms.Label lblPS_CVM1;
        private System.Windows.Forms.Button btnStartCopy;
    }
}