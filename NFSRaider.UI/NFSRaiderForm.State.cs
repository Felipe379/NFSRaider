using NFSRaider.Enums;
using NFSRaider.Raider.Search;
using System;

namespace NFSRaider.UI
{
    public partial class NFSRaiderForm
    {
        private bool IsFromFileTab => TabLoadOptions.SelectedTab == TabLoadOptions.TabPages["TabPageFromFile"];

        private void TabLoadOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateControlsState();
        }

        private void ChkTryToBruteforce_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlsState();
        }

        private void UpdateControlsState()
        {
            var isIdle = !BruteforceTaskNotFinished();
            var isFromFile = isIdle && IsFromFileTab;
            var isFromText = isIdle && !IsFromFileTab;
            var isUnhasher = isIdle && RaiderMode == RaiderMode.Unhasher;
            var usesKeyFiles = isUnhasher && (ChkUseMainKeys.Checked || ChkUseUserKeys.Checked || ChkUseMergedKeys.Checked);
            var isBruteforce = isFromText && isUnhasher && ChkTryToBruteforce.Checked;

            BtnStartStop.Text = isIdle ? "Start" : "Stop";
            MenuImportConfigurationToolStripMenuItem.Enabled = isIdle;
            MenuLoadResultsToolStripMenuItem.Enabled = isIdle;
            MenuLoadUnresolvedHashesToolStripMenuItem.Enabled = isIdle;
            MenuUseSimdToolStripMenuItem.Enabled = isIdle && LaneTable.IsCpuSupported;
            CreateMergedKeysFileToolStripMenuItem.Enabled = isIdle && (ChkUseMainKeys.Checked || ChkUseUserKeys.Checked);
            BtnClear.Enabled = isIdle;
            CboRaiderMode.Enabled = isIdle;
            CboHashTypes.Enabled = isIdle;

            BtnLoadFile.Enabled = isFromFile;
            TxtFileStartOffset.Enabled = isFromFile && isUnhasher;
            TxtFileEndOffset.Enabled = isFromFile && isUnhasher;
            LstFileLayout.Enabled = isFromFile && isUnhasher;
            CboFileLayoutType.Enabled = isFromFile && isUnhasher;
            TxtFileLayoutSize.Enabled = isFromFile && isUnhasher && CboFileLayoutType.SelectedIndex == (int)FileLayoutFieldType.Skip;
            BtnAddFileLayoutField.Enabled = isFromFile && isUnhasher;
            ChkFileRemoveDuplicates.Enabled = isFromFile;

            TxtLoadFromText.Enabled = isFromText;
            CboNumericBase.Enabled = isFromText && isUnhasher;
            ChkTryToBruteforce.Enabled = isFromText && isUnhasher;

            TxtPrefixes.Enabled = isBruteforce;
            TxtVariations.Enabled = isBruteforce;
            TxtSuffixes.Enabled = isBruteforce;
            TxtWordsBetweenVariations.Enabled = isBruteforce;
            ChkMixSeparators.Enabled = isBruteforce;
            NumMinVariations.Enabled = isBruteforce;
            NumMaxVariations.Enabled = isBruteforce;
            NumProcessorsCount.Enabled = isBruteforce;
            ChkBruteforceWithRepetition.Enabled = isBruteforce;

            ChkUseMainKeys.Enabled = isUnhasher && !ChkUseMergedKeys.Checked;
            ChkUseUserKeys.Enabled = isUnhasher && !ChkUseMergedKeys.Checked;
            ChkUseMergedKeys.Enabled = isUnhasher;
            CboEndianness.Enabled = isUnhasher;
            CboForceHashListCase.Enabled = usesKeyFiles;
            ChkKeepKeyFilesLoaded.Enabled = usesKeyFiles;
            BtnReloadKeyFiles.Enabled = usesKeyFiles && ChkKeepKeyFilesLoaded.Checked && KeysCache.IsLoaded;
        }
    }
}
