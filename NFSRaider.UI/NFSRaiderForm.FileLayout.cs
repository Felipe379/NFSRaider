using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace NFSRaider.UI
{
    public partial class NFSRaiderForm
    {
        private void CboFileLayoutType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateControlsState();
        }

        private void BtnAddFileLayoutField_Click(object sender, EventArgs e)
        {
            var field = new FileLayoutField { Type = (FileLayoutFieldType)CboFileLayoutType.SelectedIndex };

            if (field.Type == FileLayoutFieldType.Skip)
            {
                if (!(Numeric.TryParseOffset(TxtFileLayoutSize.Text, out var size) && size > 0))
                {
                    MessageBox.Show("Size to skip must be a decimal number greater than zero or a hexadecimal number starting with 0x.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                field.Size = size;
            }

            var selected = LstFileLayout.SelectedIndices;
            var index = selected.Count > 0 ? selected[selected.Count - 1] + 1 : LstFileLayout.Items.Count;
            var item = CreateFileLayoutItem(field);

            LstFileLayout.Items.Insert(index, item);
            NumberFileLayoutItems();
            LstFileLayout.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        private void LstFileLayoutContextMenu_Opening(object sender, CancelEventArgs e)
        {
            var menu = (ContextMenuStrip)sender;
            var oldItems = menu.Items.Cast<ToolStripItem>().ToArray();
            var selected = LstFileLayout.SelectedIndices;

            menu.Items.Clear();

            foreach (var item in oldItems)
                item.Dispose();

            if (selected.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            var count = LstFileLayout.Items.Count;

            menu.Items.Add(new ToolStripMenuItem("Delete", null, (s, a) => RemoveSelectedFileLayoutFields()));
            menu.Items.Add(new ToolStripMenuItem("Move to top", null, (s, a) => MoveSelectedFileLayoutFieldsToEnd(true)) { Enabled = selected[selected.Count - 1] != selected.Count - 1 });
            menu.Items.Add(new ToolStripMenuItem("Move up", null, (s, a) => MoveSelectedFileLayoutFields(-1)) { Enabled = selected[0] > 0 });
            menu.Items.Add(new ToolStripMenuItem("Move down", null, (s, a) => MoveSelectedFileLayoutFields(1)) { Enabled = selected[selected.Count - 1] < count - 1 });
            menu.Items.Add(new ToolStripMenuItem("Move to bottom", null, (s, a) => MoveSelectedFileLayoutFieldsToEnd(false)) { Enabled = selected[0] != count - selected.Count });
            e.Cancel = false;
        }

        private void MoveSelectedFileLayoutFieldsToEnd(bool toTop)
        {
            var items = LstFileLayout.SelectedItems.Cast<ListViewItem>().OrderBy(i => i.Index).ToList();

            LstFileLayout.BeginUpdate();

            foreach (var item in items)
                LstFileLayout.Items.Remove(item);

            for (var i = 0; i < items.Count; ++i)
                LstFileLayout.Items.Insert(toTop ? i : LstFileLayout.Items.Count, items[i]);

            foreach (var item in items)
                item.Selected = true;

            NumberFileLayoutItems();
            LstFileLayout.EndUpdate();
            items[0].EnsureVisible();
        }

        private void MoveSelectedFileLayoutFields(int offset)
        {
            var items = LstFileLayout.SelectedItems.Cast<ListViewItem>().OrderBy(i => -offset * i.Index).ToList();

            LstFileLayout.BeginUpdate();

            foreach (var item in items)
            {
                var index = item.Index + offset;
                LstFileLayout.Items.Remove(item);
                LstFileLayout.Items.Insert(index, item);
            }

            foreach (var item in items)
                item.Selected = true;

            NumberFileLayoutItems();
            LstFileLayout.EndUpdate();
        }

        private void LstFileLayout_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Delete)
                RemoveSelectedFileLayoutFields();
        }

        private void LstFileLayout_ClientSizeChanged(object sender, EventArgs e)
        {
            FitFileLayoutColumns();
        }

        private void FitFileLayoutColumns()
        {
            ColFileLayoutNumber.Width = TextRenderer.MeasureText("00", LstFileLayout.Font).Width + 12;

            var width = LstFileLayout.ClientSize.Width - ColFileLayoutNumber.Width;

            ColFileLayoutType.Width = width / 2;
            ColFileLayoutSize.Width = width - ColFileLayoutType.Width;
        }

        private void RemoveSelectedFileLayoutFields()
        {
            foreach (var item in LstFileLayout.SelectedItems.Cast<ListViewItem>().ToList())
                LstFileLayout.Items.Remove(item);

            NumberFileLayoutItems();
        }

        private void NumberFileLayoutItems()
        {
            for (var i = 0; i < LstFileLayout.Items.Count; ++i)
                LstFileLayout.Items[i].Text = (i + 1).ToString();
        }

        private List<FileLayoutField> GetFileLayout() => LstFileLayout.Items.Cast<ListViewItem>().Select(i => (FileLayoutField)i.Tag).ToList();

        private void SetFileLayout(IEnumerable<FileLayoutField> layout)
        {
            LstFileLayout.Items.Clear();

            foreach (var field in layout)
            {
                if (field == null || !Enum.IsDefined(field.Type) || (field.Type == FileLayoutFieldType.Skip && field.Size <= 0))
                    continue;

                LstFileLayout.Items.Add(CreateFileLayoutItem(field));
            }

            NumberFileLayoutItems();
        }

        private void RefreshFileLayoutHashSizes()
        {
            foreach (ListViewItem item in LstFileLayout.Items)
            {
                if (((FileLayoutField)item.Tag).Type == FileLayoutFieldType.Read)
                    item.SubItems[2].Text = GetHashSizeText();
            }
        }

        private ListViewItem CreateFileLayoutItem(FileLayoutField field)
        {
            var sizeText = field.Type == FileLayoutFieldType.Skip ? $"0x{field.Size:X}" : GetHashSizeText();

            return new ListViewItem(new[] { string.Empty, field.Type.GetDisplayName(), sizeText }) { Tag = field };
        }

        private string GetHashSizeText() => HashFactory.IsHash64 ? "0x8" : "0x4";
    }
}
