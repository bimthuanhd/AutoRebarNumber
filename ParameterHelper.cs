using Autodesk.Revit.DB;
using System;

namespace AutoRebarNumber
{
    public static class ParameterHelper
    {
        public static string GetParameterValue(Parameter param)
        {
            if (param == null) return string.Empty;

            if (!param.HasValue) return string.Empty;

            switch (param.StorageType)
            {
                case StorageType.String:
                    return param.AsString() ?? string.Empty;
                case StorageType.Integer:
                    return param.AsInteger().ToString();
                case StorageType.Double:
                    // AsValueString returns the formatted value with units
                    return param.AsValueString() ?? string.Empty;
                case StorageType.ElementId:
                    return param.AsElementId().IntegerValue.ToString();
                default:
                    return param.AsValueString() ?? string.Empty;
            }
        }

        public static bool SetParameterValue(Parameter param, string value)
        {
            if (param == null || param.IsReadOnly) return false;

            try
            {
                switch (param.StorageType)
                {
                    case StorageType.String:
                        return param.Set(value);
                    case StorageType.Integer:
                        if (int.TryParse(value, out int iVal)) 
                        {
                            return param.Set(iVal);
                        }
                        return false; 
                    case StorageType.Double:
                        // For doubles, we try to use SetValueString first if available (for unit conversion)
                        // But SetValueString is on the Parameter class in newer API, or via ValueString parser.
                        // Given we are in 2022 context (based on DLL path), we can try parsing.
                        // But simplicity: if it's a rebar partition (string) output, we are good.
                        // If user inputs a number for a double param, we might need parsing.
                        // For now, simple double parse:
                         if (double.TryParse(value, out double dVal)) 
                         {
                             return param.Set(dVal);
                         }
                         return false;
                     default:
                         return false;
                }
            }
            catch 
            {
                return false;
            }
        }
    }
}
