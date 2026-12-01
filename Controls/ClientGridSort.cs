using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace OccupancyMonitor.Controls
{
    // Sort the filtered source before pagination; a DataGridView page alone is not the full list.
    internal sealed class ClientGridSort<T>
    {
        private readonly DataGridView _grid;
        private readonly Action _changed;
        private PropertyInfo _property;
        private bool _ascending = true;

        internal ClientGridSort(DataGridView grid, Action changed)
        {
            _grid = grid;
            _changed = changed;
            _grid.ColumnHeaderMouseClick += ColumnHeaderMouseClick;
        }

        internal List<T> Sort(IEnumerable<T> source)
        {
            if (_property == null) return source.ToList();
            Func<T, object> key = item => _property.GetValue(item, null);
            return _ascending
                ? source.OrderBy(key, Comparer<object>.Default).ToList()
                : source.OrderByDescending(key, Comparer<object>.Default).ToList();
        }

        internal void ApplySortGlyph()
        {
            foreach (DataGridViewColumn column in _grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
                column.HeaderCell.SortGlyphDirection = _property != null &&
                    column.DataPropertyName == _property.Name
                    ? (_ascending ? SortOrder.Ascending : SortOrder.Descending)
                    : SortOrder.None;
            }
        }

        private void ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs args)
        {
            if (args.ColumnIndex < 0) return;
            string name = _grid.Columns[args.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(name)) return;
            PropertyInfo property = typeof(T).GetProperty(name);
            if (property == null) return;
            _ascending = _property != property || !_ascending;
            _property = property;
            _changed();
        }
    }
}
