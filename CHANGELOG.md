# Changelog

All notable changes to Pure.Chart.RichRelationalModel.EFCore are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.9.0.0] — 2026-12-21

### Changed

- **Breaking:** **`ChartDbContext`** now maps the chart → chart type
  (`TypeId`), chart → X axis (`XAxisId`) and chart → Y axis (`YAxisId`) foreign
  keys with `ON DELETE RESTRICT` instead of cascade delete. Deleting a chart type
  or an axis that a chart still uses now throws `DbUpdateException` and deletes
  nothing; previously it silently deleted every chart that used it, with their
  series. Deleting a chart still deletes its series.
- **Breaking:** Existing databases need a migration: the next migration you
  generate drops the three foreign keys and adds them again with
  `ON DELETE RESTRICT`. Data is kept.
- **Breaking:** Requires `Pure.Chart.RichRelationalModel.EFCore.Models.Configurations`
  0.1.0-preview.9.0.0, which brings `Pure.Chart.RichRelationalModel.EFCore.Models`
  0.1.0-preview.11.0.0 and `Pure.Primitives` 4.1.0. There, `Equals`,
  `GetHashCode` and `ToString` throw `NotSupportedException` on every model and
  primitive (compare the `Id` values instead), and the `Current*` primitives read
  UTC.

## [0.1.0-preview.8.0.0] — 2026-12-17

### Changed

- **`ChartDbContext`**'s series table now has a required `Color` column
  (max 7 characters, a `#RRGGBB` hex color), mapped from
  `ChartSeriesEFCoreModel.Color`.
- The axes table no longer has a unique index on `Legend`, so several axes
  may share the same legend.
- Requires `Pure.Chart.RichRelationalModel.EFCore.Models.Configurations`
  0.1.0-preview.8.0.0.

### Breaking Changes

- Existing databases need a migration: the series table gains the `Color`
  column and the axes table drops the `IX_Axes_Legend` unique index.

## [0.1.0-preview.7.1.0] — 2026-11-11

### Added

- .NET 11 (`net11.0`) target framework.

### Changed

- Requires `Pure.Chart.RichRelationalModel.EFCore.Models.Configurations`
  0.1.0-preview.6.1.0.

## [0.1.0-preview.6.0.0] — 2026-10-23

### Changed

- **`ChartDbContext`**'s series table now has a required `LineType` column
  (max 16 characters), mapped from `ChartSeriesEFCoreModel.LineType`.
  Existing databases need a migration that adds the column.
- Requires `Pure.Chart.RichRelationalModel.EFCore.Models.Configurations`
  0.1.0-preview.5.0.0.

## [0.1.0-preview.5.1.1] — 2026-08-04

- Maintenance release: dependency and build updates.

## [0.1.0-preview.5.1.0] — 2026-06-25

- Maintenance release: dependency and build updates.

## [0.1.0-preview.5.0.0] — 2026-04-26

- Maintenance release: dependency and build updates.

## [0.1.0-preview.4.0.0] — 2026-04-20

### Changed

- **`ChartDbContext.Series`** now exposes `DbSet<ChartSeriesEFCoreModel>` instead of
  `DbSet<SeriesEFCoreModel>`, and its model configuration now applies
  `ChartSeriesConfiguration` instead of `SeriesConfiguration`. Consumers referencing
  `SeriesEFCoreModel` or `SeriesConfiguration` must switch to the renamed types.

## [0.1.0-preview.3.0.0] — 2026-02-27

- Maintenance release: dependency and build updates.

## [0.1.0-preview.2.0.0] — 2026-02-19

### Changed

- **`ChartDbContext.Diagrams`** renamed to **`ChartDbContext.Charts`**.

### Fixed

- **`ChartDbContext`** now applies `AxisConfiguration` during model creation. Previously
  `SeriesConfiguration` was applied twice and axis entity configuration was never
  registered, so `AxisEFCoreModel` was not correctly configured.

## [0.1.0-preview.1.0.0] — 2026-02-18

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.2.1] — 2026-02-18

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.2.0] — 2026-02-18

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.1.0] — 2026-02-17

### Added

- Initial release. **`ChartDbContext`**, an EF Core `DbContext` exposing:
  - `Diagrams` — `DbSet<ChartEFCoreModel>`
  - `Types` — `DbSet<ChartTypeEFCoreModel>`
  - `Axes` — `DbSet<AxisEFCoreModel>`
  - `Series` — `DbSet<SeriesEFCoreModel>`

  Model configuration is applied via `ChartConfiguration`, `ChartTypeConfiguration`, and
  `SeriesConfiguration` from `Pure.Chart.RichRelationalModel.EFCore.Models.Configurations`.
