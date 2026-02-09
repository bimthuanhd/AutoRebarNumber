using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using System.Collections.Generic;
using System.Linq;

namespace AutoRebarNumber
{
    public static class RebarCollector
    {
        public static bool IsValidHost(Element host)
        {
            if (host == null) return false;

            // Check based on Category
            if (host.Category == null) return false;

            var validCategories = new List<BuiltInCategory>
            {
                BuiltInCategory.OST_StructuralFraming,
                BuiltInCategory.OST_StructuralColumns,
                BuiltInCategory.OST_Floors,
                BuiltInCategory.OST_Walls
            };

            int hostCatId = host.Category.Id.IntegerValue;
            foreach (var cat in validCategories)
            {
                if (hostCatId == (int)cat) return true;
            }
            return false;
        }

        public static List<Rebar> GetHostedRebars(Document doc, Element host)
        {
            List<Rebar> rebars = new List<Rebar>();
            if (host == null || doc == null) return rebars;

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Rebar));

            IEnumerable<Rebar> allRebars = collector.Cast<Rebar>();

            foreach (Rebar r in allRebars)
            {
                // Exclude rebars in systems (Area/Path reinforcement)
                if (r.IsRebarFreeForm()) continue;

                if (r.GetHostId() == host.Id)
                {
                    rebars.Add(r);
                }
            }

            return rebars;
        }
    }
}
