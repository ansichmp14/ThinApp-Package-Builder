namespace GuiThinAppBuilder
{
    partial class frmTA_BuildPkg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTA_BuildPkg));
            this.ckbTA_VirtualComputerName = new System.Windows.Forms.CheckBox();
            this.lblTA_HzVersionID = new System.Windows.Forms.Label();
            this.txtTA_PermittedGroups = new System.Windows.Forms.TextBox();
            this.ckbTA_EnablePermittedGroups = new System.Windows.Forms.CheckBox();
            this.txtTA_ForcedVirtualLoadPaths = new System.Windows.Forms.TextBox();
            this.ckbTA_ForcedVirtualLoadPaths = new System.Windows.Forms.CheckBox();
            this.txtTA_ExternalDLLs = new System.Windows.Forms.TextBox();
            this.ckbTA_ExternalDLLs = new System.Windows.Forms.CheckBox();
            this.txtTA_ExternalCOMObjects = new System.Windows.Forms.TextBox();
            this.txtTA_HzVersionID = new System.Windows.Forms.TextBox();
            this.ckbTA_ExternalCOMObjects = new System.Windows.Forms.CheckBox();
            this.ckbTA_Compression = new System.Windows.Forms.CheckBox();
            this.ckbTA_EnableWow64 = new System.Windows.Forms.CheckBox();
            this.ckbTA_BuildMSI = new System.Windows.Forms.CheckBox();
            this.ckbTA_MSICompression = new System.Windows.Forms.CheckBox();
            this.gpbTA_MsiBuildOptions = new System.Windows.Forms.GroupBox();
            this.ckbTA_MSIStream = new System.Windows.Forms.CheckBox();
            this.btnTA_Cancel = new System.Windows.Forms.Button();
            this.btnTA_Build = new System.Windows.Forms.Button();
            this.ckbTA_RemoveSandBox = new System.Windows.Forms.CheckBox();
            this.ckbTA_ReLink = new System.Windows.Forms.CheckBox();
            this.ckbTA_EnableHorizon = new System.Windows.Forms.CheckBox();
            this.gpbTA_Relink = new System.Windows.Forms.GroupBox();
            this.rtbTA_CitrixNote = new System.Windows.Forms.RichTextBox();
            this.txtTA_BuildVer = new System.Windows.Forms.TextBox();
            this.lblTA_BuildVer = new System.Windows.Forms.Label();
            this.ltvTA_BuildSelectVer = new System.Windows.Forms.ListView();
            this.lblTA_BuildTestVer = new System.Windows.Forms.Label();
            this.lblTA_SelectBuildVer = new System.Windows.Forms.Label();
            this.txtTA_CaptureVer = new System.Windows.Forms.TextBox();
            this.lblTA_CaptureVer = new System.Windows.Forms.Label();
            this.gpbTA_BuildInfo = new System.Windows.Forms.GroupBox();
            this.txtTA_AddForcedVirtloadPath = new System.Windows.Forms.TextBox();
            this.ckbTA_AddForcedVirtloadPath = new System.Windows.Forms.CheckBox();
            this.ckbTA_CtxRmvSbOnExit = new System.Windows.Forms.CheckBox();
            this.gpbTA_BuildOptions = new System.Windows.Forms.GroupBox();
            this.gpbTA_SandBoxPath = new System.Windows.Forms.GroupBox();
            this.ckbTA_EnableSandBoxPath = new System.Windows.Forms.CheckBox();
            this.txtTA_SandBoxPath = new System.Windows.Forms.TextBox();
            this.gpbTA_Horizon = new System.Windows.Forms.GroupBox();
            this.txtTA_HorizonURL = new System.Windows.Forms.TextBox();
            this.gpbTA_VBScriptOptions = new System.Windows.Forms.GroupBox();
            this.gpbTA_MsiBuildOptions.SuspendLayout();
            this.gpbTA_Relink.SuspendLayout();
            this.gpbTA_BuildInfo.SuspendLayout();
            this.gpbTA_BuildOptions.SuspendLayout();
            this.gpbTA_SandBoxPath.SuspendLayout();
            this.gpbTA_Horizon.SuspendLayout();
            this.gpbTA_VBScriptOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // ckbTA_VirtualComputerName
            // 
            this.ckbTA_VirtualComputerName.AutoSize = true;
            this.ckbTA_VirtualComputerName.Location = new System.Drawing.Point(16, 102);
            this.ckbTA_VirtualComputerName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_VirtualComputerName.Name = "ckbTA_VirtualComputerName";
            this.ckbTA_VirtualComputerName.Size = new System.Drawing.Size(216, 21);
            this.ckbTA_VirtualComputerName.TabIndex = 28;
            this.ckbTA_VirtualComputerName.Text = "Enable VirtualComputerName";
            this.ckbTA_VirtualComputerName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_VirtualComputerName.UseVisualStyleBackColor = true;
            this.ckbTA_VirtualComputerName.CheckedChanged += new System.EventHandler(this.ckbTA_VirtualComputerName_CheckedChanged);
            // 
            // lblTA_HzVersionID
            // 
            this.lblTA_HzVersionID.AutoSize = true;
            this.lblTA_HzVersionID.Location = new System.Drawing.Point(8, 48);
            this.lblTA_HzVersionID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTA_HzVersionID.Name = "lblTA_HzVersionID";
            this.lblTA_HzVersionID.Size = new System.Drawing.Size(126, 17);
            this.lblTA_HzVersionID.TabIndex = 30;
            this.lblTA_HzVersionID.Text = "Horizon VersionID:";
            // 
            // txtTA_PermittedGroups
            // 
            this.txtTA_PermittedGroups.Enabled = false;
            this.txtTA_PermittedGroups.Location = new System.Drawing.Point(16, 320);
            this.txtTA_PermittedGroups.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_PermittedGroups.Name = "txtTA_PermittedGroups";
            this.txtTA_PermittedGroups.Size = new System.Drawing.Size(301, 22);
            this.txtTA_PermittedGroups.TabIndex = 27;
            this.txtTA_PermittedGroups.Text = "<Enter AD Groups>";
            // 
            // ckbTA_EnablePermittedGroups
            // 
            this.ckbTA_EnablePermittedGroups.AutoSize = true;
            this.ckbTA_EnablePermittedGroups.Location = new System.Drawing.Point(16, 294);
            this.ckbTA_EnablePermittedGroups.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_EnablePermittedGroups.Name = "ckbTA_EnablePermittedGroups";
            this.ckbTA_EnablePermittedGroups.Size = new System.Drawing.Size(189, 21);
            this.ckbTA_EnablePermittedGroups.TabIndex = 26;
            this.ckbTA_EnablePermittedGroups.Text = "Enable Premitted Groups";
            this.ckbTA_EnablePermittedGroups.UseVisualStyleBackColor = true;
            this.ckbTA_EnablePermittedGroups.CheckedChanged += new System.EventHandler(this.ckbTA_EnablePremittedGroups_CheckedChanged);
            // 
            // txtTA_ForcedVirtualLoadPaths
            // 
            this.txtTA_ForcedVirtualLoadPaths.Enabled = false;
            this.txtTA_ForcedVirtualLoadPaths.Location = new System.Drawing.Point(16, 154);
            this.txtTA_ForcedVirtualLoadPaths.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_ForcedVirtualLoadPaths.Name = "txtTA_ForcedVirtualLoadPaths";
            this.txtTA_ForcedVirtualLoadPaths.Size = new System.Drawing.Size(301, 22);
            this.txtTA_ForcedVirtualLoadPaths.TabIndex = 23;
            this.txtTA_ForcedVirtualLoadPaths.Text = "<Enter ForcedVirtualLoadPaths>";
            // 
            // ckbTA_ForcedVirtualLoadPaths
            // 
            this.ckbTA_ForcedVirtualLoadPaths.AutoSize = true;
            this.ckbTA_ForcedVirtualLoadPaths.Location = new System.Drawing.Point(16, 128);
            this.ckbTA_ForcedVirtualLoadPaths.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_ForcedVirtualLoadPaths.Name = "ckbTA_ForcedVirtualLoadPaths";
            this.ckbTA_ForcedVirtualLoadPaths.Size = new System.Drawing.Size(230, 21);
            this.ckbTA_ForcedVirtualLoadPaths.TabIndex = 22;
            this.ckbTA_ForcedVirtualLoadPaths.Text = "Enable ForcedVirtualLoadPaths";
            this.ckbTA_ForcedVirtualLoadPaths.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_ForcedVirtualLoadPaths.UseVisualStyleBackColor = true;
            // 
            // txtTA_ExternalDLLs
            // 
            this.txtTA_ExternalDLLs.Enabled = false;
            this.txtTA_ExternalDLLs.Location = new System.Drawing.Point(16, 265);
            this.txtTA_ExternalDLLs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_ExternalDLLs.Name = "txtTA_ExternalDLLs";
            this.txtTA_ExternalDLLs.Size = new System.Drawing.Size(301, 22);
            this.txtTA_ExternalDLLs.TabIndex = 21;
            this.txtTA_ExternalDLLs.Text = "<Enter DLLs>";
            // 
            // ckbTA_ExternalDLLs
            // 
            this.ckbTA_ExternalDLLs.AutoSize = true;
            this.ckbTA_ExternalDLLs.Location = new System.Drawing.Point(16, 239);
            this.ckbTA_ExternalDLLs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_ExternalDLLs.Name = "ckbTA_ExternalDLLs";
            this.ckbTA_ExternalDLLs.Size = new System.Drawing.Size(162, 21);
            this.ckbTA_ExternalDLLs.TabIndex = 20;
            this.ckbTA_ExternalDLLs.Text = "Enable ExternalDLLs";
            this.ckbTA_ExternalDLLs.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_ExternalDLLs.UseVisualStyleBackColor = true;
            // 
            // txtTA_ExternalCOMObjects
            // 
            this.txtTA_ExternalCOMObjects.Enabled = false;
            this.txtTA_ExternalCOMObjects.Location = new System.Drawing.Point(16, 209);
            this.txtTA_ExternalCOMObjects.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_ExternalCOMObjects.Name = "txtTA_ExternalCOMObjects";
            this.txtTA_ExternalCOMObjects.Size = new System.Drawing.Size(301, 22);
            this.txtTA_ExternalCOMObjects.TabIndex = 19;
            this.txtTA_ExternalCOMObjects.Text = "<Enter COM CLSID keys>";
            // 
            // txtTA_HzVersionID
            // 
            this.txtTA_HzVersionID.Enabled = false;
            this.txtTA_HzVersionID.Location = new System.Drawing.Point(137, 44);
            this.txtTA_HzVersionID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_HzVersionID.Name = "txtTA_HzVersionID";
            this.txtTA_HzVersionID.Size = new System.Drawing.Size(40, 22);
            this.txtTA_HzVersionID.TabIndex = 29;
            this.txtTA_HzVersionID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ckbTA_ExternalCOMObjects
            // 
            this.ckbTA_ExternalCOMObjects.AutoSize = true;
            this.ckbTA_ExternalCOMObjects.Location = new System.Drawing.Point(16, 183);
            this.ckbTA_ExternalCOMObjects.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_ExternalCOMObjects.Name = "ckbTA_ExternalCOMObjects";
            this.ckbTA_ExternalCOMObjects.Size = new System.Drawing.Size(208, 21);
            this.ckbTA_ExternalCOMObjects.TabIndex = 18;
            this.ckbTA_ExternalCOMObjects.Text = "Enable ExternalCOMObjects";
            this.ckbTA_ExternalCOMObjects.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_ExternalCOMObjects.UseVisualStyleBackColor = true;
            // 
            // ckbTA_Compression
            // 
            this.ckbTA_Compression.AutoSize = true;
            this.ckbTA_Compression.Location = new System.Drawing.Point(16, 25);
            this.ckbTA_Compression.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_Compression.Name = "ckbTA_Compression";
            this.ckbTA_Compression.Size = new System.Drawing.Size(219, 21);
            this.ckbTA_Compression.TabIndex = 9;
            this.ckbTA_Compression.Text = "Enable Package Compression";
            this.ckbTA_Compression.UseVisualStyleBackColor = true;
            // 
            // ckbTA_EnableWow64
            // 
            this.ckbTA_EnableWow64.AutoSize = true;
            this.ckbTA_EnableWow64.Location = new System.Drawing.Point(16, 50);
            this.ckbTA_EnableWow64.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_EnableWow64.Name = "ckbTA_EnableWow64";
            this.ckbTA_EnableWow64.Size = new System.Drawing.Size(131, 21);
            this.ckbTA_EnableWow64.TabIndex = 13;
            this.ckbTA_EnableWow64.Text = "Enable WOW64";
            this.ckbTA_EnableWow64.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_EnableWow64.UseVisualStyleBackColor = true;
            // 
            // ckbTA_BuildMSI
            // 
            this.ckbTA_BuildMSI.AutoSize = true;
            this.ckbTA_BuildMSI.Location = new System.Drawing.Point(16, 23);
            this.ckbTA_BuildMSI.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_BuildMSI.Name = "ckbTA_BuildMSI";
            this.ckbTA_BuildMSI.Size = new System.Drawing.Size(136, 21);
            this.ckbTA_BuildMSI.TabIndex = 12;
            this.ckbTA_BuildMSI.Text = "Enable MSI Build";
            this.ckbTA_BuildMSI.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_BuildMSI.UseVisualStyleBackColor = true;
            // 
            // ckbTA_MSICompression
            // 
            this.ckbTA_MSICompression.AutoSize = true;
            this.ckbTA_MSICompression.Location = new System.Drawing.Point(16, 78);
            this.ckbTA_MSICompression.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_MSICompression.Name = "ckbTA_MSICompression";
            this.ckbTA_MSICompression.Size = new System.Drawing.Size(187, 21);
            this.ckbTA_MSICompression.TabIndex = 17;
            this.ckbTA_MSICompression.Text = "Enable MSI Compression";
            this.ckbTA_MSICompression.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_MSICompression.UseVisualStyleBackColor = true;
            // 
            // gpbTA_MsiBuildOptions
            // 
            this.gpbTA_MsiBuildOptions.Controls.Add(this.ckbTA_MSIStream);
            this.gpbTA_MsiBuildOptions.Controls.Add(this.ckbTA_BuildMSI);
            this.gpbTA_MsiBuildOptions.Controls.Add(this.ckbTA_MSICompression);
            this.gpbTA_MsiBuildOptions.Location = new System.Drawing.Point(16, 500);
            this.gpbTA_MsiBuildOptions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_MsiBuildOptions.Name = "gpbTA_MsiBuildOptions";
            this.gpbTA_MsiBuildOptions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_MsiBuildOptions.Size = new System.Drawing.Size(357, 117);
            this.gpbTA_MsiBuildOptions.TabIndex = 36;
            this.gpbTA_MsiBuildOptions.TabStop = false;
            this.gpbTA_MsiBuildOptions.Text = "MSI Build Options:";
            // 
            // ckbTA_MSIStream
            // 
            this.ckbTA_MSIStream.AutoSize = true;
            this.ckbTA_MSIStream.Location = new System.Drawing.Point(16, 49);
            this.ckbTA_MSIStream.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_MSIStream.Name = "ckbTA_MSIStream";
            this.ckbTA_MSIStream.Size = new System.Drawing.Size(165, 21);
            this.ckbTA_MSIStream.TabIndex = 18;
            this.ckbTA_MSIStream.Text = "Enable MSIStreaming";
            this.ckbTA_MSIStream.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_MSIStream.UseVisualStyleBackColor = true;
            // 
            // btnTA_Cancel
            // 
            this.btnTA_Cancel.Location = new System.Drawing.Point(519, 676);
            this.btnTA_Cancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTA_Cancel.Name = "btnTA_Cancel";
            this.btnTA_Cancel.Size = new System.Drawing.Size(100, 28);
            this.btnTA_Cancel.TabIndex = 32;
            this.btnTA_Cancel.Tag = "0";
            this.btnTA_Cancel.Text = "&Back";
            this.btnTA_Cancel.UseVisualStyleBackColor = true;
            this.btnTA_Cancel.Click += new System.EventHandler(this.btnTA_Cancel_Click);
            // 
            // btnTA_Build
            // 
            this.btnTA_Build.Enabled = false;
            this.btnTA_Build.Location = new System.Drawing.Point(632, 676);
            this.btnTA_Build.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTA_Build.Name = "btnTA_Build";
            this.btnTA_Build.Size = new System.Drawing.Size(100, 28);
            this.btnTA_Build.TabIndex = 31;
            this.btnTA_Build.Tag = "";
            this.btnTA_Build.Text = "&Build";
            this.btnTA_Build.UseVisualStyleBackColor = true;
            this.btnTA_Build.Click += new System.EventHandler(this.btnTA_Build_Click);
            // 
            // ckbTA_RemoveSandBox
            // 
            this.ckbTA_RemoveSandBox.AutoSize = true;
            this.ckbTA_RemoveSandBox.Location = new System.Drawing.Point(16, 76);
            this.ckbTA_RemoveSandBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_RemoveSandBox.Name = "ckbTA_RemoveSandBox";
            this.ckbTA_RemoveSandBox.Size = new System.Drawing.Size(226, 21);
            this.ckbTA_RemoveSandBox.TabIndex = 15;
            this.ckbTA_RemoveSandBox.Text = "Enable RemoveSandboxOnExit";
            this.ckbTA_RemoveSandBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_RemoveSandBox.UseVisualStyleBackColor = true;
            // 
            // ckbTA_ReLink
            // 
            this.ckbTA_ReLink.AutoSize = true;
            this.ckbTA_ReLink.Location = new System.Drawing.Point(11, 34);
            this.ckbTA_ReLink.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_ReLink.Name = "ckbTA_ReLink";
            this.ckbTA_ReLink.Size = new System.Drawing.Size(151, 21);
            this.ckbTA_ReLink.TabIndex = 13;
            this.ckbTA_ReLink.Text = "ReLink Package.ini";
            this.ckbTA_ReLink.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckbTA_ReLink.UseVisualStyleBackColor = true;
            this.ckbTA_ReLink.CheckedChanged += new System.EventHandler(this.ckbTA_ReLink_CheckedChanged);
            // 
            // ckbTA_EnableHorizon
            // 
            this.ckbTA_EnableHorizon.AutoSize = true;
            this.ckbTA_EnableHorizon.Location = new System.Drawing.Point(12, 23);
            this.ckbTA_EnableHorizon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_EnableHorizon.Name = "ckbTA_EnableHorizon";
            this.ckbTA_EnableHorizon.Size = new System.Drawing.Size(127, 21);
            this.ckbTA_EnableHorizon.TabIndex = 24;
            this.ckbTA_EnableHorizon.Text = "Enable Horizon";
            this.ckbTA_EnableHorizon.UseVisualStyleBackColor = true;
            this.ckbTA_EnableHorizon.CheckedChanged += new System.EventHandler(this.ckbTA_EnableHorizon_CheckedChanged);
            // 
            // gpbTA_Relink
            // 
            this.gpbTA_Relink.Controls.Add(this.ckbTA_ReLink);
            this.gpbTA_Relink.Location = new System.Drawing.Point(16, 624);
            this.gpbTA_Relink.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_Relink.Name = "gpbTA_Relink";
            this.gpbTA_Relink.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_Relink.Size = new System.Drawing.Size(355, 74);
            this.gpbTA_Relink.TabIndex = 37;
            this.gpbTA_Relink.TabStop = false;
            this.gpbTA_Relink.Text = "ReLiink Package:";
            // 
            // rtbTA_CitrixNote
            // 
            this.rtbTA_CitrixNote.BackColor = System.Drawing.SystemColors.Control;
            this.rtbTA_CitrixNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbTA_CitrixNote.Enabled = false;
            this.rtbTA_CitrixNote.Location = new System.Drawing.Point(12, 309);
            this.rtbTA_CitrixNote.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rtbTA_CitrixNote.Name = "rtbTA_CitrixNote";
            this.rtbTA_CitrixNote.ReadOnly = true;
            this.rtbTA_CitrixNote.Size = new System.Drawing.Size(328, 37);
            this.rtbTA_CitrixNote.TabIndex = 21;
            this.rtbTA_CitrixNote.Text = "Select Citrix if you need a seperate Build to be create, because of config settin" +
    "gs.";
            // 
            // txtTA_BuildVer
            // 
            this.txtTA_BuildVer.Location = new System.Drawing.Point(11, 127);
            this.txtTA_BuildVer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_BuildVer.Name = "txtTA_BuildVer";
            this.txtTA_BuildVer.Size = new System.Drawing.Size(328, 22);
            this.txtTA_BuildVer.TabIndex = 15;
            this.txtTA_BuildVer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTA_BuildVer.WordWrap = false;
            // 
            // lblTA_BuildVer
            // 
            this.lblTA_BuildVer.AutoSize = true;
            this.lblTA_BuildVer.Location = new System.Drawing.Point(7, 107);
            this.lblTA_BuildVer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTA_BuildVer.Name = "lblTA_BuildVer";
            this.lblTA_BuildVer.Size = new System.Drawing.Size(163, 17);
            this.lblTA_BuildVer.TabIndex = 14;
            this.lblTA_BuildVer.Text = "Last Build Version Used:";
            // 
            // ltvTA_BuildSelectVer
            // 
            this.ltvTA_BuildSelectVer.CheckBoxes = true;
            this.ltvTA_BuildSelectVer.Location = new System.Drawing.Point(12, 182);
            this.ltvTA_BuildSelectVer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ltvTA_BuildSelectVer.MultiSelect = false;
            this.ltvTA_BuildSelectVer.Name = "ltvTA_BuildSelectVer";
            this.ltvTA_BuildSelectVer.Size = new System.Drawing.Size(327, 118);
            this.ltvTA_BuildSelectVer.TabIndex = 11;
            this.ltvTA_BuildSelectVer.UseCompatibleStateImageBehavior = false;
            this.ltvTA_BuildSelectVer.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ltvTA_BuildSelectVer_ColumnClick);
            this.ltvTA_BuildSelectVer.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.ltvTA_BuildSelectVer_ItemCheck);
            this.ltvTA_BuildSelectVer.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.ltvTA_BuildSelectVer_ItemChecked);
            // 
            // lblTA_BuildTestVer
            // 
            this.lblTA_BuildTestVer.AutoSize = true;
            this.lblTA_BuildTestVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTA_BuildTestVer.ForeColor = System.Drawing.Color.Red;
            this.lblTA_BuildTestVer.Location = new System.Drawing.Point(4, 26);
            this.lblTA_BuildTestVer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTA_BuildTestVer.Name = "lblTA_BuildTestVer";
            this.lblTA_BuildTestVer.Size = new System.Drawing.Size(333, 17);
            this.lblTA_BuildTestVer.TabIndex = 6;
            this.lblTA_BuildTestVer.Text = "Select Alpha/RC version(s) for testing ONLY!";
            this.lblTA_BuildTestVer.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTA_SelectBuildVer
            // 
            this.lblTA_SelectBuildVer.AutoSize = true;
            this.lblTA_SelectBuildVer.Location = new System.Drawing.Point(8, 162);
            this.lblTA_SelectBuildVer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTA_SelectBuildVer.Name = "lblTA_SelectBuildVer";
            this.lblTA_SelectBuildVer.Size = new System.Drawing.Size(182, 17);
            this.lblTA_SelectBuildVer.TabIndex = 10;
            this.lblTA_SelectBuildVer.Text = "Select Version to Build with:";
            // 
            // txtTA_CaptureVer
            // 
            this.txtTA_CaptureVer.Location = new System.Drawing.Point(12, 71);
            this.txtTA_CaptureVer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_CaptureVer.Name = "txtTA_CaptureVer";
            this.txtTA_CaptureVer.Size = new System.Drawing.Size(328, 22);
            this.txtTA_CaptureVer.TabIndex = 8;
            this.txtTA_CaptureVer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTA_CaptureVer.WordWrap = false;
            // 
            // lblTA_CaptureVer
            // 
            this.lblTA_CaptureVer.AutoSize = true;
            this.lblTA_CaptureVer.Location = new System.Drawing.Point(8, 52);
            this.lblTA_CaptureVer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTA_CaptureVer.Name = "lblTA_CaptureVer";
            this.lblTA_CaptureVer.Size = new System.Drawing.Size(182, 17);
            this.lblTA_CaptureVer.TabIndex = 7;
            this.lblTA_CaptureVer.Text = "Last Capture Version Used:";
            // 
            // gpbTA_BuildInfo
            // 
            this.gpbTA_BuildInfo.Controls.Add(this.rtbTA_CitrixNote);
            this.gpbTA_BuildInfo.Controls.Add(this.txtTA_BuildVer);
            this.gpbTA_BuildInfo.Controls.Add(this.lblTA_BuildVer);
            this.gpbTA_BuildInfo.Controls.Add(this.ltvTA_BuildSelectVer);
            this.gpbTA_BuildInfo.Controls.Add(this.lblTA_BuildTestVer);
            this.gpbTA_BuildInfo.Controls.Add(this.lblTA_SelectBuildVer);
            this.gpbTA_BuildInfo.Controls.Add(this.txtTA_CaptureVer);
            this.gpbTA_BuildInfo.Controls.Add(this.lblTA_CaptureVer);
            this.gpbTA_BuildInfo.Location = new System.Drawing.Point(16, 15);
            this.gpbTA_BuildInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_BuildInfo.Name = "gpbTA_BuildInfo";
            this.gpbTA_BuildInfo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_BuildInfo.Size = new System.Drawing.Size(357, 359);
            this.gpbTA_BuildInfo.TabIndex = 35;
            this.gpbTA_BuildInfo.TabStop = false;
            this.gpbTA_BuildInfo.Text = "Build Information:";
            // 
            // txtTA_AddForcedVirtloadPath
            // 
            this.txtTA_AddForcedVirtloadPath.Enabled = false;
            this.txtTA_AddForcedVirtloadPath.Location = new System.Drawing.Point(37, 47);
            this.txtTA_AddForcedVirtloadPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_AddForcedVirtloadPath.Name = "txtTA_AddForcedVirtloadPath";
            this.txtTA_AddForcedVirtloadPath.Size = new System.Drawing.Size(301, 22);
            this.txtTA_AddForcedVirtloadPath.TabIndex = 12;
            this.txtTA_AddForcedVirtloadPath.Text = "<Enter UNC path here>";
            // 
            // ckbTA_AddForcedVirtloadPath
            // 
            this.ckbTA_AddForcedVirtloadPath.AutoSize = true;
            this.ckbTA_AddForcedVirtloadPath.Location = new System.Drawing.Point(12, 26);
            this.ckbTA_AddForcedVirtloadPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_AddForcedVirtloadPath.Name = "ckbTA_AddForcedVirtloadPath";
            this.ckbTA_AddForcedVirtloadPath.Size = new System.Drawing.Size(248, 21);
            this.ckbTA_AddForcedVirtloadPath.TabIndex = 11;
            this.ckbTA_AddForcedVirtloadPath.Text = "Enable AddForcedVirualLoadPath:";
            this.ckbTA_AddForcedVirtloadPath.UseVisualStyleBackColor = true;
            // 
            // ckbTA_CtxRmvSbOnExit
            // 
            this.ckbTA_CtxRmvSbOnExit.AutoSize = true;
            this.ckbTA_CtxRmvSbOnExit.Location = new System.Drawing.Point(12, 79);
            this.ckbTA_CtxRmvSbOnExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_CtxRmvSbOnExit.Name = "ckbTA_CtxRmvSbOnExit";
            this.ckbTA_CtxRmvSbOnExit.Size = new System.Drawing.Size(284, 21);
            this.ckbTA_CtxRmvSbOnExit.TabIndex = 10;
            this.ckbTA_CtxRmvSbOnExit.Text = "Disable RemoveSandboxOnExit for Citrix";
            this.ckbTA_CtxRmvSbOnExit.UseVisualStyleBackColor = true;
            // 
            // gpbTA_BuildOptions
            // 
            this.gpbTA_BuildOptions.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.gpbTA_BuildOptions.Controls.Add(this.gpbTA_SandBoxPath);
            this.gpbTA_BuildOptions.Controls.Add(this.gpbTA_Horizon);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_VirtualComputerName);
            this.gpbTA_BuildOptions.Controls.Add(this.txtTA_PermittedGroups);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_EnablePermittedGroups);
            this.gpbTA_BuildOptions.Controls.Add(this.txtTA_ForcedVirtualLoadPaths);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_ForcedVirtualLoadPaths);
            this.gpbTA_BuildOptions.Controls.Add(this.txtTA_ExternalDLLs);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_ExternalDLLs);
            this.gpbTA_BuildOptions.Controls.Add(this.txtTA_ExternalCOMObjects);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_ExternalCOMObjects);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_RemoveSandBox);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_Compression);
            this.gpbTA_BuildOptions.Controls.Add(this.ckbTA_EnableWow64);
            this.gpbTA_BuildOptions.Location = new System.Drawing.Point(395, 16);
            this.gpbTA_BuildOptions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_BuildOptions.Name = "gpbTA_BuildOptions";
            this.gpbTA_BuildOptions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_BuildOptions.Size = new System.Drawing.Size(357, 639);
            this.gpbTA_BuildOptions.TabIndex = 33;
            this.gpbTA_BuildOptions.TabStop = false;
            this.gpbTA_BuildOptions.Text = "Build Options:";
            // 
            // gpbTA_SandBoxPath
            // 
            this.gpbTA_SandBoxPath.Controls.Add(this.ckbTA_EnableSandBoxPath);
            this.gpbTA_SandBoxPath.Controls.Add(this.txtTA_SandBoxPath);
            this.gpbTA_SandBoxPath.Location = new System.Drawing.Point(16, 416);
            this.gpbTA_SandBoxPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_SandBoxPath.Name = "gpbTA_SandBoxPath";
            this.gpbTA_SandBoxPath.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_SandBoxPath.Size = new System.Drawing.Size(321, 89);
            this.gpbTA_SandBoxPath.TabIndex = 32;
            this.gpbTA_SandBoxPath.TabStop = false;
            this.gpbTA_SandBoxPath.Text = "SandBoxPath Setting:";
            // 
            // ckbTA_EnableSandBoxPath
            // 
            this.ckbTA_EnableSandBoxPath.AutoSize = true;
            this.ckbTA_EnableSandBoxPath.Location = new System.Drawing.Point(12, 23);
            this.ckbTA_EnableSandBoxPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_EnableSandBoxPath.Name = "ckbTA_EnableSandBoxPath";
            this.ckbTA_EnableSandBoxPath.Size = new System.Drawing.Size(163, 21);
            this.ckbTA_EnableSandBoxPath.TabIndex = 24;
            this.ckbTA_EnableSandBoxPath.Text = "Enable SandBoxPath";
            this.ckbTA_EnableSandBoxPath.UseVisualStyleBackColor = true;
            this.ckbTA_EnableSandBoxPath.CheckedChanged += new System.EventHandler(this.ckbTA_EnableSandBoxPath_CheckedChanged);
            // 
            // txtTA_SandBoxPath
            // 
            this.txtTA_SandBoxPath.Enabled = false;
            this.txtTA_SandBoxPath.Location = new System.Drawing.Point(12, 53);
            this.txtTA_SandBoxPath.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_SandBoxPath.Name = "txtTA_SandBoxPath";
            this.txtTA_SandBoxPath.Size = new System.Drawing.Size(301, 22);
            this.txtTA_SandBoxPath.TabIndex = 25;
            this.txtTA_SandBoxPath.Text = "<Enter SandBoxPath>";
            // 
            // gpbTA_Horizon
            // 
            this.gpbTA_Horizon.Controls.Add(this.lblTA_HzVersionID);
            this.gpbTA_Horizon.Controls.Add(this.txtTA_HzVersionID);
            this.gpbTA_Horizon.Controls.Add(this.ckbTA_EnableHorizon);
            this.gpbTA_Horizon.Controls.Add(this.txtTA_HorizonURL);
            this.gpbTA_Horizon.Location = new System.Drawing.Point(16, 512);
            this.gpbTA_Horizon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_Horizon.Name = "gpbTA_Horizon";
            this.gpbTA_Horizon.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_Horizon.Size = new System.Drawing.Size(321, 114);
            this.gpbTA_Horizon.TabIndex = 31;
            this.gpbTA_Horizon.TabStop = false;
            this.gpbTA_Horizon.Text = "Horizon Settings:";
            // 
            // txtTA_HorizonURL
            // 
            this.txtTA_HorizonURL.Enabled = false;
            this.txtTA_HorizonURL.Location = new System.Drawing.Point(12, 73);
            this.txtTA_HorizonURL.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTA_HorizonURL.Name = "txtTA_HorizonURL";
            this.txtTA_HorizonURL.Size = new System.Drawing.Size(301, 22);
            this.txtTA_HorizonURL.TabIndex = 25;
            this.txtTA_HorizonURL.Text = "<Enter HorizonOrgURL>";
            // 
            // gpbTA_VBScriptOptions
            // 
            this.gpbTA_VBScriptOptions.Controls.Add(this.txtTA_AddForcedVirtloadPath);
            this.gpbTA_VBScriptOptions.Controls.Add(this.ckbTA_AddForcedVirtloadPath);
            this.gpbTA_VBScriptOptions.Controls.Add(this.ckbTA_CtxRmvSbOnExit);
            this.gpbTA_VBScriptOptions.Location = new System.Drawing.Point(16, 382);
            this.gpbTA_VBScriptOptions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_VBScriptOptions.Name = "gpbTA_VBScriptOptions";
            this.gpbTA_VBScriptOptions.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gpbTA_VBScriptOptions.Size = new System.Drawing.Size(357, 111);
            this.gpbTA_VBScriptOptions.TabIndex = 34;
            this.gpbTA_VBScriptOptions.TabStop = false;
            this.gpbTA_VBScriptOptions.Text = "VBS Options:";
            // 
            // frmTA_BuildPkg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(772, 716);
            this.Controls.Add(this.gpbTA_MsiBuildOptions);
            this.Controls.Add(this.btnTA_Cancel);
            this.Controls.Add(this.btnTA_Build);
            this.Controls.Add(this.gpbTA_Relink);
            this.Controls.Add(this.gpbTA_BuildInfo);
            this.Controls.Add(this.gpbTA_BuildOptions);
            this.Controls.Add(this.gpbTA_VBScriptOptions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmTA_BuildPkg";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmTA_BuildPkg";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTA_BuildPkg_FormClosing);
            this.Load += new System.EventHandler(this.frmTA_BuildPkg_Load);
            this.gpbTA_MsiBuildOptions.ResumeLayout(false);
            this.gpbTA_MsiBuildOptions.PerformLayout();
            this.gpbTA_Relink.ResumeLayout(false);
            this.gpbTA_Relink.PerformLayout();
            this.gpbTA_BuildInfo.ResumeLayout(false);
            this.gpbTA_BuildInfo.PerformLayout();
            this.gpbTA_BuildOptions.ResumeLayout(false);
            this.gpbTA_BuildOptions.PerformLayout();
            this.gpbTA_SandBoxPath.ResumeLayout(false);
            this.gpbTA_SandBoxPath.PerformLayout();
            this.gpbTA_Horizon.ResumeLayout(false);
            this.gpbTA_Horizon.PerformLayout();
            this.gpbTA_VBScriptOptions.ResumeLayout(false);
            this.gpbTA_VBScriptOptions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.CheckBox ckbTA_VirtualComputerName;
        internal System.Windows.Forms.Label lblTA_HzVersionID;
        internal System.Windows.Forms.TextBox txtTA_PermittedGroups;
        internal System.Windows.Forms.CheckBox ckbTA_EnablePermittedGroups;
        internal System.Windows.Forms.TextBox txtTA_ForcedVirtualLoadPaths;
        internal System.Windows.Forms.CheckBox ckbTA_ForcedVirtualLoadPaths;
        internal System.Windows.Forms.TextBox txtTA_ExternalDLLs;
        internal System.Windows.Forms.CheckBox ckbTA_ExternalDLLs;
        internal System.Windows.Forms.TextBox txtTA_ExternalCOMObjects;
        internal System.Windows.Forms.TextBox txtTA_HzVersionID;
        internal System.Windows.Forms.CheckBox ckbTA_ExternalCOMObjects;
        internal System.Windows.Forms.CheckBox ckbTA_Compression;
        internal System.Windows.Forms.CheckBox ckbTA_EnableWow64;
        internal System.Windows.Forms.CheckBox ckbTA_BuildMSI;
        internal System.Windows.Forms.CheckBox ckbTA_MSICompression;
        private System.Windows.Forms.GroupBox gpbTA_MsiBuildOptions;
        internal System.Windows.Forms.CheckBox ckbTA_MSIStream;
        internal System.Windows.Forms.Button btnTA_Cancel;
        internal System.Windows.Forms.Button btnTA_Build;
        internal System.Windows.Forms.CheckBox ckbTA_RemoveSandBox;
        internal System.Windows.Forms.CheckBox ckbTA_ReLink;
        internal System.Windows.Forms.CheckBox ckbTA_EnableHorizon;
        private System.Windows.Forms.GroupBox gpbTA_Relink;
        internal System.Windows.Forms.RichTextBox rtbTA_CitrixNote;
        internal System.Windows.Forms.TextBox txtTA_BuildVer;
        internal System.Windows.Forms.Label lblTA_BuildVer;
        internal System.Windows.Forms.ListView ltvTA_BuildSelectVer;
        internal System.Windows.Forms.Label lblTA_BuildTestVer;
        internal System.Windows.Forms.Label lblTA_SelectBuildVer;
        internal System.Windows.Forms.TextBox txtTA_CaptureVer;
        internal System.Windows.Forms.Label lblTA_CaptureVer;
        internal System.Windows.Forms.GroupBox gpbTA_BuildInfo;
        internal System.Windows.Forms.TextBox txtTA_AddForcedVirtloadPath;
        internal System.Windows.Forms.CheckBox ckbTA_AddForcedVirtloadPath;
        internal System.Windows.Forms.CheckBox ckbTA_CtxRmvSbOnExit;
        internal System.Windows.Forms.GroupBox gpbTA_BuildOptions;
        private System.Windows.Forms.GroupBox gpbTA_SandBoxPath;
        internal System.Windows.Forms.CheckBox ckbTA_EnableSandBoxPath;
        internal System.Windows.Forms.TextBox txtTA_SandBoxPath;
        private System.Windows.Forms.GroupBox gpbTA_Horizon;
        internal System.Windows.Forms.TextBox txtTA_HorizonURL;
        internal System.Windows.Forms.GroupBox gpbTA_VBScriptOptions;
    }
}