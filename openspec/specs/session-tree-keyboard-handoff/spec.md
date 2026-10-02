# session-tree-keyboard-handoff Specification

## Purpose

Ensures a keystroke typed while a session row is selected in the Sessions panel tree reaches that
session's terminal rather than being silently dropped, so the user does not have to click into the
terminal pane first.

## Requirements

### Requirement: Tree-owned keys are not forwarded
The Sessions panel tree SHALL continue handling the following itself, without forwarding them to
any terminal: F2 (rename), Shift+Delete (delete), and the tree's own navigation keys (Up, Down,
Left, Right, Home, End, PageUp, PageDown).

#### Scenario: Rename still works
- **WHEN** a session row is selected and the user presses F2
- **THEN** the rename interaction starts on that row, exactly as before

#### Scenario: Navigation still works
- **WHEN** a session row is selected and the user presses Up or Down
- **THEN** the tree's selection moves accordingly and no terminal receives the keystroke

### Requirement: Other keystrokes hand off to the selected session's terminal
When the Sessions panel tree has keyboard focus and the selected node is a session with a running
terminal, any keystroke that is not a tree-owned key (per the previous requirement) SHALL move
focus to that session's terminal and SHALL deliver the triggering keystroke to it, in addition to
every keystroke typed afterward.

#### Scenario: Typing while a session is selected
- **WHEN** a session row with a running terminal is selected, the tree has keyboard focus, and the
  user types "hello"
- **THEN** focus moves to that session's terminal and "hello" - including the leading "h" that
  triggered the handoff - appears in the terminal

#### Scenario: Keystroke requiring a modifier the terminal understands
- **WHEN** a session row with a running terminal is selected and the user presses a non-tree-owned
  key combination the terminal would normally interpret (for example Tab, or Ctrl+<letter> other
  than the tree's own Shift+Delete)
- **THEN** focus moves to that session's terminal and the key combination is delivered to it

### Requirement: No eligible terminal leaves current behavior unchanged
When the Sessions panel tree has keyboard focus and either no node is selected or the selected node
has no running terminal to hand off to (for example, a project row, or a session that has not been
launched), a non-tree-owned keystroke SHALL NOT raise an error and SHALL be left exactly as it
behaves today.

#### Scenario: Typing with a project row selected
- **WHEN** a project row is selected and the user types a character
- **THEN** no terminal receives the keystroke and nothing fails
