namespace NFSRaider.UI
{
    partial class NFSRaiderForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NFSRaiderForm));
            LstUnhashed = new System.Windows.Forms.ListView();
            BtnLoadFile = new System.Windows.Forms.Button();
            TxtLoadFromText = new System.Windows.Forms.TextBox();
            GrpLoadOptions = new System.Windows.Forms.GroupBox();
            TabLoadOptions = new System.Windows.Forms.TabControl();
            TabPageFromText = new System.Windows.Forms.TabPage();
            CboNumericBase = new System.Windows.Forms.ComboBox();
            TabPageFromFile = new System.Windows.Forms.TabPage();
            ChkFileRemoveDuplicates = new System.Windows.Forms.CheckBox();
            BtnAddFileLayoutField = new System.Windows.Forms.Button();
            TxtFileLayoutSize = new System.Windows.Forms.TextBox();
            CboFileLayoutType = new System.Windows.Forms.ComboBox();
            LstFileLayout = new System.Windows.Forms.ListView();
            ColFileLayoutNumber = new System.Windows.Forms.ColumnHeader();
            ColFileLayoutType = new System.Windows.Forms.ColumnHeader();
            ColFileLayoutSize = new System.Windows.Forms.ColumnHeader();
            LblFileLoaded = new System.Windows.Forms.Label();
            LblStartOffset = new System.Windows.Forms.Label();
            LblEndOffset = new System.Windows.Forms.Label();
            TxtFileStartOffset = new System.Windows.Forms.TextBox();
            TxtFileEndOffset = new System.Windows.Forms.TextBox();
            GrpHashingOptions = new System.Windows.Forms.GroupBox();
            CboHashTypes = new System.Windows.Forms.ComboBox();
            CboEndianness = new System.Windows.Forms.ComboBox();
            TxtPrefixes = new System.Windows.Forms.TextBox();
            TxtVariations = new System.Windows.Forms.TextBox();
            TxtSuffixes = new System.Windows.Forms.TextBox();
            LblPrefixes = new System.Windows.Forms.Label();
            LblSuffixes = new System.Windows.Forms.Label();
            LblVariations = new System.Windows.Forms.Label();
            BtnStartStop = new System.Windows.Forms.Button();
            BtnClear = new System.Windows.Forms.Button();
            ChkUseMainKeys = new System.Windows.Forms.CheckBox();
            GrpStatistics = new System.Windows.Forms.GroupBox();
            LblUnresolvedHashes = new System.Windows.Forms.Label();
            LblTextUnresolvedHashes = new System.Windows.Forms.Label();
            LblTotalHashes = new System.Windows.Forms.Label();
            LblUnknownHashes = new System.Windows.Forms.Label();
            LblKnownHashes = new System.Windows.Forms.Label();
            LblTextKnownHashes = new System.Windows.Forms.Label();
            LblTextUnknownHashes = new System.Windows.Forms.Label();
            LblTextTotalHashes = new System.Windows.Forms.Label();
            LblTextCollidingStrings = new System.Windows.Forms.Label();
            LblCollidingStrings = new System.Windows.Forms.Label();
            GrpBruteforceOptions = new System.Windows.Forms.GroupBox();
            ChkMixSeparators = new System.Windows.Forms.CheckBox();
            NumProcessorsCount = new System.Windows.Forms.NumericUpDown();
            LblBruteforceOptionsProcessors = new System.Windows.Forms.Label();
            NumMaxVariations = new System.Windows.Forms.NumericUpDown();
            NumMinVariations = new System.Windows.Forms.NumericUpDown();
            ChkBruteforceWithRepetition = new System.Windows.Forms.CheckBox();
            ChkTryToBruteforce = new System.Windows.Forms.CheckBox();
            LblWordsBetweenVariations = new System.Windows.Forms.Label();
            LblBruteforceOptionsMax = new System.Windows.Forms.Label();
            LblBruteforceOptionsMin = new System.Windows.Forms.Label();
            TxtWordsBetweenVariations = new System.Windows.Forms.TextBox();
            TxtSearch = new System.Windows.Forms.TextBox();
            BtnSearchPrevious = new System.Windows.Forms.Button();
            BtnSearchNext = new System.Windows.Forms.Button();
            LblStatus = new System.Windows.Forms.Label();
            CboForceHashListCase = new System.Windows.Forms.ComboBox();
            LblTimeElapsed = new System.Windows.Forms.Label();
            ToolTipNFSRaider = new System.Windows.Forms.ToolTip(components);
            ChkUseUserKeys = new System.Windows.Forms.CheckBox();
            ChkUseMergedKeys = new System.Windows.Forms.CheckBox();
            ChkKeepKeyFilesLoaded = new System.Windows.Forms.CheckBox();
            BtnReloadKeyFiles = new System.Windows.Forms.Button();
            CboRaiderMode = new System.Windows.Forms.ComboBox();
            BtnSearchAll = new System.Windows.Forms.Button();
            ChkCaseSensitive = new System.Windows.Forms.CheckBox();
            MenuStripNFSRaider = new System.Windows.Forms.MenuStrip();
            MenuFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuImportConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuExportConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            FileToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            MenuLoadResultsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuLoadUnresolvedHashesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            FileToolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            CreateMergedKeysFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuOptionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuUseSimdToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            GrpKeyFilesOptions = new System.Windows.Forms.GroupBox();
            SplitMain = new System.Windows.Forms.SplitContainer();
            TblLists = new System.Windows.Forms.TableLayoutPanel();
            GrpLoadOptions.SuspendLayout();
            TabLoadOptions.SuspendLayout();
            TabPageFromText.SuspendLayout();
            TabPageFromFile.SuspendLayout();
            GrpHashingOptions.SuspendLayout();
            GrpStatistics.SuspendLayout();
            GrpBruteforceOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumProcessorsCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumMaxVariations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumMinVariations).BeginInit();
            MenuStripNFSRaider.SuspendLayout();
            GrpKeyFilesOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SplitMain).BeginInit();
            SplitMain.Panel1.SuspendLayout();
            SplitMain.Panel2.SuspendLayout();
            SplitMain.SuspendLayout();
            TblLists.SuspendLayout();
            SuspendLayout();
            // 
            // LstUnhashed
            // 
            LstUnhashed.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            LstUnhashed.FullRowSelect = true;
            LstUnhashed.Location = new System.Drawing.Point(14, 65);
            LstUnhashed.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            LstUnhashed.Name = "LstUnhashed";
            LstUnhashed.Size = new System.Drawing.Size(457, 602);
            LstUnhashed.TabIndex = 5;
            LstUnhashed.UseCompatibleStateImageBehavior = false;
            LstUnhashed.View = System.Windows.Forms.View.Details;
            LstUnhashed.VirtualMode = true;
            LstUnhashed.ColumnClick += LstUnhashed_ColumnClick;
            LstUnhashed.RetrieveVirtualItem += LstUnhashed_RetrieveVirtualItem;
            LstUnhashed.ClientSizeChanged += LstUnhashed_ClientSizeChanged;
            LstUnhashed.KeyDown += LstUnhashed_KeyDown;
            LstUnhashed.MouseClick += LstUnhashed_MouseClick;
            // 
            // BtnLoadFile
            // 
            BtnLoadFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            BtnLoadFile.Location = new System.Drawing.Point(7, 7);
            BtnLoadFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnLoadFile.Name = "BtnLoadFile";
            BtnLoadFile.Size = new System.Drawing.Size(183, 27);
            BtnLoadFile.TabIndex = 0;
            BtnLoadFile.Text = "Load file";
            ToolTipNFSRaider.SetToolTip(BtnLoadFile, "Choose the file to read the hashes (Unhasher) or the strings (Hasher) from");
            BtnLoadFile.UseVisualStyleBackColor = true;
            BtnLoadFile.Click += BtnLoadFile_Click;
            // 
            // TxtLoadFromText
            // 
            TxtLoadFromText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TxtLoadFromText.Location = new System.Drawing.Point(7, 35);
            TxtLoadFromText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtLoadFromText.MaxLength = 2147483646;
            TxtLoadFromText.Multiline = true;
            TxtLoadFromText.Name = "TxtLoadFromText";
            TxtLoadFromText.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            TxtLoadFromText.Size = new System.Drawing.Size(182, 263);
            TxtLoadFromText.TabIndex = 1;
            ToolTipNFSRaider.SetToolTip(TxtLoadFromText, "Unhasher: the hashes, separated by spaces, tabs or new lines.\r\nHasher: one string per line");
            // 
            // GrpLoadOptions
            // 
            GrpLoadOptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            GrpLoadOptions.Controls.Add(TabLoadOptions);
            GrpLoadOptions.Location = new System.Drawing.Point(2, 306);
            GrpLoadOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpLoadOptions.Name = "GrpLoadOptions";
            GrpLoadOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpLoadOptions.Size = new System.Drawing.Size(220, 361);
            GrpLoadOptions.TabIndex = 4;
            GrpLoadOptions.TabStop = false;
            GrpLoadOptions.Text = "Load options";
            // 
            // TabLoadOptions
            // 
            TabLoadOptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TabLoadOptions.Controls.Add(TabPageFromText);
            TabLoadOptions.Controls.Add(TabPageFromFile);
            TabLoadOptions.Location = new System.Drawing.Point(7, 22);
            TabLoadOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabLoadOptions.Name = "TabLoadOptions";
            TabLoadOptions.SelectedIndex = 0;
            TabLoadOptions.Size = new System.Drawing.Size(205, 332);
            TabLoadOptions.TabIndex = 0;
            TabLoadOptions.SelectedIndexChanged += TabLoadOptions_SelectedIndexChanged;
            // 
            // TabPageFromText
            // 
            TabPageFromText.Controls.Add(CboNumericBase);
            TabPageFromText.Controls.Add(TxtLoadFromText);
            TabPageFromText.Location = new System.Drawing.Point(4, 24);
            TabPageFromText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromText.Name = "TabPageFromText";
            TabPageFromText.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromText.Size = new System.Drawing.Size(197, 304);
            TabPageFromText.TabIndex = 0;
            TabPageFromText.Text = "Text";
            TabPageFromText.UseVisualStyleBackColor = true;
            // 
            // CboNumericBase
            // 
            CboNumericBase.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            CboNumericBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboNumericBase.FormattingEnabled = true;
            CboNumericBase.Location = new System.Drawing.Point(7, 6);
            CboNumericBase.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboNumericBase.Name = "CboNumericBase";
            CboNumericBase.Size = new System.Drawing.Size(182, 23);
            CboNumericBase.TabIndex = 0;
            ToolTipNFSRaider.SetToolTip(CboNumericBase, "Numeric base of the hashes in the text box. Values that aren't valid hashes in this base are ignored");
            CboNumericBase.SelectedIndexChanged += CboNumericBase_SelectedIndexChanged;
            // 
            // TabPageFromFile
            // 
            TabPageFromFile.Controls.Add(ChkFileRemoveDuplicates);
            TabPageFromFile.Controls.Add(BtnAddFileLayoutField);
            TabPageFromFile.Controls.Add(TxtFileLayoutSize);
            TabPageFromFile.Controls.Add(CboFileLayoutType);
            TabPageFromFile.Controls.Add(LstFileLayout);
            TabPageFromFile.Controls.Add(LblFileLoaded);
            TabPageFromFile.Controls.Add(BtnLoadFile);
            TabPageFromFile.Controls.Add(LblStartOffset);
            TabPageFromFile.Controls.Add(LblEndOffset);
            TabPageFromFile.Controls.Add(TxtFileStartOffset);
            TabPageFromFile.Controls.Add(TxtFileEndOffset);
            TabPageFromFile.Location = new System.Drawing.Point(4, 24);
            TabPageFromFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromFile.Name = "TabPageFromFile";
            TabPageFromFile.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromFile.Size = new System.Drawing.Size(197, 304);
            TabPageFromFile.TabIndex = 1;
            TabPageFromFile.Text = "File";
            TabPageFromFile.UseVisualStyleBackColor = true;
            // 
            // ChkFileRemoveDuplicates
            // 
            ChkFileRemoveDuplicates.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            ChkFileRemoveDuplicates.AutoSize = true;
            ChkFileRemoveDuplicates.Checked = true;
            ChkFileRemoveDuplicates.CheckState = System.Windows.Forms.CheckState.Checked;
            ChkFileRemoveDuplicates.Location = new System.Drawing.Point(7, 278);
            ChkFileRemoveDuplicates.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkFileRemoveDuplicates.Name = "ChkFileRemoveDuplicates";
            ChkFileRemoveDuplicates.Size = new System.Drawing.Size(166, 19);
            ChkFileRemoveDuplicates.TabIndex = 10;
            ChkFileRemoveDuplicates.Text = "Remove duplicated entries";
            ToolTipNFSRaider.SetToolTip(ChkFileRemoveDuplicates, "Keep only the first occurrence of each hash (Unhasher) or string (Hasher)");
            ChkFileRemoveDuplicates.UseVisualStyleBackColor = true;
            // 
            // BtnAddFileLayoutField
            // 
            BtnAddFileLayoutField.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            BtnAddFileLayoutField.Location = new System.Drawing.Point(7, 203);
            BtnAddFileLayoutField.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnAddFileLayoutField.Name = "BtnAddFileLayoutField";
            BtnAddFileLayoutField.Size = new System.Drawing.Size(30, 23);
            BtnAddFileLayoutField.TabIndex = 3;
            BtnAddFileLayoutField.Text = "+";
            ToolTipNFSRaider.SetToolTip(BtnAddFileLayoutField, "Add the field after the selected row, or at the end");
            BtnAddFileLayoutField.UseVisualStyleBackColor = true;
            BtnAddFileLayoutField.Click += BtnAddFileLayoutField_Click;
            // 
            // TxtFileLayoutSize
            // 
            TxtFileLayoutSize.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            TxtFileLayoutSize.Enabled = false;
            TxtFileLayoutSize.Location = new System.Drawing.Point(115, 203);
            TxtFileLayoutSize.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileLayoutSize.Name = "TxtFileLayoutSize";
            TxtFileLayoutSize.Size = new System.Drawing.Size(75, 23);
            TxtFileLayoutSize.TabIndex = 5;
            TxtFileLayoutSize.Text = "0x3";
            ToolTipNFSRaider.SetToolTip(TxtFileLayoutSize, "Bytes to skip: decimal number or hexadecimal number starting with 0x");
            // 
            // CboFileLayoutType
            // 
            CboFileLayoutType.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            CboFileLayoutType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboFileLayoutType.FormattingEnabled = true;
            CboFileLayoutType.Location = new System.Drawing.Point(41, 203);
            CboFileLayoutType.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboFileLayoutType.Name = "CboFileLayoutType";
            CboFileLayoutType.Size = new System.Drawing.Size(70, 23);
            CboFileLayoutType.TabIndex = 4;
            CboFileLayoutType.SelectedIndexChanged += CboFileLayoutType_SelectedIndexChanged;
            // 
            // LstFileLayout
            // 
            LstFileLayout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            LstFileLayout.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { ColFileLayoutNumber, ColFileLayoutType, ColFileLayoutSize });
            LstFileLayout.FullRowSelect = true;
            LstFileLayout.GridLines = true;
            LstFileLayout.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            LstFileLayout.Location = new System.Drawing.Point(7, 58);
            LstFileLayout.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            LstFileLayout.Name = "LstFileLayout";
            LstFileLayout.Size = new System.Drawing.Size(183, 140);
            LstFileLayout.TabIndex = 2;
            ToolTipNFSRaider.SetToolTip(LstFileLayout, resources.GetString("LstFileLayout.ToolTip"));
            LstFileLayout.UseCompatibleStateImageBehavior = false;
            LstFileLayout.View = System.Windows.Forms.View.Details;
            LstFileLayout.ClientSizeChanged += LstFileLayout_ClientSizeChanged;
            LstFileLayout.KeyDown += LstFileLayout_KeyDown;
            // 
            // ColFileLayoutNumber
            // 
            ColFileLayoutNumber.Text = "";
            ColFileLayoutNumber.Width = 30;
            // 
            // ColFileLayoutType
            // 
            ColFileLayoutType.Text = "Type";
            ColFileLayoutType.Width = 70;
            // 
            // ColFileLayoutSize
            // 
            ColFileLayoutSize.Text = "Size";
            ColFileLayoutSize.Width = 70;
            // 
            // LblFileLoaded
            // 
            LblFileLoaded.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            LblFileLoaded.AutoEllipsis = true;
            LblFileLoaded.Location = new System.Drawing.Point(7, 38);
            LblFileLoaded.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblFileLoaded.Name = "LblFileLoaded";
            LblFileLoaded.Size = new System.Drawing.Size(183, 15);
            LblFileLoaded.TabIndex = 1;
            LblFileLoaded.Text = "No file loaded";
            // 
            // LblStartOffset
            // 
            LblStartOffset.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            LblStartOffset.AutoSize = true;
            LblStartOffset.Location = new System.Drawing.Point(7, 233);
            LblStartOffset.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblStartOffset.Name = "LblStartOffset";
            LblStartOffset.Size = new System.Drawing.Size(64, 15);
            LblStartOffset.TabIndex = 6;
            LblStartOffset.Text = "Start offset";
            // 
            // LblEndOffset
            // 
            LblEndOffset.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            LblEndOffset.AutoSize = true;
            LblEndOffset.Location = new System.Drawing.Point(102, 233);
            LblEndOffset.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblEndOffset.Name = "LblEndOffset";
            LblEndOffset.Size = new System.Drawing.Size(60, 15);
            LblEndOffset.TabIndex = 8;
            LblEndOffset.Text = "End offset";
            // 
            // TxtFileStartOffset
            // 
            TxtFileStartOffset.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            TxtFileStartOffset.Location = new System.Drawing.Point(7, 251);
            TxtFileStartOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileStartOffset.Name = "TxtFileStartOffset";
            TxtFileStartOffset.Size = new System.Drawing.Size(88, 23);
            TxtFileStartOffset.TabIndex = 7;
            TxtFileStartOffset.Text = "0";
            ToolTipNFSRaider.SetToolTip(TxtFileStartOffset, "Decimal number or hexadecimal number starting with 0x");
            TxtFileStartOffset.Leave += TxtFileStartOffset_Leave;
            // 
            // TxtFileEndOffset
            // 
            TxtFileEndOffset.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            TxtFileEndOffset.Location = new System.Drawing.Point(102, 251);
            TxtFileEndOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileEndOffset.Name = "TxtFileEndOffset";
            TxtFileEndOffset.Size = new System.Drawing.Size(88, 23);
            TxtFileEndOffset.TabIndex = 9;
            TxtFileEndOffset.Text = "0";
            ToolTipNFSRaider.SetToolTip(TxtFileEndOffset, "Decimal number or hexadecimal number starting with 0x.\r\n0 reads until the end of the file");
            TxtFileEndOffset.Leave += TxtFileEndOffset_Leave;
            // 
            // GrpHashingOptions
            // 
            GrpHashingOptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            GrpHashingOptions.Controls.Add(CboHashTypes);
            GrpHashingOptions.Controls.Add(CboEndianness);
            GrpHashingOptions.Location = new System.Drawing.Point(229, 497);
            GrpHashingOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpHashingOptions.Name = "GrpHashingOptions";
            GrpHashingOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpHashingOptions.Size = new System.Drawing.Size(312, 53);
            GrpHashingOptions.TabIndex = 7;
            GrpHashingOptions.TabStop = false;
            GrpHashingOptions.Text = "Hashing options";
            // 
            // CboHashTypes
            // 
            CboHashTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboHashTypes.FormattingEnabled = true;
            CboHashTypes.Location = new System.Drawing.Point(187, 22);
            CboHashTypes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboHashTypes.Name = "CboHashTypes";
            CboHashTypes.Size = new System.Drawing.Size(117, 23);
            CboHashTypes.TabIndex = 1;
            ToolTipNFSRaider.SetToolTip(CboHashTypes, "Hash algorithm used to hash and compare the strings.\r\nVLT(BIN): VLT hash of the BIN hash written as 0x hex text.\r\nVLT(VLT): VLT hash of the VLT hash written as 0x hex text");
            CboHashTypes.SelectedIndexChanged += CboHashTypes_SelectedIndexChanged;
            // 
            // CboEndianness
            // 
            CboEndianness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboEndianness.FormattingEnabled = true;
            CboEndianness.Location = new System.Drawing.Point(8, 22);
            CboEndianness.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboEndianness.Name = "CboEndianness";
            CboEndianness.Size = new System.Drawing.Size(172, 23);
            CboEndianness.TabIndex = 0;
            ToolTipNFSRaider.SetToolTip(CboEndianness, resources.GetString("CboEndianness.ToolTip"));
            CboEndianness.SelectedIndexChanged += CboEndianness_SelectedIndexChanged;
            // 
            // TxtPrefixes
            // 
            TxtPrefixes.AccessibleDescription = "";
            TxtPrefixes.AccessibleName = "";
            TxtPrefixes.Dock = System.Windows.Forms.DockStyle.Fill;
            TxtPrefixes.Location = new System.Drawing.Point(0, 22);
            TxtPrefixes.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            TxtPrefixes.MaxLength = 2147483646;
            TxtPrefixes.Multiline = true;
            TxtPrefixes.Name = "TxtPrefixes";
            TxtPrefixes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            TxtPrefixes.Size = new System.Drawing.Size(175, 204);
            TxtPrefixes.TabIndex = 1;
            // 
            // TxtVariations
            // 
            TxtVariations.Dock = System.Windows.Forms.DockStyle.Fill;
            TxtVariations.Location = new System.Drawing.Point(182, 22);
            TxtVariations.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            TxtVariations.MaxLength = 2147483646;
            TxtVariations.Multiline = true;
            TxtVariations.Name = "TxtVariations";
            TxtVariations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            TxtVariations.Size = new System.Drawing.Size(173, 204);
            TxtVariations.TabIndex = 3;
            TxtVariations.Text = resources.GetString("TxtVariations.Text");
            // 
            // TxtSuffixes
            // 
            TxtSuffixes.Dock = System.Windows.Forms.DockStyle.Fill;
            TxtSuffixes.Location = new System.Drawing.Point(362, 22);
            TxtSuffixes.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            TxtSuffixes.MaxLength = 2147483646;
            TxtSuffixes.Multiline = true;
            TxtSuffixes.Name = "TxtSuffixes";
            TxtSuffixes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            TxtSuffixes.Size = new System.Drawing.Size(177, 204);
            TxtSuffixes.TabIndex = 5;
            // 
            // LblPrefixes
            // 
            LblPrefixes.AutoSize = true;
            LblPrefixes.Location = new System.Drawing.Point(0, 0);
            LblPrefixes.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            LblPrefixes.Name = "LblPrefixes";
            LblPrefixes.Size = new System.Drawing.Size(48, 15);
            LblPrefixes.TabIndex = 0;
            LblPrefixes.Text = "Prefixes";
            ToolTipNFSRaider.SetToolTip(LblPrefixes, resources.GetString("LblPrefixes.ToolTip"));
            // 
            // LblSuffixes
            // 
            LblSuffixes.AutoSize = true;
            LblSuffixes.Location = new System.Drawing.Point(362, 0);
            LblSuffixes.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            LblSuffixes.Name = "LblSuffixes";
            LblSuffixes.Size = new System.Drawing.Size(48, 15);
            LblSuffixes.TabIndex = 4;
            LblSuffixes.Text = "Suffixes";
            ToolTipNFSRaider.SetToolTip(LblSuffixes, resources.GetString("LblSuffixes.ToolTip"));
            // 
            // LblVariations
            // 
            LblVariations.AutoSize = true;
            LblVariations.Location = new System.Drawing.Point(182, 0);
            LblVariations.Name = "LblVariations";
            LblVariations.Size = new System.Drawing.Size(58, 15);
            LblVariations.TabIndex = 2;
            LblVariations.Text = "Variations";
            ToolTipNFSRaider.SetToolTip(LblVariations, resources.GetString("LblVariations.ToolTip"));
            // 
            // BtnStartStop
            // 
            BtnStartStop.Location = new System.Drawing.Point(2, 244);
            BtnStartStop.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnStartStop.Name = "BtnStartStop";
            BtnStartStop.Size = new System.Drawing.Size(106, 27);
            BtnStartStop.TabIndex = 1;
            BtnStartStop.Text = "Start/Stop";
            ToolTipNFSRaider.SetToolTip(BtnStartStop, "Start with the current options, or stop the running search");
            BtnStartStop.UseVisualStyleBackColor = true;
            BtnStartStop.Click += BtnStartStop_Click;
            // 
            // BtnClear
            // 
            BtnClear.Location = new System.Drawing.Point(116, 244);
            BtnClear.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnClear.Name = "BtnClear";
            BtnClear.Size = new System.Drawing.Size(106, 27);
            BtnClear.TabIndex = 2;
            BtnClear.Text = "Clear";
            ToolTipNFSRaider.SetToolTip(BtnClear, "Remove all the results from the list");
            BtnClear.UseVisualStyleBackColor = true;
            BtnClear.Click += BtnClear_Click;
            // 
            // ChkUseMainKeys
            // 
            ChkUseMainKeys.AutoSize = true;
            ChkUseMainKeys.Checked = true;
            ChkUseMainKeys.CheckState = System.Windows.Forms.CheckState.Checked;
            ChkUseMainKeys.Location = new System.Drawing.Point(164, 22);
            ChkUseMainKeys.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkUseMainKeys.Name = "ChkUseMainKeys";
            ChkUseMainKeys.Size = new System.Drawing.Size(123, 19);
            ChkUseMainKeys.TabIndex = 3;
            ChkUseMainKeys.Text = "Use MainKeys files";
            ToolTipNFSRaider.SetToolTip(ChkUseMainKeys, "Use all the files under \"Keys\\MainKeys\" folder");
            ChkUseMainKeys.UseVisualStyleBackColor = true;
            ChkUseMainKeys.CheckedChanged += ChkUseMainKeys_CheckedChanged;
            // 
            // GrpStatistics
            // 
            GrpStatistics.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            GrpStatistics.Controls.Add(LblUnresolvedHashes);
            GrpStatistics.Controls.Add(LblTextUnresolvedHashes);
            GrpStatistics.Controls.Add(LblTotalHashes);
            GrpStatistics.Controls.Add(LblUnknownHashes);
            GrpStatistics.Controls.Add(LblKnownHashes);
            GrpStatistics.Controls.Add(LblTextKnownHashes);
            GrpStatistics.Controls.Add(LblTextUnknownHashes);
            GrpStatistics.Controls.Add(LblTextTotalHashes);
            GrpStatistics.Controls.Add(LblTextCollidingStrings);
            GrpStatistics.Controls.Add(LblCollidingStrings);
            GrpStatistics.Location = new System.Drawing.Point(229, 561);
            GrpStatistics.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpStatistics.Name = "GrpStatistics";
            GrpStatistics.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpStatistics.Size = new System.Drawing.Size(312, 106);
            GrpStatistics.TabIndex = 8;
            GrpStatistics.TabStop = false;
            GrpStatistics.Text = "Statistics";
            // 
            // LblUnresolvedHashes
            // 
            LblUnresolvedHashes.AutoSize = true;
            LblUnresolvedHashes.Location = new System.Drawing.Point(128, 33);
            LblUnresolvedHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblUnresolvedHashes.Name = "LblUnresolvedHashes";
            LblUnresolvedHashes.Size = new System.Drawing.Size(13, 15);
            LblUnresolvedHashes.TabIndex = 3;
            LblUnresolvedHashes.Text = "0";
            // 
            // LblTextUnresolvedHashes
            // 
            LblTextUnresolvedHashes.AutoSize = true;
            LblTextUnresolvedHashes.Location = new System.Drawing.Point(8, 33);
            LblTextUnresolvedHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextUnresolvedHashes.Name = "LblTextUnresolvedHashes";
            LblTextUnresolvedHashes.Size = new System.Drawing.Size(108, 15);
            LblTextUnresolvedHashes.TabIndex = 2;
            LblTextUnresolvedHashes.Text = "Unresolved hashes:";
            ToolTipNFSRaider.SetToolTip(LblTextUnresolvedHashes, "Hashes without a known string that are in the unresolved keys files, some with a known start of the string");
            // 
            // LblTotalHashes
            // 
            LblTotalHashes.AutoSize = true;
            LblTotalHashes.Location = new System.Drawing.Point(128, 84);
            LblTotalHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTotalHashes.Name = "LblTotalHashes";
            LblTotalHashes.Size = new System.Drawing.Size(13, 15);
            LblTotalHashes.TabIndex = 9;
            LblTotalHashes.Text = "0";
            // 
            // LblUnknownHashes
            // 
            LblUnknownHashes.AutoSize = true;
            LblUnknownHashes.Location = new System.Drawing.Point(128, 67);
            LblUnknownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblUnknownHashes.Name = "LblUnknownHashes";
            LblUnknownHashes.Size = new System.Drawing.Size(13, 15);
            LblUnknownHashes.TabIndex = 7;
            LblUnknownHashes.Text = "0";
            // 
            // LblKnownHashes
            // 
            LblKnownHashes.AutoSize = true;
            LblKnownHashes.Location = new System.Drawing.Point(128, 16);
            LblKnownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblKnownHashes.Name = "LblKnownHashes";
            LblKnownHashes.Size = new System.Drawing.Size(13, 15);
            LblKnownHashes.TabIndex = 1;
            LblKnownHashes.Text = "0";
            // 
            // LblTextKnownHashes
            // 
            LblTextKnownHashes.AutoSize = true;
            LblTextKnownHashes.Location = new System.Drawing.Point(8, 16);
            LblTextKnownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextKnownHashes.Name = "LblTextKnownHashes";
            LblTextKnownHashes.Size = new System.Drawing.Size(86, 15);
            LblTextKnownHashes.TabIndex = 0;
            LblTextKnownHashes.Text = "Known hashes:";
            ToolTipNFSRaider.SetToolTip(LblTextKnownHashes, "Hashes with at least one known string");
            // 
            // LblTextUnknownHashes
            // 
            LblTextUnknownHashes.AutoSize = true;
            LblTextUnknownHashes.Location = new System.Drawing.Point(8, 67);
            LblTextUnknownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextUnknownHashes.Name = "LblTextUnknownHashes";
            LblTextUnknownHashes.Size = new System.Drawing.Size(100, 15);
            LblTextUnknownHashes.TabIndex = 6;
            LblTextUnknownHashes.Text = "Unknown hashes:";
            ToolTipNFSRaider.SetToolTip(LblTextUnknownHashes, "Hashes not found in the key files nor in the unresolved keys files");
            // 
            // LblTextTotalHashes
            // 
            LblTextTotalHashes.AutoSize = true;
            LblTextTotalHashes.Location = new System.Drawing.Point(8, 84);
            LblTextTotalHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextTotalHashes.Name = "LblTextTotalHashes";
            LblTextTotalHashes.Size = new System.Drawing.Size(88, 15);
            LblTextTotalHashes.TabIndex = 8;
            LblTextTotalHashes.Text = "Total of hashes:";
            ToolTipNFSRaider.SetToolTip(LblTextTotalHashes, "Number of different hashes in the list");
            // 
            // LblTextCollidingStrings
            // 
            LblTextCollidingStrings.AutoSize = true;
            LblTextCollidingStrings.Location = new System.Drawing.Point(8, 50);
            LblTextCollidingStrings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextCollidingStrings.Name = "LblTextCollidingStrings";
            LblTextCollidingStrings.Size = new System.Drawing.Size(96, 15);
            LblTextCollidingStrings.TabIndex = 4;
            LblTextCollidingStrings.Text = "Colliding strings:";
            ToolTipNFSRaider.SetToolTip(LblTextCollidingStrings, "Known strings of hashes that have two or more different known strings of the same type");
            // 
            // LblCollidingStrings
            // 
            LblCollidingStrings.AutoSize = true;
            LblCollidingStrings.Location = new System.Drawing.Point(128, 50);
            LblCollidingStrings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblCollidingStrings.Name = "LblCollidingStrings";
            LblCollidingStrings.Size = new System.Drawing.Size(13, 15);
            LblCollidingStrings.TabIndex = 5;
            LblCollidingStrings.Text = "0";
            // 
            // GrpBruteforceOptions
            // 
            GrpBruteforceOptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            GrpBruteforceOptions.Controls.Add(ChkMixSeparators);
            GrpBruteforceOptions.Controls.Add(NumProcessorsCount);
            GrpBruteforceOptions.Controls.Add(LblBruteforceOptionsProcessors);
            GrpBruteforceOptions.Controls.Add(NumMaxVariations);
            GrpBruteforceOptions.Controls.Add(NumMinVariations);
            GrpBruteforceOptions.Controls.Add(ChkBruteforceWithRepetition);
            GrpBruteforceOptions.Controls.Add(ChkTryToBruteforce);
            GrpBruteforceOptions.Controls.Add(LblWordsBetweenVariations);
            GrpBruteforceOptions.Controls.Add(LblBruteforceOptionsMax);
            GrpBruteforceOptions.Controls.Add(LblBruteforceOptionsMin);
            GrpBruteforceOptions.Controls.Add(TxtWordsBetweenVariations);
            GrpBruteforceOptions.Location = new System.Drawing.Point(229, 244);
            GrpBruteforceOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpBruteforceOptions.Name = "GrpBruteforceOptions";
            GrpBruteforceOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpBruteforceOptions.Size = new System.Drawing.Size(312, 130);
            GrpBruteforceOptions.TabIndex = 5;
            GrpBruteforceOptions.TabStop = false;
            GrpBruteforceOptions.Text = "Bruteforce options";
            // 
            // ChkMixSeparators
            // 
            ChkMixSeparators.AutoSize = true;
            ChkMixSeparators.Checked = true;
            ChkMixSeparators.CheckState = System.Windows.Forms.CheckState.Checked;
            ChkMixSeparators.Location = new System.Drawing.Point(201, 39);
            ChkMixSeparators.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkMixSeparators.Name = "ChkMixSeparators";
            ChkMixSeparators.Size = new System.Drawing.Size(103, 19);
            ChkMixSeparators.TabIndex = 2;
            ChkMixSeparators.Text = "Mix separators";
            ToolTipNFSRaider.SetToolTip(ChkMixSeparators, "Each junction between two variations picks its own word between them (e.g. with \"-,_\" and 3 variations: A-B-C, A-B_C, A_B-C and A_B_C)");
            ChkMixSeparators.UseVisualStyleBackColor = true;
            // 
            // NumProcessorsCount
            // 
            NumProcessorsCount.Location = new System.Drawing.Point(256, 70);
            NumProcessorsCount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            NumProcessorsCount.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            NumProcessorsCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumProcessorsCount.Name = "NumProcessorsCount";
            NumProcessorsCount.Size = new System.Drawing.Size(48, 23);
            NumProcessorsCount.TabIndex = 8;
            ToolTipNFSRaider.SetToolTip(NumProcessorsCount, "Number of threads used by the bruteforce");
            NumProcessorsCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            NumProcessorsCount.Leave += NumProcessorsCount_Leave;
            // 
            // LblBruteforceOptionsProcessors
            // 
            LblBruteforceOptionsProcessors.AutoSize = true;
            LblBruteforceOptionsProcessors.Location = new System.Drawing.Point(188, 74);
            LblBruteforceOptionsProcessors.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblBruteforceOptionsProcessors.Name = "LblBruteforceOptionsProcessors";
            LblBruteforceOptionsProcessors.Size = new System.Drawing.Size(63, 15);
            LblBruteforceOptionsProcessors.TabIndex = 7;
            LblBruteforceOptionsProcessors.Text = "Processors";
            // 
            // NumMaxVariations
            // 
            NumMaxVariations.Location = new System.Drawing.Point(132, 70);
            NumMaxVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            NumMaxVariations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumMaxVariations.Name = "NumMaxVariations";
            NumMaxVariations.Size = new System.Drawing.Size(48, 23);
            NumMaxVariations.TabIndex = 6;
            ToolTipNFSRaider.SetToolTip(NumMaxVariations, "Maximum number of variations in each generated string");
            NumMaxVariations.Value = new decimal(new int[] { 6, 0, 0, 0 });
            NumMaxVariations.Leave += NumMaxVariations_Leave;
            // 
            // NumMinVariations
            // 
            NumMinVariations.Location = new System.Drawing.Point(41, 70);
            NumMinVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            NumMinVariations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumMinVariations.Name = "NumMinVariations";
            NumMinVariations.Size = new System.Drawing.Size(48, 23);
            NumMinVariations.TabIndex = 4;
            ToolTipNFSRaider.SetToolTip(NumMinVariations, "Minimum number of variations in each generated string");
            NumMinVariations.Value = new decimal(new int[] { 1, 0, 0, 0 });
            NumMinVariations.Leave += NumMinVariations_Leave;
            // 
            // ChkBruteforceWithRepetition
            // 
            ChkBruteforceWithRepetition.AutoSize = true;
            ChkBruteforceWithRepetition.Location = new System.Drawing.Point(147, 103);
            ChkBruteforceWithRepetition.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkBruteforceWithRepetition.Name = "ChkBruteforceWithRepetition";
            ChkBruteforceWithRepetition.Size = new System.Drawing.Size(157, 19);
            ChkBruteforceWithRepetition.TabIndex = 10;
            ChkBruteforceWithRepetition.Text = "Variations with repetition";
            ToolTipNFSRaider.SetToolTip(ChkBruteforceWithRepetition, "Allow the same variation to be used more than once in a generated string");
            ChkBruteforceWithRepetition.UseVisualStyleBackColor = true;
            ChkBruteforceWithRepetition.CheckedChanged += ChkBruteforceWithRepetition_CheckedChanged;
            // 
            // ChkTryToBruteforce
            // 
            ChkTryToBruteforce.AutoSize = true;
            ChkTryToBruteforce.Location = new System.Drawing.Point(8, 103);
            ChkTryToBruteforce.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkTryToBruteforce.Name = "ChkTryToBruteforce";
            ChkTryToBruteforce.Size = new System.Drawing.Size(113, 19);
            ChkTryToBruteforce.TabIndex = 9;
            ChkTryToBruteforce.Text = "Try to bruteforce";
            ToolTipNFSRaider.SetToolTip(ChkTryToBruteforce, "Generate strings from the prefixes, variations and suffixes and compare their hashes with the loaded hashes");
            ChkTryToBruteforce.UseVisualStyleBackColor = true;
            ChkTryToBruteforce.CheckedChanged += ChkTryToBruteforce_CheckedChanged;
            // 
            // LblWordsBetweenVariations
            // 
            LblWordsBetweenVariations.AutoSize = true;
            LblWordsBetweenVariations.Location = new System.Drawing.Point(8, 18);
            LblWordsBetweenVariations.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblWordsBetweenVariations.Name = "LblWordsBetweenVariations";
            LblWordsBetweenVariations.Size = new System.Drawing.Size(143, 15);
            LblWordsBetweenVariations.TabIndex = 0;
            LblWordsBetweenVariations.Text = "Words between variations";
            ToolTipNFSRaider.SetToolTip(LblWordsBetweenVariations, resources.GetString("LblWordsBetweenVariations.ToolTip"));
            // 
            // LblBruteforceOptionsMax
            // 
            LblBruteforceOptionsMax.AutoSize = true;
            LblBruteforceOptionsMax.Location = new System.Drawing.Point(97, 74);
            LblBruteforceOptionsMax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblBruteforceOptionsMax.Name = "LblBruteforceOptionsMax";
            LblBruteforceOptionsMax.Size = new System.Drawing.Size(30, 15);
            LblBruteforceOptionsMax.TabIndex = 5;
            LblBruteforceOptionsMax.Text = "Max";
            // 
            // LblBruteforceOptionsMin
            // 
            LblBruteforceOptionsMin.AutoSize = true;
            LblBruteforceOptionsMin.Location = new System.Drawing.Point(8, 74);
            LblBruteforceOptionsMin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblBruteforceOptionsMin.Name = "LblBruteforceOptionsMin";
            LblBruteforceOptionsMin.Size = new System.Drawing.Size(28, 15);
            LblBruteforceOptionsMin.TabIndex = 3;
            LblBruteforceOptionsMin.Text = "Min";
            // 
            // TxtWordsBetweenVariations
            // 
            TxtWordsBetweenVariations.Location = new System.Drawing.Point(8, 37);
            TxtWordsBetweenVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtWordsBetweenVariations.MaxLength = 2147483646;
            TxtWordsBetweenVariations.Name = "TxtWordsBetweenVariations";
            TxtWordsBetweenVariations.Size = new System.Drawing.Size(185, 23);
            TxtWordsBetweenVariations.TabIndex = 1;
            // 
            // TxtSearch
            // 
            TxtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TxtSearch.Location = new System.Drawing.Point(14, 3);
            TxtSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtSearch.Name = "TxtSearch";
            TxtSearch.Size = new System.Drawing.Size(457, 23);
            TxtSearch.TabIndex = 0;
            ToolTipNFSRaider.SetToolTip(TxtSearch, "Text to search for in the hashes, strings and infos of the list");
            // 
            // BtnSearchPrevious
            // 
            BtnSearchPrevious.Location = new System.Drawing.Point(13, 32);
            BtnSearchPrevious.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnSearchPrevious.Name = "BtnSearchPrevious";
            BtnSearchPrevious.Size = new System.Drawing.Size(110, 27);
            BtnSearchPrevious.TabIndex = 1;
            BtnSearchPrevious.Text = "Previous";
            ToolTipNFSRaider.SetToolTip(BtnSearchPrevious, "Select the previous result whose hash, string or info contains the search text");
            BtnSearchPrevious.UseVisualStyleBackColor = true;
            BtnSearchPrevious.Click += BtnSearchPrevious_Click;
            // 
            // BtnSearchNext
            // 
            BtnSearchNext.Location = new System.Drawing.Point(129, 32);
            BtnSearchNext.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnSearchNext.Name = "BtnSearchNext";
            BtnSearchNext.Size = new System.Drawing.Size(111, 27);
            BtnSearchNext.TabIndex = 2;
            BtnSearchNext.Text = "Next";
            ToolTipNFSRaider.SetToolTip(BtnSearchNext, "Select the next result whose hash, string or info contains the search text");
            BtnSearchNext.UseVisualStyleBackColor = true;
            BtnSearchNext.Click += BtnSearchNext_Click;
            // 
            // LblStatus
            // 
            LblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            LblStatus.AutoSize = true;
            LblStatus.Location = new System.Drawing.Point(14, 698);
            LblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblStatus.Name = "LblStatus";
            LblStatus.Size = new System.Drawing.Size(0, 15);
            LblStatus.TabIndex = 1;
            // 
            // CboForceHashListCase
            // 
            CboForceHashListCase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboForceHashListCase.FormattingEnabled = true;
            CboForceHashListCase.Location = new System.Drawing.Point(8, 78);
            CboForceHashListCase.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboForceHashListCase.Name = "CboForceHashListCase";
            CboForceHashListCase.Size = new System.Drawing.Size(149, 23);
            CboForceHashListCase.TabIndex = 2;
            ToolTipNFSRaider.SetToolTip(CboForceHashListCase, "Case applied to the strings of the key files. All tries them as they are, in lowercase and in uppercase");
            CboForceHashListCase.SelectedIndexChanged += CboForceHashListCase_SelectedIndexChanged;
            // 
            // LblTimeElapsed
            // 
            LblTimeElapsed.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            LblTimeElapsed.Location = new System.Drawing.Point(785, 698);
            LblTimeElapsed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTimeElapsed.Name = "LblTimeElapsed";
            LblTimeElapsed.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            LblTimeElapsed.Size = new System.Drawing.Size(233, 15);
            LblTimeElapsed.TabIndex = 2;
            LblTimeElapsed.Text = "Time elapsed: HHHH:mm:ss.fff";
            // 
            // ToolTipNFSRaider
            // 
            ToolTipNFSRaider.AutoPopDelay = 15000;
            ToolTipNFSRaider.InitialDelay = 500;
            ToolTipNFSRaider.ReshowDelay = 100;
            ToolTipNFSRaider.ToolTipTitle = "Info";
            // 
            // ChkUseUserKeys
            // 
            ChkUseUserKeys.AutoSize = true;
            ChkUseUserKeys.Checked = true;
            ChkUseUserKeys.CheckState = System.Windows.Forms.CheckState.Checked;
            ChkUseUserKeys.Location = new System.Drawing.Point(164, 51);
            ChkUseUserKeys.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkUseUserKeys.Name = "ChkUseUserKeys";
            ChkUseUserKeys.Size = new System.Drawing.Size(119, 19);
            ChkUseUserKeys.TabIndex = 4;
            ChkUseUserKeys.Text = "Use UserKeys files";
            ToolTipNFSRaider.SetToolTip(ChkUseUserKeys, "Use all the files under \"Keys\\UserKeys\" folder");
            ChkUseUserKeys.UseVisualStyleBackColor = true;
            ChkUseUserKeys.CheckedChanged += ChkUseUserKeys_CheckedChanged;
            // 
            // ChkUseMergedKeys
            // 
            ChkUseMergedKeys.AutoSize = true;
            ChkUseMergedKeys.Location = new System.Drawing.Point(164, 80);
            ChkUseMergedKeys.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkUseMergedKeys.Name = "ChkUseMergedKeys";
            ChkUseMergedKeys.Size = new System.Drawing.Size(140, 19);
            ChkUseMergedKeys.TabIndex = 5;
            ChkUseMergedKeys.Text = "Use merged Keys files";
            ToolTipNFSRaider.SetToolTip(ChkUseMergedKeys, "Use the merged keys file in \"Keys\\Keys.txt\" for faster results");
            ChkUseMergedKeys.UseVisualStyleBackColor = true;
            ChkUseMergedKeys.CheckedChanged += ChkUseMergedKeys_CheckedChanged;
            // 
            // ChkKeepKeyFilesLoaded
            // 
            ChkKeepKeyFilesLoaded.AutoSize = true;
            ChkKeepKeyFilesLoaded.Location = new System.Drawing.Point(8, 22);
            ChkKeepKeyFilesLoaded.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkKeepKeyFilesLoaded.Name = "ChkKeepKeyFilesLoaded";
            ChkKeepKeyFilesLoaded.Size = new System.Drawing.Size(136, 19);
            ChkKeepKeyFilesLoaded.TabIndex = 0;
            ChkKeepKeyFilesLoaded.Text = "Keep key files loaded";
            ToolTipNFSRaider.SetToolTip(ChkKeepKeyFilesLoaded, "Keep the loaded key files in memory between runs, so they are not read again every time");
            ChkKeepKeyFilesLoaded.UseVisualStyleBackColor = true;
            ChkKeepKeyFilesLoaded.CheckedChanged += ChkKeepKeyFilesLoaded_CheckedChanged;
            // 
            // BtnReloadKeyFiles
            // 
            BtnReloadKeyFiles.Location = new System.Drawing.Point(8, 48);
            BtnReloadKeyFiles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnReloadKeyFiles.Name = "BtnReloadKeyFiles";
            BtnReloadKeyFiles.Size = new System.Drawing.Size(149, 23);
            BtnReloadKeyFiles.TabIndex = 1;
            BtnReloadKeyFiles.Text = "Reload key files";
            ToolTipNFSRaider.SetToolTip(BtnReloadKeyFiles, "Discard the key files kept in memory. They are read again on the next run");
            BtnReloadKeyFiles.UseVisualStyleBackColor = true;
            BtnReloadKeyFiles.Click += BtnReloadKeyFiles_Click;
            // 
            // CboRaiderMode
            // 
            CboRaiderMode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            CboRaiderMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboRaiderMode.FormattingEnabled = true;
            CboRaiderMode.Location = new System.Drawing.Point(2, 277);
            CboRaiderMode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboRaiderMode.Name = "CboRaiderMode";
            CboRaiderMode.Size = new System.Drawing.Size(220, 23);
            CboRaiderMode.TabIndex = 3;
            ToolTipNFSRaider.SetToolTip(CboRaiderMode, "Unhasher finds the strings of the loaded hashes. Hasher calculates the hashes of the loaded strings");
            CboRaiderMode.SelectedIndexChanged += CboRaiderMode_SelectedIndexChanged;
            // 
            // BtnSearchAll
            // 
            BtnSearchAll.Location = new System.Drawing.Point(246, 32);
            BtnSearchAll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnSearchAll.Name = "BtnSearchAll";
            BtnSearchAll.Size = new System.Drawing.Size(110, 27);
            BtnSearchAll.TabIndex = 3;
            BtnSearchAll.Text = "All";
            ToolTipNFSRaider.SetToolTip(BtnSearchAll, "Select all the results whose hash, string or info contains the search text");
            BtnSearchAll.UseVisualStyleBackColor = true;
            BtnSearchAll.Click += BtnSearchAll_Click;
            // 
            // ChkCaseSensitive
            // 
            ChkCaseSensitive.AutoSize = true;
            ChkCaseSensitive.Location = new System.Drawing.Point(364, 37);
            ChkCaseSensitive.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkCaseSensitive.Name = "ChkCaseSensitive";
            ChkCaseSensitive.Size = new System.Drawing.Size(99, 19);
            ChkCaseSensitive.TabIndex = 4;
            ChkCaseSensitive.Text = "Case sensitive";
            ToolTipNFSRaider.SetToolTip(ChkCaseSensitive, "Match the search text with the exact letter case");
            ChkCaseSensitive.UseVisualStyleBackColor = true;
            ChkCaseSensitive.CheckedChanged += ChkCaseSensitive_CheckedChanged;
            // 
            // MenuStripNFSRaider
            // 
            MenuStripNFSRaider.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { MenuFileToolStripMenuItem, MenuOptionsToolStripMenuItem });
            MenuStripNFSRaider.Location = new System.Drawing.Point(0, 0);
            MenuStripNFSRaider.Name = "MenuStripNFSRaider";
            MenuStripNFSRaider.Size = new System.Drawing.Size(1032, 24);
            MenuStripNFSRaider.TabIndex = 3;
            MenuStripNFSRaider.Text = "MenuStripNFSRaider";
            // 
            // MenuFileToolStripMenuItem
            // 
            MenuFileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MenuImportConfigurationToolStripMenuItem, MenuExportConfigurationToolStripMenuItem, FileToolStripSeparator1, MenuLoadResultsToolStripMenuItem, MenuLoadUnresolvedHashesToolStripMenuItem, FileToolStripSeparator2, CreateMergedKeysFileToolStripMenuItem });
            MenuFileToolStripMenuItem.Name = "MenuFileToolStripMenuItem";
            MenuFileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            MenuFileToolStripMenuItem.Text = "File";
            // 
            // MenuImportConfigurationToolStripMenuItem
            // 
            MenuImportConfigurationToolStripMenuItem.Name = "MenuImportConfigurationToolStripMenuItem";
            MenuImportConfigurationToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuImportConfigurationToolStripMenuItem.Text = "Import configuration...";
            MenuImportConfigurationToolStripMenuItem.ToolTipText = "Load the configuration from a JSON file";
            MenuImportConfigurationToolStripMenuItem.Click += MenuImportConfigurationToolStripMenuItem_Click;
            // 
            // MenuExportConfigurationToolStripMenuItem
            // 
            MenuExportConfigurationToolStripMenuItem.Name = "MenuExportConfigurationToolStripMenuItem";
            MenuExportConfigurationToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuExportConfigurationToolStripMenuItem.Text = "Export configuration...";
            MenuExportConfigurationToolStripMenuItem.ToolTipText = "Save the current configuration to a JSON file";
            MenuExportConfigurationToolStripMenuItem.Click += MenuExportConfigurationToolStripMenuItem_Click;
            // 
            // FileToolStripSeparator1
            // 
            FileToolStripSeparator1.Name = "FileToolStripSeparator1";
            FileToolStripSeparator1.Size = new System.Drawing.Size(197, 6);
            // 
            // MenuLoadResultsToolStripMenuItem
            // 
            MenuLoadResultsToolStripMenuItem.Name = "MenuLoadResultsToolStripMenuItem";
            MenuLoadResultsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuLoadResultsToolStripMenuItem.Text = "Load results...";
            MenuLoadResultsToolStripMenuItem.ToolTipText = "Load results saved from the list and add them to it";
            MenuLoadResultsToolStripMenuItem.Click += MenuLoadResultsToolStripMenuItem_Click;
            // 
            // MenuLoadUnresolvedHashesToolStripMenuItem
            // 
            MenuLoadUnresolvedHashesToolStripMenuItem.Name = "MenuLoadUnresolvedHashesToolStripMenuItem";
            MenuLoadUnresolvedHashesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuLoadUnresolvedHashesToolStripMenuItem.Text = "Load unresolved hashes";
            MenuLoadUnresolvedHashesToolStripMenuItem.ToolTipText = "Load the hashes from the unresolved keys files into the text box";
            MenuLoadUnresolvedHashesToolStripMenuItem.Click += MenuLoadUnresolvedHashesToolStripMenuItem_Click;
            // 
            // FileToolStripSeparator2
            // 
            FileToolStripSeparator2.Name = "FileToolStripSeparator2";
            FileToolStripSeparator2.Size = new System.Drawing.Size(197, 6);
            // 
            // CreateMergedKeysFileToolStripMenuItem
            // 
            CreateMergedKeysFileToolStripMenuItem.Name = "CreateMergedKeysFileToolStripMenuItem";
            CreateMergedKeysFileToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            CreateMergedKeysFileToolStripMenuItem.Text = "Create merged keys file";
            CreateMergedKeysFileToolStripMenuItem.ToolTipText = "Create a merged Keys.txt file under the \"Keys\" folder";
            CreateMergedKeysFileToolStripMenuItem.Click += CreateMergedKeysFileToolStripMenuItem_Click;
            // 
            // MenuOptionsToolStripMenuItem
            // 
            MenuOptionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { MenuUseSimdToolStripMenuItem });
            MenuOptionsToolStripMenuItem.Name = "MenuOptionsToolStripMenuItem";
            MenuOptionsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            MenuOptionsToolStripMenuItem.Text = "Options";
            // 
            // MenuUseSimdToolStripMenuItem
            // 
            MenuUseSimdToolStripMenuItem.Checked = true;
            MenuUseSimdToolStripMenuItem.CheckOnClick = true;
            MenuUseSimdToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            MenuUseSimdToolStripMenuItem.Name = "MenuUseSimdToolStripMenuItem";
            MenuUseSimdToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            MenuUseSimdToolStripMenuItem.Text = "Use SIMD";
            MenuUseSimdToolStripMenuItem.ToolTipText = "Bruteforce VLT and VLT64 hashes in parallel lanes using AVX2 instructions (disabled if the CPU doesn't support AVX2)";
            // 
            // GrpKeyFilesOptions
            // 
            GrpKeyFilesOptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            GrpKeyFilesOptions.Controls.Add(BtnReloadKeyFiles);
            GrpKeyFilesOptions.Controls.Add(ChkKeepKeyFilesLoaded);
            GrpKeyFilesOptions.Controls.Add(CboForceHashListCase);
            GrpKeyFilesOptions.Controls.Add(ChkUseMergedKeys);
            GrpKeyFilesOptions.Controls.Add(ChkUseMainKeys);
            GrpKeyFilesOptions.Controls.Add(ChkUseUserKeys);
            GrpKeyFilesOptions.Location = new System.Drawing.Point(229, 381);
            GrpKeyFilesOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpKeyFilesOptions.Name = "GrpKeyFilesOptions";
            GrpKeyFilesOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpKeyFilesOptions.Size = new System.Drawing.Size(312, 109);
            GrpKeyFilesOptions.TabIndex = 6;
            GrpKeyFilesOptions.TabStop = false;
            GrpKeyFilesOptions.Text = "Key files options";
            // 
            // SplitMain
            // 
            SplitMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SplitMain.Location = new System.Drawing.Point(0, 24);
            SplitMain.Name = "SplitMain";
            // 
            // SplitMain.Panel1
            // 
            SplitMain.Panel1.Controls.Add(LstUnhashed);
            SplitMain.Panel1.Controls.Add(ChkCaseSensitive);
            SplitMain.Panel1.Controls.Add(BtnSearchAll);
            SplitMain.Panel1.Controls.Add(BtnSearchNext);
            SplitMain.Panel1.Controls.Add(BtnSearchPrevious);
            SplitMain.Panel1.Controls.Add(TxtSearch);
            // 
            // SplitMain.Panel2
            // 
            SplitMain.Panel2.Controls.Add(GrpStatistics);
            SplitMain.Panel2.Controls.Add(GrpHashingOptions);
            SplitMain.Panel2.Controls.Add(GrpKeyFilesOptions);
            SplitMain.Panel2.Controls.Add(GrpBruteforceOptions);
            SplitMain.Panel2.Controls.Add(GrpLoadOptions);
            SplitMain.Panel2.Controls.Add(CboRaiderMode);
            SplitMain.Panel2.Controls.Add(BtnClear);
            SplitMain.Panel2.Controls.Add(BtnStartStop);
            SplitMain.Panel2.Controls.Add(TblLists);
            SplitMain.Size = new System.Drawing.Size(1032, 667);
            SplitMain.SplitterDistance = 473;
            SplitMain.TabIndex = 0;
            SplitMain.MouseDoubleClick += SplitMain_MouseDoubleClick;
            // 
            // TblLists
            // 
            TblLists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TblLists.ColumnCount = 3;
            TblLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            TblLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            TblLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            TblLists.Controls.Add(LblPrefixes, 0, 0);
            TblLists.Controls.Add(TxtPrefixes, 0, 1);
            TblLists.Controls.Add(LblVariations, 1, 0);
            TblLists.Controls.Add(TxtVariations, 1, 1);
            TblLists.Controls.Add(LblSuffixes, 2, 0);
            TblLists.Controls.Add(TxtSuffixes, 2, 1);
            TblLists.Location = new System.Drawing.Point(2, 11);
            TblLists.Name = "TblLists";
            TblLists.RowCount = 2;
            TblLists.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            TblLists.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TblLists.Size = new System.Drawing.Size(539, 226);
            TblLists.TabIndex = 0;
            // 
            // NFSRaiderForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1032, 720);
            Controls.Add(SplitMain);
            Controls.Add(LblTimeElapsed);
            Controls.Add(LblStatus);
            Controls.Add(MenuStripNFSRaider);
            MainMenuStrip = MenuStripNFSRaider;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "NFSRaiderForm";
            Text = "NFS-Raider";
            Load += NFSRaiderForm_Load;
            GrpLoadOptions.ResumeLayout(false);
            TabLoadOptions.ResumeLayout(false);
            TabPageFromText.ResumeLayout(false);
            TabPageFromText.PerformLayout();
            TabPageFromFile.ResumeLayout(false);
            TabPageFromFile.PerformLayout();
            GrpHashingOptions.ResumeLayout(false);
            GrpStatistics.ResumeLayout(false);
            GrpStatistics.PerformLayout();
            GrpBruteforceOptions.ResumeLayout(false);
            GrpBruteforceOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumProcessorsCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumMaxVariations).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumMinVariations).EndInit();
            MenuStripNFSRaider.ResumeLayout(false);
            MenuStripNFSRaider.PerformLayout();
            GrpKeyFilesOptions.ResumeLayout(false);
            GrpKeyFilesOptions.PerformLayout();
            SplitMain.Panel1.ResumeLayout(false);
            SplitMain.Panel1.PerformLayout();
            SplitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)SplitMain).EndInit();
            SplitMain.ResumeLayout(false);
            TblLists.ResumeLayout(false);
            TblLists.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListView LstUnhashed;
        private System.Windows.Forms.Button BtnLoadFile;
        private System.Windows.Forms.TextBox TxtLoadFromText;
        private System.Windows.Forms.GroupBox GrpLoadOptions;
        private System.Windows.Forms.Label LblEndOffset;
        private System.Windows.Forms.Label LblStartOffset;
        private System.Windows.Forms.GroupBox GrpHashingOptions;
        private System.Windows.Forms.TextBox TxtPrefixes;
        private System.Windows.Forms.TextBox TxtVariations;
        private System.Windows.Forms.TextBox TxtSuffixes;
        private System.Windows.Forms.Label LblPrefixes;
        private System.Windows.Forms.Label LblSuffixes;
        private System.Windows.Forms.Label LblVariations;
        private System.Windows.Forms.TextBox TxtFileStartOffset;
        private System.Windows.Forms.TextBox TxtFileEndOffset;
        private System.Windows.Forms.Button BtnStartStop;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.CheckBox ChkUseMainKeys;
        private System.Windows.Forms.GroupBox GrpStatistics;
        private System.Windows.Forms.Label LblTotalHashes;
        private System.Windows.Forms.Label LblUnknownHashes;
        private System.Windows.Forms.Label LblKnownHashes;
        private System.Windows.Forms.Label LblTextKnownHashes;
        private System.Windows.Forms.Label LblTextUnknownHashes;
        private System.Windows.Forms.Label LblTextTotalHashes;
        private System.Windows.Forms.Label LblTextCollidingStrings;
        private System.Windows.Forms.Label LblCollidingStrings;
        private System.Windows.Forms.GroupBox GrpBruteforceOptions;
        private System.Windows.Forms.Label LblWordsBetweenVariations;
        private System.Windows.Forms.Label LblBruteforceOptionsMax;
        private System.Windows.Forms.Label LblBruteforceOptionsMin;
        private System.Windows.Forms.TextBox TxtWordsBetweenVariations;
        private System.Windows.Forms.TextBox TxtSearch;
        private System.Windows.Forms.Button BtnSearchPrevious;
        private System.Windows.Forms.Button BtnSearchNext;
        private System.Windows.Forms.Label LblStatus;
        private System.Windows.Forms.CheckBox ChkTryToBruteforce;
        private System.Windows.Forms.CheckBox ChkBruteforceWithRepetition;
        private System.Windows.Forms.ComboBox CboForceHashListCase;
        private System.Windows.Forms.NumericUpDown NumMinVariations;
        private System.Windows.Forms.NumericUpDown NumMaxVariations;
        private System.Windows.Forms.Label LblTimeElapsed;
        private System.Windows.Forms.ComboBox CboHashTypes;
        private System.Windows.Forms.ComboBox CboEndianness;
        private System.Windows.Forms.NumericUpDown NumProcessorsCount;
        private System.Windows.Forms.Label LblBruteforceOptionsProcessors;
        private System.Windows.Forms.ToolTip ToolTipNFSRaider;
        private System.Windows.Forms.Button BtnSearchAll;
        private System.Windows.Forms.TabControl TabLoadOptions;
        private System.Windows.Forms.TabPage TabPageFromFile;
        private System.Windows.Forms.TabPage TabPageFromText;
        private System.Windows.Forms.Label LblFileLoaded;
        private System.Windows.Forms.ListView LstFileLayout;
        private System.Windows.Forms.ColumnHeader ColFileLayoutNumber;
        private System.Windows.Forms.ColumnHeader ColFileLayoutType;
        private System.Windows.Forms.ColumnHeader ColFileLayoutSize;
        private System.Windows.Forms.ComboBox CboFileLayoutType;
        private System.Windows.Forms.TextBox TxtFileLayoutSize;
        private System.Windows.Forms.Button BtnAddFileLayoutField;
        private System.Windows.Forms.CheckBox ChkFileRemoveDuplicates;
        private System.Windows.Forms.ComboBox CboRaiderMode;
        private System.Windows.Forms.CheckBox ChkCaseSensitive;
        private System.Windows.Forms.ComboBox CboNumericBase;
        private System.Windows.Forms.CheckBox ChkUseUserKeys;
        private System.Windows.Forms.MenuStrip MenuStripNFSRaider;
        private System.Windows.Forms.ToolStripMenuItem MenuFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuExportConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuImportConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CreateMergedKeysFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuLoadResultsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator FileToolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator FileToolStripSeparator2;
        private System.Windows.Forms.CheckBox ChkUseMergedKeys;
        private System.Windows.Forms.ToolStripMenuItem MenuLoadUnresolvedHashesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuOptionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuUseSimdToolStripMenuItem;
        private System.Windows.Forms.Label LblTextUnresolvedHashes;
        private System.Windows.Forms.Label LblUnresolvedHashes;
        private System.Windows.Forms.GroupBox GrpKeyFilesOptions;
        private System.Windows.Forms.Button BtnReloadKeyFiles;
        private System.Windows.Forms.CheckBox ChkKeepKeyFilesLoaded;
        private System.Windows.Forms.CheckBox ChkMixSeparators;
        private System.Windows.Forms.SplitContainer SplitMain;
        private System.Windows.Forms.TableLayoutPanel TblLists;
    }
}

