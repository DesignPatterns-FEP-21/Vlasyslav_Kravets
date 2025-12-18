using MiniDB.Models;
using System.Collections.Generic;

namespace MiniDB.Query
{
    public static class JoinedTable
    {
        // Inner join: leftCol value equals rightCol value
        public static Table InnerJoin(Table left, Table right, string leftCol, string rightCol, string? resultName = null)
        {
            resultName ??= left.Name + "_join_" + right.Name;
            var newCols = new List<Column>();
            foreach (var c in left.Columns.Values) newCols.Add(new Column(left.Name + "." + c.Name, c.Type, c.Nullable, c.PrimaryKey));
            foreach (var c in right.Columns.Values) newCols.Add(new Column(right.Name + "." + c.Name, c.Type, c.Nullable, c.PrimaryKey));
            var result = new Table(resultName, newCols);

            foreach (var l in left.Rows)
            {
                foreach (var r in right.Rows)
                {
                    l.Data.TryGetValue(leftCol, out var lv);
                    r.Data.TryGetValue(rightCol, out var rv);
                    if (lv != null && rv != null && lv.Equals(rv))
                    {
                        var rowData = new Dictionary<string, object?>();
                        foreach (var c in left.Columns.Values) rowData[left.Name + "." + c.Name] = l.Data.ContainsKey(c.Name) ? l.Data[c.Name] : null;
                        foreach (var c in right.Columns.Values) rowData[right.Name + "." + c.Name] = r.Data.ContainsKey(c.Name) ? r.Data[c.Name] : null;
                        result.Insert(rowData);
                    }
                }
            }
            return result;
        }
    }
}
