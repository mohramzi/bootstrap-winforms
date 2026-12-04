# Bootstrap WinForms Controls

[![NuGet](https://shields.io)](https://nuget.org)
[![License: MIT](https://shields.io)](https://opensource.org)
[![.NET](https://shields.io)](https://microsoft.com)

A modern, customizable **Bootstrap-styled UI control library** for .NET Windows Forms (`net10.0-windows`). Designed to bring clean web-inspired aesthetics, focus rings, and instant Light/Dark mode theming to desktop applications.

---

## ✨ Included Components

### Windows & Theme Management
* **`BootstrapForm`** — Custom modern window frame with clean title bar styling.
* **`BootstrapDialog`** — Styled modal dialog replacement for standard Windows message boxes.
* **`BootstrapThemeManager`** — Drag-and-drop non-visual component to switch between **Light Mode** and **Dark Mode** across all forms simultaneously.

### Inputs & Forms
* `BootstrapButton`, `BootstrapTextBox`, `BootstrapIconTextBox`, `BootstrapInputGroup`
* `BootstrapCheckBox`, `BootstrapRadio`, `BootstrapToggleSwitch`
* `BootstrapSelect`, `BootstrapMultiSelect`, `BootstrapDatePicker`, `BootstrapNumericUpDown`
* `BootstrapSlider`, `BootstrapRating`

### Navigation & Layout
* `BootstrapNavbar` / `BootstrapMenu`, `BootstrapSidebar`, `BootstrapTab`, `BootstrapTabControl`
* `BootstrapBreadcrumb`, `BootstrapPagination`, `BootstrapStepper`
* `BootstrapCard`, `BootstrapAccordion`, `BootstrapContextMenu`

### Data Display & Feedback
* `BootstrapTable`, `BootstrapListView`, `BootstrapTreeView`
* `BootstrapAlert`, `BootstrapToast`, `BootstrapBadge`, `BootstrapAvatar`
* `BootstrapProgressBar`, `BootstrapSpinner`, `BootstrapToolTip`, `BootstrapLabel`, `BootstrapLinkLabel`

---

## 📦 Installation

Install via **NuGet Package Manager Console**:

```powershell
Install-Package Bootstrap.WinForms
```

Or via **.NET CLI**:

```bash
dotnet add package Bootstrap.WinForms
```

---

## 🚀 Quick Start

### Switching Light & Dark Mode Globally

Drag `BootstrapThemeManager` onto your main form from the Visual Studio Toolbox, or toggle the theme globally from anywhere in your code:

```csharp
using Bootstrap;

// Toggle between Light and Dark Mode across all open forms
BootstrapThemeManager.ToggleTheme();

// Or apply a specific theme with a custom primary color
BootstrapThemeManager.ApplyGlobalTheme(
    BootstrapThemeManager.ThemeMode.Dark, 
    Color.FromArgb(13, 110, 253)
);
```

---

## 📄 License

This project is licensed under the **MIT License**.
