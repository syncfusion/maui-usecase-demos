# Mind Map Maker for Visual Brainstorming

## .NET MAUI Application Specification

**Version:** 1.1
**Status:** Revised. Approved for spike work. Not yet approved for full implementation (see Section 12).
**Application Name:** Mind Map Maker
**Application Type:** Interactive Visual Brainstorming Showcase
**Platform:** .NET MAUI
**Primary Control:** Syncfusion SfDiagram
**Architecture:** MVVM
**Data Storage:** In-memory only
**Target Platforms:** Windows, Android, iOS, and Mac Catalyst
**Target Audience:** Students, Educators, Business Analysts, Product Managers, Software Architects, and Project Managers

---

## 0. Changes From Version 1.0

| Area | Version 1.0 | Version 1.1 |
|---|---|---|
| SfDiagram layout | Assumed a native MindMap layout | Mind map layout is calculated by the app (MindMapLayoutService). Native layout is not assumed. |
| Bidirectional branches | Assumed native support | Built in the app layout logic. |
| Drag and drop | Mentioned without rules | Dragging does not change relationships in v1. Reordering uses explicit commands. |
| Export | PNG, SVG, PDF required | PNG required. SVG and PDF optional, each validated separately. |
| Undo and redo | Listed as a feature | Command history owned by the app, synchronized with the model. |
| Expand and collapse | Listed as a feature | Collapsed topics stay in the model. Only visibility and layout change. |
| Text view | Full view | Read-only in v1. |
| Node styling | Ten properties | Three properties in v1: fill color, shape, font size. Text color is included for contrast. |
| Multiple maps | Full document management | Session list with create, switch, and delete. No rename, duplicate, or other document tools in v1. |
| Supporting controls | Controls assigned to many operations | Each control has a stated reason. Native MAUI controls are used where they are simpler. |

---

## 1. Solution Overview

### 1.1 Purpose

Mind Map Maker is an interactive visual brainstorming application. Users create a central topic, add branches and subtopics, arrange them in a readable layout, and explore the map.

The app is inspired by the Syncfusion React Mind Map Maker showcase. It is not a feature copy. The React showcase is a reference only. Each feature in this spec is checked against the .NET MAUI Syncfusion Diagram before it is built.

SfDiagram is the workspace. The diagram shows the map. The topic model holds the data.

### 1.2 Core Capabilities (Version 1)

- Create a mind map with one central topic.
- Add main topics, subtopics, and sibling topics.
- Edit topic text, fill color, shape, and font size.
- Delete a topic and, after confirmation, its descendants.
- Lay out the map automatically, with main branches on the left and right.
- Expand and collapse branches.
- Zoom, pan, and fit the map to the screen.
- Undo and redo editing commands.
- Search topics and jump to a result.
- View the map as a read-only hierarchical list.
- Open predefined sample maps.
- Keep several maps in memory during one app session.
- Export the diagram as PNG.

### 1.3 Data Management

All data lives in memory. The app uses:

- `ObservableCollection<T>` for lists that the UI shows.
- Observable properties (CommunityToolkit.Mvvm) for values the UI binds to.
- One application-level session service.
- MVVM data binding.

No database, no local files for maps, and no restore after restart. Data is lost when the process ends. Exported files are the only files the app writes, and they are created only when the user asks for them.

---

## 2. Business Problem

### 2.1 Problem Statement

Brainstorming sessions produce many ideas and many links between them. Plain notes make these links hard to see. Users cannot easily:

- See how ideas relate to each other.
- Sort topics into levels of importance.
- Turn a loose list into a clear structure.
- Change the structure without rewriting everything.

### 2.2 Example

A software architect plans a mobile application.

**Central topic:** Mobile Application

**Main topics:** UI Design, Architecture, Data Management, Testing, Deployment

**Subtopics:**

- UI Design: Navigation, Themes, Accessibility
- Architecture: MVVM, Services, Dependency Injection
- Data Management: Models, Collections, Data Binding
- Testing: Unit Testing, UI Testing, Platform Testing
- Deployment: Windows, Android, iOS, Mac Catalyst

The app shows these links as connected nodes. The architect can add a branch, move the view, and change a color without losing the structure.

---

## 3. Objectives

The user can:

