# Changelog

All notable changes to this repository are documented here.

## Unreleased

### Added

- Added .NET 10 WinForms support (`net10.0-windows`) alongside .NET Framework 4.8.1 using a shared implementation.
- Added regression coverage for native virtual-list item counts, scroll-position preservation during resizing, and modern WinForms designer serialization metadata.
- Added per-monitor DPI font rescaling with non-compounding transitions, virtual-list safety, and preservation of explicit column widths.
- Added a dedicated MSTest regression suite for `ObjectListView2022`, covering .NET Framework 4.8.1 and .NET 10 Windows.
- Added behavioral coverage for filtering, sorting, grouping, fast/virtual lists, tree lists, check-state handling, Munger access, hot-item behavior, context-menu handling, state persistence, and performance-sensitive paths.
- Added `GetAllObjectsWithMappedCheckState()` for enumerating objects with a specific persisted check state.
- Added Windows CI workflows for building and running the unit test suite on both target frameworks in Debug and Release configurations.

### Changed

- Pinned C# 10 across all projects and constrained SDK selection to the .NET 10 SDK feature bands.
- Added explicit serialization metadata for modern WinForms while retaining the legacy framework's existing metadata.
- Removed obsolete source TODOs and abandoned design sketches after reviewing their continued relevance.
- Replaced BinaryFormatter-based ObjectListView state persistence with XML serialization while preserving the existing `SaveState()` and `RestoreState()` byte-array API.
- Improved checked-object handling for ordinary lists by avoiding unnecessary timing overhead and reducing sparse-selection allocation cost.
- Restored the optimized non-virtual checked-object retrieval path while preserving virtual-list behavior.
- Preserved and expanded the newer cached Munger implementation and added coverage for repeated reads and writes.
- Aligned keyboard context-menu activation with mouse right-click behavior for the focused item, including Context Menu key and Shift+F10 handling.
- Restored design-time serialization and namespace compatibility metadata needed by existing WinForms designer integrations.
- Updated dependencies and CI metadata.
- Expanded and corrected XML documentation across the public surface.
- Expanded CI branch coverage so pushes to `fix/**` and `feat/**` run the Debug and Release unit-test matrix.

### Fixed

- Corrected virtual-list size updates on modern WinForms while retaining the no-scroll native update and falling back to the public setter if the private backing field is unavailable.
- Generated typed aspect getters now return null when an intermediate member is null.
- Prevented initial data binding from selecting the first row while preserving later `CurrencyManager` position-driven selection in data, fast-data, and tree-data lists.
- Fixed `EditingCellBorderDecoration(bool useLightBox)` so the constructor honors its `useLightBox` argument.
- Made `OLVListItem` hyperlink and subitem access safe when its WinForms subitem collection contains non-`OLVListSubItem` entries.
- Fixed stale TreeListView object indexes after refreshing an expanded branch whose children changed.
- Restored the intended Release-mode default for `Munger.IgnoreMissingAspects`.
- Corrected persistent check-state regression coverage so list rebuild behavior is exercised with an actual column.
- Preserved mapped check states for filtered and virtual objects.
- Corrected XML documentation warnings, including stale or missing parameter documentation and undocumented public members.
- Guarded list rebuild, sort cleanup, hot-item refresh, and column filtering against operations during control disposal.
- Restored cell-tooltip state only after a replacement native handle is created, avoiding teardown-time tooltip work against a destroyed handle.
- Handled invalid `HDITEM` marshalling narrowly during header tracking and item-changing notifications without swallowing unrelated message-processing failures.
- Preserved the relative order of rows with equal sort keys in normal, fast/virtual, and tree list sorting.
- Restored custom overlay compatibility for implementations of the original [`IOverlay` contract](https://objectlistview.sourceforge.net/cs/overlays.html) that do not also implement `ITransparentOverlay`; these overlays now fall back to the historical default overlay alpha (`128`) instead of throwing `NullReferenceException` while binding their glass panel.
- Restored `OverlayTransparency` for plain `IOverlay` implementations, including its `0`-to-`255` clamping behavior, while preserving per-overlay transparency for `ITransparentOverlay`; the original project's [overlay implementation notes](https://objectlistview.sourceforge.net/cs/blog1.html) document the global transparency behavior.

### Removed

- Removed obsolete compatibility properties that were no longer needed.
- Removed stale source-control metadata, dead code, unused helpers, commented-out implementation remnants, and formatting debris.
- Removed BinaryFormatter object-graph deserialization from state persistence.

### Compatibility notes

- State saved by the previous BinaryFormatter implementation is not migrated and is rejected by the XML-based `RestoreState()` implementation.
- Applications that still reference other removed obsolete compatibility properties must update to the supported replacements.
- The library targets .NET Framework 4.8.1 and .NET 10 Windows and remains strongly named.
- C# 10 is empirically qualified on both targets; it exceeds Microsoft's officially supported C# 7.3 baseline for .NET Framework.
- Modern WinForms designer metadata and scroll preservation are covered by automated tests; interactive Visual Studio designer compatibility and the private-field fallback have not been independently qualified.
