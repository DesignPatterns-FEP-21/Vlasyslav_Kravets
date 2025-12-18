using MiniDB.Interfaces;
using System;

namespace MiniDB.Models
{
    public abstract class DataType : IDataType
    {
        public abstract string Name { get; }
        public abstract bool Validate(object? value);
    }

    public class IntegerType : DataType
    {
        public override string Name => "int";
        public override bool Validate(object? value) => value == null || value is int;
    }

    public class StringType : DataType
    {
        public int? MaxLength { get; }
        public StringType(int? maxLength = null) { MaxLength = maxLength; }
        public override string Name => "string";
        public override bool Validate(object? value)
        {
            if (value == null) return true;
            if (value is string s)
            {
                if (MaxLength.HasValue && s.Length > MaxLength.Value) return false;
                return true;
            }
            return false;
        }
    }

    public class BooleanType : DataType
    {
        public override string Name => "bool";
        public override bool Validate(object? value) => value == null || value is bool;
    }

    public class DateType : DataType
    {
        public override string Name => "date";
        public override bool Validate(object? value) => value == null || value is DateTime;
    }
}