1. Create a map from a central topic.
2. Build a structure with several levels of subtopics.
3. Edit topic text and basic style.
4. Delete topics safely, with undo.
5. Let the layout place topics without manual positioning.
6. Collapse and expand branches to manage large maps.
7. Move around a large map and search it.
8. Undo and redo changes.
9. Read the map as a text outline.
10. Export the diagram as an image.
11. Open sample maps and edit them without changing the originals.

### 3.1 Primary Objective

Build an interactive mind map editor on Syncfusion .NET MAUI SfDiagram. The app must show clearly which parts use SfDiagram features and which parts the app builds itself.

### 3.2 Out of Scope (Version 1)

- AI features of any kind, including AI-generated maps, prompts, and Azure OpenAI.
- Database, SQLite, cloud storage, and local JSON persistence.
- Saving or loading maps as files. Only image export is allowed.
- User accounts and authentication.
- Real-time collaboration and sync.
- Drag-to-reparent (moving a topic to a new parent by dragging). This is an optional later feature.
- Rename, duplicate, and reorder of whole maps.
- Vertical (top and bottom) branch layout.
- Print.

---

## 4. Technology Decisions

### 4.1 SfDiagram Capabilities

The .NET MAUI Diagram documentation describes nodes, connectors, labels, ports, symbol palettes, zoom and pan support, selection, and export. The documentation lists flowchart and organization chart use cases. It does not list a mind map layout.

The repository sample `DiagramBuilder` uses the `Syncfusion.Maui.Diagram` package with:

- `Node` and `Connector` collections bound to `SfDiagram`.
- Connector kinds for straight, orthogonal, and Bezier connectors.
- An export pipeline with PNG, JPEG, PDF, and SVG format options.
- Mind map templates that are created in code.

The `DiagramBuilder` sample shows these APIs in use. It does not prove that every export format works on every platform. The layout documentation page could not be read during this review, so the layout API is not confirmed.

**Decision:** The app calculates topic positions itself. The app does not depend on a native mind map layout. Each SfDiagram feature used in v1 must be confirmed in a spike before the feature is built (see Section 12).

### 4.2 Verification Status

| Capability | Status | Evidence | Action |
|---|---|---|---|
| Node and connector collections | Confirmed | `DiagramBuilder` sample | Use. |
| Straight and orthogonal connectors | Confirmed | `DiagramBuilder` sample | Use. |
| Bezier connectors | Probable | `DiagramBuilder` sample uses them | Confirm in spike. Fall back to orthogonal. |
| Native mind map layout | Not confirmed | Not in documentation read | Do not use. App layout is used. |
| Automatic layout API | Not confirmed | Layout page not readable | Use app layout. Set node positions directly. |
| Pan and zoom | Probable | Documented as a diagram feature | Confirm zoom range and touch support in spike. |
| Inline text editing on node | Not confirmed | Not in documentation read | Use the properties panel for text edits in v1. Add inline editing only if the spike confirms it. |
| Node visibility (for collapse) | Not confirmed | Not in documentation read | Confirm in spike. If missing, remove collapsed nodes and connectors from the diagram collections and keep them in the model. |
| Selection events | Confirmed | `DiagramBuilder` uses `SelectionChanged` | Use. |
| PNG export | Confirmed | `DiagramBuilder` export pipeline | Use. Priority. |
| JPEG export | Confirmed | `DiagramBuilder` export pipeline | Not required. |
| PDF export | Probable | Format listed in sample | Validate per platform. Optional. |
| SVG export | Probable | Format listed in sample | Validate per platform. Optional. |

### 4.3 Supporting Controls

Use Syncfusion controls where they add value. Use native MAUI controls where they are simpler.

| Control | Use in v1 | Reason |
|---|---|---|
| SfDiagram | Mind map canvas, selection, zoom, pan, export | Primary control. |
| SfButton | Primary toolbar actions (Add Topic, Add Subtopic, Add Sibling, Delete, Undo, Redo, Zoom, Fit, Export) | Consistent styling. |
| SfListView | Sample map list, current session map list, search results, text view | Grouped and styled lists. Text view uses indentation by depth. |
| SfTextInputLayout | Map name, central topic, topic title, search box | Labels and validation messages. |
| SfComboBox | Shape, connector type, font size | Fixed choices with search not needed. |
| SfPopup | New map dialog, delete confirmation, export options | Modal dialogs. |
| Native `Picker` or `Button` | Branch direction (Left, Right, Auto), expand and collapse toggles | Two or three fixed options. Simpler than a Syncfusion control. |
| Native `ScrollView`, `Grid`, `VerticalStackLayout` | Page layout | Standard layout. |

