using MiniDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniDB.Query
{
    public class SimpleQuery
    {
        private IEnumerable<Row> _source;
        private List<Func<Row, bool>> _predicates = new();
        private IEnumerable<string>? _selectColumns;
        private string? _orderBy;
        private bool _ascending = true;

        public SimpleQuery(IEnumerable<Row> source)
        {
            _source = source;
        }

        public SimpleQuery Where(Func<Row, bool> predicate) { _predicates.Add(predicate); return this; }
        public SimpleQuery Select(params string[] cols) { _selectColumns = cols; return this; }
        public SimpleQuery OrderBy(string column, bool ascending = true) { _orderBy = column; _ascending = ascending; return this; }

        public List<Row> Execute()
        {
            var q = _source;
            foreach (var p in _predicates) q = q.Where(p);
            if (!string.IsNullOrEmpty(_orderBy))
            {
                q = _ascending ? q.OrderBy(r => r.Data.ContainsKey(_orderBy) ? r.Data[_orderBy] : null)
                               : q.OrderByDescending(r => r.Data.ContainsKey(_orderBy) ? r.Data[_orderBy] : null);
            }

            if (_selectColumns != null)
            {
                var res = new List<Row>();
                foreach (var r in q)
                {
                    var nr = new Row();
                    foreach (var c in _selectColumns) nr.Data[c] = r.Data.ContainsKey(c) ? r.Data[c] : null;
                    res.Add(nr);
                }
                return res;
            }

            return q.ToList();
        }

        public int Count() => Execute().Count;
        public double Sum(string col)
        {
            var rows = Execute();
            double s = 0;
            foreach (var r in rows)
            {
                if (r.Data.TryGetValue(col, out var v) && v != null) s += Convert.ToDouble(v);
            }
            return s;
        }
        public double Avg(string col)
        {
            var rows = Execute();
            var vals = rows.Where(r => r.Data.ContainsKey(col) && r.Data[col] != null).Select(r => Convert.ToDouble(r.Data[col])).ToList();
            return vals.Count == 0 ? 0 : vals.Average();
        }
    }
}
