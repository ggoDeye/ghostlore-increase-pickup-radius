# Autopickup Filtered Items Analysis

## Overview

This document analyzes the Ghostlore codebase to identify opportunities for enhancing the Increase Pickup Radius mod with autopickup functionality for items that pass the user's filter file.

## Current System Analysis

### 1. AutoPickItem Class (`AutoPickItem.cs`)

The core autopickup system is handled by the `AutoPickItem` class:

**Key Components:**

- `vacuumDistance`: Range for detecting items to vacuum toward player
- `pickDistance`: Range for actually picking up items
- `vacuumSpeed`: Speed at which items move toward player
- `updatedAttributes`: Combined item attributes from all inventories with autopickup enabled

**Current Logic Flow:**

1. `FixedUpdate()` runs every frame
2. Uses `Physics2D.CircleCastNonAlloc()` to find items within `vacuumDistance`
3. For each found item:
   - Checks if item has matching `updatedAttributes` (bitwise AND)
   - If item is beyond `pickDistance`, calls `VacuumItem()` to move it closer
   - If item is within `pickDistance`, calls `PickupOffGround()` to pick it up

**Critical Code (lines 78-91):**

```csharp
if (component == null || component.Item.Terminated ||
    (component.Item.Attributes & updatedAttributes) == 0 ||
    !component.Item.OnFloor)
{
    continue;
}
```

### 2. Inventory Autopickup System

**Inventory Class (`Inventory.cs`):**

- `autopickupFilter`: `ItemAttributes` field that defines what items this inventory will autopickup
- `AutopickupFilter` property: Public getter for the filter
- `AutoPickupOffGround` attribute: Flag indicating if inventory participates in autopickup

**AutoPickItem.UpdateItemFilter() Method:**

```csharp
public void UpdateItemFilter()
{
    updatedAttributes = attributes;
    Inventory[] inventories = parent.Inventories;
    foreach (Inventory inventory in inventories)
    {
        inventory.UpdateItemRequired();
        if (inventory.HasItemRequired &&
            (inventory.Attributes & InventoryAttributes.AutoPickupOffGround) != InventoryAttributes.None)
        {
            updatedAttributes |= inventory.AutopickupFilter; // Bitwise OR combines filters
        }
    }
}
```

### 3. Item Filter System

**ItemFilterManager (`ItemFilterManager.cs`):**

- Manages user-configured item filters from `.filter` files
- `PassedFilter(ItemInstance itemInstance)`: Returns `ItemFilterResult` indicating if item passes filter
- `SetLootFilter(string value)`: Loads filter from file path

**ItemFilterResult Structure:**

```csharp
public struct ItemFilterResult
{
    public bool Passed;        // Whether item passed the filter
    public Color EffectColor;  // Visual effect color
    public bool ShowOrHide;    // Whether to show or hide item
    public bool Continue;      // Whether to continue checking other filter rules
}
```

**Item Filter Integration:**

- Items that fail the filter get `ItemInstanceState.FailedItemFilter` flag set
- This is checked in `ItemInstance.IsHiddenInInventory` property
- Filter state is refreshed via `ItemManager.RefreshLootFilter()`

## Enhancement Opportunities

### 1. Primary Enhancement: Filter-Based Autopickup

**Approach:** Modify the `AutoPickItem.FixedUpdate()` method to check item filter results in addition to attribute matching.

**Implementation Strategy:**

```csharp
// In AutoPickItem.FixedUpdate(), after attribute check:
if (component == null || component.Item.Terminated ||
    (component.Item.Attributes & updatedAttributes) == 0 ||
    !component.Item.OnFloor)
{
    continue;
}

// NEW: Add filter check
ItemFilterResult filterResult = Singleton<ItemFilterManager>.instance.PassedFilter(component.Item);
if (!filterResult.Passed || !filterResult.ShowOrHide)
{
    continue; // Skip items that don't pass the user's filter
}
```