---

## 5. Layout Strategy

### 5.1 Principle

The app owns the layout. `MindMapLayoutService` calculates a position for every visible topic. SfDiagram draws the nodes at those positions. Connectors follow the source and target nodes.

The layout is recalculated after each structural change, expand or collapse, branch direction change, or sample load.

### 5.2 Rules

1. The central topic sits at the center of the layout area.
2. Each main topic belongs to the left side or the right side.
3. Each subtopic belongs to the same side as its main topic. It inherits the side.
4. Within one side, main topics are placed in sibling order from top to bottom.
5. Each topic's children are placed to the right of it (on the right side) or to the left of it (on the left side).
6. The vertical position of a parent is the middle of its visible children. A leaf takes the next free row.
7. The space between sibling rows depends on the number of visible leaves below each sibling. This prevents overlaps.
8. Layout uses `SortOrder` only. It never changes `SortOrder`. User order is kept.
9. Collapsed topics have no visible children. Their subtree takes one row.

### 5.3 Side Assignment

- When a new main topic is added, it goes to the side with fewer main topics. On a tie, it goes to the right.
- The user can change a main topic's side to Left, Right, or Auto. Auto means the app assigns the side by the rule above.
- Changing the side of a main topic moves its whole subtree.

### 5.4 Output

The layout service returns a position for each visible topic. The `DiagramAdapter` writes those positions to the nodes. The layout service does not touch the topic model except for reading it.

---

## 6. Core Mind Map Structure

### 6.1 Structure Components

Every map contains:

1. One central topic.
2. Main topics, directly connected to the central topic.
3. Subtopics, connected to their parent topic at any depth.
4. Connectors, one for each parent-child link.

### 6.2 Central Topic

- Has an ID, title, fill color, text color, shape, and font size.
- Has no parent.
- Is always visible.
- Cannot be deleted. The delete command is disabled for it.
- Cannot be a sibling target. Add Sibling is disabled for it.

### 6.3 Main Topics

- Have a parent ID that points to the central topic.
- Have a side (Left, Right, or Auto).
- Are placed by the layout rules in Section 5.

### 6.4 Subtopics

- Have a parent ID that points to a main topic or another subtopic.
- Inherit the side of their main topic.
- Can be nested as deep as the user needs. The layout handles depth. Very deep maps may need horizontal scrolling. Performance targets are in Section 11.

### 6.5 Hierarchy Rules

- Every topic has a unique ID.
- Every topic except the central topic has a parent ID.
- A topic cannot be its own parent.
- A topic cannot become a descendant of itself. The app checks this before any change.
- Deleting a topic deletes its descendants too, after confirmation when there are descendants.
- Expanding or collapsing never deletes data.

### 6.6 Sibling Order

- Each topic has a `SortOrder` among its siblings. Values are integers starting at 0.
- Add Sibling inserts the new topic directly after the selected topic.
- Move Up and Move Down swap a topic with its previous or next sibling. These commands are undoable.
- Layout and the text view use `SortOrder`. Changing layout never changes `SortOrder`.

---

## 7. Interaction Rules

### 7.1 Selection

- A single tap on a node selects it. The properties panel shows that node.
- A tap on empty canvas clears the selection. The properties panel shows the map summary.
- Add Topic, Add Subtopic, and Add Sibling select the new topic.
- Selection in SfDiagram and selection in the view model must stay the same. The view model is the source. The diagram follows it.
- Only one topic is selected at a time in v1.

### 7.2 Text Editing

- v1 edits text in the properties panel (SfTextInputLayout). Changes apply when the user presses Enter or leaves the field.
- If the spike confirms inline editing on the node, double-tap opens inline editing. The inline editor writes to the same model property.
- A blank title is not allowed. The app restores the previous title and shows a message.

### 7.3 Dragging Nodes

