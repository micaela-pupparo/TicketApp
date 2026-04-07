---
description: Use when generating UI, ViewModels, navigation, or reviewing architectural decisions in this WPF MVVM application
# applyTo: '**/*.cs, **/*.xaml'
---

Provide project context and coding guidelines that AI should follow when generating code, answering questions, or reviewing changes.

## Architecture Overview

This project follows a layered architecture combined with the MVVM pattern for WPF.

Main goals:

- Separation of concerns
- Maintainability
- Testability
- Clean and scalable structure

---

## Layers

### 1. Presentation Layer (WPF + MVVM)

Includes:

- Views (XAML)
- ViewModels
- Commands (ICommand)

Rules:

- Do not include business logic in code-behind
- Do not use event handlers (Click, Loaded, etc.)
- Use bindings and ICommand
- Use ObservableCollection for lists
- UI state handled via ViewModel (IsLoading, ErrorMessage, etc.)

---

### 2. Application Layer (Services)

Includes:

- TicketService
- CommentService
- ExportService

Responsibilities:

- Business logic
- Data orchestration
- Async operations

---

### 3. Infrastructure Layer (EF Core)

Includes:

- DbContext
- Entity configurations
- Migrations

Rules:

- Use Include() for relationships
- Use AsNoTracking() for read-only queries
- Avoid N+1 queries

---

## Navigation Strategy

Navigation is handled via a service:

- Interface: IDialogService
- Implementation: DialogService

Rules:

- ViewModels must not instantiate Views
- Do not use "new Window()" inside ViewModels
- Navigation handled via dependency injection
- Use modal windows for:
  - TicketDetailWindow
  - TicketFormWindow

Main structure:

- MainWindow = Ticket list
- Secondary windows for detail and forms

---

## MVVM Rules (Strict)

Always enforce:

- Use INotifyPropertyChanged
- Use ICommand for all UI interactions
- No code-behind logic
- No direct UI manipulation
- All data must flow through bindings

---

## Async and Performance

- Always use async/await for data operations
- Never block the UI thread
- Use IsLoading flags to indicate progress

---

## UI States

Each screen must support:

- Loading (IsLoading)
- Empty (empty collections)
- Error (ErrorMessage)

---

## Design Principles

- Prefer simplicity over overengineering
- Avoid unnecessary abstractions
- Keep ViewModels focused and small
- Use dependency injection for services and navigation

---

## Anti-patterns to avoid

- Code-behind logic
- Event handlers in XAML
- Instantiating Views inside ViewModels
- Blocking calls (.Result / .Wait())
- Mixing UI and business logic

---

## Summary

Prioritize:

1. MVVM purity
2. Clean separation of concerns
3. Readable and maintainable code
