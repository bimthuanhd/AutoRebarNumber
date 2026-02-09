using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using AutoRebarNumber.ViewModel;
using AutoRebarNumber.View;
using System;
using System.Windows.Interop;

namespace AutoRebarNumber
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                // Prompt user to select host
                Reference refElem = uidoc.Selection.PickObject(ObjectType.Element, "Select a host element (Framing, Column, Floor, Wall)");
                Element host = doc.GetElement(refElem);

                if (!RebarCollector.IsValidHost(host))
                {
                    TaskDialog.Show("AutoRebarNumber", "Selected element is not a valid structural host.");
                    return Result.Failed;
                }

                if (RebarCollector.GetHostedRebars(doc, host).Count == 0)
                {
                    TaskDialog.Show("AutoRebarNumber", "Selected host does not contain any rebars.");
                    return Result.Failed;
                }

                // Launch UI
                MainViewModel vm = new MainViewModel(doc, host);
                MainView view = new MainView();
                view.DataContext = vm;
                
                // Allow ViewModel to close the view
                vm.CloseAction = new Action(() => view.Close());

                // Set owner to Revit window
                WindowInteropHelper helper = new WindowInteropHelper(view);
                helper.Owner = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

                view.ShowDialog();

                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