Dragging a node does not change any relationship in v1.

- Under automatic layout, a dragged node snaps back to its layout position when the layout next runs.
- The app may disable dragging for nodes. If the spike shows that dragging cannot be turned off per node, the drag result is discarded and the layout runs again.
- Reordering is done with Move Up and Move Down. Each move is one undoable command.
- Drag-to-reparent (dropping a topic under a different parent) is out of v1.

### 7.4 Branch Direction

- Main topics alternate sides as they are added (Section 5.3).
- The user can set a main topic to Left, Right, or Auto.
- A subtopic cannot have its own side. It follows its main topic.
- Changing side moves the whole subtree. The layout runs again.

### 7.5 Expand and Collapse

- Each topic has an `IsExpanded` value. Collapsed means the children are hidden.
- Collapsing a topic hides its descendants and their connectors. The descendants stay in the model.
- Expanding a topic shows its children again, with the same state they had before.
- The central topic is always visible.
- Expand All and Collapse All change `IsExpanded` for every topic that has children.

### 7.6 Deletion

- Deleting a leaf topic (no children) needs no confirmation.
- Deleting a topic with descendants opens an SfPopup confirmation. The popup shows the count of topics that will be removed.
- Deleting the central topic is disabled.
- Every deletion is one undoable command. Undo restores the topic, its descendants, their order, and their connectors.

### 7.7 Zoom and Pan

- Zoom In and Zoom Out change the zoom by a fixed step.
- Zoom is limited to 25% to 300%.
- Fit to Screen sets the zoom so that the whole visible map fits.
- Pan works with mouse drag and touch drag, as the platform allows.
- The zoom level is saved with the map in session memory, so switching maps restores it.

### 7.8 Selection With Empty Map

- A new map has one central topic and nothing else. The central topic is selected.
- Delete, Add Sibling, Move Up, and Move Down are disabled when they do not apply.

---

## 8. User Workflow

### Step 1: Launch

- Load the sample maps into memory. Open the first sample map.
- Show the header, toolbar, diagram canvas, and properties panel.
- Show the status bar with zoom, topic count, and the selected topic.

### Step 2: Create a Map

The user chooses **New Mind Map**. An SfPopup asks for:

- Map name (required).
- Central topic title (required).
- Layout orientation (Horizontal only in v1, shown as read-only).

On **Create**:

- A new map is added to the session list and becomes the active map.
- The central topic is created and selected.
- The diagram is centered.

On **Cancel**, nothing changes.

### Step 3: Add a Main Topic

The user selects the central topic and chooses **Add Topic**.

- A new main topic is created. It is placed on the side chosen by Section 5.3.
- A connector is created.
- The layout runs.
- The new topic is selected. The title field in the properties panel gets focus.

### Step 4: Add a Subtopic

The user selects a topic and chooses **Add Subtopic**.

- The new topic is the last child of the selected topic.
- The selected topic is expanded if it was collapsed.
- The layout runs. The new topic is selected.

### Step 5: Add a Sibling

The user selects a non-central topic and chooses **Add Sibling**.

- The new topic has the same parent and is inserted after the selected topic.
- The layout runs. The new topic is selected.

### Step 6: Edit a Topic

The user edits the title, fill color, text color, shape, font size, or branch side in the properties panel. Each change is one undoable command where the change is discrete. Text changes that happen within one editing session are merged into one command.

### Step 7: Organize

- Move Up and Move Down change sibling order.
- Expand and Collapse show or hide branches.
- Branch side changes move subtrees.

### Step 8: Navigate

- Zoom In, Zoom Out, Fit to Screen, and pan.
- Search (Section 9.2) selects a topic. Its ancestors are expanded and the view moves to it.

### Step 9: Export

The user chooses **Export**, then PNG. SVG and PDF appear only if the spike confirms them on the platform. The app saves the file through the platform's share or save flow. Export does not store anything in the session.

### Step 10: Switch Maps

The session list shows all maps created or opened in this run. The user can switch maps or delete a map. Switching restores that map's topics, expansion state, side settings, and zoom.

---

## 9. Functional Requirements

### FR-01: Create Map

