namespace GuiThinAppBuilder
{
    partial class frmCmdLineExec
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Node1");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Node0", new System.Windows.Forms.TreeNode[] {
            treeNode1});
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCmdLineExec));
            this.tssCmdLIneStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblNativeinstallPath = new System.Windows.Forms.Label();
            this.trvALL_CLE = new System.Windows.Forms.TreeView();
            this.txtNativeMediaPath = new System.Windows.Forms.TextBox();
            this.rdbProdMediaRepo = new System.Windows.Forms.RadioButton();
            this.rdbDefault = new System.Windows.Forms.RadioButton();
            this.rdbDevMediaRepo = new System.Windows.Forms.RadioButton();
            this.rdbVendorMediaRepo = new System.Windows.Forms.RadioButton();
            this.gpbCmdlineRepository = new System.Windows.Forms.GroupBox();
            this.gpbCmdLine = new System.Windows.Forms.GroupBox();
            this.lblSelectedCmdString = new System.Windows.Forms.Label();
            this.lblPO_RVPMF_Treeview = new System.Windows.Forms.Label();
            this.txtCmdLineString = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.lstALL_CLE_MstFiles = new System.Windows.Forms.ListBox();
            this.lblMST = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCmdlineExecute = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lstALL_CLE_MsiFiles = new System.Windows.Forms.ListBox();
            this.lblPrimaryMSI = new System.Windows.Forms.Label();
            this.gpbCmdlineRepository.SuspendLayout();
            this.gpbCmdLine.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tssCmdLIneStatus
            // 
            this.tssCmdLIneStatus.Name = "tssCmdLIneStatus";
            this.tssCmdLIneStatus.Size = new System.Drawing.Size(0, 17);
            this.tssCmdLIneStatus.ToolTipText = "Status";
            // 
            // lblNativeinstallPath
            // 
            this.lblNativeinstallPath.AutoSize = true;
            this.lblNativeinstallPath.Location = new System.Drawing.Point(12, 64);
            this.lblNativeinstallPath.Name = "lblNativeinstallPath";
            this.lblNativeinstallPath.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblNativeinstallPath.Size = new System.Drawing.Size(128, 13);
            this.lblNativeinstallPath.TabIndex = 38;
            this.lblNativeinstallPath.Text = "Native Media Install Path;";
            // 
            // trvALL_CLE
            // 
            this.trvALL_CLE.CheckBoxes = true;
            this.trvALL_CLE.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.trvALL_CLE.Location = new System.Drawing.Point(17, 40);
            this.trvALL_CLE.Name = "trvALL_CLE";
            treeNode1.Name = "Node1";
            treeNode1.Text = "Node1";
            treeNode2.Name = "Node0";
            treeNode2.Text = "Node0";
            this.trvALL_CLE.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode2});
            this.trvALL_CLE.Size = new System.Drawing.Size(477, 211);
            this.trvALL_CLE.TabIndex = 15;
            this.trvALL_CLE.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.lstALL_CLE_AfterCheck);
            // 
            // txtNativeMediaPath
            // 
            this.txtNativeMediaPath.Location = new System.Drawing.Point(12, 80);
            this.txtNativeMediaPath.Name = "txtNativeMediaPath";
            this.txtNativeMediaPath.Size = new System.Drawing.Size(511, 20);
            this.txtNativeMediaPath.TabIndex = 37;
            this.txtNativeMediaPath.TextChanged += new System.EventHandler(this.txtNativeMediaPath_TextChanged);
            // 
            // rdbProdMediaRepo
            // 
            this.rdbProdMediaRepo.AutoSize = true;
            this.rdbProdMediaRepo.Enabled = false;
            this.rdbProdMediaRepo.Location = new System.Drawing.Point(377, 19);
            this.rdbProdMediaRepo.Name = "rdbProdMediaRepo";
            this.rdbProdMediaRepo.Size = new System.Drawing.Size(132, 17);
            this.rdbProdMediaRepo.TabIndex = 3;
            this.rdbProdMediaRepo.Text = "Prod Media Repository";
            this.rdbProdMediaRepo.UseVisualStyleBackColor = true;
            this.rdbProdMediaRepo.CheckedChanged += new System.EventHandler(this.rdbProdMediaRepo_CheckedChanged);
            // 
            // rdbDefault
            // 
            this.rdbDefault.AutoSize = true;
            this.rdbDefault.Location = new System.Drawing.Point(394, 67);
            this.rdbDefault.Name = "rdbDefault";
            this.rdbDefault.Size = new System.Drawing.Size(59, 17);
            this.rdbDefault.TabIndex = 2;
            this.rdbDefault.Text = "Default";
            this.rdbDefault.UseVisualStyleBackColor = true;
            // 
            // rdbDevMediaRepo
            // 
            this.rdbDevMediaRepo.AutoSize = true;
            this.rdbDevMediaRepo.Location = new System.Drawing.Point(199, 20);
            this.rdbDevMediaRepo.Name = "rdbDevMediaRepo";
            this.rdbDevMediaRepo.Size = new System.Drawing.Size(130, 17);
            this.rdbDevMediaRepo.TabIndex = 1;
            this.rdbDevMediaRepo.Text = "Dev Media Repository";
            this.rdbDevMediaRepo.UseVisualStyleBackColor = true;
            this.rdbDevMediaRepo.CheckedChanged += new System.EventHandler(this.rdbDevMediaRepo_CheckedChanged);
            // 
            // rdbVendorMediaRepo
            // 
            this.rdbVendorMediaRepo.AutoSize = true;
            this.rdbVendorMediaRepo.Location = new System.Drawing.Point(17, 20);
            this.rdbVendorMediaRepo.Name = "rdbVendorMediaRepo";
            this.rdbVendorMediaRepo.Size = new System.Drawing.Size(144, 17);
            this.rdbVendorMediaRepo.TabIndex = 0;
            this.rdbVendorMediaRepo.Text = "Vendor Media Repository";
            this.rdbVendorMediaRepo.UseVisualStyleBackColor = true;
            this.rdbVendorMediaRepo.CheckedChanged += new System.EventHandler(this.rdbVendorMediaRepo_CheckedChanged);
            // 
            // gpbCmdlineRepository
            // 
            this.gpbCmdlineRepository.Controls.Add(this.rdbProdMediaRepo);
            this.gpbCmdlineRepository.Controls.Add(this.rdbDefault);
            this.gpbCmdlineRepository.Controls.Add(this.rdbDevMediaRepo);
            this.gpbCmdlineRepository.Controls.Add(this.rdbVendorMediaRepo);
            this.gpbCmdlineRepository.Location = new System.Drawing.Point(12, 12);
            this.gpbCmdlineRepository.Name = "gpbCmdlineRepository";
            this.gpbCmdlineRepository.Size = new System.Drawing.Size(511, 49);
            this.gpbCmdlineRepository.TabIndex = 36;
            this.gpbCmdlineRepository.TabStop = false;
            this.gpbCmdlineRepository.Text = "Select Media Repository:";
            // 
            // gpbCmdLine
            // 
            this.gpbCmdLine.Controls.Add(this.trvALL_CLE);
            this.gpbCmdLine.Controls.Add(this.lblSelectedCmdString);
            this.gpbCmdLine.Controls.Add(this.lblPO_RVPMF_Treeview);
            this.gpbCmdLine.Controls.Add(this.txtCmdLineString);
            this.gpbCmdLine.Enabled = false;
            this.gpbCmdLine.Location = new System.Drawing.Point(12, 106);
            this.gpbCmdLine.Name = "gpbCmdLine";
            this.gpbCmdLine.Size = new System.Drawing.Size(511, 383);
            this.gpbCmdLine.TabIndex = 35;
            this.gpbCmdLine.TabStop = false;
            // 
            // lblSelectedCmdString
            // 
            this.lblSelectedCmdString.AutoSize = true;
            this.lblSelectedCmdString.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedCmdString.Location = new System.Drawing.Point(17, 271);
            this.lblSelectedCmdString.Name = "lblSelectedCmdString";
            this.lblSelectedCmdString.Size = new System.Drawing.Size(152, 13);
            this.lblSelectedCmdString.TabIndex = 22;
            this.lblSelectedCmdString.Text = "CmdLine to be Launched:";
            // 
            // lblPO_RVPMF_Treeview
            // 
            this.lblPO_RVPMF_Treeview.AutoSize = true;
            this.lblPO_RVPMF_Treeview.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPO_RVPMF_Treeview.Location = new System.Drawing.Point(17, 17);
            this.lblPO_RVPMF_Treeview.Name = "lblPO_RVPMF_Treeview";
            this.lblPO_RVPMF_Treeview.Size = new System.Drawing.Size(330, 13);
            this.lblPO_RVPMF_Treeview.TabIndex = 14;
            this.lblPO_RVPMF_Treeview.Text = "Select Executable and supporting file to create CmdLine:";
            // 
            // txtCmdLineString
            // 
            this.txtCmdLineString.Location = new System.Drawing.Point(17, 287);
            this.txtCmdLineString.Multiline = true;
            this.txtCmdLineString.Name = "txtCmdLineString";
            this.txtCmdLineString.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCmdLineString.Size = new System.Drawing.Size(477, 84);
            this.txtCmdLineString.TabIndex = 21;
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(281, 506);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(109, 25);
            this.btnBack.TabIndex = 34;
            this.btnBack.Text = "<--&Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lstALL_CLE_MstFiles
            // 
            this.lstALL_CLE_MstFiles.FormattingEnabled = true;
            this.lstALL_CLE_MstFiles.Location = new System.Drawing.Point(12, 713);
            this.lstALL_CLE_MstFiles.Name = "lstALL_CLE_MstFiles";
            this.lstALL_CLE_MstFiles.Size = new System.Drawing.Size(477, 82);
            this.lstALL_CLE_MstFiles.TabIndex = 33;
            // 
            // lblMST
            // 
            this.lblMST.AutoSize = true;
            this.lblMST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMST.Location = new System.Drawing.Point(12, 697);
            this.lblMST.Name = "lblMST";
            this.lblMST.Size = new System.Drawing.Size(91, 13);
            this.lblMST.TabIndex = 32;
            this.lblMST.Text = "Select MST(s):";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(188, 506);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 29;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCmdlineExecute
            // 
            this.btnCmdlineExecute.Enabled = false;
            this.btnCmdlineExecute.Location = new System.Drawing.Point(406, 506);
            this.btnCmdlineExecute.Name = "btnCmdlineExecute";
            this.btnCmdlineExecute.Size = new System.Drawing.Size(117, 23);
            this.btnCmdlineExecute.TabIndex = 28;
            this.btnCmdlineExecute.Tag = "ASSIGN";
            this.btnCmdlineExecute.Text = "&Launch Installer";
            this.btnCmdlineExecute.UseVisualStyleBackColor = true;
            this.btnCmdlineExecute.Click += new System.EventHandler(this.btnCmdlineExecute_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssCmdLIneStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 546);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(538, 22);
            this.statusStrip1.TabIndex = 39;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lstALL_CLE_MsiFiles
            // 
            this.lstALL_CLE_MsiFiles.FormattingEnabled = true;
            this.lstALL_CLE_MsiFiles.Location = new System.Drawing.Point(12, 603);
            this.lstALL_CLE_MsiFiles.Name = "lstALL_CLE_MsiFiles";
            this.lstALL_CLE_MsiFiles.Size = new System.Drawing.Size(477, 82);
            this.lstALL_CLE_MsiFiles.TabIndex = 31;
            // 
            // lblPrimaryMSI
            // 
            this.lblPrimaryMSI.AutoSize = true;
            this.lblPrimaryMSI.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrimaryMSI.Location = new System.Drawing.Point(12, 587);
            this.lblPrimaryMSI.Name = "lblPrimaryMSI";
            this.lblPrimaryMSI.Size = new System.Drawing.Size(118, 13);
            this.lblPrimaryMSI.TabIndex = 30;
            this.lblPrimaryMSI.Text = "Select Primary MSI:";
            // 
            // frmCmdLineExec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(538, 568);
            this.Controls.Add(this.lblNativeinstallPath);
            this.Controls.Add(this.txtNativeMediaPath);
            this.Controls.Add(this.gpbCmdlineRepository);
            this.Controls.Add(this.gpbCmdLine);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lstALL_CLE_MstFiles);
            this.Controls.Add(this.lblMST);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCmdlineExecute);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.lstALL_CLE_MsiFiles);
            this.Controls.Add(this.lblPrimaryMSI);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmCmdLineExec";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmCmdLineExec";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmCmdLineExec_FormClosing);
            this.Load += new System.EventHandler(this.frmCmdLineExec_Load);
            this.gpbCmdlineRepository.ResumeLayout(false);
            this.gpbCmdlineRepository.PerformLayout();
            this.gpbCmdLine.ResumeLayout(false);
            this.gpbCmdLine.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripStatusLabel tssCmdLIneStatus;
        private System.Windows.Forms.Label lblNativeinstallPath;
        internal System.Windows.Forms.TreeView trvALL_CLE;
        private System.Windows.Forms.TextBox txtNativeMediaPath;
        private System.Windows.Forms.RadioButton rdbProdMediaRepo;
        private System.Windows.Forms.RadioButton rdbDefault;
        private System.Windows.Forms.RadioButton rdbDevMediaRepo;
        private System.Windows.Forms.RadioButton rdbVendorMediaRepo;
        private System.Windows.Forms.GroupBox gpbCmdlineRepository;
        private System.Windows.Forms.GroupBox gpbCmdLine;
        internal System.Windows.Forms.Label lblSelectedCmdString;
        internal System.Windows.Forms.Label lblPO_RVPMF_Treeview;
        private System.Windows.Forms.TextBox txtCmdLineString;
        private System.Windows.Forms.Button btnBack;
        internal System.Windows.Forms.ListBox lstALL_CLE_MstFiles;
        internal System.Windows.Forms.Label lblMST;
        internal System.Windows.Forms.Button btnCancel;
        internal System.Windows.Forms.Button btnCmdlineExecute;
        private System.Windows.Forms.StatusStrip statusStrip1;
        internal System.Windows.Forms.ListBox lstALL_CLE_MsiFiles;
        internal System.Windows.Forms.Label lblPrimaryMSI;
    }
}