using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public class DataGridViewSorter
    {
        private DataGridView dataGridView;
        private int lastColumnIndex = -1;
        private SortOrder sortOrder = SortOrder.None;

        public DataGridViewSorter(DataGridView dgv)
        {
            dataGridView = dgv;
            dataGridView.ColumnHeaderMouseClick += DataGridView_ColumnHeaderMouseClick;
        }

        private void DataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0) return;

            if (lastColumnIndex == e.ColumnIndex)
            {
                sortOrder = sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                sortOrder = SortOrder.Ascending;
            }

            lastColumnIndex = e.ColumnIndex;
            SortData(e.ColumnIndex);
        }

        private void SortData(int columnIndex)
        {
            if (dataGridView.DataSource == null) return;

            var data = (dataGridView.DataSource as System.Collections.IList);
            if (data == null || data.Count == 0) return;

            var itemType = data[0].GetType();
            var property = itemType.GetProperty(dataGridView.Columns[columnIndex].DataPropertyName);
            if (property == null) return;

            var list = new List<object>();
            foreach (var item in data)
            {
                list.Add(item);
            }

            if (sortOrder == SortOrder.Ascending)
            {
                list.Sort((x, y) => CompareValues(property.GetValue(x), property.GetValue(y)));
            }
            else
            {
                list.Sort((x, y) => CompareValues(property.GetValue(y), property.GetValue(x)));
            }

            dataGridView.DataSource = null;
            dataGridView.DataSource = list;

            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            dataGridView.Columns[columnIndex].HeaderCell.SortGlyphDirection = sortOrder;
        }

        private int CompareValues(object x, object y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            if (x is IComparable comparableX && y is IComparable comparableY)
            {
                return comparableX.CompareTo(comparableY);
            }

            return string.Compare(x.ToString(), y.ToString());
        }
    }
}