**Inputs:** Map name, central topic title.
**Behavior:** Create a map with a unique ID, a central topic, and an empty undo history. Add it to the session. Make it active.
**Validation:** Map name and central topic title are required. Blank or whitespace-only values are rejected.

### FR-02: Add Main Topic

**Behavior:** Create a topic whose parent is the central topic. Assign a side (Section 5.3). Set `SortOrder` to the end of the list. Create a connector. Run the layout. Select the topic.

### FR-03: Add Subtopic

**Behavior:** Create a topic whose parent is the selected topic. Set `SortOrder` to the end of its children. Expand the parent if it was collapsed. Create a connector. Run the layout. Select the topic.

### FR-04: Add Sibling

**Behavior:** Create a topic with the same parent as the selected topic. Insert it after the selected topic. Renumber `SortOrder` for later siblings. Run the layout.
**Restriction:** Not allowed for the central topic.

### FR-05: Edit Topic

**Editable properties in v1:**

- Title (required, not blank).
- Fill color (from a fixed palette of 8 colors).
- Text color (from the same palette).
- Shape (Rounded Rectangle, Rectangle, Ellipse).
- Font size (12, 14, 16, 20, 24).
- Branch side (main topics only).

**Behavior:** Update the model. The adapter updates the node. Editing never changes parent or sibling order.

### FR-06: Delete Topic

**Behavior:** Remove the topic, its descendants, and their connectors from the model and diagram. Run the layout. Add an undo entry.
**Confirmation:** Required when there are descendants. Not required for leaves.
**Restriction:** Central topic cannot be deleted.

### FR-07: Automatic Layout

**Behavior:** Run `MindMapLayoutService` after every structural change, expand or collapse, side change, or sample load. Positions follow Section 5.
**Quality target:** No two visible nodes overlap. Connectors do not pass through nodes where a simple route exists. Connector routing quality is checked in the spike.

### FR-08: Branch Side

**Options:** Left, Right, Auto (for main topics).
**Behavior:** Update the side. Move the subtree. Run the layout.

### FR-09: Expand and Collapse

**Operations:** Expand Selected, Collapse Selected, Expand All, Collapse All.
**Behavior:** Change `IsExpanded`. Hide or show descendants and connectors. Run the layout. Keep all data.

### FR-10: Node Style

**Properties in v1:** Fill color, text color, shape, font size.
**Behavior:** The change is shown on the node at once.
**Deferred:** Border color, border thickness, opacity, font weight. These are not in v1.

### FR-11: Connector Style

**Properties in v1:** Connector type (Straight, Orthogonal, and Bezier if the spike confirms it).
**Deferred:** Stroke color and stroke thickness. Add them only if the spike shows they are easy to set.
**Behavior:** Connectors follow their source and target nodes. Changing the type updates all connectors.

### FR-12: Zoom and Pan

**Operations:** Zoom In, Zoom Out, Reset Zoom (100%), Fit to Screen, pan.
**Range:** 25% to 300%.
**Behavior:** Mouse and touch as the platform allows.

### FR-13: Undo and Redo

**Commands covered:**

- Add topic (main, subtopic, sibling).
- Delete topic (with descendants).
- Edit topic property (title, color, shape, font size).
- Change branch side.
- Move Up and Move Down.

**Not undoable:** Expand, collapse, zoom, pan, selection. These are view state. They are saved per map but not in the history.

**Behavior:** Undo and redo change the model first. Then the layout runs and the adapter updates the diagram. See Section 10.4.

### FR-14: Diagram View

**Behavior:** SfDiagram shows the active map. It shows nodes, connectors, selection, zoom, and pan. The diagram is a view of the model. It does not store data.

### FR-15: Text View

**Behavior:** Show the active map as an outline in an SfListView. Each row shows a topic title, indented by depth. Collapsed topics show their children as hidden.
**Read-only:** No editing in v1. Tapping a row selects the topic in the diagram and in the properties panel.
**Sync:** Reads the same model. Updates when the model changes.

### FR-16: Search

**Fields:** Title and description. (The description is not editable in v1, so it is empty for most topics. Search still checks it.)
**Behavior:** Matches are listed in an SfListView. Tapping a result expands its ancestors, selects the topic, and centers the view on it.
**Empty result:** Show "No topics match your search."

### FR-17: Sample Maps

