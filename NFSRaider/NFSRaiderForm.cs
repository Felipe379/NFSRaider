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
using System.Diagnostics;
using System.IO;
using System.Linq;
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
            UpdateControlsState();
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
            Status = LblStatus.Text;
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
        private string Status { get; set; }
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
        private HashType HiddenHashTypes { get; set; }
        private HashSet<HashStatus> HiddenStatuses { get; } = new HashSet<HashStatus>();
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

        private StringComparison SearchOptionStringComparison { get; set; } = StringComparison.OrdinalIgnoreCase;

        private CancellationTokenSource CancellationTokenSource { get; set; }
        private Task BruteforceTask { get; set; }
        private bool BruteforceTaskNotFinished() => BruteforceTask?.Status != null && !new[] { TaskStatus.Faulted, TaskStatus.Canceled, TaskStatus.RanToCompletion }.Contains(BruteforceTask.Status);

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
                UpdateTimeElapsed();
                MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                _timer.Resume();
            }));
        }

        public void UpdateProgressDuringBruteforce(long testedCandidates, double totalCandidates)
        {
            Invoke((MethodInvoker)(() =>
            {
                if (totalCandidates > 0)
                    ShowStatus($"Bruteforce progress: {Math.Min(1, testedCandidates / totalCandidates):P2} ({testedCandidates:N0} of {totalCandidates:N0} candidates)");

                UpdateTimeElapsed();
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
            Status = text;
            ShowStatus(text);
        }

        private void ShowStatus(string text)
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
                if (IsFromFileTab)
                    await RaidFromFile();
                else if (RaiderMode == RaiderMode.Unhasher)
                    await UnhashFromText();
                else if (RaiderMode == RaiderMode.Hasher)
                    await HashFromText();
            }
            catch (Exception ex)
            {
                UpdateControlsState();
                ShowException(ex);
            }
        }

        private async Task RaidFromFile()
        {
            var message = string.Empty;
            var startOffset = 0L;
            var endOffset = 0L;
            var readHashes = 0;
            var skipHashes = 0;

            if (string.IsNullOrWhiteSpace(FilePath) || !File.Exists(FilePath))
                message += $"- File not found.{Environment.NewLine}";

            if (!(ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked))
                message += $"- You must either use the keys files or try to bruteforce.{Environment.NewLine}";

            if (RaiderMode == RaiderMode.Unhasher)
            {
                if (!Numeric.TryParseOffset(TxtFileStartOffset.Text, out startOffset))
                    message += $"- Start offset must be a positive decimal number or a hexadecimal number starting with 0x.{Environment.NewLine}";

                if (!Numeric.TryParseOffset(TxtFileEndOffset.Text, out endOffset))
                    message += $"- End offset must be a positive decimal number or a hexadecimal number starting with 0x.{Environment.NewLine}";

                if (!int.TryParse(TxtFileReadHashes.Text, out readHashes) || readHashes < 0)
                    message += $"- Read hashes must be a number equal or greater than zero.{Environment.NewLine}";

                if (!int.TryParse(TxtFileSkipHashes.Text, out skipHashes) || skipHashes < 0)
                    message += $"- Skip hashes must be a number equal or greater than zero.{Environment.NewLine}";
            }

            if (ShowValidationErrors(message))
                return;

            Action<List<RaiderResult>, CancellationToken> raid;

            if (RaiderMode == RaiderMode.Unhasher)
            {
                var buildKeys = new BuildKeys(HashFactory, CaseFactory, ChkUseMainKeys.Checked, ChkUseUserKeys.Checked, ChkUseMergedKeys.Checked, NumProcessorsCount.Value, ActiveKeysCache);
                raid = new FileUnhash(this, HashFactory, FilePath, UnhashingEndianness, buildKeys, startOffset, endOffset, readHashes, skipHashes).UnhashFromFile;
            }
            else
            {
                raid = new FileHash(this, HashFactory, FilePath).HashFromFile;
            }

            await StartRaid(cancellationToken =>
            {
                var results = new List<RaiderResult>();

                try
                {
                    raid(results, cancellationToken);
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
            }, new TimeElapsed());
        }

        private async Task UnhashFromText()
        {
            var message = string.Empty;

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

            if (ShowValidationErrors(message))
                return;

            var bruteForce = new Unhash(this, HashFactory, CaseFactory, new UnhashOptions
            {
                GenerateOption = GenerateOption,
                Endianness = UnhashingEndianness,
                Hashes = TxtLoadFromText.Text,
                NumericBase = Numeric.Bases[NumericBase].Base,
                CheckMainKeys = ChkUseMainKeys.Checked,
                CheckUserKeys = ChkUseUserKeys.Checked,
                CheckMergedKeys = ChkUseMergedKeys.Checked,
                TryBruteForce = ChkTryToBruteforce.Checked,
                Prefixes = TxtPrefixes.Text,
                Suffixes = TxtSuffixes.Text,
                Variations = TxtVariations.Text,
                WordsBetweenVariations = TxtWordsBetweenVariations.Text,
                MinVariations = Convert.ToInt32(NumMinVariations.Value),
                MaxVariations = Convert.ToInt32(NumMaxVariations.Value),
                ProcessorCount = Convert.ToInt32(NumProcessorsCount.Value),
                UseSimd = MenuUseSimdToolStripMenuItem.Checked,
            }, ActiveKeysCache);

            await StartRaid(bruteForce.Raid, new TimeElapsed(bruteForce.UpdateTimeElapsed, TimeSpan.FromSeconds(1)), TaskCreationOptions.LongRunning);
        }

        private async Task HashFromText()
        {
            var message = string.Empty;

            if (string.IsNullOrWhiteSpace(TxtLoadFromText.Text))
                message += $"- You must include hashes on the list.{Environment.NewLine}";

            if (ShowValidationErrors(message))
                return;

            await StartRaid(new Raider.Hash(this, HashFactory, TxtLoadFromText.Text).HashStrings, new TimeElapsed());
        }

        private static bool ShowValidationErrors(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            MessageBox.Show($"Failed to raid:{Environment.NewLine}{message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return true;
        }

        private async Task StartRaid(Action<CancellationToken> raid, TimeElapsed timer, TaskCreationOptions creationOptions = TaskCreationOptions.DenyChildAttach)
        {
            CancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = CancellationTokenSource.Token;

            _timer = timer;
            _timer.Start();

            BruteforceTask = Task.Factory.StartNew(() => raid(cancellationToken), cancellationToken, creationOptions, TaskScheduler.Default)
                .ContinueWith(t => Invoke((MethodInvoker)(() => BruteforceFinished(t))));

            UpdateControlsState();

            await BruteforceTask;

            UpdateControlsState();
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
            UpdateTimeElapsed();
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

            ShowStatus(Status);
        }

        private static void ReleaseMemory()
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);
        }

        private void UpdateTimeElapsed()
        {
            if (_timer != null)
                LblTimeElapsed.Text = $"Time elapsed: {_timer}";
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
                UpdateControlsState();
        }

        private void ChkUseUserKeys_CheckedChanged(object sender, EventArgs e)
        {
            if (ConfirmKeyFilesOptionsChange(ChkUseUserKeys))
                UpdateControlsState();
        }

        private void ChkUseMergedKeys_CheckedChanged(object sender, EventArgs e)
        {
            if (ConfirmKeyFilesOptionsChange(ChkUseMergedKeys))
                UpdateControlsState();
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

            UpdateControlsState();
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

            UpdateControlsState();
        }

        private void CboEndianness_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Enum.IsDefined(typeof(Endianness), CboEndianness.SelectedIndex))
                UnhashingEndianness = (Endianness)CboEndianness.SelectedIndex;
            else
                UnhashingEndianness = Endianness.BigEndian;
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

        private void MenuLoadUnresolvedHashesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var defaultValues = HashFactory.IsHash64 ? new List<ulong> { 0x0, 0xFFFFFFFFFFFFFFFF } : new List<ulong> { 0x0, 0xFFFFFFFF };
            var defaultNumericBase = NumericBase.Hexadecimal;
            var defaultEndianness = Endianness.BigEndian;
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
    }
}
