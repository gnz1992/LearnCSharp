# Project 6: Task Manager CLI

**Difficulty:** Advanced
**OOP Focus:** Generics, Design Patterns (Command, Observer, Repository), SOLID principles, Delegates & Events

---

## The Story

Build a full interactive command-line task manager. Users type commands to
create, update, filter, and complete tasks. The application saves data to a
file so tasks persist between runs.

This project introduces **design patterns** and **advanced C#** features.
It is intentionally open-ended - there are multiple valid designs.

---

## Features the application must have

### Task model
A task has:
- ID (auto-incrementing int)
- Title (required, max 100 chars)
- Description (optional)
- Priority: `Low`, `Medium`, `High`, `Critical`
- Status: `Todo`, `InProgress`, `Done`, `Cancelled`
- Due date (optional, nullable `DateTime?`)
- Tags (a list of strings, e.g. "work", "personal")
- Created date, Last modified date

### Commands the user can type

| Command | What it does |
|---------|-------------|
| `add` | Prompts for title, priority, due date, tags and creates a task |
| `list` | Shows all tasks (with filtering options) |
| `done <id>` | Marks a task as Done |
| `start <id>` | Marks a task as InProgress |
| `cancel <id>` | Marks a task as Cancelled |
| `edit <id>` | Prompts to update any field of the task |
| `delete <id>` | Deletes a task (asks for confirmation) |
| `filter priority <level>` | Shows tasks filtered by priority |
| `filter tag <tag>` | Shows tasks with a specific tag |
| `filter due` | Shows tasks due today or overdue |
| `filter status <status>` | Shows tasks with a specific status |
| `sort priority` | Lists tasks sorted by priority (Critical first) |
| `sort due` | Lists tasks sorted by due date (soonest first) |
| `stats` | Shows counts per status and per priority |
| `help` | Lists all commands |
| `quit` | Saves and exits |

---

## Design patterns to apply

### 1. Command Pattern
Each user command (`add`, `done`, `edit`, etc.) is its own class.
- Define an `ICommand` interface with `Execute()` and optionally `Undo()`
- Each class like `AddTaskCommand`, `CompleteTaskCommand` implements `ICommand`
- A `CommandProcessor` receives a raw string, parses it, finds the right command, and calls `Execute()`
- This way: adding new commands doesn't require changing the main loop

### 2. Repository Pattern
Don't scatter data access through the whole program.
- Define an `ITaskRepository` interface:
  - `Add(Task task)`
  - `Update(Task task)`
  - `Delete(int id)`
  - `GetById(int id)`
  - `GetAll()`
  - `GetWhere(Func<Task, bool> predicate)`
- Implement `InMemoryTaskRepository` that stores tasks in a `List<Task>`
- Implement `FileTaskRepository` that reads/writes tasks to a JSON or CSV file
- The commands depend on `ITaskRepository` - they don't care if it's in-memory or on disk

### 3. Observer Pattern (Events & Delegates)
The task system raises events that other parts of the app can listen to.
- Define a `TaskEventArgs` class (inherits `EventArgs`) with the affected task
- `TaskRepository` raises events:
  - `TaskAdded`
  - `TaskCompleted`
  - `TaskDeleted`
- A `NotificationService` subscribes to these events and prints notifications:
  - "Task #5 marked as complete!"
  - "Overdue alert: Task #3 'Fix bug' was due yesterday!"

---

## Generics to use

- `ITaskRepository` uses a generic base: `IRepository<T, TId>` with CRUD operations. `ITaskRepository` then extends `IRepository<Task, int>`.
- Create a generic `Result<T>` type for operations that can fail:
  - Has a `bool IsSuccess` property
  - Has a `T Value` (when success) and a `string Error` (when failure)
  - Commands return `Result<Task>` instead of throwing exceptions for user errors

---

## SOLID principles checklist

Before finishing, verify your design:
- **S** - Single Responsibility: does each class have exactly one reason to change?
- **O** - Open/Closed: can you add a new command without editing existing classes?
- **L** - Liskov: can `FileTaskRepository` replace `InMemoryTaskRepository` without breaking anything?
- **I** - Interface Segregation: are your interfaces small and focused?
- **D** - Dependency Inversion: do high-level classes depend on interfaces, not concrete classes?

---

## Example interaction

```
Task Manager v1.0 | 5 tasks loaded.
Type 'help' for commands.

> add
Title: Fix login bug
Priority (Low/Medium/High/Critical): High
Due date (dd/MM/yyyy or skip): 20/02/2026
Tags (comma-separated or skip): work, backend
Task #6 created. [HIGH] Fix login bug - due 20 Feb 2026

> list
ID  | Priority | Status     | Title                    | Due
----|----------|------------|--------------------------|----------
1   | Medium   | Done       | Update README            |
2   | High     | InProgress | Refactor auth module     | 18 Feb
3   | Critical | Todo       | Deploy to production     | 15 Feb !!OVERDUE
4   | Low      | Todo       | Clean up old branches    |
6   | High     | Todo       | Fix login bug            | 20 Feb

> done 6
Task #6 "Fix login bug" marked as Done!

> filter due
Overdue tasks:
  #3 [CRITICAL] Deploy to production - was due 15 Feb 2026

> stats
Status:    Todo: 2  |  InProgress: 1  |  Done: 2  |  Cancelled: 0
Priority:  Low: 1   |  Medium: 1      |  High: 1  |  Critical: 1

> quit
Saving 5 tasks... Done. Goodbye!
```

---

## File persistence format (your choice)

Pick one:
- **CSV**: one task per line, fields separated by commas (simple but fragile with special chars)
- **JSON**: structured, handles special characters - look at `System.Text.Json`
- **Custom format**: your own line-based format

---

## Suggested build order

1. `Task` model and enums
2. `IRepository<T,TId>` and `InMemoryTaskRepository`
3. Basic `ICommand` and a few commands (`AddTaskCommand`, `ListCommand`)
4. Main loop in `Program.cs` that reads input and dispatches commands
5. `CommandProcessor` to parse and route commands
6. Add more commands one by one
7. Events and `NotificationService`
8. `FileTaskRepository` for persistence
9. `Result<T>` type and wire it through

---

## Hints (not code - just direction)

- For `Func<Task, bool> predicate` in `GetWhere` - the caller passes a lambda like `t => t.Priority == Priority.High`
- For the generic `IRepository<T, TId>`: the interface has methods like `T GetById(TId id)` - very reusable
- C# events use the `event` keyword: `public event EventHandler<TaskEventArgs>? TaskAdded`
- To raise an event: `TaskAdded?.Invoke(this, new TaskEventArgs(task))`
- To subscribe: `repo.TaskAdded += OnTaskAdded`
- For `Result<T>`: use a `static` factory method pattern: `Result<T>.Success(value)` and `Result<T>.Failure("message")`
- Parsing the command string: `string[] parts = input.Split(' ')` - `parts[0]` is the command, the rest are arguments

---

## Bonus Challenges

1. **Undo system** - `ICommand` already has `Undo()` - implement it and add an `undo` CLI command
2. **Recurring tasks** - tasks that auto-recreate themselves after being completed (e.g. "Weekly team meeting")
3. **Sub-tasks** - tasks can have child tasks. A parent task is only "Done" when all children are done.
4. **Export** - `export csv` and `export json` commands write filtered task lists to files
5. **Due-date reminders on startup** - on launch, immediately show all overdue and today-due tasks prominently