**Samples:** Software Development, Project Planning, Product Roadmap, Learning Roadmap, Business Strategy.
**Behavior:** Each sample is a fixed definition in code. Opening a sample creates a new copy in the session. Editing the copy never changes the definition.
**Repeat opens:** A session may open the same sample more than once. Each copy gets a new ID.

### FR-18: Export

**Formats:**

| Format | Status | Rule |
|---|---|---|
| PNG | Required | Ship in v1. |
| SVG | Optional | Ship only if the spike shows a correct export on all four platforms. |
| PDF | Optional | Ship only if the spike shows a correct export on all four platforms. |

**Fallback:** If SVG or PDF is not confirmed, the option is hidden. The app does not build its own renderer.
**Content:** The full diagram, not only the visible area. Colors, connectors, and labels must appear in the file.
**Output:** The file goes through the platform save or share flow. Nothing is saved in app storage.

### FR-19: Session Maps

**Operations:** Create, select (switch), delete.
**Not in v1:** Rename, duplicate.
**Behavior:**

- Creating a map never changes existing maps.
- Switching restores that map's data, expansion state, sides, zoom, and undo history.
- Deleting a map asks for confirmation and removes it from the session. Its undo history is removed too.
- Samples can be opened again as new copies.

---

## 10. Architecture

### 10.1 Principle

The topic model is the only source of truth. The diagram is a view. Every change starts in the model. The adapter then updates the diagram.

### 10.2 Components

| Component | Responsibility |
|---|---|
| `MindMapDocument` | One map: ID, name, root topic ID, topics, layout settings, zoom, and undo history reference. |
| `MindMapTopic` | One topic: ID, parent ID, title, description, side, `IsExpanded`, `SortOrder`, style. |
| `TopicStyle` | Fill color, text color, shape, font size. |
| `MindMapLayoutSettings` | Orientation (Horizontal in v1), connector type, spacing values. |
| `MindMapSessionService` | Holds the list of session maps and the active map. Singleton. |
| `MindMapEditorViewModel` | Runs commands for the active map. Holds the selected topic. Exposes bindable state. |
| `DiagramAdapter` | Turns topics into SfDiagram nodes and connectors. Writes positions. Reads selection and zoom changes back to the view model. |
| `MindMapLayoutService` | Calculates positions for visible topics (Section 5). |
| `UndoRedoService` | Keeps the command history for one map. |
| `MindMapExportService` | Exports the diagram to the supported formats and calls the platform save or share flow. |
| `SampleMapCatalog` | Holds the five sample definitions in code. Returns new copies. |

### 10.3 Data Flow

1. User action (for example, Add Subtopic) calls a command in `MindMapEditorViewModel`.
2. The command changes the model and records an undo entry.
3. `MindMapLayoutService` runs over the visible topics.
4. `DiagramAdapter` adds, removes, or updates nodes and connectors to match the model.
5. Selection and zoom changes in SfDiagram go back to the view model through events.

### 10.4 Undo and Redo

- Each command stores enough data to reverse itself. For delete, the command stores the removed topic subtree and each topic's `SortOrder`.
- Undo applies the reverse action to the model. Then the layout runs and the adapter syncs.
- Redo applies the original action again.
- A new command after an undo clears the redo stack.
- Text edits within one editing session form one command. The session ends when the field loses focus or Enter is pressed.
- The history is capped at 100 commands per map.

### 10.5 Adapter Rules

- Nodes are keyed by topic ID. The adapter never creates a node without a topic.
- Connectors are keyed by parent and child ID. A connector is removed when either end is removed.
- The adapter does not store business data. It reads from the model.

---

## 11. Non-Functional Requirements

| Area | Target |
|---|---|
| Map size | Smooth editing up to about 300 visible topics. Behavior above that is not guaranteed in v1. |
| Layout time | Under 100 ms for 300 visible topics on a mid-range desktop. Measured in the spike. |
| Memory | Sessions hold only what the user opens. No background save. |
| Platforms | Windows, Android, iOS, Mac Catalyst. Each platform is tested in the spike. |
| Accessibility | Every button has a label for screen readers. Colors have enough contrast for text (WCAG AA target). Keyboard use on desktop for main commands. |
| Privacy | No data leaves the device. No analytics. |

