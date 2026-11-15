namespace NFSRaider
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
            TabPageFromFile = new System.Windows.Forms.TabPage();
            TxtFileReadHashes = new System.Windows.Forms.TextBox();
            LblReadHashes = new System.Windows.Forms.Label();
            LblStartOffset = new System.Windows.Forms.Label();
            TxtFileSkipHashes = new System.Windows.Forms.TextBox();
            LblEndOffset = new System.Windows.Forms.Label();
            LblSkipHashes = new System.Windows.Forms.Label();
            TxtFileStartOffset = new System.Windows.Forms.TextBox();
            TxtFileEndOffset = new System.Windows.Forms.TextBox();
            TabPageFromText = new System.Windows.Forms.TabPage();
            CboNumericBase = new System.Windows.Forms.ComboBox();
            GrpHashingOptions = new System.Windows.Forms.GroupBox();
            CboHashTypes = new System.Windows.Forms.ComboBox();
            CboEndianness = new System.Windows.Forms.ComboBox();
            TxtPrefixes = new System.Windows.Forms.TextBox();
            TxtVariations = new System.Windows.Forms.TextBox();
            TxtSuffixes = new System.Windows.Forms.TextBox();
            LblPrefixes = new System.Windows.Forms.Label();
            LblSuffixes = new System.Windows.Forms.Label();
            LblVariations = new System.Windows.Forms.Label();
            LblExportOptionsExportFormat = new System.Windows.Forms.Label();
            TxtExportFormat = new System.Windows.Forms.TextBox();
            GrpListOptions = new System.Windows.Forms.GroupBox();
            ChkSeparateUnmatching = new System.Windows.Forms.CheckBox();
            CboNumericBaseLst = new System.Windows.Forms.ComboBox();
            BtnResetFormat = new System.Windows.Forms.Button();
            ChkExportSelectedOnly = new System.Windows.Forms.CheckBox();
            ChkReverseHashes = new System.Windows.Forms.CheckBox();
            ChkIgnoreRepeatedStrings = new System.Windows.Forms.CheckBox();
            BtnUpdateList = new System.Windows.Forms.Button();
            BtnExportHashes = new System.Windows.Forms.Button();
            ChkGroupByHashes = new System.Windows.Forms.CheckBox();
            BtnStartStop = new System.Windows.Forms.Button();
            BtnClear = new System.Windows.Forms.Button();
            ChkUseMainKeys = new System.Windows.Forms.CheckBox();
            GrpStats = new System.Windows.Forms.GroupBox();
            LblUnresolvedHashes = new System.Windows.Forms.Label();
            LblTextUnresolvedHashes = new System.Windows.Forms.Label();
            LblTotalHashes = new System.Windows.Forms.Label();
            LblUnknownHashes = new System.Windows.Forms.Label();
            LblKnownHashes = new System.Windows.Forms.Label();
            LblTextKnownHashes = new System.Windows.Forms.Label();
            LblTextUnknownHashes = new System.Windows.Forms.Label();
            LblTextTotalHashes = new System.Windows.Forms.Label();
            GrpBruteforceOptions = new System.Windows.Forms.GroupBox();
            NumericProcessorsCount = new System.Windows.Forms.NumericUpDown();
            LblBruteforceOptionsProcessors = new System.Windows.Forms.Label();
            NumericMaxVariations = new System.Windows.Forms.NumericUpDown();
            NumericMinVariations = new System.Windows.Forms.NumericUpDown();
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
            BtnSearchAll = new System.Windows.Forms.Button();
            CboRaiderMode = new System.Windows.Forms.ComboBox();
            ChkCaseSensitive = new System.Windows.Forms.CheckBox();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            CreateMergedKeysFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            FileToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            MenuImportConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuExportConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            MenuLoadUnresolvedHashesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            GrpKeyFilesOptions = new System.Windows.Forms.GroupBox();
            ChkIgnoreUnmatching = new System.Windows.Forms.CheckBox();
            GrpLoadOptions.SuspendLayout();
            TabLoadOptions.SuspendLayout();
            TabPageFromFile.SuspendLayout();
            TabPageFromText.SuspendLayout();
            GrpHashingOptions.SuspendLayout();
            GrpListOptions.SuspendLayout();
            GrpStats.SuspendLayout();
            GrpBruteforceOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumericProcessorsCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumericMaxVariations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumericMinVariations).BeginInit();
            menuStrip1.SuspendLayout();
            GrpKeyFilesOptions.SuspendLayout();
            SuspendLayout();
            // 
            // LstUnhashed
            // 
            LstUnhashed.FullRowSelect = true;
            LstUnhashed.HideSelection = false;
            LstUnhashed.Location = new System.Drawing.Point(14, 89);
            LstUnhashed.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            LstUnhashed.Name = "LstUnhashed";
            LstUnhashed.Size = new System.Drawing.Size(343, 379);
            LstUnhashed.TabIndex = 5;
            LstUnhashed.UseCompatibleStateImageBehavior = false;
            LstUnhashed.View = System.Windows.Forms.View.Details;
            LstUnhashed.VirtualMode = true;
            LstUnhashed.ColumnClick += LstUnhashed_ColumnClick;
            LstUnhashed.RetrieveVirtualItem += LstUnhashed_RetrieveVirtualItem;
            LstUnhashed.KeyDown += LstUnhashed_KeyDown;
            LstUnhashed.MouseClick += LstUnhashed_MouseClick;
            // 
            // BtnLoadFile
            // 
            BtnLoadFile.Location = new System.Drawing.Point(7, 7);
            BtnLoadFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnLoadFile.Name = "BtnLoadFile";
            BtnLoadFile.Size = new System.Drawing.Size(144, 27);
            BtnLoadFile.TabIndex = 0;
            BtnLoadFile.Text = "Load file";
            BtnLoadFile.UseVisualStyleBackColor = true;
            BtnLoadFile.Click += BtnLoadFile_Click;
            // 
            // TxtLoadFromText
            // 
            TxtLoadFromText.Location = new System.Drawing.Point(7, 35);
            TxtLoadFromText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtLoadFromText.MaxLength = 2147483646;
            TxtLoadFromText.Multiline = true;
            TxtLoadFromText.Name = "TxtLoadFromText";
            TxtLoadFromText.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            TxtLoadFromText.Size = new System.Drawing.Size(298, 304);
            TxtLoadFromText.TabIndex = 1;
            // 
            // GrpLoadOptions
            // 
            GrpLoadOptions.Controls.Add(TabLoadOptions);
            GrpLoadOptions.Location = new System.Drawing.Point(364, 268);
            GrpLoadOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpLoadOptions.Name = "GrpLoadOptions";
            GrpLoadOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpLoadOptions.Size = new System.Drawing.Size(334, 402);
            GrpLoadOptions.TabIndex = 16;
            GrpLoadOptions.TabStop = false;
            GrpLoadOptions.Text = "Load options";
            // 
            // TabLoadOptions
            // 
            TabLoadOptions.Controls.Add(TabPageFromFile);
            TabLoadOptions.Controls.Add(TabPageFromText);
            TabLoadOptions.Location = new System.Drawing.Point(7, 22);
            TabLoadOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabLoadOptions.Name = "TabLoadOptions";
            TabLoadOptions.SelectedIndex = 0;
            TabLoadOptions.Size = new System.Drawing.Size(320, 373);
            TabLoadOptions.TabIndex = 0;
            TabLoadOptions.SelectedIndexChanged += TabLoadOptions_SelectedIndexChanged;
            // 
            // TabPageFromFile
            // 
            TabPageFromFile.Controls.Add(TxtFileReadHashes);
            TabPageFromFile.Controls.Add(BtnLoadFile);
            TabPageFromFile.Controls.Add(LblReadHashes);
            TabPageFromFile.Controls.Add(LblStartOffset);
            TabPageFromFile.Controls.Add(TxtFileSkipHashes);
            TabPageFromFile.Controls.Add(LblEndOffset);
            TabPageFromFile.Controls.Add(LblSkipHashes);
            TabPageFromFile.Controls.Add(TxtFileStartOffset);
            TabPageFromFile.Controls.Add(TxtFileEndOffset);
            TabPageFromFile.Location = new System.Drawing.Point(4, 24);
            TabPageFromFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromFile.Name = "TabPageFromFile";
            TabPageFromFile.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromFile.Size = new System.Drawing.Size(312, 345);
            TabPageFromFile.TabIndex = 0;
            TabPageFromFile.Text = "File";
            TabPageFromFile.UseVisualStyleBackColor = true;
            // 
            // TxtFileReadHashes
            // 
            TxtFileReadHashes.Location = new System.Drawing.Point(7, 148);
            TxtFileReadHashes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileReadHashes.Name = "TxtFileReadHashes";
            TxtFileReadHashes.Size = new System.Drawing.Size(144, 23);
            TxtFileReadHashes.TabIndex = 6;
            TxtFileReadHashes.Text = "0";
            ToolTipNFSRaider.SetToolTip(TxtFileReadHashes, "Number of hashes read before skipping");
            TxtFileReadHashes.Leave += TxtFileReadHashes_Leave;
            // 
            // LblReadHashes
            // 
            LblReadHashes.AutoSize = true;
            LblReadHashes.Location = new System.Drawing.Point(7, 128);
            LblReadHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblReadHashes.Name = "LblReadHashes";
            LblReadHashes.Size = new System.Drawing.Size(72, 15);
            LblReadHashes.TabIndex = 5;
            LblReadHashes.Text = "Read hashes";
            // 
            // LblStartOffset
            // 
            LblStartOffset.AutoSize = true;
            LblStartOffset.Location = new System.Drawing.Point(7, 38);
            LblStartOffset.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblStartOffset.Name = "LblStartOffset";
            LblStartOffset.Size = new System.Drawing.Size(64, 15);
            LblStartOffset.TabIndex = 1;
            LblStartOffset.Text = "Start offset";
            // 
            // TxtFileSkipHashes
            // 
            TxtFileSkipHashes.Location = new System.Drawing.Point(7, 193);
            TxtFileSkipHashes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileSkipHashes.Name = "TxtFileSkipHashes";
            TxtFileSkipHashes.Size = new System.Drawing.Size(144, 23);
            TxtFileSkipHashes.TabIndex = 8;
            TxtFileSkipHashes.Text = "0";
            ToolTipNFSRaider.SetToolTip(TxtFileSkipHashes, "Number of hashes skipped after each read block");
            TxtFileSkipHashes.Leave += TxtFileSkipHashes_Leave;
            // 
            // LblEndOffset
            // 
            LblEndOffset.AutoSize = true;
            LblEndOffset.Location = new System.Drawing.Point(7, 83);
            LblEndOffset.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblEndOffset.Name = "LblEndOffset";
            LblEndOffset.Size = new System.Drawing.Size(60, 15);
            LblEndOffset.TabIndex = 3;
            LblEndOffset.Text = "End offset";
            // 
            // LblSkipHashes
            // 
            LblSkipHashes.AutoSize = true;
            LblSkipHashes.Location = new System.Drawing.Point(7, 173);
            LblSkipHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblSkipHashes.Name = "LblSkipHashes";
            LblSkipHashes.Size = new System.Drawing.Size(68, 15);
            LblSkipHashes.TabIndex = 7;
            LblSkipHashes.Text = "Skip hashes";
            // 
            // TxtFileStartOffset
            // 
            TxtFileStartOffset.Location = new System.Drawing.Point(7, 58);
            TxtFileStartOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileStartOffset.Name = "TxtFileStartOffset";
            TxtFileStartOffset.Size = new System.Drawing.Size(144, 23);
            TxtFileStartOffset.TabIndex = 2;
            TxtFileStartOffset.Text = "0";
            ToolTipNFSRaider.SetToolTip(TxtFileStartOffset, "Decimal number or hexadecimal number starting with 0x");
            TxtFileStartOffset.Leave += TxtFileStartOffset_Leave;
            // 
            // TxtFileEndOffset
            // 
            TxtFileEndOffset.Location = new System.Drawing.Point(7, 103);
            TxtFileEndOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtFileEndOffset.Name = "TxtFileEndOffset";
            TxtFileEndOffset.Size = new System.Drawing.Size(144, 23);
            TxtFileEndOffset.TabIndex = 4;
            TxtFileEndOffset.Text = "0";
            ToolTipNFSRaider.SetToolTip(TxtFileEndOffset, "Decimal number or hexadecimal number starting with 0x.\r\n0 reads until the end of the file");
            TxtFileEndOffset.Leave += TxtFileEndOffset_Leave;
            // 
            // TabPageFromText
            // 
            TabPageFromText.Controls.Add(CboNumericBase);
            TabPageFromText.Controls.Add(TxtLoadFromText);
            TabPageFromText.Location = new System.Drawing.Point(4, 24);
            TabPageFromText.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromText.Name = "TabPageFromText";
            TabPageFromText.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TabPageFromText.Size = new System.Drawing.Size(312, 345);
            TabPageFromText.TabIndex = 1;
            TabPageFromText.Text = "Text";
            TabPageFromText.UseVisualStyleBackColor = true;
            // 
            // CboNumericBase
            // 
            CboNumericBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboNumericBase.FormattingEnabled = true;
            CboNumericBase.Location = new System.Drawing.Point(7, 6);
            CboNumericBase.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboNumericBase.Name = "CboNumericBase";
            CboNumericBase.Size = new System.Drawing.Size(298, 23);
            CboNumericBase.TabIndex = 0;
            CboNumericBase.SelectedIndexChanged += CboNumericBase_SelectedIndexChanged;
            // 
            // GrpHashingOptions
            // 
            GrpHashingOptions.Controls.Add(CboHashTypes);
            GrpHashingOptions.Controls.Add(CboEndianness);
            GrpHashingOptions.Location = new System.Drawing.Point(705, 521);
            GrpHashingOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpHashingOptions.Name = "GrpHashingOptions";
            GrpHashingOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpHashingOptions.Size = new System.Drawing.Size(312, 53);
            GrpHashingOptions.TabIndex = 19;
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
            ToolTipNFSRaider.SetToolTip(CboHashTypes, "Hash algorithm used to hash and compare the strings");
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
            ToolTipNFSRaider.SetToolTip(CboEndianness, "Byte order of the loaded hashes: big-endian, little-endian or both");
            CboEndianness.SelectedIndexChanged += CboEndianness_SelectedIndexChanged;
            // 
            // TxtPrefixes
            // 
            TxtPrefixes.AccessibleDescription = "";
            TxtPrefixes.AccessibleName = "";
            TxtPrefixes.Location = new System.Drawing.Point(478, 57);
            TxtPrefixes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtPrefixes.MaxLength = 2147483646;
            TxtPrefixes.Multiline = true;
            TxtPrefixes.Name = "TxtPrefixes";
            TxtPrefixes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            TxtPrefixes.Size = new System.Drawing.Size(175, 204);
            TxtPrefixes.TabIndex = 11;
            // 
            // TxtVariations
            // 
            TxtVariations.Location = new System.Drawing.Point(660, 57);
            TxtVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtVariations.MaxLength = 2147483646;
            TxtVariations.Multiline = true;
            TxtVariations.Name = "TxtVariations";
            TxtVariations.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            TxtVariations.Size = new System.Drawing.Size(175, 204);
            TxtVariations.TabIndex = 13;
            TxtVariations.Text = resources.GetString("TxtVariations.Text");
            // 
            // TxtSuffixes
            // 
            TxtSuffixes.Location = new System.Drawing.Point(842, 57);
            TxtSuffixes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtSuffixes.MaxLength = 2147483646;
            TxtSuffixes.Multiline = true;
            TxtSuffixes.Name = "TxtSuffixes";
            TxtSuffixes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            TxtSuffixes.Size = new System.Drawing.Size(175, 204);
            TxtSuffixes.TabIndex = 15;
            // 
            // LblPrefixes
            // 
            LblPrefixes.AutoSize = true;
            LblPrefixes.Location = new System.Drawing.Point(478, 35);
            LblPrefixes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblPrefixes.Name = "LblPrefixes";
            LblPrefixes.Size = new System.Drawing.Size(48, 15);
            LblPrefixes.TabIndex = 10;
            LblPrefixes.Text = "Prefixes";
            ToolTipNFSRaider.SetToolTip(LblPrefixes, "Use comma (,) or a new line to separate each prefix.\r\nIf you want to use comma (,) you must escape it (\\,). Same goes for backslash (\\), you must escape it (\\\\).\r\nAn empty entry also tries without prefix: an empty line, a comma at the end of a line or a new line at the end of the list all count as an empty entry.");
            // 
            // LblSuffixes
            // 
            LblSuffixes.AutoSize = true;
            LblSuffixes.Location = new System.Drawing.Point(842, 35);
            LblSuffixes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblSuffixes.Name = "LblSuffixes";
            LblSuffixes.Size = new System.Drawing.Size(48, 15);
            LblSuffixes.TabIndex = 14;
            LblSuffixes.Text = "Suffixes";
            ToolTipNFSRaider.SetToolTip(LblSuffixes, "Use comma (,) or a new line to separate each suffix.\r\nIf you want to use comma (,) you must escape it (\\,). Same goes for backslash (\\), you must escape it (\\\\).\r\nAn empty entry also tries without suffix: an empty line, a comma at the end of a line or a new line at the end of the list all count as an empty entry.");
            // 
            // LblVariations
            // 
            LblVariations.AutoSize = true;
            LblVariations.Location = new System.Drawing.Point(660, 35);
            LblVariations.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblVariations.Name = "LblVariations";
            LblVariations.Size = new System.Drawing.Size(58, 15);
            LblVariations.TabIndex = 12;
            LblVariations.Text = "Variations";
            ToolTipNFSRaider.SetToolTip(LblVariations, resources.GetString("LblVariations.ToolTip"));
            // 
            // LblExportOptionsExportFormat
            // 
            LblExportOptionsExportFormat.AutoSize = true;
            LblExportOptionsExportFormat.Location = new System.Drawing.Point(8, 127);
            LblExportOptionsExportFormat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblExportOptionsExportFormat.Name = "LblExportOptionsExportFormat";
            LblExportOptionsExportFormat.Size = new System.Drawing.Size(80, 15);
            LblExportOptionsExportFormat.TabIndex = 8;
            LblExportOptionsExportFormat.Text = "Export format";
            // 
            // TxtExportFormat
            // 
            TxtExportFormat.Location = new System.Drawing.Point(93, 123);
            TxtExportFormat.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtExportFormat.Name = "TxtExportFormat";
            TxtExportFormat.Size = new System.Drawing.Size(148, 23);
            TxtExportFormat.TabIndex = 9;
            TxtExportFormat.Text = "0x(HASH) - (STRING)";
            // 
            // GrpListOptions
            // 
            GrpListOptions.Controls.Add(ChkIgnoreUnmatching);
            GrpListOptions.Controls.Add(ChkSeparateUnmatching);
            GrpListOptions.Controls.Add(CboNumericBaseLst);
            GrpListOptions.Controls.Add(BtnResetFormat);
            GrpListOptions.Controls.Add(ChkExportSelectedOnly);
            GrpListOptions.Controls.Add(ChkReverseHashes);
            GrpListOptions.Controls.Add(ChkIgnoreRepeatedStrings);
            GrpListOptions.Controls.Add(BtnUpdateList);
            GrpListOptions.Controls.Add(BtnExportHashes);
            GrpListOptions.Controls.Add(ChkGroupByHashes);
            GrpListOptions.Controls.Add(TxtExportFormat);
            GrpListOptions.Controls.Add(LblExportOptionsExportFormat);
            GrpListOptions.Location = new System.Drawing.Point(14, 482);
            GrpListOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpListOptions.Name = "GrpListOptions";
            GrpListOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpListOptions.Size = new System.Drawing.Size(343, 188);
            GrpListOptions.TabIndex = 6;
            GrpListOptions.TabStop = false;
            GrpListOptions.Text = "List options";
            // 
            // ChkSeparateUnmatching
            // 
            ChkSeparateUnmatching.AutoSize = true;
            ChkSeparateUnmatching.Enabled = false;
            ChkSeparateUnmatching.Location = new System.Drawing.Point(8, 74);
            ChkSeparateUnmatching.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkSeparateUnmatching.Name = "ChkSeparateUnmatching";
            ChkSeparateUnmatching.Size = new System.Drawing.Size(175, 19);
            ChkSeparateUnmatching.TabIndex = 4;
            ChkSeparateUnmatching.Text = "Separate unmatching strings";
            ToolTipNFSRaider.SetToolTip(ChkSeparateUnmatching, "For hashes with a known string start (from the unresolved keys), move the strings that do not start with it to a separate group of the same hash");
            ChkSeparateUnmatching.UseVisualStyleBackColor = true;
            // 
            // CboNumericBaseLst
            // 
            CboNumericBaseLst.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboNumericBaseLst.FormattingEnabled = true;
            CboNumericBaseLst.Location = new System.Drawing.Point(8, 22);
            CboNumericBaseLst.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboNumericBaseLst.Name = "CboNumericBaseLst";
            CboNumericBaseLst.Size = new System.Drawing.Size(160, 23);
            CboNumericBaseLst.TabIndex = 0;
            CboNumericBaseLst.SelectedIndexChanged += CboNumericBaseLst_SelectedIndexChanged;
            // 
            // BtnResetFormat
            // 
            BtnResetFormat.Location = new System.Drawing.Point(248, 121);
            BtnResetFormat.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnResetFormat.Name = "BtnResetFormat";
            BtnResetFormat.Size = new System.Drawing.Size(87, 27);
            BtnResetFormat.TabIndex = 10;
            BtnResetFormat.Text = "Reset format";
            BtnResetFormat.UseVisualStyleBackColor = true;
            BtnResetFormat.Click += BtnResetFormat_Click;
            // 
            // ChkExportSelectedOnly
            // 
            ChkExportSelectedOnly.AutoSize = true;
            ChkExportSelectedOnly.Location = new System.Drawing.Point(8, 98);
            ChkExportSelectedOnly.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkExportSelectedOnly.Name = "ChkExportSelectedOnly";
            ChkExportSelectedOnly.Size = new System.Drawing.Size(132, 19);
            ChkExportSelectedOnly.TabIndex = 6;
            ChkExportSelectedOnly.Text = "Export selected only";
            ToolTipNFSRaider.SetToolTip(ChkExportSelectedOnly, "Export only the selected lines instead of the whole list");
            ChkExportSelectedOnly.UseVisualStyleBackColor = true;
            // 
            // ChkReverseHashes
            // 
            ChkReverseHashes.AutoSize = true;
            ChkReverseHashes.Location = new System.Drawing.Point(188, 98);
            ChkReverseHashes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkReverseHashes.Name = "ChkReverseHashes";
            ChkReverseHashes.Size = new System.Drawing.Size(105, 19);
            ChkReverseHashes.TabIndex = 7;
            ChkReverseHashes.Text = "Reverse hashes";
            ToolTipNFSRaider.SetToolTip(ChkReverseHashes, "Show the hashes with their bytes reversed");
            ChkReverseHashes.UseVisualStyleBackColor = true;
            // 
            // ChkIgnoreRepeatedStrings
            // 
            ChkIgnoreRepeatedStrings.AutoSize = true;
            ChkIgnoreRepeatedStrings.Location = new System.Drawing.Point(188, 50);
            ChkIgnoreRepeatedStrings.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkIgnoreRepeatedStrings.Name = "ChkIgnoreRepeatedStrings";
            ChkIgnoreRepeatedStrings.Size = new System.Drawing.Size(147, 19);
            ChkIgnoreRepeatedStrings.TabIndex = 3;
            ChkIgnoreRepeatedStrings.Text = "Ignore repeated strings";
            ToolTipNFSRaider.SetToolTip(ChkIgnoreRepeatedStrings, "Show each string only once, even if it appears more than once in the list");
            ChkIgnoreRepeatedStrings.UseVisualStyleBackColor = true;
            // 
            // BtnUpdateList
            // 
            BtnUpdateList.Location = new System.Drawing.Point(175, 153);
            BtnUpdateList.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnUpdateList.Name = "BtnUpdateList";
            BtnUpdateList.Size = new System.Drawing.Size(160, 27);
            BtnUpdateList.TabIndex = 12;
            BtnUpdateList.Text = "Update list";
            BtnUpdateList.UseVisualStyleBackColor = true;
            BtnUpdateList.Click += BtnUpdateList_Click;
            // 
            // BtnExportHashes
            // 
            BtnExportHashes.Location = new System.Drawing.Point(8, 153);
            BtnExportHashes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnExportHashes.Name = "BtnExportHashes";
            BtnExportHashes.Size = new System.Drawing.Size(160, 27);
            BtnExportHashes.TabIndex = 11;
            BtnExportHashes.Text = "Export hashes";
            BtnExportHashes.UseVisualStyleBackColor = true;
            BtnExportHashes.Click += BtnExportHashes_Click;
            // 
            // ChkGroupByHashes
            // 
            ChkGroupByHashes.AutoSize = true;
            ChkGroupByHashes.Location = new System.Drawing.Point(8, 50);
            ChkGroupByHashes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkGroupByHashes.Name = "ChkGroupByHashes";
            ChkGroupByHashes.Size = new System.Drawing.Size(114, 19);
            ChkGroupByHashes.TabIndex = 2;
            ChkGroupByHashes.Text = "Group by hashes";
            ToolTipNFSRaider.SetToolTip(ChkGroupByHashes, "Group the strings found for the same hash. A collapsed group shows them in a single line, separated by \" / \"");
            ChkGroupByHashes.UseVisualStyleBackColor = true;
            ChkGroupByHashes.CheckedChanged += ChkGroupByHashes_CheckedChanged;
            // 
            // BtnStartStop
            // 
            BtnStartStop.Location = new System.Drawing.Point(364, 57);
            BtnStartStop.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnStartStop.Name = "BtnStartStop";
            BtnStartStop.Size = new System.Drawing.Size(107, 27);
            BtnStartStop.TabIndex = 7;
            BtnStartStop.Text = "Start/Stop";
            BtnStartStop.UseVisualStyleBackColor = true;
            BtnStartStop.Click += BtnStartStop_Click;
            // 
            // BtnClear
            // 
            BtnClear.Location = new System.Drawing.Point(364, 90);
            BtnClear.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnClear.Name = "BtnClear";
            BtnClear.Size = new System.Drawing.Size(107, 27);
            BtnClear.TabIndex = 8;
            BtnClear.Text = "Clear";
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
            ToolTipNFSRaider.SetToolTip(ChkUseMainKeys, "Use all the files under \"Key\\MainKeys\" folder");
            ChkUseMainKeys.UseVisualStyleBackColor = true;
            ChkUseMainKeys.CheckedChanged += ChkUseMainKeys_CheckedChanged;
            // 
            // GrpStats
            // 
            GrpStats.Controls.Add(LblUnresolvedHashes);
            GrpStats.Controls.Add(LblTextUnresolvedHashes);
            GrpStats.Controls.Add(LblTotalHashes);
            GrpStats.Controls.Add(LblUnknownHashes);
            GrpStats.Controls.Add(LblKnownHashes);
            GrpStats.Controls.Add(LblTextKnownHashes);
            GrpStats.Controls.Add(LblTextUnknownHashes);
            GrpStats.Controls.Add(LblTextTotalHashes);
            GrpStats.Location = new System.Drawing.Point(705, 581);
            GrpStats.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpStats.Name = "GrpStats";
            GrpStats.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpStats.Size = new System.Drawing.Size(312, 89);
            GrpStats.TabIndex = 20;
            GrpStats.TabStop = false;
            GrpStats.Text = "Stats";
            // 
            // LblUnresolvedHashes
            // 
            LblUnresolvedHashes.AutoSize = true;
            LblUnresolvedHashes.Location = new System.Drawing.Point(124, 33);
            LblUnresolvedHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblUnresolvedHashes.Name = "LblUnresolvedHashes";
            LblUnresolvedHashes.Size = new System.Drawing.Size(13, 15);
            LblUnresolvedHashes.TabIndex = 3;
            LblUnresolvedHashes.Text = "0";
            // 
            // LblTextUnresolvedHashes
            // 
            LblTextUnresolvedHashes.AutoSize = true;
            LblTextUnresolvedHashes.Location = new System.Drawing.Point(4, 33);
            LblTextUnresolvedHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextUnresolvedHashes.Name = "LblTextUnresolvedHashes";
            LblTextUnresolvedHashes.Size = new System.Drawing.Size(108, 15);
            LblTextUnresolvedHashes.TabIndex = 2;
            LblTextUnresolvedHashes.Text = "Unresolved hashes:";
            // 
            // LblTotalHashes
            // 
            LblTotalHashes.AutoSize = true;
            LblTotalHashes.Location = new System.Drawing.Point(124, 67);
            LblTotalHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTotalHashes.Name = "LblTotalHashes";
            LblTotalHashes.Size = new System.Drawing.Size(13, 15);
            LblTotalHashes.TabIndex = 7;
            LblTotalHashes.Text = "0";
            // 
            // LblUnknownHashes
            // 
            LblUnknownHashes.AutoSize = true;
            LblUnknownHashes.Location = new System.Drawing.Point(124, 50);
            LblUnknownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblUnknownHashes.Name = "LblUnknownHashes";
            LblUnknownHashes.Size = new System.Drawing.Size(13, 15);
            LblUnknownHashes.TabIndex = 5;
            LblUnknownHashes.Text = "0";
            // 
            // LblKnownHashes
            // 
            LblKnownHashes.AutoSize = true;
            LblKnownHashes.Location = new System.Drawing.Point(124, 16);
            LblKnownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblKnownHashes.Name = "LblKnownHashes";
            LblKnownHashes.Size = new System.Drawing.Size(13, 15);
            LblKnownHashes.TabIndex = 1;
            LblKnownHashes.Text = "0";
            // 
            // LblTextKnownHashes
            // 
            LblTextKnownHashes.AutoSize = true;
            LblTextKnownHashes.Location = new System.Drawing.Point(4, 16);
            LblTextKnownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextKnownHashes.Name = "LblTextKnownHashes";
            LblTextKnownHashes.Size = new System.Drawing.Size(86, 15);
            LblTextKnownHashes.TabIndex = 0;
            LblTextKnownHashes.Text = "Known hashes:";
            // 
            // LblTextUnknownHashes
            // 
            LblTextUnknownHashes.AutoSize = true;
            LblTextUnknownHashes.Location = new System.Drawing.Point(4, 50);
            LblTextUnknownHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextUnknownHashes.Name = "LblTextUnknownHashes";
            LblTextUnknownHashes.Size = new System.Drawing.Size(100, 15);
            LblTextUnknownHashes.TabIndex = 4;
            LblTextUnknownHashes.Text = "Unknown hashes:";
            // 
            // LblTextTotalHashes
            // 
            LblTextTotalHashes.AutoSize = true;
            LblTextTotalHashes.Location = new System.Drawing.Point(4, 67);
            LblTextTotalHashes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTextTotalHashes.Name = "LblTextTotalHashes";
            LblTextTotalHashes.Size = new System.Drawing.Size(88, 15);
            LblTextTotalHashes.TabIndex = 6;
            LblTextTotalHashes.Text = "Total of hashes:";
            // 
            // GrpBruteforceOptions
            // 
            GrpBruteforceOptions.Controls.Add(NumericProcessorsCount);
            GrpBruteforceOptions.Controls.Add(LblBruteforceOptionsProcessors);
            GrpBruteforceOptions.Controls.Add(NumericMaxVariations);
            GrpBruteforceOptions.Controls.Add(NumericMinVariations);
            GrpBruteforceOptions.Controls.Add(ChkBruteforceWithRepetition);
            GrpBruteforceOptions.Controls.Add(ChkTryToBruteforce);
            GrpBruteforceOptions.Controls.Add(LblWordsBetweenVariations);
            GrpBruteforceOptions.Controls.Add(LblBruteforceOptionsMax);
            GrpBruteforceOptions.Controls.Add(LblBruteforceOptionsMin);
            GrpBruteforceOptions.Controls.Add(TxtWordsBetweenVariations);
            GrpBruteforceOptions.Location = new System.Drawing.Point(705, 268);
            GrpBruteforceOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpBruteforceOptions.Name = "GrpBruteforceOptions";
            GrpBruteforceOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpBruteforceOptions.Size = new System.Drawing.Size(312, 130);
            GrpBruteforceOptions.TabIndex = 17;
            GrpBruteforceOptions.TabStop = false;
            GrpBruteforceOptions.Text = "Bruteforce options";
            // 
            // NumericProcessorsCount
            // 
            NumericProcessorsCount.Location = new System.Drawing.Point(256, 70);
            NumericProcessorsCount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            NumericProcessorsCount.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            NumericProcessorsCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumericProcessorsCount.Name = "NumericProcessorsCount";
            NumericProcessorsCount.Size = new System.Drawing.Size(48, 23);
            NumericProcessorsCount.TabIndex = 7;
            NumericProcessorsCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            ToolTipNFSRaider.SetToolTip(NumericProcessorsCount, "Number of threads used by the bruteforce");
            NumericProcessorsCount.Leave += NumericProcessorsCount_Leave;
            // 
            // LblBruteforceOptionsProcessors
            // 
            LblBruteforceOptionsProcessors.AutoSize = true;
            LblBruteforceOptionsProcessors.Location = new System.Drawing.Point(188, 72);
            LblBruteforceOptionsProcessors.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblBruteforceOptionsProcessors.Name = "LblBruteforceOptionsProcessors";
            LblBruteforceOptionsProcessors.Size = new System.Drawing.Size(63, 15);
            LblBruteforceOptionsProcessors.TabIndex = 6;
            LblBruteforceOptionsProcessors.Text = "Processors";
            // 
            // NumericMaxVariations
            // 
            NumericMaxVariations.Location = new System.Drawing.Point(132, 70);
            NumericMaxVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            NumericMaxVariations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumericMaxVariations.Name = "NumericMaxVariations";
            NumericMaxVariations.Size = new System.Drawing.Size(48, 23);
            NumericMaxVariations.TabIndex = 5;
            NumericMaxVariations.Value = new decimal(new int[] { 6, 0, 0, 0 });
            NumericMaxVariations.Leave += NumericMaxVariations_Leave;
            // 
            // NumericMinVariations
            // 
            NumericMinVariations.Location = new System.Drawing.Point(41, 70);
            NumericMinVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            NumericMinVariations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumericMinVariations.Name = "NumericMinVariations";
            NumericMinVariations.Size = new System.Drawing.Size(48, 23);
            NumericMinVariations.TabIndex = 3;
            NumericMinVariations.Value = new decimal(new int[] { 1, 0, 0, 0 });
            NumericMinVariations.Leave += NumericMinVariations_Leave;
            // 
            // ChkBruteforceWithRepetition
            // 
            ChkBruteforceWithRepetition.AutoSize = true;
            ChkBruteforceWithRepetition.Location = new System.Drawing.Point(147, 103);
            ChkBruteforceWithRepetition.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkBruteforceWithRepetition.Name = "ChkBruteforceWithRepetition";
            ChkBruteforceWithRepetition.Size = new System.Drawing.Size(157, 19);
            ChkBruteforceWithRepetition.TabIndex = 9;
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
            ChkTryToBruteforce.TabIndex = 8;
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
            ToolTipNFSRaider.SetToolTip(LblWordsBetweenVariations, "Use comma (,) to separate each word between variations. A new line is not a separator here, it becomes part of the word.\r\nIf you want to use comma (,) you must escape it (\\,). Same goes for backslash (\\), you must escape it (\\\\).\r\nLeave it empty to join the variations without a word between them. An empty entry (e.g. a comma at the end) also joins them without a word.");
            // 
            // LblBruteforceOptionsMax
            // 
            LblBruteforceOptionsMax.AutoSize = true;
            LblBruteforceOptionsMax.Location = new System.Drawing.Point(97, 72);
            LblBruteforceOptionsMax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblBruteforceOptionsMax.Name = "LblBruteforceOptionsMax";
            LblBruteforceOptionsMax.Size = new System.Drawing.Size(30, 15);
            LblBruteforceOptionsMax.TabIndex = 4;
            LblBruteforceOptionsMax.Text = "Max";
            // 
            // LblBruteforceOptionsMin
            // 
            LblBruteforceOptionsMin.AutoSize = true;
            LblBruteforceOptionsMin.Location = new System.Drawing.Point(8, 72);
            LblBruteforceOptionsMin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblBruteforceOptionsMin.Name = "LblBruteforceOptionsMin";
            LblBruteforceOptionsMin.Size = new System.Drawing.Size(28, 15);
            LblBruteforceOptionsMin.TabIndex = 2;
            LblBruteforceOptionsMin.Text = "Min";
            // 
            // TxtWordsBetweenVariations
            // 
            TxtWordsBetweenVariations.Location = new System.Drawing.Point(8, 37);
            TxtWordsBetweenVariations.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtWordsBetweenVariations.MaxLength = 2147483646;
            TxtWordsBetweenVariations.Name = "TxtWordsBetweenVariations";
            TxtWordsBetweenVariations.Size = new System.Drawing.Size(296, 23);
            TxtWordsBetweenVariations.TabIndex = 1;
            // 
            // TxtSearch
            // 
            TxtSearch.Location = new System.Drawing.Point(14, 27);
            TxtSearch.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            TxtSearch.Name = "TxtSearch";
            TxtSearch.Size = new System.Drawing.Size(227, 23);
            TxtSearch.TabIndex = 0;
            // 
            // BtnSearchPrevious
            // 
            BtnSearchPrevious.Location = new System.Drawing.Point(14, 57);
            BtnSearchPrevious.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnSearchPrevious.Name = "BtnSearchPrevious";
            BtnSearchPrevious.Size = new System.Drawing.Size(110, 27);
            BtnSearchPrevious.TabIndex = 2;
            BtnSearchPrevious.Text = "Previous";
            BtnSearchPrevious.UseVisualStyleBackColor = true;
            BtnSearchPrevious.Click += BtnSearchPrevious_Click;
            // 
            // BtnSearchNext
            // 
            BtnSearchNext.Location = new System.Drawing.Point(130, 57);
            BtnSearchNext.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnSearchNext.Name = "BtnSearchNext";
            BtnSearchNext.Size = new System.Drawing.Size(111, 27);
            BtnSearchNext.TabIndex = 3;
            BtnSearchNext.Text = "Next";
            BtnSearchNext.UseVisualStyleBackColor = true;
            BtnSearchNext.Click += BtnSearchNext_Click;
            // 
            // LblStatus
            // 
            LblStatus.AutoSize = true;
            LblStatus.Location = new System.Drawing.Point(14, 677);
            LblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblStatus.Name = "LblStatus";
            LblStatus.Size = new System.Drawing.Size(84, 15);
            LblStatus.TabIndex = 21;
            LblStatus.Text = "No file loaded.";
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
            LblTimeElapsed.Location = new System.Drawing.Point(784, 677);
            LblTimeElapsed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            LblTimeElapsed.Name = "LblTimeElapsed";
            LblTimeElapsed.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            LblTimeElapsed.Size = new System.Drawing.Size(233, 15);
            LblTimeElapsed.TabIndex = 22;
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
            ToolTipNFSRaider.SetToolTip(ChkUseUserKeys, "Use all the files under \"Key\\UserKeys\" folder");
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
            // BtnSearchAll
            // 
            BtnSearchAll.Location = new System.Drawing.Point(247, 57);
            BtnSearchAll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            BtnSearchAll.Name = "BtnSearchAll";
            BtnSearchAll.Size = new System.Drawing.Size(110, 27);
            BtnSearchAll.TabIndex = 4;
            BtnSearchAll.Text = "All";
            BtnSearchAll.UseVisualStyleBackColor = true;
            BtnSearchAll.Click += BtnSearchAll_Click;
            // 
            // CboRaiderMode
            // 
            CboRaiderMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CboRaiderMode.FormattingEnabled = true;
            CboRaiderMode.Location = new System.Drawing.Point(364, 123);
            CboRaiderMode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            CboRaiderMode.Name = "CboRaiderMode";
            CboRaiderMode.Size = new System.Drawing.Size(107, 23);
            CboRaiderMode.TabIndex = 9;
            ToolTipNFSRaider.SetToolTip(CboRaiderMode, "Unhasher finds the strings of the loaded hashes. Hasher calculates the hashes of the loaded strings");
            CboRaiderMode.SelectedIndexChanged += CboRaiderMode_SelectedIndexChanged;
            // 
            // ChkCaseSensitive
            // 
            ChkCaseSensitive.AutoSize = true;
            ChkCaseSensitive.Location = new System.Drawing.Point(247, 29);
            ChkCaseSensitive.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkCaseSensitive.Name = "ChkCaseSensitive";
            ChkCaseSensitive.Size = new System.Drawing.Size(99, 19);
            ChkCaseSensitive.TabIndex = 1;
            ChkCaseSensitive.Text = "Case sensitive";
            ChkCaseSensitive.UseVisualStyleBackColor = true;
            ChkCaseSensitive.CheckedChanged += ChkCaseSensitive_CheckedChanged;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1031, 24);
            menuStrip1.TabIndex = 23;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { CreateMergedKeysFileToolStripMenuItem, FileToolStripSeparator1, MenuImportConfigurationToolStripMenuItem, MenuExportConfigurationToolStripMenuItem, MenuLoadUnresolvedHashesToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // CreateMergedKeysFileToolStripMenuItem
            // 
            CreateMergedKeysFileToolStripMenuItem.Name = "CreateMergedKeysFileToolStripMenuItem";
            CreateMergedKeysFileToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            CreateMergedKeysFileToolStripMenuItem.Text = "Create merged keys file";
            CreateMergedKeysFileToolStripMenuItem.ToolTipText = "Create a merged Keys.txt file under the \"Keys\" folder";
            CreateMergedKeysFileToolStripMenuItem.Click += CreateMergedKeysFileToolStripMenuItem_Click;
            // 
            // FileToolStripSeparator1
            // 
            FileToolStripSeparator1.Name = "FileToolStripSeparator1";
            FileToolStripSeparator1.Size = new System.Drawing.Size(197, 6);
            // 
            // MenuImportConfigurationToolStripMenuItem
            // 
            MenuImportConfigurationToolStripMenuItem.Name = "MenuImportConfigurationToolStripMenuItem";
            MenuImportConfigurationToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuImportConfigurationToolStripMenuItem.Text = "Import configuration";
            MenuImportConfigurationToolStripMenuItem.Click += MenuImportConfigurationToolStripMenuItem_Click;
            // 
            // MenuExportConfigurationToolStripMenuItem
            // 
            MenuExportConfigurationToolStripMenuItem.Name = "MenuExportConfigurationToolStripMenuItem";
            MenuExportConfigurationToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuExportConfigurationToolStripMenuItem.Text = "Export configuration";
            MenuExportConfigurationToolStripMenuItem.Click += MenuExportConfigurationToolStripMenuItem_Click;
            // 
            // MenuLoadUnresolvedHashesToolStripMenuItem
            // 
            MenuLoadUnresolvedHashesToolStripMenuItem.Name = "MenuLoadUnresolvedHashesToolStripMenuItem";
            MenuLoadUnresolvedHashesToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            MenuLoadUnresolvedHashesToolStripMenuItem.Text = "Load unresolved hashes";
            MenuLoadUnresolvedHashesToolStripMenuItem.ToolTipText = "Load the hashes from the unresolved keys files into the text box";
            MenuLoadUnresolvedHashesToolStripMenuItem.Click += MenuLoadUnresolvedHashesToolStripMenuItem_Click;
            // 
            // GrpKeyFilesOptions
            // 
            GrpKeyFilesOptions.Controls.Add(BtnReloadKeyFiles);
            GrpKeyFilesOptions.Controls.Add(ChkKeepKeyFilesLoaded);
            GrpKeyFilesOptions.Controls.Add(CboForceHashListCase);
            GrpKeyFilesOptions.Controls.Add(ChkUseMergedKeys);
            GrpKeyFilesOptions.Controls.Add(ChkUseMainKeys);
            GrpKeyFilesOptions.Controls.Add(ChkUseUserKeys);
            GrpKeyFilesOptions.Location = new System.Drawing.Point(705, 405);
            GrpKeyFilesOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpKeyFilesOptions.Name = "GrpKeyFilesOptions";
            GrpKeyFilesOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            GrpKeyFilesOptions.Size = new System.Drawing.Size(312, 109);
            GrpKeyFilesOptions.TabIndex = 18;
            GrpKeyFilesOptions.TabStop = false;
            GrpKeyFilesOptions.Text = "Key files options";
            // 
            // ChkIgnoreUnmatching
            // 
            ChkIgnoreUnmatching.AutoSize = true;
            ChkIgnoreUnmatching.Enabled = false;
            ChkIgnoreUnmatching.Location = new System.Drawing.Point(188, 74);
            ChkIgnoreUnmatching.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            ChkIgnoreUnmatching.Name = "ChkIgnoreUnmatching";
            ChkIgnoreUnmatching.Size = new System.Drawing.Size(124, 19);
            ChkIgnoreUnmatching.TabIndex = 5;
            ChkIgnoreUnmatching.Text = "Ignore unmatching";
            ToolTipNFSRaider.SetToolTip(ChkIgnoreUnmatching, "For hashes with a known string start (from the unresolved keys), show only the strings that start with it");
            ChkIgnoreUnmatching.UseVisualStyleBackColor = true;
            // 
            // NFSRaiderForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1031, 699);
            Controls.Add(GrpKeyFilesOptions);
            Controls.Add(CboRaiderMode);
            Controls.Add(LblTimeElapsed);
            Controls.Add(ChkCaseSensitive);
            Controls.Add(LblStatus);
            Controls.Add(GrpBruteforceOptions);
            Controls.Add(BtnSearchAll);
            Controls.Add(GrpStats);
            Controls.Add(TxtSearch);
            Controls.Add(BtnClear);
            Controls.Add(BtnSearchNext);
            Controls.Add(BtnStartStop);
            Controls.Add(GrpListOptions);
            Controls.Add(BtnSearchPrevious);
            Controls.Add(LblVariations);
            Controls.Add(LblSuffixes);
            Controls.Add(LblPrefixes);
            Controls.Add(TxtSuffixes);
            Controls.Add(TxtVariations);
            Controls.Add(TxtPrefixes);
            Controls.Add(GrpHashingOptions);
            Controls.Add(LstUnhashed);
            Controls.Add(GrpLoadOptions);
            Controls.Add(menuStrip1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "NFSRaiderForm";
            Text = "NFS-Raider";
            GrpLoadOptions.ResumeLayout(false);
            TabLoadOptions.ResumeLayout(false);
            TabPageFromFile.ResumeLayout(false);
            TabPageFromFile.PerformLayout();
            TabPageFromText.ResumeLayout(false);
            TabPageFromText.PerformLayout();
            GrpHashingOptions.ResumeLayout(false);
            GrpListOptions.ResumeLayout(false);
            GrpListOptions.PerformLayout();
            GrpStats.ResumeLayout(false);
            GrpStats.PerformLayout();
            GrpBruteforceOptions.ResumeLayout(false);
            GrpBruteforceOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumericProcessorsCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumericMaxVariations).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumericMinVariations).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            GrpKeyFilesOptions.ResumeLayout(false);
            GrpKeyFilesOptions.PerformLayout();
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
        private System.Windows.Forms.Label LblExportOptionsExportFormat;
        private System.Windows.Forms.TextBox TxtExportFormat;
        private System.Windows.Forms.GroupBox GrpListOptions;
        private System.Windows.Forms.Button BtnExportHashes;
        private System.Windows.Forms.TextBox TxtFileStartOffset;
        private System.Windows.Forms.TextBox TxtFileEndOffset;
        private System.Windows.Forms.Button BtnStartStop;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.CheckBox ChkUseMainKeys;
        private System.Windows.Forms.GroupBox GrpStats;
        private System.Windows.Forms.Label LblTotalHashes;
        private System.Windows.Forms.Label LblUnknownHashes;
        private System.Windows.Forms.Label LblKnownHashes;
        private System.Windows.Forms.Label LblTextKnownHashes;
        private System.Windows.Forms.Label LblTextUnknownHashes;
        private System.Windows.Forms.Label LblTextTotalHashes;
        private System.Windows.Forms.TextBox TxtFileSkipHashes;
        private System.Windows.Forms.Label LblSkipHashes;
        private System.Windows.Forms.GroupBox GrpBruteforceOptions;
        private System.Windows.Forms.Label LblWordsBetweenVariations;
        private System.Windows.Forms.Label LblBruteforceOptionsMax;
        private System.Windows.Forms.Label LblBruteforceOptionsMin;
        private System.Windows.Forms.TextBox TxtWordsBetweenVariations;
        private System.Windows.Forms.TextBox TxtSearch;
        private System.Windows.Forms.Button BtnSearchPrevious;
        private System.Windows.Forms.Button BtnSearchNext;
        private System.Windows.Forms.TextBox TxtFileReadHashes;
        private System.Windows.Forms.Label LblReadHashes;
        private System.Windows.Forms.Button BtnUpdateList;
        private System.Windows.Forms.Label LblStatus;
        private System.Windows.Forms.CheckBox ChkTryToBruteforce;
        private System.Windows.Forms.CheckBox ChkBruteforceWithRepetition;
        private System.Windows.Forms.CheckBox ChkIgnoreRepeatedStrings;
        private System.Windows.Forms.CheckBox ChkGroupByHashes;
        private System.Windows.Forms.ComboBox CboForceHashListCase;
        private System.Windows.Forms.NumericUpDown NumericMinVariations;
        private System.Windows.Forms.NumericUpDown NumericMaxVariations;
        private System.Windows.Forms.CheckBox ChkReverseHashes;
        private System.Windows.Forms.Label LblTimeElapsed;
        private System.Windows.Forms.ComboBox CboHashTypes;
        private System.Windows.Forms.ComboBox CboEndianness;
        private System.Windows.Forms.NumericUpDown NumericProcessorsCount;
        private System.Windows.Forms.Label LblBruteforceOptionsProcessors;
        private System.Windows.Forms.ToolTip ToolTipNFSRaider;
        private System.Windows.Forms.Button BtnSearchAll;
        private System.Windows.Forms.TabControl TabLoadOptions;
        private System.Windows.Forms.TabPage TabPageFromFile;
        private System.Windows.Forms.TabPage TabPageFromText;
        private System.Windows.Forms.ComboBox CboRaiderMode;
        private System.Windows.Forms.CheckBox ChkCaseSensitive;
        private System.Windows.Forms.Button BtnResetFormat;
        private System.Windows.Forms.CheckBox ChkExportSelectedOnly;
        private System.Windows.Forms.ComboBox CboNumericBase;
        private System.Windows.Forms.ComboBox CboNumericBaseLst;
        private System.Windows.Forms.CheckBox ChkUseUserKeys;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuExportConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuImportConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CreateMergedKeysFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator FileToolStripSeparator1;
        private System.Windows.Forms.CheckBox ChkUseMergedKeys;
        private System.Windows.Forms.ToolStripMenuItem MenuLoadUnresolvedHashesToolStripMenuItem;
        private System.Windows.Forms.Label LblTextUnresolvedHashes;
        private System.Windows.Forms.Label LblUnresolvedHashes;
        private System.Windows.Forms.GroupBox GrpKeyFilesOptions;
        private System.Windows.Forms.Button BtnReloadKeyFiles;
        private System.Windows.Forms.CheckBox ChkKeepKeyFilesLoaded;
        private System.Windows.Forms.CheckBox ChkSeparateUnmatching;
        private System.Windows.Forms.CheckBox ChkIgnoreUnmatching;
    }
}

