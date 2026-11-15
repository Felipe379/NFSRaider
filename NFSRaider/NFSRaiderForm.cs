using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys;
using NFSRaider.Raider;
using NFSRaider.Raider.Model;
using NFSRaider.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NFSRaider
{
    public partial class NFSRaiderForm : Form, IRaiderSender
    {
        public NFSRaiderForm()
        {
            InitializeComponent();
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            FillComboBox<CaseOptions>(CboForceHashListCase);
            FillComboBox<Endianness>(CboEndianness);
            FillComboBox<HashType>(CboHashTypes);
            FillComboBox<RaiderMode>(CboRaiderMode);
            FillComboBox<NumericBase>(CboNumericBase);
            FillComboBox<NumericBase>(CboNumericBaseLst);
            SetExportFormatToolTip();
            ComponentsChanged();
            LstUnhashed.ContextMenuStrip = new ContextMenuStrip();
            LstUnhashed.ContextMenuStrip.Opening += LstUnhashedContextMenu_Opening;
            UpdateListColumns(false);
            ChkBruteforceWithRepetition.Checked = Convert.ToBoolean((int)GenerateOption.WithRepetition);
            ChkCaseSensitive.Checked = new[] { StringComparison.CurrentCulture, StringComparison.InvariantCulture, StringComparison.Ordinal }.Contains(StringComparison.OrdinalIgnoreCase);
            CboForceHashListCase.SelectedIndex = (int)CaseOptions.None;
            CboEndianness.SelectedIndex = (int)Endianness.BigEndian;
            CboHashTypes.SelectedIndex = (int)HashType.Bin;
            CboRaiderMode.SelectedIndex = (int)RaiderMode.Unhasher;
            CboNumericBase.SelectedIndex = (int)NumericBase.Hexadecimal;
            CboNumericBaseLst.SelectedIndex = (int)NumericBase.Hexadecimal;
            LblTimeElapsed.Text = string.Empty;
            NumericProcessorsCount.Maximum = Environment.ProcessorCount;
            NumericProcessorsCount.Value = Math.Max(1, Environment.ProcessorCount / 2);

#if DEBUG
            Text += " - Debug";
#endif
        }

        private static void FillComboBox<TEnum>(ComboBox comboBox) where TEnum : struct, Enum
        {
            comboBox.Items.AddRange(Enum.GetValues<TEnum>().Select(c => (object)c.GetDisplayName()).ToArray());
        }

        private void SetExportFormatToolTip()
        {
            var placeholders = Enum.GetValues<ResultsPlaceholder>().Select(c => c.GetDisplayName() + " - " + c switch
            {
                ResultsPlaceholder.Hash => "the hash, in the numeric base selected for the list",
                ResultsPlaceholder.Type => "the hash type: " + string.Join(", ", Enum.GetValues<HashType>().Select(d => d.GetDisplayName())),
                _ => "the string; a collapsed group joins all its strings with \" / \"",
            });

            var toolTip = $"Format of each line exported by \"Export hashes\" and copied by \"Copy rows\" (Ctrl+C).{Environment.NewLine}" +
                $"Accepted placeholders:{Environment.NewLine}" +
                string.Join(Environment.NewLine, placeholders);

            ToolTipNFSRaider.SetToolTip(LblExportOptionsExportFormat, toolTip);
            ToolTipNFSRaider.SetToolTip(TxtExportFormat, toolTip);
        }

        private HashFactory HashFactory { get; set; }
        private CaseFactory CaseFactory { get; set; }

        private List<RaiderResult> ResultsSource { get; set; } = new List<RaiderResult>();
        private string FilePath { get; set; }
        private GenerateOption GenerateOption { get; set; }
        private Endianness UnhashingEndianness { get; set; }
        private ResultsColumn? SortColumn { get; set; }
        private bool SortDescending { get; set; }
        private HashSet<ResultsColumn> VisibleColumns { get; } = new HashSet<ResultsColumn> { ResultsColumn.Hash, ResultsColumn.String };
        private List<ResultsColumn?> DisplayedColumns { get; } = new List<ResultsColumn?>();
        private bool ListGroupedByHashes { get; set; }
        private RaiderMode RaiderMode { get; set; }
        private NumericBase NumericBase { get; set; }
        private NumericBase NumericBaseLst { get; set; }
        private KeysCache KeysCache { get; } = new KeysCache();
        private ResultsList ResultsList { get; } = new ResultsList();
        private KeysCache ActiveKeysCache => ChkKeepKeyFilesLoaded.Checked ? KeysCache : null;

        private TimeElapsed _timer;
        private bool _isImportingConfiguration;
        private bool _isRevertingCheckBox;
        private bool _isListOutdated;
        private double _averageCharWidth;
        private readonly Stopwatch _listRebuildTimer = Stopwatch.StartNew();
        private static readonly TimeSpan ListRebuildInterval = TimeSpan.FromSeconds(5);

        private StringComparison SearchOptionStringComparasion { get; set; } = StringComparison.OrdinalIgnoreCase;

        private CancellationTokenSource CancellationTokenSource { get; set; }
        private Task BruteforceTask { get; set; }
        private bool BruteforceTaskNotFinished() => BruteforceTask?.Status != null && !new[] { TaskStatus.Faulted, TaskStatus.Canceled, TaskStatus.RanToCompletion }.Contains(BruteforceTask.Status);

        public void UpdateFormDuringBruteforce(RaiderResult result)
        {
            Invoke((MethodInvoker)(() =>
            {
                ResultsSource.Add(result);
                AddedToResultsSource(new[] { result });
            }));
        }


        public void UpdateFormDuringBruteforce(IEnumerable<RaiderResult> results)
        {
            var resultsList = results as List<RaiderResult> ?? results.ToList();
            Invoke((MethodInvoker)(() =>
            {
                ResultsSource.AddRange(resultsList);
                AddedToResultsSource(resultsList);
            }));
        }

        public void GenericMessageBoxDuringBruteForce(string title, string text)
        {
            Invoke((MethodInvoker)(() =>
            {
                _timer.Stop();
                UpdateTimeEllapsed();
                MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _timer.Resume();
            }));
        }

        private void BtnLoadFile_Click(object sender, EventArgs e)
        {
            using var fileDialog = new OpenFileDialog();
            if (fileDialog.ShowDialog() == DialogResult.OK)
                LoadFile(fileDialog.FileName);
        }

        private void LoadFile(string filePath)
        {
            FilePath = filePath;
            SetStatus($"File loaded in {FilePath}");
        }

        private void SetStatus(string text)
        {
            LblStatus.Text = text.Length > 150 ? string.Concat(text.AsSpan(0, 150), "...") : text;
        }

        private async void BtnStartStop_Click(object sender, EventArgs e)
        {
            if (BruteforceTaskNotFinished())
            {
                CancellationTokenSource?.Cancel(true);

                return;
            }

            try
            {
                if (BruteforceTaskNotFinished())
                    return;

                var message = string.Empty;

                if (TabLoadOptions.SelectedTab == TabLoadOptions.TabPages["TabPageFromFile"])
                {
                    if (string.IsNullOrWhiteSpace(FilePath) || !File.Exists(FilePath))
                        message += $"- File not found.{Environment.NewLine}";

                    if (!(ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked))
                        message += $"- You must either use the keys files or try to bruteforce.{Environment.NewLine}";

                    if (RaiderMode == RaiderMode.Unhasher)
                    {
                        if (!Numeric.TryParseOffset(TxtFileStartOffset.Text, out _))
                            message += $"- Start offset must be a positive decimal number or a hexadecimal number starting with 0x.{Environment.NewLine}";

                        if (!Numeric.TryParseOffset(TxtFileEndOffset.Text, out _))
                            message += $"- End offset must be a positive decimal number or a hexadecimal number starting with 0x.{Environment.NewLine}";

                        if (!int.TryParse(TxtFileReadHashes.Text, out var readHashes) || readHashes < 0)
                            message += $"- Read hashes must be a number equal or greater than zero.{Environment.NewLine}";

                        if (!int.TryParse(TxtFileSkipHashes.Text, out var skipHashes) || skipHashes < 0)
                            message += $"- Skip hashes must be a number equal or greater than zero.{Environment.NewLine}";
                    }

                    if (string.IsNullOrWhiteSpace(message))
                    {
                        FileUnhash fileUnhash = null;
                        FileHash fileHash = null;

                        if (RaiderMode == RaiderMode.Unhasher)
                        {
                            var buildKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumericProcessorsCount.Value, ActiveKeysCache);
                            fileUnhash = new FileUnhash(this, HashFactory, FilePath, UnhashingEndianness, buildKeys,
                                TxtFileStartOffset.Text, TxtFileEndOffset.Text, TxtFileReadHashes.Text, TxtFileSkipHashes.Text);
                        }
                        else if (RaiderMode == RaiderMode.Hasher)
                        {
                            fileHash = new FileHash(this, HashFactory, FilePath);
                        }

                        CancellationTokenSource = new CancellationTokenSource();
                        DisableComponentsDuringBruteforce();

                        _timer = new TimeElapsed();
                        _timer.Start();

                        BruteforceTask = Task.Run(() =>
                        {
                            var results = new List<RaiderResult>();

                            try
                            {
                                if (fileUnhash != null)
                                    fileUnhash.UnhashFromFile(results, CancellationTokenSource.Token);
                                else
                                    fileHash?.HashFromFile(results, CancellationTokenSource.Token);
                            }
                            finally
                            {
                                if (results.Any())
                                {
                                    Invoke((MethodInvoker)(() =>
                                    {
                                        ResultsSource = results;
                                        ChangedResultsSource();
                                    }));
                                }
                            }
                        }, CancellationTokenSource.Token).ContinueWith(t => Invoke((MethodInvoker)(() => BruteforceFinished(t))));

                        await BruteforceTask;

                        ComponentsChanged();
                    }
                    else
                    {
                        message = $"Failed to raid:{Environment.NewLine}{message}";
                        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (TabLoadOptions.SelectedTab == TabLoadOptions.TabPages["TabPageFromText"])
                {
                    if (RaiderMode == RaiderMode.Unhasher)
                    {
                        if (!(ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked) && !ChkTryToBruteforce.Checked)
                            message += $"- You must either use the keys files or try to bruteforce.{Environment.NewLine}";
                        if (string.IsNullOrWhiteSpace(TxtLoadFromText.Text))
                            message += $"- You must include hashes on the list.{Environment.NewLine}";
                        if (ChkTryToBruteforce.Checked)
                        {
                            if (Convert.ToInt32(NumericMinVariations.Text) > Convert.ToInt32(NumericMaxVariations.Text))
                                message += $"- Minimum amount of variations cannot be bigger than the maximum amount of variations.{Environment.NewLine}";
                            if (string.IsNullOrWhiteSpace(TxtPrefixes.Text) && string.IsNullOrWhiteSpace(TxtVariations.Text) && string.IsNullOrWhiteSpace(TxtSuffixes.Text))
                                message += $"- You must fill at least one of those: Prefixes, Variations or Suffixes.";
                        }

                        if (string.IsNullOrWhiteSpace(message))
                        {
                            CancellationTokenSource = new CancellationTokenSource();
                            DisableComponentsDuringBruteforce();

                            var bruteForce = new Unhash(this, HashFactory, CaseFactory, GenerateOption, UnhashingEndianness, TxtLoadFromText.Text, Numeric.Bases[NumericBase].Base,
                                ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, ChkTryToBruteforce.Checked,
                                TxtPrefixes.Text, TxtSuffixes.Text, TxtVariations.Text, TxtWordsBetweenVariations.Text, NumericMinVariations.Value, NumericMaxVariations.Value, NumericProcessorsCount.Value, ActiveKeysCache);
                            _timer = new TimeElapsed(bruteForce.UpdateTimeElapsed, TimeSpan.FromSeconds(1));

                            _timer.Start();

                            BruteforceTask = Task.Factory.StartNew(t =>
                            {
                                bruteForce.Raid(CancellationTokenSource.Token);
                            }, default, CancellationTokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default)
                            .ContinueWith(t => Invoke((MethodInvoker)(() => BruteforceFinished(t))));

                            await BruteforceTask;

                            ComponentsChanged();
                        }
                        else
                        {
                            message = $"Failed to raid:{Environment.NewLine}{message}";
                            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (RaiderMode == RaiderMode.Hasher)
                    {
                        if (string.IsNullOrWhiteSpace(TxtLoadFromText.Text))
                            message += $"- You must include hashes on the list.{Environment.NewLine}";

                        if (string.IsNullOrWhiteSpace(message))
                        {
                            CancellationTokenSource = new CancellationTokenSource();
                            DisableComponentsDuringBruteforce();

                            _timer = new TimeElapsed();
                            _timer.Start();

                            var hashStrings = new Raider.Hash(this, HashFactory, TxtLoadFromText.Text);

                            BruteforceTask = Task.Run(() =>
                            {
                                hashStrings.HashStrings(CancellationTokenSource.Token);
                            }, CancellationTokenSource.Token).ContinueWith(t => Invoke((MethodInvoker)(() => BruteforceFinished(t))));

                            await BruteforceTask;

                            ComponentsChanged();
                        }
                        else
                        {
                            message = $"Failed to raid:{Environment.NewLine}{message}";
                            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ComponentsChanged();
                ShowException(ex);
            }
        }

        private static void ShowException(Exception ex)
        {
            if (MessageBox.Show($"An exception has occurred! You can check the details below:{Environment.NewLine}{Environment.NewLine}" +
                ex.ToString() +
                $"{Environment.NewLine}{Environment.NewLine}Do you want to continue anyway? The application may not work properly.", "Exception", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No)
            {
                Application.Exit();
            }
        }

        private void BruteforceFinished(Task task = null)
        {
            _timer.StopAndDispose();
            UpdateTimeEllapsed();
            _timer = null;

            if (_isListOutdated)
                ChangedResultsSource();

            GC.Collect();

            if (task?.IsFaulted == true)
                ShowException(task.Exception.GetBaseException());
            else if (task?.IsCanceled == true)
                MessageBox.Show("Stopped!", "Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Completed!", "Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ResultsList.Clear();
            LstUnhashed.SelectedIndices.Clear();
            LstUnhashed.VirtualListSize = 0;
            LblKnownHashes.Text = "0";
            LblUnresolvedHashes.Text = "0";
            LblUnknownHashes.Text = "0";
            LblTotalHashes.Text = "0";
            ResultsSource = new List<RaiderResult>();
        }

        private void ChangedResultsSource()
        {
            var currentSelectedItem = LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1;

            var options = GetResultsListOptions();
            ResultsList.Build(ResultsSource, options);
            _listRebuildTimer.Restart();
            _isListOutdated = false;

            UpdateListColumns(options.GroupByHashes);
            UpdateListStats(currentSelectedItem);
        }

        private void AddedToResultsSource(IEnumerable<RaiderResult> results)
        {
            var currentSelectedItem = LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1;

            var options = GetResultsListOptions();

            if (!_isListOutdated && ResultsList.TryAppend(results, options))
                UpdateListStats(currentSelectedItem);
            else if (!ResultsList.CanAppend(options.SortColumn) && BruteforceTaskNotFinished() && _listRebuildTimer.Elapsed < ListRebuildInterval)
                _isListOutdated = true;
            else
                ChangedResultsSource();
        }

        private ResultsListOptions GetResultsListOptions()
        {
            return new ResultsListOptions
            {
                SortColumn = SortColumn,
                SortDescending = SortDescending,
                IgnoreRepeatedStrings = ChkIgnoreRepeatedStrings.Checked,
                GroupByHashes = ChkGroupByHashes.Checked,
                SeparateUnmatching = ChkSeparateUnmatching.Enabled && ChkSeparateUnmatching.Checked,
                IgnoreUnmatching = ChkIgnoreUnmatching.Enabled && ChkIgnoreUnmatching.Checked,
                ReverseHashes = ChkReverseHashes.Checked,
                Format = TxtExportFormat.Text,
                NumericBase = NumericBaseLst,
            };
        }

        private void UpdateListStats(int currentSelectedItem)
        {
            var knownHashes = ResultsList.CountOf(HashStatus.Known);
            var unresolvedHashes = ResultsList.CountOf(HashStatus.Unresolved);
            var unknownHashes = ResultsList.CountOf(HashStatus.Unknown);

            LblKnownHashes.Text = knownHashes.ToString();
            LblUnresolvedHashes.Text = unresolvedHashes.ToString();
            LblUnknownHashes.Text = unknownHashes.ToString();
            LblTotalHashes.Text = (knownHashes + unresolvedHashes + unknownHashes).ToString();

            RefreshListRows(Math.Min(currentSelectedItem, ResultsList.Rows.Count - 1), false);

            UpdateTimeEllapsed();
        }

        private void RefreshListRows(int selectedRow, bool ensureVisible)
        {
            LstUnhashed.BeginUpdate();
            LstUnhashed.SelectedIndices.Clear();
            LstUnhashed.VirtualListSize = ResultsList.Rows.Count;

            var stringColumn = DisplayedColumns.IndexOf(ResultsColumn.String);

            if (stringColumn >= 0)
            {
                if (_averageCharWidth == 0)
                    _averageCharWidth = TextRenderer.MeasureText("0123456789ABCDEFabcdef_", LstUnhashed.Font).Width / 23.0;

                var column = LstUnhashed.Columns[stringColumn];
                column.Width = Math.Min(30000, Math.Max(column.Width, (int)(ResultsList.MaxStringLength * _averageCharWidth)));
            }

            if (selectedRow >= 0)
            {
                LstUnhashed.SelectedIndices.Add(selectedRow);
                LstUnhashed.FocusedItem = LstUnhashed.Items[selectedRow];

                if (ensureVisible)
                    LstUnhashed.EnsureVisible(selectedRow);
            }

            LstUnhashed.Invalidate();
            LstUnhashed.EndUpdate();
        }

        private void UpdateListColumns(bool groupByHashes)
        {
            ListGroupedByHashes = groupByHashes;

            var columns = new List<ResultsColumn?>();

            if (groupByHashes)
                columns.Add(null);

            columns.AddRange(Enum.GetValues<ResultsColumn>().Where(VisibleColumns.Contains).Select(c => (ResultsColumn?)c));

            if (!columns.SequenceEqual(DisplayedColumns))
            {
                var hashText = "0x" + new string('0', Numeric.Bases[NumericBaseLst].L64);

                LstUnhashed.BeginUpdate();
                LstUnhashed.Columns.Clear();
                DisplayedColumns.Clear();
                DisplayedColumns.AddRange(columns);

                foreach (var column in columns)
                {
                    var width = column switch
                    {
                        null => TextRenderer.MeasureText("[+] 00000", LstUnhashed.Font).Width,
                        ResultsColumn.Hash => TextRenderer.MeasureText(hashText, LstUnhashed.Font).Width + 12,
                        ResultsColumn.String => Math.Max(120, LstUnhashed.ClientSize.Width - LstUnhashed.Columns.Cast<ColumnHeader>().Sum(c => c.Width)),
                        _ => TextRenderer.MeasureText("Unresolved ▲", LstUnhashed.Font).Width + 12,
                    };

                    LstUnhashed.Columns.Add(string.Empty, width);
                }

                LstUnhashed.EndUpdate();
            }

            RefreshColumnHeaders();
        }

        private void RefreshColumnHeaders()
        {
            for (int i = 0; i < DisplayedColumns.Count; i++)
            {
                var column = DisplayedColumns[i];

                LstUnhashed.Columns[i].Text = column == null
                    ? string.Empty
                    : column.Value.GetDisplayName() + (SortColumn == column ? (SortDescending ? " ▼" : " ▲") : string.Empty);
            }
        }

        private void LstUnhashed_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            var column = DisplayedColumns[e.Column];

            if (column == null)
                return;

            if (SortColumn != column)
            {
                SortColumn = column;
                SortDescending = false;
            }
            else if (!SortDescending)
            {
                SortDescending = true;
            }
            else
            {
                SortColumn = null;
                SortDescending = false;
            }

            ChangedResultsSource();
        }

        private void LstUnhashed_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            var cells = new string[DisplayedColumns.Count];

            for (int i = 0; i < cells.Length; i++)
            {
                if (e.ItemIndex >= ResultsList.Rows.Count)
                    cells[i] = string.Empty;
                else if (DisplayedColumns[i] == null)
                    cells[i] = ResultsList.GetGroupText(e.ItemIndex);
                else
                    cells[i] = ResultsList.GetCellText(e.ItemIndex, DisplayedColumns[i].Value);
            }

            e.Item = new ListViewItem(cells);
        }

        private void LstUnhashed_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            var hit = LstUnhashed.HitTest(e.Location);

            if (hit.Item == null || hit.SubItem == null)
                return;

            var column = hit.Item.SubItems.IndexOf(hit.SubItem);

            if (column < 0 || column >= DisplayedColumns.Count || DisplayedColumns[column] != null)
                return;

            if (ResultsList.Toggle(hit.Item.Index))
                RefreshListRows(hit.Item.Index, false);
        }

        private void LstUnhashedContextMenu_Opening(object sender, CancelEventArgs e)
        {
            var menu = (ContextMenuStrip)sender;
            var point = LstUnhashed.PointToClient(Cursor.Position);
            var topItem = LstUnhashed.VirtualListSize > 0 ? LstUnhashed.TopItem : null;
            var headerHeight = topItem != null ? LstUnhashed.GetItemRect(topItem.Index).Top : LstUnhashed.Font.Height + 8;

            menu.Items.Clear();

            if (point.Y < headerHeight)
            {
                foreach (var column in Enum.GetValues<ResultsColumn>())
                {
                    var text = ResultsList.CanAppend(column) ? column.GetDisplayName() : $"{column.GetDisplayName()}  (sorting by it updates slower while running)";
                    var item = new ToolStripMenuItem(text) { Checked = VisibleColumns.Contains(column) };
                    item.Click += (_, __) => ToggleListColumn(column);
                    menu.Items.Add(item);
                }

                return;
            }

            if (LstUnhashed.SelectedIndices.Count <= 0)
            {
                e.Cancel = true;
                return;
            }

            var rows = LstUnhashed.SelectedIndices.Cast<int>().ToList();
            menu.Items.Add("Copy rows", null, (_, __) => CopyToClipboard(ResultsList.GetExportLines(rows)));
            menu.Items.Add("Copy hashes", null, (_, __) => CopyToClipboard(ResultsList.GetHashes(rows)));
            menu.Items.Add("Copy strings", null, (_, __) => CopyToClipboard(ResultsList.GetStrings(rows)));
            menu.Items.Add("Copy strings joined ( / )", null, (_, __) => CopyToClipboard(ResultsList.GetJoinedStrings(rows)));
        }

        private void ToggleListColumn(ResultsColumn column)
        {
            if (VisibleColumns.Contains(column))
            {
                if (VisibleColumns.Count == 1)
                    return;

                VisibleColumns.Remove(column);

                if (SortColumn == column)
                {
                    SortColumn = null;
                    SortDescending = false;
                    ChangedResultsSource();
                    return;
                }
            }
            else
            {
                VisibleColumns.Add(column);
            }

            UpdateListColumns(ListGroupedByHashes);
            RefreshListRows(LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1, false);
        }

        private static void CopyToClipboard(List<string> lines)
        {
            if (lines.Count > 0)
                Clipboard.SetData(DataFormats.StringFormat, string.Join(Environment.NewLine, lines));
        }

        private void UpdateTimeEllapsed()
        {
            if (_timer != null)
                LblTimeElapsed.Text = $"Time elapsed: {_timer}";
        }

        private void TabLoadOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComponentsChanged();
        }

        private void CreateMergedKeysFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var keysToCombine = new List<string>();

            if (ChkUseMainKeys.Checked)
                keysToCombine.Add("\"Keys\\MainKeys\"");

            if (ChkUseUserKeys.Checked)
                keysToCombine.Add("\"Keys\\UserKeys\"");

            if (MessageBox.Show($"This will merge all the files in the folders {string.Join(" and ", keysToCombine)} into a single file, may take some time and can use a lot of RAM memory if there are a lot of .txt files.{Environment.NewLine}Do you want to continue?", "Create merged list of keys", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (KeysCache.IsLoaded && KeysCache.UseMergedKeysFile)
                    ReleaseKeysCache();

                var getAllKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumericProcessorsCount.Value);
                var keysFileCreated = getAllKeys.WriteKeysToFile();
                GC.Collect();

                if (keysFileCreated)
                    MessageBox.Show("Keys file created!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TxtFileStartOffset_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFileStartOffset.Text))
                TxtFileStartOffset.Text = "0";
        }

        private void TxtFileEndOffset_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFileEndOffset.Text))
                TxtFileEndOffset.Text = "0";
        }

        private void TxtFileReadHashes_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFileReadHashes.Text))
                TxtFileReadHashes.Text = "0";
        }

        private void TxtFileSkipHashes_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFileSkipHashes.Text))
                TxtFileSkipHashes.Text = "0";
        }

        private void NumericMinVariations_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumericMinVariations.Text))
                NumericMinVariations.Text = "0";
        }

        private void NumericMaxVariations_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumericMaxVariations.Text))
                NumericMaxVariations.Text = "1";
        }


        private void NumericProcessorsCount_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumericProcessorsCount.Text))
                NumericProcessorsCount.Text = "1";
        }

        private void ChkBruteforceWithRepetition_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkBruteforceWithRepetition.Checked)
                GenerateOption = GenerateOption.WithRepetition;
            else
                GenerateOption = GenerateOption.WithoutRepetition;
        }

        private void ChkUseMainKeys_CheckedChanged(object sender, EventArgs e)
        {
            if (ConfirmKeyFilesOptionsChange(ChkUseMainKeys))
                KeyListChanged();
        }


        private void ChkUseUserKeys_CheckedChanged(object sender, EventArgs e)
        {
            if (ConfirmKeyFilesOptionsChange(ChkUseUserKeys))
                KeyListChanged();
        }

        private void ChkUseMergedKeys_CheckedChanged(object sender, EventArgs e)
        {
            if (ConfirmKeyFilesOptionsChange(ChkUseMergedKeys))
                KeyListChanged();
        }

        private void ChkKeepKeyFilesLoaded_CheckedChanged(object sender, EventArgs e)
        {
            if (_isRevertingCheckBox)
                return;

            if (_isImportingConfiguration)
            {
                if (!ChkKeepKeyFilesLoaded.Checked)
                    ReleaseKeysCache();
            }
            else if (ChkKeepKeyFilesLoaded.Checked)
            {
                MessageBox.Show($"The key files will be kept in memory after the next run, so the following runs don't need to read them again.{Environment.NewLine}" +
                    $"This can use several GB of RAM while the application is open, including during bruteforce.{Environment.NewLine}" +
                    $"Changes made to the key files are only used after clicking \"Reload key files\" or unchecking this option.",
                    "Keep key files loaded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (KeysCache.IsLoaded)
            {
                if (MessageBox.Show($"Unchecking this option releases the key files kept in memory and every run will read them again.{Environment.NewLine}Do you want to continue?",
                    "Keep key files loaded", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    RevertCheckBox(ChkKeepKeyFilesLoaded);
                    return;
                }

                ReleaseKeysCache();
            }

            KeyListChanged();
        }

        private void BtnReloadKeyFiles_Click(object sender, EventArgs e)
        {
            ReleaseKeysCache();
            MessageBox.Show("The key files kept in memory were released and will be read again on the next run.", "Reload key files", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ConfirmKeyFilesOptionsChange(CheckBox checkBox)
        {
            if (_isRevertingCheckBox)
                return false;

            if (!KeysCache.IsLoaded)
                return true;

            if (_isImportingConfiguration || MessageBox.Show($"Changing the key files options releases the key files kept in memory and they will be read again on the next run.{Environment.NewLine}Do you want to continue?",
                "Keep key files loaded", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                ReleaseKeysCache();
                return true;
            }

            RevertCheckBox(checkBox);
            return false;
        }

        private void RevertCheckBox(CheckBox checkBox)
        {
            _isRevertingCheckBox = true;

            try
            {
                checkBox.Checked = !checkBox.Checked;
            }
            finally
            {
                _isRevertingCheckBox = false;
            }
        }

        private void ReleaseKeysCache()
        {
            KeysCache.Clear();
            BtnReloadKeyFiles.Enabled = false;
            GC.Collect();
        }

        private void KeyListChanged()
        {
            CboForceHashListCase.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked;
            ChkKeepKeyFilesLoaded.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked;
            BtnReloadKeyFiles.Enabled = ChkKeepKeyFilesLoaded.Enabled && ChkKeepKeyFilesLoaded.Checked && KeysCache.IsLoaded;
            CreateMergedKeysFileToolStripMenuItem.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked;

            ChkUseMainKeys.Enabled = !ChkUseMergedKeys.Checked;
            ChkUseUserKeys.Enabled = !ChkUseMergedKeys.Checked;
        }

        private void CboNumericBase_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Enum.IsDefined(typeof(NumericBase), CboNumericBase.SelectedIndex))
                NumericBase = (NumericBase)CboNumericBase.SelectedIndex;
            else
                NumericBase = NumericBase.Hexadecimal;
        }

        private void CboRaiderMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Enum.IsDefined(typeof(RaiderMode), CboRaiderMode.SelectedIndex))
                RaiderMode = (RaiderMode)CboRaiderMode.SelectedIndex;
            else
                RaiderMode = RaiderMode.Unhasher;

            ComponentsChanged();
        }

        private void CboEndianness_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Enum.IsDefined(typeof(Endianness), CboEndianness.SelectedIndex))
                UnhashingEndianness = (Endianness)CboEndianness.SelectedIndex;
            else
                UnhashingEndianness = Endianness.LittleEndian;
        }

        private void CboHashTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            var hashType = HashType.Bin;
            if (Enum.IsDefined(typeof(HashType), CboHashTypes.SelectedIndex))
                hashType = (HashType)CboHashTypes.SelectedIndex;

            HashFactory = HashFactory.GetHashType(hashType);
        }

        private void CboNumericBaseLst_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Enum.IsDefined(typeof(NumericBase), CboNumericBaseLst.SelectedIndex))
                NumericBaseLst = (NumericBase)CboNumericBaseLst.SelectedIndex;
            else
                NumericBaseLst = NumericBase.Hexadecimal;
        }

        private void CboForceHashListCase_SelectedIndexChanged(object sender, EventArgs e)
        {
            var caseOption = CaseOptions.None;
            if (Enum.IsDefined(typeof(CaseOptions), CboForceHashListCase.SelectedIndex))
                caseOption = (CaseOptions)CboForceHashListCase.SelectedIndex;

            CaseFactory = CaseFactory.GetCaseType(caseOption);
        }


        private void Search(bool forward)
        {
            if (ResultsList.Rows.Count <= 0)
                return;

            if (string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                LstUnhashed.SelectedIndices.Clear();
                return;
            }

            var selected = LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1;
            var row = ResultsList.Find(TxtSearch.Text, SearchOptionStringComparasion, selected, forward);

            if (row < 0)
                return;

            RefreshListRows(row, true);
            LstUnhashed.Focus();
        }

        private void BtnSearchPrevious_Click(object sender, EventArgs e)
        {
            Search(false);
        }

        private void BtnSearchNext_Click(object sender, EventArgs e)
        {
            Search(true);
        }


        private void BtnSearchAll_Click(object sender, EventArgs e)
        {
            var listOfItems = ResultsList.FindAll(TxtSearch.Text, SearchOptionStringComparasion);

            if (listOfItems.Any())
            {
                RefreshListRows(-1, false);

                LstUnhashed.BeginUpdate();

                foreach (var item in listOfItems)
                {
                    LstUnhashed.SelectedIndices.Add(item);
                }

                LstUnhashed.EnsureVisible(listOfItems[0]);
                LstUnhashed.EndUpdate();
            }
            LstUnhashed.Focus();
        }

        private void ChkGroupByHashes_CheckedChanged(object sender, EventArgs e)
        {
            ChkSeparateUnmatching.Enabled = ChkGroupByHashes.Checked;
            ChkIgnoreUnmatching.Enabled = ChkGroupByHashes.Checked;
        }

        private void ChkCaseSensitive_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkCaseSensitive.Checked)
                SearchOptionStringComparasion = StringComparison.Ordinal;
            else
                SearchOptionStringComparasion = StringComparison.OrdinalIgnoreCase;
        }

        private void BtnResetFormat_Click(object sender, EventArgs e)
        {
            TxtExportFormat.Text = "0x(HASH) - (STRING)";
        }

        private void BtnExportHashes_Click(object sender, EventArgs e)
        {
            var dataToExport = ChkExportSelectedOnly.Checked ? ResultsList.GetExportLines(LstUnhashed.SelectedIndices.Cast<int>()) : ResultsList.GetExportLines();
            if (dataToExport.Any())
            {
                using var saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllLines(saveFileDialog.FileName, dataToExport);

                    if (MessageBox.Show($"List exported to file:{Environment.NewLine}{Path.GetFileName(saveFileDialog.FileName)}{Environment.NewLine}Do you want to open it?",
                        "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            else
            {
                MessageBox.Show("No hashes to export.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateList_Click(object sender, EventArgs e)
        {
            ChangedResultsSource();
        }

        private void LstUnhashed_KeyDown(object sender, KeyEventArgs e)
        {
            if (LstUnhashed.SelectedIndices.Count <= 0)
                return;

            if (e.Control == true && e.KeyCode == System.Windows.Forms.Keys.C)
            {
                CopyToClipboard(ResultsList.GetExportLines(LstUnhashed.SelectedIndices.Cast<int>()));
                return;
            }

            var row = LstUnhashed.FocusedItem?.Index ?? LstUnhashed.SelectedIndices[0];

            if (row >= ResultsList.Rows.Count)
                return;

            switch (e.KeyCode)
            {
                case System.Windows.Forms.Keys.Right:
                    if (ResultsList.Expand(row))
                    {
                        RefreshListRows(row, true);
                        e.Handled = true;
                    }
                    break;
                case System.Windows.Forms.Keys.Left:
                    if (ResultsList.Collapse(row, out var headerRow))
                    {
                        RefreshListRows(headerRow, true);
                        e.Handled = true;
                    }
                    break;
                case System.Windows.Forms.Keys.Enter:
                    if (ResultsList.Toggle(row))
                    {
                        RefreshListRows(row, true);
                        e.Handled = true;
                    }
                    break;
                default:
                    break;
            }
        }

        private void ComponentsChanged()
        {
            if (BruteforceTaskNotFinished())
                return;

            BtnStartStop.Text = "Start";
            MenuImportConfigurationToolStripMenuItem.Enabled = true;
            MenuLoadUnresolvedHashesToolStripMenuItem.Enabled = true;
            BtnClear.Enabled = true;
            CreateMergedKeysFileToolStripMenuItem.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked;
            CboRaiderMode.Enabled = true;
            CboHashTypes.Enabled = true;

            if (TabLoadOptions.SelectedTab == TabLoadOptions.TabPages["TabPageFromFile"])
            {
                BtnLoadFile.Enabled = true;
                TxtLoadFromText.Enabled = false;
                TxtPrefixes.Enabled = false;
                TxtVariations.Enabled = false;
                TxtSuffixes.Enabled = false;
                NumericMinVariations.Enabled = false;
                NumericMaxVariations.Enabled = false;
                NumericProcessorsCount.Enabled = false;
                TxtWordsBetweenVariations.Enabled = false;
                ChkTryToBruteforce.Enabled = false;
                ChkBruteforceWithRepetition.Enabled = false;
                CboNumericBase.Enabled = false;

                if (RaiderMode == RaiderMode.Unhasher)
                {
                    ChkUseMainKeys.Enabled = !ChkUseMergedKeys.Checked;
                    ChkUseUserKeys.Enabled = !ChkUseMergedKeys.Checked;
                    ChkUseMergedKeys.Enabled = true;
                    TxtFileStartOffset.Enabled = true;
                    TxtFileEndOffset.Enabled = true;
                    TxtFileReadHashes.Enabled = true;
                    TxtFileSkipHashes.Enabled = true;
                    CboEndianness.Enabled = true;
                    CboForceHashListCase.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked;
                    ChkKeepKeyFilesLoaded.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked;
                    BtnReloadKeyFiles.Enabled = ChkKeepKeyFilesLoaded.Enabled && ChkKeepKeyFilesLoaded.Checked && KeysCache.IsLoaded;
                }
                else
                {
                    ChkUseMainKeys.Enabled = false;
                    ChkUseUserKeys.Enabled = false;
                    ChkUseMergedKeys.Enabled = false;
                    TxtFileStartOffset.Enabled = false;
                    TxtFileEndOffset.Enabled = false;
                    TxtFileReadHashes.Enabled = false;
                    TxtFileSkipHashes.Enabled = false;
                    CboEndianness.Enabled = false;
                    CboForceHashListCase.Enabled = false;
                    ChkKeepKeyFilesLoaded.Enabled = false;
                    BtnReloadKeyFiles.Enabled = false;
                }
            }
            else
            {
                TxtFileStartOffset.Enabled = false;
                TxtFileEndOffset.Enabled = false;
                BtnLoadFile.Enabled = false;
                TxtFileReadHashes.Enabled = false;
                TxtFileSkipHashes.Enabled = false;
                TxtLoadFromText.Enabled = true;
                TxtPrefixes.Enabled = false;
                TxtVariations.Enabled = false;
                TxtSuffixes.Enabled = false;
                NumericMinVariations.Enabled = false;
                NumericMaxVariations.Enabled = false;
                NumericProcessorsCount.Enabled = false;
                TxtWordsBetweenVariations.Enabled = false;
                ChkBruteforceWithRepetition.Enabled = false;

                if (RaiderMode == RaiderMode.Unhasher)
                {
                    ChkUseMainKeys.Enabled = !ChkUseMergedKeys.Checked;
                    ChkUseUserKeys.Enabled = !ChkUseMergedKeys.Checked;
                    ChkUseMergedKeys.Enabled = true;
                    ChkTryToBruteforce.Enabled = true;
                    CboEndianness.Enabled = true;
                    CboNumericBase.Enabled = true;
                    CboForceHashListCase.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked;
                    ChkKeepKeyFilesLoaded.Enabled = ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked;
                    BtnReloadKeyFiles.Enabled = ChkKeepKeyFilesLoaded.Enabled && ChkKeepKeyFilesLoaded.Checked && KeysCache.IsLoaded;

                    BruteForceChecked();
                }
                else
                {
                    ChkUseMainKeys.Enabled = false;
                    ChkUseUserKeys.Enabled = false;
                    ChkUseMergedKeys.Enabled = false;
                    ChkTryToBruteforce.Enabled = false;
                    CboEndianness.Enabled = false;
                    CboNumericBase.Enabled = false;
                    CboForceHashListCase.Enabled = false;
                    ChkKeepKeyFilesLoaded.Enabled = false;
                    BtnReloadKeyFiles.Enabled = false;
                }
            }
        }

        private void ChkTryToBruteforce_CheckedChanged(object sender, EventArgs e)
        {
            BruteForceChecked();
        }

        private void BruteForceChecked()
        {
            TxtPrefixes.Enabled = ChkTryToBruteforce.Checked;
            TxtVariations.Enabled = ChkTryToBruteforce.Checked;
            TxtSuffixes.Enabled = ChkTryToBruteforce.Checked;
            NumericMinVariations.Enabled = ChkTryToBruteforce.Checked;
            NumericMaxVariations.Enabled = ChkTryToBruteforce.Checked;
            NumericProcessorsCount.Enabled = ChkTryToBruteforce.Checked;
            TxtWordsBetweenVariations.Enabled = ChkTryToBruteforce.Checked;
            ChkBruteforceWithRepetition.Enabled = ChkTryToBruteforce.Checked;

        }

        private void DisableComponentsDuringBruteforce()
        {
            BtnStartStop.Text = "Stop";

            MenuImportConfigurationToolStripMenuItem.Enabled = false;
            MenuLoadUnresolvedHashesToolStripMenuItem.Enabled = false;
            BtnLoadFile.Enabled = false;
            TxtFileStartOffset.Enabled = false;
            TxtFileEndOffset.Enabled = false;
            TxtFileReadHashes.Enabled = false;
            TxtFileSkipHashes.Enabled = false;
            TxtLoadFromText.Enabled = false;
            BtnClear.Enabled = false;
            TxtPrefixes.Enabled = false;
            TxtVariations.Enabled = false;
            TxtSuffixes.Enabled = false;
            NumericMinVariations.Enabled = false;
            NumericMaxVariations.Enabled = false;
            NumericProcessorsCount.Enabled = false;
            TxtWordsBetweenVariations.Enabled = false;
            CreateMergedKeysFileToolStripMenuItem.Enabled = false;
            ChkUseMainKeys.Enabled = false;
            ChkUseUserKeys.Enabled = false;
            ChkUseMergedKeys.Enabled = false;
            ChkBruteforceWithRepetition.Enabled = false;
            ChkTryToBruteforce.Enabled = false;
            CboHashTypes.Enabled = false;
            CboEndianness.Enabled = false;
            CboForceHashListCase.Enabled = false;
            ChkKeepKeyFilesLoaded.Enabled = false;
            BtnReloadKeyFiles.Enabled = false;
            CboRaiderMode.Enabled = false;
            CboNumericBase.Enabled = false;
        }

        private void MenuImportConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var fileDialog = new OpenFileDialog();
            fileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var r = new StreamReader(fileDialog.FileName))
                    {
                        var json = r.ReadToEnd();
                        var importedData = JsonSerializer.Deserialize<RaiderConfiguration>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        if (importedData == null)
                            return;

                        if (ImportedConfigurationReleasesKeysCache(importedData) &&
                            MessageBox.Show($"The imported configuration changes the key files options, so the key files kept in memory will be released and read again on the next run.{Environment.NewLine}Do you want to continue?",
                            "Import configuration", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                            return;

                        NumericMinVariations.Value = GetValidValue(NumericMinVariations, importedData.MinVariations);
                        NumericMaxVariations.Value = GetValidValue(NumericMaxVariations, importedData.MaxVariations);
                        NumericProcessorsCount.Value = GetValidValue(NumericProcessorsCount, importedData.ProcessorsCount);
                        CboNumericBase.SelectedIndex = GetValidIndex(CboNumericBase, importedData.NumericBase);
                        ChkBruteforceWithRepetition.Checked = importedData.WithRepetition ?? ChkBruteforceWithRepetition.Checked;
                        CboEndianness.SelectedIndex = GetValidIndex(CboEndianness, importedData.Endianess);
                        CboHashTypes.SelectedIndex = GetValidIndex(CboHashTypes, importedData.HashType);
                        ChkTryToBruteforce.Checked = importedData.TryToBruteforce ?? ChkTryToBruteforce.Checked;
                        _isImportingConfiguration = true;

                        try
                        {
                            ChkUseMainKeys.Checked = importedData.UseMainKeys ?? ChkUseMainKeys.Checked;
                            ChkUseUserKeys.Checked = importedData.UseUserKeys ?? ChkUseUserKeys.Checked;
                            ChkUseMergedKeys.Checked = importedData.UseMergedKeys ?? ChkUseMergedKeys.Checked;
                            ChkKeepKeyFilesLoaded.Checked = importedData.KeepKeyFilesLoaded ?? ChkKeepKeyFilesLoaded.Checked;
                        }
                        finally
                        {
                            _isImportingConfiguration = false;
                        }
                        CboForceHashListCase.SelectedIndex = GetValidIndex(CboForceHashListCase, importedData.ForceHashListCase);

                        CboRaiderMode.SelectedIndex = GetValidIndex(CboRaiderMode, importedData.RaiderMode);

                        if (importedData.LoadOptionsTab >= 0 && importedData.LoadOptionsTab < TabLoadOptions.TabCount)
                            TabLoadOptions.SelectedIndex = importedData.LoadOptionsTab.Value;

                        if (!string.IsNullOrWhiteSpace(importedData.FilePath))
                        {
                            if (File.Exists(importedData.FilePath))
                                LoadFile(importedData.FilePath);
                            else
                                SetStatus($"File from the imported configuration was not found: {importedData.FilePath}");
                        }

                        if (!string.IsNullOrWhiteSpace(importedData.FileStartOffset))
                            TxtFileStartOffset.Text = importedData.FileStartOffset;

                        if (!string.IsNullOrWhiteSpace(importedData.FileEndOffset))
                            TxtFileEndOffset.Text = importedData.FileEndOffset;

                        if (!string.IsNullOrWhiteSpace(importedData.FileReadHashes))
                            TxtFileReadHashes.Text = importedData.FileReadHashes;

                        if (!string.IsNullOrWhiteSpace(importedData.FileSkipHashes))
                            TxtFileSkipHashes.Text = importedData.FileSkipHashes;

                        if (!string.IsNullOrWhiteSpace(importedData.Prefixes))
                            TxtPrefixes.Text = importedData.Prefixes;

                        if (!string.IsNullOrWhiteSpace(importedData.Suffixes))
                            TxtSuffixes.Text = importedData.Suffixes;

                        if (!string.IsNullOrWhiteSpace(importedData.WordsBetweenVariations))
                            TxtWordsBetweenVariations.Text = importedData.WordsBetweenVariations;

                        if (!string.IsNullOrWhiteSpace(importedData.Variations))
                            TxtVariations.Text = importedData.Variations;

                        if (!string.IsNullOrWhiteSpace(importedData.LoadedFromText))
                            TxtLoadFromText.Text = importedData.LoadedFromText;

                        ComponentsChanged();
                    }
                }
                catch (Exception ex)
                {
                    ShowException(ex);
                }
            }
        }

        private bool ImportedConfigurationReleasesKeysCache(RaiderConfiguration importedData)
        {
            if (!ChkKeepKeyFilesLoaded.Checked || !KeysCache.IsLoaded)
                return false;

            return !(importedData.KeepKeyFilesLoaded ?? true) ||
                (importedData.UseMainKeys ?? ChkUseMainKeys.Checked) != ChkUseMainKeys.Checked ||
                (importedData.UseUserKeys ?? ChkUseUserKeys.Checked) != ChkUseUserKeys.Checked ||
                (importedData.UseMergedKeys ?? ChkUseMergedKeys.Checked) != ChkUseMergedKeys.Checked;
        }

        private static decimal GetValidValue(NumericUpDown numeric, decimal? value)
        {
            return Math.Clamp(value ?? numeric.Value, numeric.Minimum, numeric.Maximum);
        }

        private static int GetValidIndex(ComboBox comboBox, int? index)
        {
            return index >= 0 && index < comboBox.Items.Count ? index.Value : comboBox.SelectedIndex;
        }

        private void MenuExportConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var fields = new string[] { TxtPrefixes.Text, TxtSuffixes.Text, TxtWordsBetweenVariations.Text, TxtVariations.Text, TxtLoadFromText.Text, FilePath };
            if (!fields.All(t => string.IsNullOrEmpty(t)))
            {
                var dataToExport = new RaiderConfiguration
                {
                    Prefixes = TxtPrefixes.Text,
                    Suffixes = TxtSuffixes.Text,
                    WordsBetweenVariations = TxtWordsBetweenVariations.Text,
                    Variations = TxtVariations.Text,
                    LoadedFromText = TxtLoadFromText.Text,
                    MinVariations = NumericMinVariations.Value,
                    MaxVariations = NumericMaxVariations.Value,
                    ProcessorsCount = NumericProcessorsCount.Value,
                    NumericBase = CboNumericBase.SelectedIndex,
                    WithRepetition = ChkBruteforceWithRepetition.Checked,
                    Endianess = CboEndianness.SelectedIndex,
                    HashType = CboHashTypes.SelectedIndex,
                    TryToBruteforce = ChkTryToBruteforce.Checked,
                    UseMainKeys = ChkUseMainKeys.Checked,
                    UseUserKeys = ChkUseUserKeys.Checked,
                    UseMergedKeys = ChkUseMergedKeys.Checked,
                    KeepKeyFilesLoaded = ChkKeepKeyFilesLoaded.Checked,
                    ForceHashListCase = CboForceHashListCase.SelectedIndex,
                    LoadOptionsTab = TabLoadOptions.SelectedIndex,
                    RaiderMode = CboRaiderMode.SelectedIndex,
                    FilePath = FilePath,
                    FileStartOffset = TxtFileStartOffset.Text,
                    FileEndOffset = TxtFileEndOffset.Text,
                    FileReadHashes = TxtFileReadHashes.Text,
                    FileSkipHashes = TxtFileSkipHashes.Text,
                };

                var dataToExportJson = JsonSerializer.Serialize(dataToExport);

                using var saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "JSON Files (*.json)|*.json";
                saveFileDialog.DefaultExt = "json";
                saveFileDialog.AddExtension = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveFileDialog.FileName, dataToExportJson);

                    if (MessageBox.Show($"Configuration exported to file:{Environment.NewLine}{Path.GetFileName(saveFileDialog.FileName)}{Environment.NewLine}Do you want to open it?",
                        "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            else
            {
                MessageBox.Show("No configuration to export.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuLoadUnresolvedHashesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var defaultValues = HashFactory.IsHash64 ? new List<ulong> { 0x0, 0xFFFFFFFFFFFFFFFF } : new List<ulong> { 0x0, 0xFFFFFFFF };
            var defaultNumericBase = NumericBase.Hexadecimal;
            var defaultEndianness = Endianness.LittleEndian;
            var defaultNumericBaseValues = Numeric.Bases[defaultNumericBase];
            var leadingZeroes = HashFactory.IsHash64 ? defaultNumericBaseValues.L64 : defaultNumericBaseValues.L32;

            var buildKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumericProcessorsCount.Value, ActiveKeysCache);
            var unresolvedKeys = buildKeys.GetUnresolvedKeys()
                .Where(k => !defaultValues.Contains(k.Key))
                .Select(k => "0x" + k.Key.ToBaseString(defaultNumericBaseValues.Base).PadLeft(leadingZeroes, '0'))
                .Distinct();

            TxtLoadFromText.Text = string.Join(Environment.NewLine, unresolvedKeys);
            CboEndianness.SelectedIndex = (int)defaultEndianness;
            CboNumericBase.SelectedIndex = (int)defaultNumericBase;
            TabLoadOptions.SelectedIndex = 1;
        }
    }
}
