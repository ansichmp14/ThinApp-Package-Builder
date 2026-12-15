namespace GuiThinAppBuilder
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.fbdALL_Manual = new System.Windows.Forms.FolderBrowserDialog();
            this.ofdALL_Manual = new System.Windows.Forms.OpenFileDialog();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblSelectPrevPackage = new System.Windows.Forms.Label();
            this.txtPackageNamePasted = new System.Windows.Forms.TextBox();
            this.lblExampleCustBuildVer = new System.Windows.Forms.Label();
            this.lblCBVCNT = new System.Windows.Forms.Label();
            this.txtCustBuildVer = new System.Windows.Forms.TextBox();
            this.lblCustomBldVer = new System.Windows.Forms.Label();
            this.lblPNMsg = new System.Windows.Forms.Label();
            this.lblProjectNameTitle = new System.Windows.Forms.Label();
            this.lblPNCNT = new System.Windows.Forms.Label();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.lblBVCNT = new System.Windows.Forms.Label();
            this.lblBuildVerType = new System.Windows.Forms.Label();
            this.gpbProjectSettings = new System.Windows.Forms.GroupBox();
            this.lblAppVerExample = new System.Windows.Forms.Label();
            this.lblAVCNT = new System.Windows.Forms.Label();
            this.lblANCNT = new System.Windows.Forms.Label();
            this.cboBuildVer = new System.Windows.Forms.ComboBox();
            this.lblVNCNT = new System.Windows.Forms.Label();
            this.lblVendorNameExample = new System.Windows.Forms.Label();
            this.lblAppNameExample = new System.Windows.Forms.Label();
            this.lblBuildVer = new System.Windows.Forms.Label();
            this.txtAppVersion = new System.Windows.Forms.TextBox();
            this.lblAppVer = new System.Windows.Forms.Label();
            this.txtAppName = new System.Windows.Forms.TextBox();
            this.lblAppName = new System.Windows.Forms.Label();
            this.txtVendorName = new System.Windows.Forms.TextBox();
            this.lblVendorName = new System.Windows.Forms.Label();
            this.btnContinue = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.ckbDebugMsg = new System.Windows.Forms.CheckBox();
            this.rdbThinApp = new System.Windows.Forms.RadioButton();
            this.gpbProjectSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // fbdALL_Manual
            // 
            this.fbdALL_Manual.ShowNewFolderButton = false;
            // 
            // ofdALL_Manual
            // 
            this.ofdALL_Manual.FileName = "ofdALL_Manual";
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(299, 44);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(73, 20);
            this.btnBrowse.TabIndex = 27;
            this.btnBrowse.Text = "&Browse...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // lblSelectPrevPackage
            // 
            this.lblSelectPrevPackage.AutoSize = true;
            this.lblSelectPrevPackage.Location = new System.Drawing.Point(17, 28);
            this.lblSelectPrevPackage.Name = "lblSelectPrevPackage";
            this.lblSelectPrevPackage.Size = new System.Drawing.Size(203, 13);
            this.lblSelectPrevPackage.TabIndex = 26;
            this.lblSelectPrevPackage.Text = "Select or Paste Previous Package Name:";
            // 
            // txtPackageNamePasted
            // 
            this.txtPackageNamePasted.Location = new System.Drawing.Point(13, 44);
            this.txtPackageNamePasted.Name = "txtPackageNamePasted";
            this.txtPackageNamePasted.Size = new System.Drawing.Size(264, 20);
            this.txtPackageNamePasted.TabIndex = 25;
            this.txtPackageNamePasted.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPackageNamePasted.TextChanged += new System.EventHandler(this.txtPackageNamePasted_TextChanged);
            // 
            // lblExampleCustBuildVer
            // 
            this.lblExampleCustBuildVer.AutoSize = true;
            this.lblExampleCustBuildVer.Location = new System.Drawing.Point(86, 261);
            this.lblExampleCustBuildVer.Name = "lblExampleCustBuildVer";
            this.lblExampleCustBuildVer.Size = new System.Drawing.Size(112, 13);
            this.lblExampleCustBuildVer.TabIndex = 9;
            this.lblExampleCustBuildVer.Text = "Example: 00TA0 or 00";
            // 
            // lblCBVCNT
            // 
            this.lblCBVCNT.AutoSize = true;
            this.lblCBVCNT.Location = new System.Drawing.Point(234, 241);
            this.lblCBVCNT.Name = "lblCBVCNT";
            this.lblCBVCNT.Size = new System.Drawing.Size(13, 13);
            this.lblCBVCNT.TabIndex = 20;
            this.lblCBVCNT.Text = "0";
            this.lblCBVCNT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtCustBuildVer
            // 
            this.txtCustBuildVer.Enabled = false;
            this.txtCustBuildVer.Location = new System.Drawing.Point(156, 238);
            this.txtCustBuildVer.Name = "txtCustBuildVer";
            this.txtCustBuildVer.Size = new System.Drawing.Size(72, 20);
            this.txtCustBuildVer.TabIndex = 4;
            this.txtCustBuildVer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCustBuildVer.TextChanged += new System.EventHandler(this.txtCustBuildVer_TextChanged);
            // 
            // lblCustomBldVer
            // 
            this.lblCustomBldVer.AutoSize = true;
            this.lblCustomBldVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomBldVer.Location = new System.Drawing.Point(55, 241);
            this.lblCustomBldVer.Name = "lblCustomBldVer";
            this.lblCustomBldVer.Size = new System.Drawing.Size(95, 13);
            this.lblCustomBldVer.TabIndex = 10;
            this.lblCustomBldVer.Text = "Cust. Build Ver:";
            // 
            // lblPNMsg
            // 
            this.lblPNMsg.Location = new System.Drawing.Point(89, 316);
            this.lblPNMsg.Name = "lblPNMsg";
            this.lblPNMsg.Size = new System.Drawing.Size(228, 56);
            this.lblPNMsg.TabIndex = 5;
            this.lblPNMsg.Text = "  If the [PackageName] and count is RED, you have  to many characters. The count " +
    "will display the  number of character(s) over the allowed Project Name total cou" +
    "nt.";
            this.lblPNMsg.Visible = false;
            // 
            // lblProjectNameTitle
            // 
            this.lblProjectNameTitle.AutoSize = true;
            this.lblProjectNameTitle.Location = new System.Drawing.Point(74, 284);
            this.lblProjectNameTitle.Name = "lblProjectNameTitle";
            this.lblProjectNameTitle.Size = new System.Drawing.Size(181, 13);
            this.lblProjectNameTitle.TabIndex = 8;
            this.lblProjectNameTitle.Text = "PackageName with character count:\r\n";
            // 
            // lblPNCNT
            // 
            this.lblPNCNT.AutoSize = true;
            this.lblPNCNT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPNCNT.ForeColor = System.Drawing.Color.Green;
            this.lblPNCNT.Location = new System.Drawing.Point(358, 300);
            this.lblPNCNT.Name = "lblPNCNT";
            this.lblPNCNT.Size = new System.Drawing.Size(14, 13);
            this.lblPNCNT.TabIndex = 5;
            this.lblPNCNT.Text = "0";
            this.lblPNCNT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProjectName
            // 
            this.lblProjectName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblProjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProjectName.ForeColor = System.Drawing.Color.Green;
            this.lblProjectName.Location = new System.Drawing.Point(46, 297);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(306, 19);
            this.lblProjectName.TabIndex = 7;
            this.lblProjectName.Text = "<PackageName>";
            this.lblProjectName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBVCNT
            // 
            this.lblBVCNT.AutoSize = true;
            this.lblBVCNT.Location = new System.Drawing.Point(206, 214);
            this.lblBVCNT.Name = "lblBVCNT";
            this.lblBVCNT.Size = new System.Drawing.Size(13, 13);
            this.lblBVCNT.TabIndex = 19;
            this.lblBVCNT.Text = "0";
            this.lblBVCNT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuildVerType
            // 
            this.lblBuildVerType.AutoSize = true;
            this.lblBuildVerType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuildVerType.ForeColor = System.Drawing.Color.Green;
            this.lblBuildVerType.Location = new System.Drawing.Point(139, 214);
            this.lblBuildVerType.Name = "lblBuildVerType";
            this.lblBuildVerType.Size = new System.Drawing.Size(11, 13);
            this.lblBuildVerType.TabIndex = 18;
            this.lblBuildVerType.Text = "-";
            // 
            // gpbProjectSettings
            // 
            this.gpbProjectSettings.AutoSize = true;
            this.gpbProjectSettings.Controls.Add(this.btnBrowse);
            this.gpbProjectSettings.Controls.Add(this.lblSelectPrevPackage);
            this.gpbProjectSettings.Controls.Add(this.txtPackageNamePasted);
            this.gpbProjectSettings.Controls.Add(this.lblExampleCustBuildVer);
            this.gpbProjectSettings.Controls.Add(this.lblCBVCNT);
            this.gpbProjectSettings.Controls.Add(this.txtCustBuildVer);
            this.gpbProjectSettings.Controls.Add(this.lblCustomBldVer);
            this.gpbProjectSettings.Controls.Add(this.lblPNMsg);
            this.gpbProjectSettings.Controls.Add(this.lblProjectNameTitle);
            this.gpbProjectSettings.Controls.Add(this.lblPNCNT);
            this.gpbProjectSettings.Controls.Add(this.lblProjectName);
            this.gpbProjectSettings.Controls.Add(this.lblBVCNT);
            this.gpbProjectSettings.Controls.Add(this.lblBuildVerType);
            this.gpbProjectSettings.Controls.Add(this.lblAppVerExample);
            this.gpbProjectSettings.Controls.Add(this.lblAVCNT);
            this.gpbProjectSettings.Controls.Add(this.lblANCNT);
            this.gpbProjectSettings.Controls.Add(this.cboBuildVer);
            this.gpbProjectSettings.Controls.Add(this.lblVNCNT);
            this.gpbProjectSettings.Controls.Add(this.lblVendorNameExample);
            this.gpbProjectSettings.Controls.Add(this.lblAppNameExample);
            this.gpbProjectSettings.Controls.Add(this.lblBuildVer);
            this.gpbProjectSettings.Controls.Add(this.txtAppVersion);
            this.gpbProjectSettings.Controls.Add(this.lblAppVer);
            this.gpbProjectSettings.Controls.Add(this.txtAppName);
            this.gpbProjectSettings.Controls.Add(this.lblAppName);
            this.gpbProjectSettings.Controls.Add(this.txtVendorName);
            this.gpbProjectSettings.Controls.Add(this.lblVendorName);
            this.gpbProjectSettings.Enabled = false;
            this.gpbProjectSettings.Location = new System.Drawing.Point(12, 12);
            this.gpbProjectSettings.Name = "gpbProjectSettings";
            this.gpbProjectSettings.Size = new System.Drawing.Size(390, 388);
            this.gpbProjectSettings.TabIndex = 13;
            this.gpbProjectSettings.TabStop = false;
            this.gpbProjectSettings.Text = "Project Settings:";
            // 
            // lblAppVerExample
            // 
            this.lblAppVerExample.AutoSize = true;
            this.lblAppVerExample.Location = new System.Drawing.Point(69, 195);
            this.lblAppVerExample.Name = "lblAppVerExample";
            this.lblAppVerExample.Size = new System.Drawing.Size(116, 13);
            this.lblAppVerExample.TabIndex = 12;
            this.lblAppVerExample.Text = "Example: 2010 or 5.9.4";
            // 
            // lblAVCNT
            // 
            this.lblAVCNT.AutoSize = true;
            this.lblAVCNT.Location = new System.Drawing.Point(206, 175);
            this.lblAVCNT.Name = "lblAVCNT";
            this.lblAVCNT.Size = new System.Drawing.Size(13, 13);
            this.lblAVCNT.TabIndex = 21;
            this.lblAVCNT.Text = "0";
            this.lblAVCNT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblANCNT
            // 
            this.lblANCNT.AutoSize = true;
            this.lblANCNT.Location = new System.Drawing.Point(283, 136);
            this.lblANCNT.Name = "lblANCNT";
            this.lblANCNT.Size = new System.Drawing.Size(13, 13);
            this.lblANCNT.TabIndex = 22;
            this.lblANCNT.Text = "0";
            this.lblANCNT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboBuildVer
            // 
            this.cboBuildVer.Enabled = false;
            this.cboBuildVer.FormattingEnabled = true;
            this.cboBuildVer.Items.AddRange(new object[] {
            "",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15"});
            this.cboBuildVer.Location = new System.Drawing.Point(156, 211);
            this.cboBuildVer.Name = "cboBuildVer";
            this.cboBuildVer.Size = new System.Drawing.Size(44, 21);
            this.cboBuildVer.TabIndex = 3;
            this.cboBuildVer.SelectedIndexChanged += new System.EventHandler(this.cboBuildVer_SelectedIndexChanged);
            // 
            // lblVNCNT
            // 
            this.lblVNCNT.AutoSize = true;
            this.lblVNCNT.Location = new System.Drawing.Point(248, 97);
            this.lblVNCNT.Name = "lblVNCNT";
            this.lblVNCNT.Size = new System.Drawing.Size(13, 13);
            this.lblVNCNT.TabIndex = 23;
            this.lblVNCNT.Text = "0";
            this.lblVNCNT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVendorNameExample
            // 
            this.lblVendorNameExample.AutoSize = true;
            this.lblVendorNameExample.Location = new System.Drawing.Point(26, 117);
            this.lblVendorNameExample.Name = "lblVendorNameExample";
            this.lblVendorNameExample.Size = new System.Drawing.Size(254, 13);
            this.lblVendorNameExample.TabIndex = 16;
            this.lblVendorNameExample.Text = "Example: Microsoft or PGT (Leave Blank if not used)";
            // 
            // lblAppNameExample
            // 
            this.lblAppNameExample.AutoSize = true;
            this.lblAppNameExample.Location = new System.Drawing.Point(55, 156);
            this.lblAppNameExample.Name = "lblAppNameExample";
            this.lblAppNameExample.Size = new System.Drawing.Size(194, 13);
            this.lblAppNameExample.TabIndex = 14;
            this.lblAppNameExample.Text = "Example: OfficeStd or NotePadPlusPlus";
            // 
            // lblBuildVer
            // 
            this.lblBuildVer.AutoSize = true;
            this.lblBuildVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuildVer.Location = new System.Drawing.Point(52, 214);
            this.lblBuildVer.Name = "lblBuildVer";
            this.lblBuildVer.Size = new System.Drawing.Size(85, 13);
            this.lblBuildVer.TabIndex = 11;
            this.lblBuildVer.Text = "Build Version:";
            // 
            // txtAppVersion
            // 
            this.txtAppVersion.Enabled = false;
            this.txtAppVersion.Location = new System.Drawing.Point(128, 172);
            this.txtAppVersion.Name = "txtAppVersion";
            this.txtAppVersion.Size = new System.Drawing.Size(72, 20);
            this.txtAppVersion.TabIndex = 2;
            this.txtAppVersion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAppVersion.TextChanged += new System.EventHandler(this.txtAppVersion_TextChanged);
            // 
            // lblAppVer
            // 
            this.lblAppVer.AutoSize = true;
            this.lblAppVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppVer.Location = new System.Drawing.Point(43, 175);
            this.lblAppVer.Name = "lblAppVer";
            this.lblAppVer.Size = new System.Drawing.Size(79, 13);
            this.lblAppVer.TabIndex = 13;
            this.lblAppVer.Text = "App Version:";
            // 
            // txtAppName
            // 
            this.txtAppName.Location = new System.Drawing.Point(142, 133);
            this.txtAppName.Name = "txtAppName";
            this.txtAppName.Size = new System.Drawing.Size(135, 20);
            this.txtAppName.TabIndex = 1;
            this.txtAppName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAppName.TextChanged += new System.EventHandler(this.txtAppName_TextChanged);
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.Location = new System.Drawing.Point(26, 136);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(110, 13);
            this.lblAppName.TabIndex = 15;
            this.lblAppName.Text = "Application Name:";
            // 
            // txtVendorName
            // 
            this.txtVendorName.Location = new System.Drawing.Point(107, 94);
            this.txtVendorName.Name = "txtVendorName";
            this.txtVendorName.Size = new System.Drawing.Size(135, 20);
            this.txtVendorName.TabIndex = 0;
            this.txtVendorName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtVendorName.TextChanged += new System.EventHandler(this.txtVendorName_TextChanged);
            // 
            // lblVendorName
            // 
            this.lblVendorName.AutoSize = true;
            this.lblVendorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVendorName.Location = new System.Drawing.Point(14, 97);
            this.lblVendorName.Name = "lblVendorName";
            this.lblVendorName.Size = new System.Drawing.Size(87, 13);
            this.lblVendorName.TabIndex = 17;
            this.lblVendorName.Text = "Vendor Name:";
            // 
            // btnContinue
            // 
            this.btnContinue.Enabled = false;
            this.btnContinue.Location = new System.Drawing.Point(326, 450);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(75, 23);
            this.btnContinue.TabIndex = 14;
            this.btnContinue.Text = "C&ontinue";
            this.btnContinue.UseVisualStyleBackColor = true;
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(245, 450);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ckbDebugMsg
            // 
            this.ckbDebugMsg.AutoSize = true;
            this.ckbDebugMsg.Enabled = false;
            this.ckbDebugMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbDebugMsg.ForeColor = System.Drawing.Color.Red;
            this.ckbDebugMsg.Location = new System.Drawing.Point(20, 417);
            this.ckbDebugMsg.Name = "ckbDebugMsg";
            this.ckbDebugMsg.Size = new System.Drawing.Size(347, 17);
            this.ckbDebugMsg.TabIndex = 12;
            this.ckbDebugMsg.Text = "Load Test Package Parameters (Used for Testing ONLY)";
            this.ckbDebugMsg.UseVisualStyleBackColor = true;
            this.ckbDebugMsg.CheckedChanged += new System.EventHandler(this.ckbDebugMsg_CheckedChanged);
            // 
            // rdbThinApp
            // 
            this.rdbThinApp.AutoSize = true;
            this.rdbThinApp.Location = new System.Drawing.Point(20, 450);
            this.rdbThinApp.Name = "rdbThinApp";
            this.rdbThinApp.Size = new System.Drawing.Size(65, 17);
            this.rdbThinApp.TabIndex = 16;
            this.rdbThinApp.Text = "ThinApp";
            this.rdbThinApp.UseVisualStyleBackColor = true;
            this.rdbThinApp.Visible = false;
            this.rdbThinApp.CheckedChanged += new System.EventHandler(this.rdbThinApp_CheckedChanged);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(416, 483);
            this.Controls.Add(this.rdbThinApp);
            this.Controls.Add(this.gpbProjectSettings);
            this.Controls.Add(this.btnContinue);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.ckbDebugMsg);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PHRAMC-GTB: Main Window";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.gpbProjectSettings.ResumeLayout(false);
            this.gpbProjectSettings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FolderBrowserDialog fbdALL_Manual;
        private System.Windows.Forms.OpenFileDialog ofdALL_Manual;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblSelectPrevPackage;
        private System.Windows.Forms.TextBox txtPackageNamePasted;
        private System.Windows.Forms.Label lblExampleCustBuildVer;
        private System.Windows.Forms.Label lblCBVCNT;
        private System.Windows.Forms.TextBox txtCustBuildVer;
        private System.Windows.Forms.Label lblCustomBldVer;
        private System.Windows.Forms.Label lblPNMsg;
        private System.Windows.Forms.Label lblProjectNameTitle;
        private System.Windows.Forms.Label lblPNCNT;
        private System.Windows.Forms.Label lblProjectName;
        private System.Windows.Forms.Label lblBVCNT;
        private System.Windows.Forms.Label lblBuildVerType;
        private System.Windows.Forms.GroupBox gpbProjectSettings;
        private System.Windows.Forms.Label lblAppVerExample;
        private System.Windows.Forms.Label lblAVCNT;
        private System.Windows.Forms.Label lblANCNT;
        private System.Windows.Forms.ComboBox cboBuildVer;
        private System.Windows.Forms.Label lblVNCNT;
        private System.Windows.Forms.Label lblVendorNameExample;
        private System.Windows.Forms.Label lblAppNameExample;
        private System.Windows.Forms.Label lblBuildVer;
        private System.Windows.Forms.TextBox txtAppVersion;
        private System.Windows.Forms.Label lblAppVer;
        private System.Windows.Forms.TextBox txtAppName;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.TextBox txtVendorName;
        private System.Windows.Forms.Label lblVendorName;
        private System.Windows.Forms.Button btnContinue;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox ckbDebugMsg;
        private System.Windows.Forms.RadioButton rdbThinApp;
    }
}