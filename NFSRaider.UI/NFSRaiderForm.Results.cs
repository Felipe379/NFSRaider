using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NFSRaider.UI
{
    public partial class NFSRaiderForm
    {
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
                UpdateTimeElapsed();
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
                HiddenHashTypes = HiddenHashTypes,
                HiddenStatuses = new HashSet<HashStatus>(HiddenStatuses),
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

            UpdateTimeElapsed();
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

        private void LstUnhashed_ClientSizeChanged(object sender, EventArgs e)
        {
            var index = DisplayedColumns.IndexOf(ResultsColumn.String);
            if (index < 0 || index >= LstUnhashed.Columns.Count)
                return;

            var otherColumnsWidth = LstUnhashed.Columns.Cast<ColumnHeader>().Where((_, i) => i != index).Sum(c => c.Width);
            LstUnhashed.Columns[index].Width = Math.Max(ColumnWidth(ResultsColumn.String), LstUnhashed.ClientSize.Width - otherColumnsWidth);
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

                if (GroupByHashes)
                {
                    if (rows.Any(c => ResultsList.Rows[c].Group.IsExpandable))
                    {
                        menu.Items.Add("Expand selected groups", null, (_, __) => SetSelectedExpanded(true));
                        menu.Items.Add("Collapse selected groups", null, (_, __) => SetSelectedExpanded(false));
                    }

                    menu.Items.Add("Expand all groups", null, (_, __) => SetAllExpanded(true));
                    menu.Items.Add("Collapse all groups", null, (_, __) => SetAllExpanded(false));
                    menu.Items.Add(new ToolStripSeparator());
                }
            }

            var listOptionsItem = new ToolStripMenuItem("List options");
            AddListOptionItems(listOptionsItem.DropDownItems);
            menu.Items.Add(listOptionsItem);
        }

        private void SetSelectedExpanded(bool expand)
        {
            if (ResultsList.SetExpanded(GetSelectedRows(), expand, out var headerRow))
                RefreshListRows(headerRow, true);
        }

        private void SetAllExpanded(bool expand)
        {
            if (ResultsList.SetAllExpanded(expand))
                RefreshListRows(-1, false);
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
            AddFilterItems(items);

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

        private void AddFilterItems(ToolStripItemCollection items)
        {
            var hashTypesItem = new ToolStripMenuItem("Hash types");

            foreach (var hashType in Enum.GetValues<HashType>())
            {
                var item = new ToolStripMenuItem(hashType.GetDisplayName()) { Checked = (HiddenHashTypes & hashType) == 0 };
                item.Click += (_, __) =>
                {
                    HiddenHashTypes ^= hashType;
                    ChangedListOptions();
                };
                hashTypesItem.DropDownItems.Add(item);
            }

            var statusesItem = new ToolStripMenuItem("Statuses");

            foreach (var status in Enum.GetValues<HashStatus>())
            {
                var item = new ToolStripMenuItem(status.GetDisplayName()) { Checked = !HiddenStatuses.Contains(status) };
                item.Click += (_, __) =>
                {
                    if (!HiddenStatuses.Remove(status))
                        HiddenStatuses.Add(status);

                    ChangedListOptions();
                };
                statusesItem.DropDownItems.Add(item);
            }

            items.Add(new ToolStripSeparator());
            items.Add(hashTypesItem);
            items.Add(statusesItem);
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
            var row = ResultsList.Find(TxtSearch.Text, SearchOptionStringComparison, selected, forward);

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
            var listOfItems = ResultsList.FindAll(TxtSearch.Text, SearchOptionStringComparison);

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
                SearchOptionStringComparison = StringComparison.Ordinal;
            else
                SearchOptionStringComparison = StringComparison.OrdinalIgnoreCase;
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
