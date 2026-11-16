using NFSRaider.Raider.Model;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace NFSRaider
{
    public partial class NFSRaiderForm
    {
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
                        CboEndianness.SelectedIndex = GetValidIndex(CboEndianness, importedData.Endianness);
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

                        UpdateControlsState();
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
                    Endianness = CboEndianness.SelectedIndex,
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
    }
}
