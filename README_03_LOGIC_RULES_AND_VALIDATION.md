# Core Logic, Rules & Constraints

## Host Validation Rules
- Selected element must belong to one of:
  - Structural Framing
  - Structural Column
  - Floor
  - Wall
- Host must contain at least one Rebar.
- Otherwise: tool exits with message.

## Rebar Scope
- Only Rebar elements directly hosted by the selected element.
- Area Reinforcement / Path Reinforcement are NOT included (future scope).

## Mapping Rules
- Each "Current Value" can appear only once in the DataGrid.
- New Value cannot be empty.
- Current Value == New Value is invalid.
- Mapping is evaluated before any transaction starts.

## Execution Logic (Concept)
1. Collect all rebars hosted by the selected element.
2. Build mapping dictionary:
   - currentValue → newValue
3. Validate mappings.
4. Start ONE transaction.
5. For each rebar:
   - If its parameter value exists in mapping:
     - Assign the mapped new value.
6. Commit transaction.

## Swap & Conflict Handling
- Swap scenarios are supported implicitly by mapping.
- Example:
  - A → B
  - B → A
- Tool does NOT rely on sequential set order.
- Temporary overwrite must be avoided (implementation detail).

## Non-Goals (Out of Scope)
- Multi-host selection
- Multi-parameter editing at once
- Automatic renumbering logic
- Rebar Set / Shape editing