---

## 12. Open Decisions and Spike Plan

Before full implementation, run a short spike. It confirms the items marked "Not confirmed" or "Probable" in Section 4.2. Each spike result is recorded in a short note in this folder.

| Spike | Question | Pass condition | If it fails |
|---|---|---|---|
| S1 | Can SfDiagram show nodes at set positions and update them on each layout run? | Positions update without flicker on all four platforms. | Rebuild the diagram on each layout. Check speed. |
| S2 | Can node visibility or removal be used for collapse? | Collapsed topics disappear with connectors. Expand restores them. | Remove and re-add nodes from the model. |
| S3 | Are Bezier connectors available and correct? | Connectors draw and follow nodes. | Use orthogonal only. Remove Bezier from the connector list. |
| S4 | Can the user drag nodes, and can dragging be turned off per node? | Drag behavior matches Section 7.3. | Discard drag results and run layout again. |
| S5 | Does inline text editing exist on nodes? | Works on all platforms. | Keep the properties panel editor only. |
| S6 | Does PNG export include the full diagram and all colors and connectors? | Image matches the diagram on all platforms. | Escalate. PNG is required. |
| S7 | Do SVG and PDF export work correctly? | Each format passes on all platforms. | Hide the option. Remove from v1. |
| S8 | Zoom range, pan, and touch behavior | 25% to 300%, pan works with mouse and touch. | Use the platform default and state the range that works. |
| S9 | Layout speed with 300 topics | Section 11 target met. | Reduce spacing work or limit the visible depth. |

### Open Decisions for the Product Owner

1. Confirm that dragging does not reparent topics in v1 (Section 7.3).
2. Confirm that Horizontal is the only orientation in v1.
3. Confirm that text editing is in the properties panel in v1, with inline editing added only if S5 passes.
4. Confirm the export scope: PNG required, SVG and PDF optional.
5. Confirm that map rename and duplicate are out of v1.

---

## 13. Application Screens

### 13.1 Desktop Layout

- **Header:** App name, active map name, New Mind Map, Sample Maps, Export.
- **Compact toolbar:** Add Topic, Add Subtopic, Add Sibling, Delete, Undo, Redo, Move Up, Move Down, Expand, Collapse, Zoom In, Zoom Out, Fit to Screen.
- **Main canvas:** SfDiagram, large, central.
- **Properties panel (collapsible):** Title, fill color, text color, shape, font size, branch side, connector type. Shows map summary when nothing is selected.
- **Session list:** Lists the maps in this session. Used to switch maps.
- **Text view:** Toggled from the header. Shows the read-only outline.
- **Status bar:** Zoom, total topics, selected topic title.

### 13.2 Mobile Layout

Mobile does not show the full desktop workspace.

- **Compact header:** Map name and an overflow menu (New Mind Map, Sample Maps, Session Maps, Export, Text View).
- **SfDiagram:** Occupies most of the screen.
- **Contextual bottom toolbar:** Shows Add Subtopic, Add Sibling, Delete, Undo, Redo for the selected topic.
- **Floating action button:** Add Topic.
- **Properties:** Bottom sheet (SfPopup in bottom position) for the selected topic.
- **Text view and search:** Full-page views.

### 13.3 Screen States

| State | What the user sees |
|---|---|
| Empty session | Sample map opens on launch. A banner offers New Mind Map. |
| No selection | Properties panel shows map summary. Selection-only commands are disabled. |
| Topic selected | Properties panel shows the topic. |
| Central topic selected | Delete and Add Sibling are disabled. |
| Confirmation | SfPopup asks before deleting a topic with descendants. |
| Export in progress | Export button shows busy. The diagram stays usable. |
| Search with no match | "No topics match your search." |

---

## 14. Glossary

| Term | Meaning |
|---|---|
| Map | One mind map in the session. |
| Central topic | The root topic. It has no parent. |
| Topic | One node in a map. |
| Main topic | A topic whose parent is the central topic. |
| Subtopic | A topic whose parent is not the central topic. |
| Side | Left or Right of the central topic. Main topics have a side. Subtopics inherit it. |
| Visible topic | A topic whose ancestors are all expanded. |
| Session | The period from app start to app exit. |
