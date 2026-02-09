# User Flow & UI Specification

## User Flow
1. User selects one element in the model.
2. Tool checks:
   - Is the element a structural host?
   - Does it contain rebars?
3. If any check fails:
   - Show error message.
   - Do NOT open the view.
4. If checks pass:
   - Open the tool UI.

## UI Layout

### 1. Parameter Selection
- ComboBox (single selection)
- Lists available rebar parameters:
  - Partition
  - Rebar Number
  - Mark
  - (extendable)

### 2. DataGrid (Mapping Table)

Columns:
- Current Value (ComboBox)
  - Dropdown shows DISTINCT existing values of the selected parameter
  - Values are collected from all rebars of the host
- New Value (TextBox)
  - User inputs desired new value
- Actions
  - Add row
  - Delete row

Each row represents ONE mapping rule:
Current Value → New Value

### 3. Actions
- Add: Adds a new mapping row
- Delete: Removes selected mapping row
- Run: Executes mapping logic
