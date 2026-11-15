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
using System.Text;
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
            ComponentsChanged();
            LstUnhashed.ContextMenuStrip = new ContextMenuStrip();
            LstUnhashed.ContextMenuStrip.Opening += LstUnhashedContextMenu_Opening;
            UpdateListColumns();
            ChkBruteforceWithRepetition.Checked = Convert.ToBoolean((int)GenerateOption.WithRepetition);
            ChkCaseSensitive.Checked = new[] { StringComparison.CurrentCulture, StringComparison.InvariantCulture, StringComparison.Ordinal }.Contains(StringComparison.OrdinalIgnoreCase);
            CboForceHashListCase.SelectedIndex = (int)CaseOptions.None;
            CboEndianness.SelectedIndex = (int)Endianness.BigEndian;
            CboHashTypes.SelectedIndex = Array.IndexOf(Enum.GetValues<HashType>(), HashType.Bin);
            CboRaiderMode.SelectedIndex = (int)RaiderMode.Unhasher;
            CboNumericBase.SelectedIndex = (int)NumericBase.Hexadecimal;
            LblTimeElapsed.Text = string.Empty;
            NumProcessorsCount.Maximum = Environment.ProcessorCount;
            NumProcessorsCount.Value = Math.Max(1, Environment.ProcessorCount / 2);

#if DEBUG
            Text += " - Debug";
