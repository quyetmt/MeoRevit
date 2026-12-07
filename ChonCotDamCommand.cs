using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace MeoRevit
{
    // Bộ lọc: chỉ Cột kết cấu và Dầm (Structural Framing) được chọn
    public class CotDamFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            BuiltInCategory? bic = elem.Category?.BuiltInCategory;
            return bic == BuiltInCategory.OST_StructuralColumns
                || bic == BuiltInCategory.OST_StructuralFraming;
        }

        public bool AllowReference(Reference reference, XYZ position)
            => false;
    }

    [Transaction(TransactionMode.ReadOnly)]
    public class ChonCotDamCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData,
            ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            try
            {
                IList<Reference> refs = uidoc.Selection.PickObjects(
                    ObjectType.Element, new CotDamFilter(),
                    "Quét chọn: chỉ Cột & Dầm, xong bấm Finish");

                List<ElementId> ids = refs.Select(r => r.ElementId).ToList();
                uidoc.Selection.SetElementIds(ids);

                TaskDialog.Show("Mẹo Revit", $"Đã chọn {ids.Count} cột/dầm.");
                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;   // người dùng bấm ESC / Cancel
            }
        }
    }
}