### 2. Secondary Enhancement: Custom Filter Integration

**Approach:** Create a custom filter system that can be configured via the mod's config file.

**Implementation Strategy:**

1. Add filter configuration to `ModConfig.cs`
2. Create a custom filter checker that can be toggled on/off
3. Integrate with existing `AutoPickItem` logic

### 3. Tertiary Enhancement: Smart Filtering

**Approach:** Add intelligent filtering based on item value, rarity, or other criteria.

**Implementation Strategy:**

- Add configurable thresholds for item level, rarity, cost
- Implement custom logic to determine pickup priority
- Allow users to configure "always pickup" vs "filter-based pickup" modes

## Technical Implementation Points

### 1. Harmony Patching Strategy

**Target Method:** `AutoPickItem.FixedUpdate()`
**Patch Type:** Transpiler or Postfix
**Considerations:**

- Transpiler would allow inserting filter check before the attribute check
- Postfix would require more complex logic to prevent pickup after the fact
- Transpiler is preferred for performance (early exit)

### 2. Configuration Integration

**ModConfig.cs Enhancements:**

```csharp
[Header("Filter Settings")]
[Tooltip("Enable autopickup for items that pass the user's filter file")]
public bool EnableFilterBasedAutopickup = true;

[Tooltip("Enable autopickup for items that fail the filter (opposite behavior)")]
public bool EnableInverseFilterAutopickup = false;

[Tooltip("Minimum item level to autopickup (0 = no limit)")]
[Range(0, 100)]
public int MinimumItemLevel = 0;
```

### 3. Performance Considerations

**Current Performance:**

- `FixedUpdate()` runs every physics frame
- `Physics2D.CircleCastNonAlloc()` is already called
- Adding filter check adds minimal overhead

**Optimization Strategies:**

- Cache filter results for items that haven't changed
- Only check filter when item attributes change
- Use early exit patterns to minimize processing

## Implementation Plan

### Phase 1: Basic Filter Integration

1. Add filter check to `AutoPickItem.FixedUpdate()`
2. Add configuration options to `ModConfig.cs`
3. Test with existing filter files

### Phase 2: Enhanced Configuration

1. Add inverse filter option
2. Add minimum level/rarity thresholds
3. Add debug logging for filter decisions

### Phase 3: Advanced Features

1. Custom filter rules beyond the game's filter system
2. Smart pickup based on inventory space
3. Priority-based pickup (e.g., always pickup gems, filter everything else)

## Code Examples

### Basic Filter Integration Patch

```csharp
[HarmonyTranspiler]
[HarmonyPatch(typeof(AutoPickItem), "FixedUpdate")]
static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
{
    // Insert filter check after attribute check but before pickup logic
    // Implementation would inject ItemFilterManager.PassedFilter() call
}
```

### Configuration Integration

```csharp
// In ModConfig.cs
public void ApplySettings()
{
    AutoPickItemPatch.PickupRadiusMultiplier = PickupRadiusMultiplier;
    AutoPickItemPatch.VacuumSpeedMultiplier = VacuumSpeedMultiplier;
    AutoPickItemPatch.EnableFilterBasedAutopickup = EnableFilterBasedAutopickup;
    AutoPickItemPatch.EnableInverseFilterAutopickup = EnableInverseFilterAutopickup;
    AutoPickItemPatch.MinimumItemLevel = MinimumItemLevel;
}
```

## Conclusion

The Ghostlore codebase provides excellent opportunities for enhancing the Increase Pickup Radius mod with filter-based autopickup functionality. The existing `ItemFilterManager` system can be easily integrated into the `AutoPickItem` logic with minimal performance impact. The modular design allows for incremental implementation and testing of features.

**Recommended Next Steps:**

1. Implement basic filter integration as a proof of concept
2. Add configuration options for user control
3. Test with various filter files to ensure compatibility
4. Add advanced features based on user feedback
