using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using AutoRebarNumber.Model;

namespace AutoRebarNumber.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly Document _doc;
        private readonly Element _host;
        private readonly List<Rebar> _rebars;
        
        public ObservableCollection<string> Parameters { get; set; }
        public ObservableCollection<MappingItem> Mappings { get; set; }
        public ObservableCollection<string> AvailableValues { get; set; }

        private string _selectedParameter;
        public string SelectedParameter
        {
            get { return _selectedParameter; }
            set 
            { 
                _selectedParameter = value; 
                OnPropertyChanged();
                LoadAvailableValues();
                Mappings.Clear(); // Clear mappings when parameter changes
            }
        }

        private MappingItem _selectedMapping;
        public MappingItem SelectedMapping
        {
            get { return _selectedMapping; }
            set { _selectedMapping = value; OnPropertyChanged(); }
        }

        public RelayCommand AddRowCommand { get; set; }
        public RelayCommand DeleteRowCommand { get; set; }
        public RelayCommand RunCommand { get; set; }

        public Action CloseAction { get; set; }

        public MainViewModel(Document doc, Element host)
        {
            _doc = doc;
            _host = host;
            _rebars = RebarCollector.GetHostedRebars(_doc, _host);

            Parameters = new ObservableCollection<string>
            {
                "Partition",
                "Rebar Number", // "Rebar Number" parameter name is actually "Rebar Number" or "Number"? Usually "Rebar Number" in UI, param name might be distinct.
                // BuiltInParameter.REBAR_NUMBER is "REBAR_NUMBER". Display name is "Rebar Number".
                // BuiltInParameter.REBAR_ELEM_HOST_MARK is "Mark" (standard mark).
                // "Partition" is REBAR_ELEM_SCHEDULE_MARK (Schedule Mark) or REBAR_NUMBER_SUFFIX/PREFIX? 
                // Actually "Partition" is a property of Rebar Numbering. 
                // Let's assume user refers to standard visible parameters.
                "Mark"
            };

            Mappings = new ObservableCollection<MappingItem>();
            AvailableValues = new ObservableCollection<string>();

            AddRowCommand = new RelayCommand(AddRow);
            DeleteRowCommand = new RelayCommand(DeleteRow, CanDeleteRow);
            RunCommand = new RelayCommand(Run, CanRun);
            
            SelectedParameter = Parameters.FirstOrDefault();
        }

        private void LoadAvailableValues()
        {
            AvailableValues.Clear();
            if (string.IsNullOrEmpty(SelectedParameter)) return;

            // Collect distinct values for the selected parameter from all rebars
            HashSet<string> values = new HashSet<string>();

            foreach (var rebar in _rebars)
            {
                Parameter param = rebar.LookupParameter(SelectedParameter);
                if (param != null)
                {
                    string val = ParameterHelper.GetParameterValue(param);
                    if (!string.IsNullOrEmpty(val))
                    {
                        values.Add(val);
                    }
                }
            }

            foreach (var v in values.OrderBy(x => x))
            {
                AvailableValues.Add(v);
            }
        }

        private void AddRow(object obj)
        {
            Mappings.Add(new MappingItem { CurrentValue = "", NewValue = "", EnableSwap = false });
        }

        private void DeleteRow(object obj)
        {
            if (obj is MappingItem item)
            {
                Mappings.Remove(item);
            }
            else if (SelectedMapping != null)
            {
                Mappings.Remove(SelectedMapping);
            }
        }

        private bool CanDeleteRow(object obj)
        {
            return SelectedMapping != null;
        }

        private void Run(object obj)
        {
            // Logic to apply changes
            ApplyChanges();
            CloseAction?.Invoke();
        }

        private bool CanRun(object obj)
        {
           // Validate logic:
           // 1. Mappings exist? Maybe not required (if 0 mappings, nothing happens).
           // 2. No duplicate Current Values.
           // 3. New value not empty.
           // 4. Current != New.
           
           if (Mappings.Count == 0) return false;

           var currentValues = Mappings.Select(m => m.CurrentValue).ToList();
           if (currentValues.Count != currentValues.Distinct().Count()) return false; // Duplicates

           foreach (var m in Mappings)
           {
               if (string.IsNullOrWhiteSpace(m.NewValue)) return false;
               if (m.CurrentValue == m.NewValue) return false;
               if (string.IsNullOrEmpty(m.CurrentValue)) return false;
           }

           return true;
        }

        private void ApplyChanges()
        {
            using (Transaction t = new Transaction(_doc, "Auto Rebar Numbering"))
            {
                t.Start();
                
                foreach (var mapping in Mappings)
                {
                    string oldVal = mapping.CurrentValue;
                    string newVal = mapping.NewValue;
                    bool swap = mapping.EnableSwap;

                    // 1. Find all rebars that HAVE the Current Value
                    var rebarsWithCurrent = _rebars.Where(r => {
                        Parameter p = r.LookupParameter(SelectedParameter);
                        return p != null && ParameterHelper.GetParameterValue(p) == oldVal;
                    }).ToList();

                    if (rebarsWithCurrent.Count == 0) continue;

                    // 2. If swap enabled, find all rebars that HAVE the New Value
                    List<Rebar> rebarsWithNew = new List<Rebar>();
                    if (swap)
                    {
                        rebarsWithNew = _rebars.Where(r => {
                            Parameter p = r.LookupParameter(SelectedParameter);
                            return p != null && ParameterHelper.GetParameterValue(p) == newVal;
                        }).ToList();
                    }

                    // 3. Perform the swap/assignment
                    if (swap && rebarsWithNew.Count > 0)
                    {
                        // Use a temporary value to avoid conflict issues
                        string tempValue = "TEMP_" + Guid.NewGuid().ToString().Substring(0, 8);
                        
                        foreach (var r in rebarsWithCurrent) 
                            ParameterHelper.SetParameterValue(r.LookupParameter(SelectedParameter), tempValue);
                        
                        foreach (var r in rebarsWithNew) 
                            ParameterHelper.SetParameterValue(r.LookupParameter(SelectedParameter), oldVal);
                        
                        foreach (var r in rebarsWithCurrent) 
                            ParameterHelper.SetParameterValue(r.LookupParameter(SelectedParameter), newVal);
                    }
                    else
                    {
                        // Just assign normally
                        foreach (var r in rebarsWithCurrent) 
                            ParameterHelper.SetParameterValue(r.LookupParameter(SelectedParameter), newVal);
                    }
                }
                
                t.Commit();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