#endif
        }

        private static void FillComboBox<TEnum>(ComboBox comboBox) where TEnum : struct, Enum
        {
            comboBox.Items.AddRange(Enum.GetValues<TEnum>().Select(c => (object)c.GetDisplayName()).ToArray());
        }

        private HashFactory HashFactory { get; set; }
        private CaseFactory CaseFactory { get; set; }

        private List<RaiderResult> ResultsSource { get; set; } = new List<RaiderResult>();
        private string FilePath { get; set; }
        private GenerateOption GenerateOption { get; set; }
        private Endianness UnhashingEndianness { get; set; }
        private ResultsColumn? SortColumn { get; set; }
        private bool SortDescending { get; set; }
        private HashSet<ResultsColumn> VisibleColumns { get; } = new HashSet<ResultsColumn> { ResultsColumn.Hash, ResultsColumn.Type, ResultsColumn.String };
        private List<ResultsColumn?> DisplayedColumns { get; } = new List<ResultsColumn?>();
        private RaiderMode RaiderMode { get; set; }
        private NumericBase NumericBase { get; set; }
        private NumericBase NumericBaseLst { get; set; }
        private bool ReverseHashes { get; set; }
        private bool GroupByHashes { get; set; }
        private bool SeparateUnmatching { get; set; }
        private bool IgnoreUnmatching { get; set; }
        private bool IgnoreRepeatedStrings { get; set; }
        private bool ShowUniqueCollidingStrings { get; set; }
        private KeysCache KeysCache { get; } = new KeysCache();
        private ResultsList ResultsList { get; } = new ResultsList();
        private KeysCache ActiveKeysCache => ChkKeepKeyFilesLoaded.Checked ? KeysCache : null;

        private TimeElapsed _timer;
        private bool _isImportingConfiguration;
        private bool _isRevertingCheckBox;
        private bool _isContextMenuFromKeyboard;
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
                            var buildKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumProcessorsCount.Value, ActiveKeysCache);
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
                            if (Convert.ToInt32(NumMinVariations.Text) > Convert.ToInt32(NumMaxVariations.Text))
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
                                TxtPrefixes.Text, TxtSuffixes.Text, TxtVariations.Text, TxtWordsBetweenVariations.Text, NumMinVariations.Value, NumMaxVariations.Value, NumProcessorsCount.Value, MenuUseSimdToolStripMenuItem.Checked, ActiveKeysCache);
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
            CancellationTokenSource?.Dispose();
            CancellationTokenSource = null;

            if (ResultsList.IsSortPending)
                ApplyListSort();

            ReleaseMemory();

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
            LblCollidingStrings.Text = "0";
            ResultsSource = new List<RaiderResult>();
            ReleaseMemory();
        }

        private static void ReleaseMemory()
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);
        }

        private void ChangedListOptions()
        {
            ChangedResultsSource();
            GC.Collect();
        }

        private void ChangedResultsSource()
        {
            var currentSelectedItem = LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1;

            var options = GetResultsListOptions();
            ResultsList.Build(ResultsSource, options);
            _listRebuildTimer.Restart();

            UpdateListColumns();
            UpdateListStats(currentSelectedItem);
        }

        private void AddedToResultsSource(IEnumerable<RaiderResult> results)
        {
            var currentSelectedItem = LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1;

            if (!ResultsList.TryAppend(results, GetResultsListOptions()))
            {
                ChangedResultsSource();
            }
            else if (!ResultsList.IsSortPending)
            {
                UpdateListStats(currentSelectedItem);
            }
            else if (BruteforceTaskNotFinished() && _listRebuildTimer.Elapsed < ListRebuildInterval)
            {
                UpdateStatistics();
                UpdateTimeEllapsed();
            }
            else
            {
                ApplyListSort();
            }
        }

        private void ApplyListSort()
        {
            var currentSelectedItem = LstUnhashed.SelectedIndices.Count > 0 ? LstUnhashed.SelectedIndices[0] : -1;

            ResultsList.ApplySort();
            _listRebuildTimer.Restart();

            UpdateListStats(currentSelectedItem);
        }

        private ResultsListOptions GetResultsListOptions()
        {
            return new ResultsListOptions
            {
                SortColumn = SortColumn,
                SortDescending = SortDescending,
                IgnoreRepeatedStrings = IgnoreRepeatedStrings,
                ShowUniqueCollidingStrings = ShowUniqueCollidingStrings,
                GroupByHashes = GroupByHashes,
                SeparateUnmatching = GroupByHashes && SeparateUnmatching,
                IgnoreUnmatching = GroupByHashes && IgnoreUnmatching,
                ReverseHashes = ReverseHashes,
                NumericBase = NumericBaseLst,
            };
        }

        private void UpdateStatistics()
        {
            var knownHashes = ResultsList.CountOf(HashStatus.Known);
            var unresolvedHashes = ResultsList.CountOf(HashStatus.Unresolved);
            var unknownHashes = ResultsList.CountOf(HashStatus.Unknown);

            LblKnownHashes.Text = knownHashes.ToString();
            LblUnresolvedHashes.Text = unresolvedHashes.ToString();
            LblUnknownHashes.Text = unknownHashes.ToString();
            LblTotalHashes.Text = (knownHashes + unresolvedHashes + unknownHashes).ToString();
            LblCollidingStrings.Text = ResultsList.CollidingStrings.ToString();
        }

        private void UpdateListStats(int currentSelectedItem)
        {
            UpdateStatistics();

            RefreshListRows(Math.Min(currentSelectedItem, ResultsList.Rows.Count - 1), false);

            UpdateTimeEllapsed();
        }

        private void RefreshListRows(int selectedRow, bool ensureVisible)
        {
            LstUnhashed.BeginUpdate();
            LstUnhashed.SelectedIndices.Clear();
            LstUnhashed.VirtualListSize = ResultsList.Rows.Count;

            for (int i = 0; i < DisplayedColumns.Count; i++)
            {
                var width = Math.Max(LstUnhashed.Columns[i].Width, ColumnWidth(DisplayedColumns[i]));

                if (LstUnhashed.Columns[i].Width != width)
                    LstUnhashed.Columns[i].Width = width;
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

        private List<ResultsColumn> GetDataColumns()
        {
            return Enum.GetValues<ResultsColumn>().Where(VisibleColumns.Contains).ToList();
        }

        private void UpdateListColumns()
        {
            var columns = new List<ResultsColumn?> { null };
            columns.AddRange(GetDataColumns().Select(c => (ResultsColumn?)c));

            if (!columns.SequenceEqual(DisplayedColumns))
            {
                LstUnhashed.BeginUpdate();
                LstUnhashed.Columns.Clear();
                DisplayedColumns.Clear();
                DisplayedColumns.AddRange(columns);

                foreach (var column in columns)
                {
                    var width = column == ResultsColumn.String
                        ? Math.Max(ColumnWidth(column), LstUnhashed.ClientSize.Width - LstUnhashed.Columns.Cast<ColumnHeader>().Sum(c => c.Width))
                        : ColumnWidth(column);

                    LstUnhashed.Columns.Add(string.Empty, width);
                }

                LstUnhashed.EndUpdate();
            }

            RefreshColumnHeaders();
        }

        private int ColumnWidth(ResultsColumn? column)
        {
            if (_averageCharWidth == 0)
                _averageCharWidth = TextRenderer.MeasureText("0123456789ABCDEFabcdef_", LstUnhashed.Font).Width / 23.0;

            if (column == null)
            {
                var digits = new string('0', Math.Max(2, ResultsList.Rows.Count.ToString().Length));
                return TextRenderer.MeasureText(GroupByHashes ? $"{digits}* [+] ({digits})" : $"{digits}*", LstUnhashed.Font).Width + 12;
            }

            var headerWidth = TextRenderer.MeasureText(column.Value.GetDisplayName() + " ▲", LstUnhashed.Font).Width + 12;
            var numericBase = Numeric.Bases[NumericBaseLst];

            var contentWidth = column switch
            {
                ResultsColumn.Hash => TextRenderer.MeasureText(NumericBaseLst.GetEnumMemberValue() + new string('0', ResultsList.HasHash64 ? numericBase.L64 : numericBase.L32), LstUnhashed.Font).Width + 12,
                ResultsColumn.Info => (int)(ResultsList.MaxInfoLength * _averageCharWidth) + 12,
                ResultsColumn.String => (int)(ResultsList.MaxStringLength * _averageCharWidth),
                _ => TextRenderer.MeasureText("Unresolved", LstUnhashed.Font).Width + 12,
            };

            return Math.Min(30000, Math.Max(headerWidth, contentWidth));
        }

        private void RefreshColumnHeaders()
        {
            for (int i = 0; i < DisplayedColumns.Count; i++)
            {
                var column = DisplayedColumns[i];

                var text = column == null
                    ? string.Empty
                    : column.Value.GetDisplayName() + (SortColumn == column ? (SortDescending ? " ▼" : " ▲") : string.Empty);

                if (LstUnhashed.Columns[i].Text != text)
                    LstUnhashed.Columns[i].Text = text;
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

            if (ResultsList.TryChangeSort(GetResultsListOptions()))
            {
                RefreshColumnHeaders();
                ApplyListSort();
            }
            else
            {
                ChangedListOptions();
            }
        }

        private void LstUnhashed_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            var cells = new string[DisplayedColumns.Count];

            for (int i = 0; i < cells.Length; i++)
            {
                if (e.ItemIndex >= ResultsList.Rows.Count)
                    cells[i] = string.Empty;
                else if (DisplayedColumns[i] == null)
                    cells[i] = ResultsList.GetRowText(e.ItemIndex);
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
            var isFromKeyboard = _isContextMenuFromKeyboard;
            var oldItems = menu.Items.Cast<ToolStripItem>().ToArray();

            _isContextMenuFromKeyboard = false;
            menu.Items.Clear();
            e.Cancel = false;

            foreach (var item in oldItems)
                item.Dispose();

            if (!isFromKeyboard && point.Y < headerHeight)
            {
                AddListOptionItems(menu.Items);
                return;
            }

            if (ResultsList.Rows.Count > 0)
            {
                var rows = GetSelectedRows();

                if (rows.Length > 0)
                {
                    AddCopyItems(menu, ResultsList.HasGroupHeader(rows));
                    menu.Items.Add(new ToolStripSeparator());
                    menu.Items.Add($"Save selected ({rows.Length})", null, (_, __) => SaveResults(GetSelectedRows()));
                }

                menu.Items.Add("Save all", null, (_, __) => SaveResults(null));
                menu.Items.Add(new ToolStripSeparator());
            }

            var listOptionsItem = new ToolStripMenuItem("List options");
            AddListOptionItems(listOptionsItem.DropDownItems);
            menu.Items.Add(listOptionsItem);
        }

        private void AddListOptionItems(ToolStripItemCollection items)
        {
            foreach (var column in Enum.GetValues<ResultsColumn>())
            {
                var item = new ToolStripMenuItem(column.GetDisplayName()) { Checked = VisibleColumns.Contains(column) };
                item.Click += (_, __) => ToggleListColumn(column);
                items.Add(item);
            }

            items.Add(new ToolStripSeparator());
            AddListOptionItem(items, "Group by hashes", "Group the results of the same hash. Click [+] / [-] in the first column, or press Enter, to expand or collapse a group",
                GroupByHashes, true, () => GroupByHashes = !GroupByHashes);
            AddListOptionItem(items, "Separate unmatching strings", "For hashes with a known string start (from the unresolved keys), move the strings that do not start with it to a separate group of the same hash",
                SeparateUnmatching, GroupByHashes, () => SeparateUnmatching = !SeparateUnmatching);
            AddListOptionItem(items, "Ignore unmatching", "For hashes with a known string start (from the unresolved keys), show only the strings that start with it",
                IgnoreUnmatching, GroupByHashes, () => IgnoreUnmatching = !IgnoreUnmatching);
            AddListOptionItem(items, "Ignore repeated strings", "Show each string only once, even if it appears more than once in the list",
                IgnoreRepeatedStrings, true, () => IgnoreRepeatedStrings = !IgnoreRepeatedStrings);
            AddListOptionItem(items, "Show unique colliding strings", "Show only the known strings of hashes that have two or more different known strings of the same type, each string once per hash",
                ShowUniqueCollidingStrings, true, () => ShowUniqueCollidingStrings = !ShowUniqueCollidingStrings);

            if (VisibleColumns.Contains(ResultsColumn.Hash))
                AddHashFormatItems(items);
        }

        private void AddListOptionItem(ToolStripItemCollection items, string text, string toolTip, bool isChecked, bool enabled, Action toggle)
        {
            var item = new ToolStripMenuItem(text) { Checked = isChecked, Enabled = enabled, ToolTipText = toolTip };
            item.Click += (_, __) =>
            {
                toggle();
                ChangedListOptions();
            };
            items.Add(item);
        }

        private void AddHashFormatItems(ToolStripItemCollection items)
        {
            var baseItem = new ToolStripMenuItem("Hash base");

            foreach (var numericBase in Enum.GetValues<NumericBase>())
            {
                var item = new ToolStripMenuItem($"{numericBase.GetDisplayName()} ({numericBase.GetEnumMemberValue()})") { Checked = NumericBaseLst == numericBase };
                item.Click += (_, __) =>
                {
                    NumericBaseLst = numericBase;
                    HashFormatChanged();
                };
                baseItem.DropDownItems.Add(item);
            }

            var reverseItem = new ToolStripMenuItem("Reverse hashes") { Checked = ReverseHashes, ToolTipText = "Show the hashes with their bytes reversed" };
            reverseItem.Click += (_, __) =>
            {
                ReverseHashes = !ReverseHashes;
                HashFormatChanged();
            };

            items.Add(new ToolStripSeparator());
            items.Add(baseItem);
            items.Add(reverseItem);
        }

        private void HashFormatChanged()
        {
            DisplayedColumns.Clear();
            ChangedListOptions();
        }

        private void AddCopyItems(ContextMenuStrip menu, bool hasGroupHeader)
        {
            AddCopyItem(menu, "Copy rows", rows => ResultsList.GetLines(rows, GetDataColumns()));

            foreach (var column in DisplayedColumns)
            {
                switch (column)
                {
                    case ResultsColumn.Hash:
                        AddCopyItem(menu, "Copy hashes", ResultsList.GetHashes);
                        break;
                    case ResultsColumn.Type:
                        AddCopyItem(menu, "Copy types", ResultsList.GetTypes);
                        break;
                    case ResultsColumn.String:
                        if (hasGroupHeader)
                        {
                            AddCopyItem(menu, "Copy string (header only)", ResultsList.GetHeaderStrings);
                            AddCopyItem(menu, "Copy strings (all from the group)", ResultsList.GetGroupStrings);
                            AddCopyItem(menu, "Copy strings joined ( / )", ResultsList.GetJoinedGroupStrings);
                        }
                        else
                            AddCopyItem(menu, "Copy strings", ResultsList.GetStrings);
                        break;
                    case ResultsColumn.Status:
                        AddCopyItem(menu, "Copy statuses", ResultsList.GetStatuses);
                        break;
                    case ResultsColumn.Info:
                        AddCopyItem(menu, "Copy infos", ResultsList.GetInfos);
                        break;
                    default:
                        break;
                }
            }
        }

        private void SaveResults(int[] rows)
        {
            var columns = GetDataColumns();
            var missingColumns = new[] { ResultsColumn.Hash, ResultsColumn.Type, ResultsColumn.String }.Where(c => !columns.Contains(c)).ToList();

            if (missingColumns.Count > 0)
            {
                var losses = missingColumns.Select(c => "- " + c.GetDisplayName() + ": " + c switch
                {
                    ResultsColumn.Hash => "the unresolved and unknown hashes can't be loaded back",
                    ResultsColumn.Type => "the file can't be loaded back",
                    _ => "the strings and known starts are lost",
                });

                if (MessageBox.Show($"Only the displayed columns are saved, and these are hidden:{Environment.NewLine}{string.Join(Environment.NewLine, losses)}{Environment.NewLine}Do you want to continue?",
                    "Save results", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
                    return;
            }

            using var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            var savedLines = 0;

            using (var writer = new StreamWriter(saveFileDialog.FileName, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(ResultsFile.Header(columns));

                foreach (var line in ResultsList.EnumerateLines(rows ?? Enumerable.Range(0, ResultsList.Rows.Count), columns))
                {
                    writer.WriteLine(line);
                    savedLines++;
                }
            }

            if (MessageBox.Show($"{savedLines} results saved to file:{Environment.NewLine}{Path.GetFileName(saveFileDialog.FileName)}{Environment.NewLine}Do you want to open it?",
                "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = saveFileDialog.FileName,
                    UseShellExecute = true
                })?.Dispose();
            }
        }

        private void AddCopyItem(ContextMenuStrip menu, string text, Func<int[], List<string>> getLines)
        {
            menu.Items.Add(text, null, (_, __) => CopyToClipboard(getLines(GetSelectedRows())));
        }

        private int[] GetSelectedRows()
        {
            var rows = new int[LstUnhashed.SelectedIndices.Count];
            LstUnhashed.SelectedIndices.CopyTo(rows, 0);
            return rows;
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
                    ChangedListOptions();
                    return;
                }
            }
            else
            {
                VisibleColumns.Add(column);
            }

            UpdateListColumns();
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

                var getAllKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumProcessorsCount.Value);
                var keysFileCreated = getAllKeys.WriteKeysToFile();
                ReleaseMemory();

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

        private void NumMinVariations_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumMinVariations.Text))
                NumMinVariations.Text = "0";
        }

        private void NumMaxVariations_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumMaxVariations.Text))
                NumMaxVariations.Text = "1";
        }


        private void NumProcessorsCount_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumProcessorsCount.Text))
                NumProcessorsCount.Text = "1";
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
            ReleaseMemory();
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
            var hashTypes = Enum.GetValues<HashType>();
            var hashType = CboHashTypes.SelectedIndex >= 0 && CboHashTypes.SelectedIndex < hashTypes.Length ? hashTypes[CboHashTypes.SelectedIndex] : HashType.Bin;

            HashFactory = HashFactory.GetHashType(hashType);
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

        private void ChkCaseSensitive_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkCaseSensitive.Checked)
                SearchOptionStringComparasion = StringComparison.Ordinal;
            else
                SearchOptionStringComparasion = StringComparison.OrdinalIgnoreCase;
        }

        private void LstUnhashed_KeyDown(object sender, KeyEventArgs e)
        {
            _isContextMenuFromKeyboard = e.KeyCode == System.Windows.Forms.Keys.Apps || (e.Shift && e.KeyCode == System.Windows.Forms.Keys.F10);

            if (LstUnhashed.SelectedIndices.Count <= 0)
                return;

            if (e.Control == true && e.KeyCode == System.Windows.Forms.Keys.C)
            {
                CopyToClipboard(ResultsList.GetLines(GetSelectedRows(), GetDataColumns()));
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
            MenuLoadResultsToolStripMenuItem.Enabled = true;
            MenuLoadUnresolvedHashesToolStripMenuItem.Enabled = true;
            MenuUseSimdToolStripMenuItem.Enabled = true;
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
                NumMinVariations.Enabled = false;
                NumMaxVariations.Enabled = false;
                NumProcessorsCount.Enabled = false;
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
                NumMinVariations.Enabled = false;
                NumMaxVariations.Enabled = false;
                NumProcessorsCount.Enabled = false;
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
            NumMinVariations.Enabled = ChkTryToBruteforce.Checked;
            NumMaxVariations.Enabled = ChkTryToBruteforce.Checked;
            NumProcessorsCount.Enabled = ChkTryToBruteforce.Checked;
            TxtWordsBetweenVariations.Enabled = ChkTryToBruteforce.Checked;
            ChkBruteforceWithRepetition.Enabled = ChkTryToBruteforce.Checked;

        }

        private void DisableComponentsDuringBruteforce()
        {
            BtnStartStop.Text = "Stop";

            MenuImportConfigurationToolStripMenuItem.Enabled = false;
            MenuLoadResultsToolStripMenuItem.Enabled = false;
            MenuLoadUnresolvedHashesToolStripMenuItem.Enabled = false;
            MenuUseSimdToolStripMenuItem.Enabled = false;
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
            NumMinVariations.Enabled = false;
            NumMaxVariations.Enabled = false;
            NumProcessorsCount.Enabled = false;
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

                        NumMinVariations.Value = GetValidValue(NumMinVariations, importedData.MinVariations);
                        NumMaxVariations.Value = GetValidValue(NumMaxVariations, importedData.MaxVariations);
                        NumProcessorsCount.Value = GetValidValue(NumProcessorsCount, importedData.ProcessorsCount);
                        CboNumericBase.SelectedIndex = GetValidIndex(CboNumericBase, importedData.NumericBase);
                        ChkBruteforceWithRepetition.Checked = importedData.WithRepetition ?? ChkBruteforceWithRepetition.Checked;
                        CboEndianness.SelectedIndex = GetValidIndex(CboEndianness, importedData.Endianess);
                        CboHashTypes.SelectedIndex = GetValidIndex(CboHashTypes, importedData.HashType);
                        ChkTryToBruteforce.Checked = importedData.TryToBruteforce ?? ChkTryToBruteforce.Checked;
                        MenuUseSimdToolStripMenuItem.Checked = importedData.UseSimd ?? MenuUseSimdToolStripMenuItem.Checked;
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
                    MinVariations = NumMinVariations.Value,
                    MaxVariations = NumMaxVariations.Value,
                    ProcessorsCount = NumProcessorsCount.Value,
                    NumericBase = CboNumericBase.SelectedIndex,
                    WithRepetition = ChkBruteforceWithRepetition.Checked,
                    Endianess = CboEndianness.SelectedIndex,
                    HashType = CboHashTypes.SelectedIndex,
                    TryToBruteforce = ChkTryToBruteforce.Checked,
                    UseSimd = MenuUseSimdToolStripMenuItem.Checked,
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
                    File.WriteAllText(saveFileDialog.FileName, dataToExportJson, new UTF8Encoding(true));

                    if (MessageBox.Show($"Configuration exported to file:{Environment.NewLine}{Path.GetFileName(saveFileDialog.FileName)}{Environment.NewLine}Do you want to open it?",
                        "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        })?.Dispose();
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

            var buildKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumProcessorsCount.Value, ActiveKeysCache);
            var unresolvedKeys = buildKeys.GetUnresolvedKeys()
                .Where(k => k.Status == HashStatus.Unresolved && !defaultValues.Contains(k.Hash))
                .Select(k => defaultNumericBase.GetEnumMemberValue() + k.Hash.ToBaseString(defaultNumericBaseValues.Base).PadLeft(leadingZeroes, '0'))
                .Distinct();

            TxtLoadFromText.Text = string.Join(Environment.NewLine, unresolvedKeys);
            CboEndianness.SelectedIndex = (int)defaultEndianness;
            CboNumericBase.SelectedIndex = (int)defaultNumericBase;
            TabLoadOptions.SelectedIndex = 1;
        }

        private void MenuLoadResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            fileDialog.Multiselect = true;

            if (fileDialog.ShowDialog() != DialogResult.OK)
                return;

            var summary = new ResultsFileSummary();
            var results = new List<RaiderResult>();

            try
            {
                foreach (var file in fileDialog.FileNames)
                    results.AddRange(ResultsFile.Read(File.ReadLines(file), NumericBaseLst, ReverseHashes, summary));
            }
            catch (Exception ex)
            {
                ShowException(ex);
                return;
            }

            ResultsSource.AddRange(results);
            AddedToResultsSource(results);
            ReleaseMemory();

            var message = $"{summary.Results} results loaded from {summary.Lines} lines in {fileDialog.FileNames.Length} file(s).";

            if (summary.KnownStarts > 0)
                message += $"{Environment.NewLine}{summary.KnownStarts} lines have a string that doesn't match their hash and were loaded as known starts.";

            if (summary.Skipped.Count > 0)
                message += $"{Environment.NewLine}{Environment.NewLine}Skipped lines:{Environment.NewLine}" + string.Join(Environment.NewLine, summary.Skipped.Select(c => $"- {c.Value} {c.Key.GetDisplayName()}"));

            MessageBox.Show(message, "Load results", MessageBoxButtons.OK, summary.Skipped.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }
    }
}
