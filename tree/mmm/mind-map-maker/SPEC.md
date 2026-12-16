# Mind Map Maker for Visual Brainstorming

## .NET MAUI Application Specification

**Version:** 1.0
**Application Name:** Mind Map Maker
**Application Type:** Interactive Visual Brainstorming Showcase
**Platform:** .NET MAUI
**Primary Control:** Syncfusion SfDiagram
**Primary Capability:** Interactive Mind Map Creation and Editing
**Architecture:** MVVM
**Data Storage:** In-Memory Collections
**Target Platforms:** Windows, Android, iOS, and Mac Catalyst
**Target Audience:** Students, Educators, Business Analysts, Product Managers, Software Architects, and Project Managers

---

## 1. Solution Overview

### Purpose

Mind Map Maker is an interactive visual brainstorming application that allows users to create, organize, and visualize ideas through hierarchical mind maps.

The application is inspired by the Syncfusion React Mind Map Maker showcase and adapted for .NET MAUI using Syncfusion controls.

Users can create a central topic, add related branches, organize subtopics, customize their appearance, and navigate the complete mind map.

The application focuses on the visual representation and interactive management of mind map structures.

The entire experience is centered around **Syncfusion SfDiagram**, which serves as the primary workspace for creating and editing mind maps.

### Core Capabilities

The application should support:

- Creating mind maps.
- Adding central topics.
- Adding main topics.
- Adding subtopics.
- Adding sibling topics.
- Editing topic text.
- Deleting topics.
- Organizing hierarchical relationships.
- Automatic mind map layout.
- Left and right branch positioning.
- Expanding and collapsing branches.
- Customizing node appearance.
- Customizing connectors.
- Zooming and panning.
- Undo and redo.
- Switching between diagram and text views.
- Searching topics.
- Exporting mind maps.
- Working with predefined sample mind maps.

### Data Management

All mind map data must be maintained in memory.

Use:

- ObservableCollection
- Observable properties
- Application-level state management
- MVVM data binding

No database or persistent file storage is required.

Mind maps should remain available while the application is running.

Data is cleared when the application process terminates.

---

## 2. Business Problem

### Problem Statement

Brainstorming sessions often involve multiple ideas, topics, and relationships.

Traditional note-taking methods make it difficult to:

- Understand relationships between ideas.
- Organize topics hierarchically.
- Visualize complex information.
- Identify major and supporting concepts.
- Rearrange ideas dynamically.
- Present information clearly.

### Example

A software architect wants to organize the structure of a mobile application.

**Central Topic:** Mobile Application

**Main Topics:**

1. UI Design
2. Architecture
3. Data Management
4. Testing
5. Deployment

**Subtopics:**

- **UI Design:** Navigation, Themes, Accessibility
- **Architecture:** MVVM, Services, Dependency Injection
- **Data Management:** Models, Collections, Data Binding
- **Testing:** Unit Testing, UI Testing, Platform Testing
- **Deployment:** Windows, Android, iOS, Mac Catalyst

The application displays these relationships through connected nodes in an interactive diagram.

---

## 3. Solution Objectives

The application should enable users to:

1. Create a mind map from a central topic.
2. Add unlimited logical branches, subject to practical performance limits.
3. Add multiple levels of subtopics.
4. Edit and rename topics.
5. Delete topics and their associated branches.
6. Organize topics using automatic layouts.
7. Customize node colors, shapes, and text.
8. Customize connector appearance.
9. Expand and collapse branches.
10. Navigate large mind maps.
11. Undo and redo editing operations.
12. Switch between visual and hierarchical text views.
13. Search and locate topics.
14. Export diagrams.
15. Explore predefined sample mind maps.

### Primary Objective

Build a fully interactive mind map editor using Syncfusion .NET MAUI Diagram.

### Out of Scope

The following features must not be implemented:

- AI integration.
- AI-generated mind maps.
- AI prompts.
- Azure OpenAI.
- SQLite.
- Database integration.
- Cloud storage.
- Local JSON persistence.
- File-based mind map saving and loading.
- User authentication.
- Real-time collaboration.
- Online synchronization.
- User account management.

The solution must remain focused on mind map creation and visualization.

---

## 4. Hero Control Strategy

### Primary Control

**Syncfusion SfDiagram**

SfDiagram is the core component of the application.

It is responsible for:

- Rendering the mind map.
- Displaying topics as nodes.
- Connecting topics through connectors.
- Managing diagram selection.
- Supporting topic interactions.
- Applying automatic layouts.
- Supporting zoom and pan.
- Displaying customized topic styles.

### Mind Map Layout

Use the Syncfusion MindMap layout.

Recommended configuration:

- Layout Type: MindMap
- Default Orientation: Horizontal
- Root Topic: Central Position
- Main Branches: Left and Right
- Child Topics: Hierarchical
- Automatic Layout: Enabled

### Supporting Syncfusion Controls

**SfButton**

Use for: New Mind Map, Add Topic, Add Subtopic, Add Sibling, Delete, Undo, Redo, Zoom In, Zoom Out, Fit to Screen, Expand All, Collapse All, Export.

**SfListView**

Use for: Sample mind map selection; hierarchical text representation where suitable; topic search results; current-session mind map selection.

**SfTextInputLayout**

Use for: Mind map name; central topic name; topic editing; topic search.

**SfComboBox**

Use for: Layout orientation; topic shape; connector type; font size; branch direction.

**SfPopup**

Use for: Creating a new mind map; editing topic properties; deletion confirmation; export options.

Use standard .NET MAUI layout elements where necessary for positioning and arranging Syncfusion controls.

---

## 5. Core Mind Map Structure

### Objective

Represent ideas through a hierarchical structure consisting of topics and their relationships.

### Structure Components

Every mind map contains:

1. Central Topic
2. Main Topics
3. Subtopics
4. Topic Relationships
5. Connectors

### 5.1 Central Topic

The central topic represents the main idea.

Example: **Project Planning**

Properties:

- Unique ID
- Title
- Description
- Background Color
- Text Color
- Shape
- Font Size

Rules:

- Each mind map contains exactly one central topic.
- The central topic has no parent.
- All other topics must be connected directly or indirectly to it.
- The central topic cannot be deleted independently.

### 5.2 Main Topics

Main topics are directly connected to the central topic.

Example (Project Planning): Requirements, Design, Development, Testing, Deployment.

Properties:

- Unique ID
- Parent ID
- Title
- Branch Direction
- Style

Main topics may be positioned on either side of the central topic.

### 5.3 Subtopics

Subtopics represent additional information under a parent topic.

Example (Development):

- Frontend
  - UI Components
  - Navigation
  - Styling
- Backend
  - API
  - Services
  - Data Models

Subtopics may contain additional child topics.

### 5.4 Hierarchy Rules

- Every topic must have a unique identifier.
- Every topic except the root must have a parent.
- One parent can contain multiple children.
- A topic cannot be its own parent.
- Circular relationships are not permitted.
- Deleting a parent also deletes its descendants after confirmation.
- Moving topics must preserve valid parent-child relationships.

### 5.5 Topic Ordering

Each topic should maintain a sibling order.

The application must support:

- Adding a topic after an existing sibling.
- Reordering sibling topics.
- Maintaining topic order during layout updates.
- Preserving the logical hierarchy after rearrangement.

---

## 6. User Workflow

### Step 1: Launch Application

When the application starts:

- Display the Mind Map Maker workspace.
- Initialize the diagram.
- Load a predefined sample mind map into memory.
- Display the toolbar.
- Display the diagram canvas.
- Enable topic selection.

### Step 2: Create Mind Map

User selects **New Mind Map**.

Display a popup with: Mind Map Name, Central Topic, Orientation, Create, Cancel.

After selecting Create:

- Create a new in-memory mind map.
- Generate the root topic.
- Initialize the topic collection.
- Render the central node.
- Center the diagram.

### Step 3: Add Main Topic

User selects the central topic and chooses **Add Topic**.

Expected behavior:

- Create a new topic.
- Assign the root as its parent.
- Generate a connector.
- Update the diagram.
- Apply automatic layout.
- Enter topic editing mode.

### Step 4: Add Subtopic

User selects an existing topic and chooses **Add Subtopic**.

Expected behavior:

- Create a child topic.
- Assign the selected topic as its parent.
- Update the hierarchy.
- Create the connector.
- Refresh the layout.

### Step 5: Edit Topic

User selects or double-taps a topic.

Allow editing: Title, Description, Color, Shape, Font Size, Branch Direction.

Changes must immediately update the diagram.

### Step 6: Organize Mind Map

Users can:

- Rearrange topics.
- Change branch direction.
- Expand branches.
- Collapse branches.
- Change layout orientation.
- Adjust spacing.

### Step 7: Navigate Mind Map

Users can:

- Zoom in.
- Zoom out.
- Pan.
- Fit the complete diagram to the viewport.
- Search topics.
- Navigate to selected topics.

### Step 8: Export Mind Map

User selects **Export**.

Supported formats: PNG, SVG, PDF.

Exporting creates an output document without introducing persistent application storage.

### Step 9: Create Another Mind Map

Users can create multiple mind maps during the same application session.

The application maintains these maps in memory.

Users can switch between current-session maps.

No maps are restored after application termination.

---

## 7. Functional Requirements

### FR-01: Mind Map Creation

**Description:** Create a new mind map.

**Inputs:** Mind Map Name, Central Topic, Layout Orientation.

**Expected Behavior:**

- Generate unique map ID.
- Create root topic.
- Initialize topic collection.
- Initialize diagram.
- Display root topic.

**Validation:**

- Mind map name is required.
- Central topic name is required.
- Empty names are not permitted.

### FR-02: Add Main Topic

**Description:** Add a topic directly connected to the central topic.

**Expected Behavior:**

- Create a unique topic ID.
- Set root topic as parent.
- Add topic to collection.
- Create diagram node.
- Create connector.
- Refresh layout.

### FR-03: Add Subtopic

**Description:** Add a child topic under a selected topic.

**Expected Behavior:**

- Identify selected topic.
- Generate child topic.
- Assign parent ID.
- Update hierarchy.
- Create connector.
- Recalculate layout.

### FR-04: Add Sibling Topic

**Description:** Create a topic at the same hierarchy level as the selected topic.

**Expected Behavior:**

- Identify selected topic's parent.
- Create a new topic with the same parent.
- Insert it after the selected topic.
- Update the diagram.

The root topic must not support sibling creation.

### FR-05: Edit Topic

**Description:** Modify an existing topic.

**Editable Properties:** Title, Description, Background Color, Text Color, Border Color, Shape, Font Size, Font Weight.

**Expected Behavior:**

- Changes update the in-memory model.
- Diagram reflects changes immediately.
- Editing does not alter topic relationships.

### FR-06: Delete Topic

**Description:** Remove a topic.

**Expected Behavior:**

- Select topic.
- Choose Delete.
- Confirm when descendants exist.
- Remove topic and descendants.
- Remove associated connectors.
- Refresh layout.

**Restriction:** The central topic cannot be deleted independently.

### FR-07: Automatic Layout

**Description:** Arrange topics automatically.

**Supported Orientations:** Horizontal, Vertical.

**Expected Behavior:**

- Topics follow the hierarchy.
- Branches are arranged consistently.
- Connectors remain attached.
- Overlapping is minimized.
- Layout updates after structural changes.

### FR-08: Branch Direction

**Description:** Control the direction of main branches.

**Options:** Left, Right, Automatic.

**Expected Behavior:**

- Update selected branch direction.
- Recalculate the layout.
- Preserve the hierarchy.
- Keep descendants associated with their parent.

### FR-09: Expand and Collapse

**Description:** Control branch visibility.

**Operations:** Expand Selected Branch, Collapse Selected Branch, Expand All, Collapse All.

**Expected Behavior:**

- Collapsed branches hide descendants without deleting them.
- Expanded branches restore their descendants.
- The central topic must remain visible.

### FR-10: Node Styling

**Description:** Customize the appearance of topics.

**Properties:** Background Color, Border Color, Border Thickness, Text Color, Font Size, Font Weight, Shape, Opacity.

**Expected Behavior:** Styling changes must be reflected immediately.

### FR-11: Connector Styling

**Description:** Customize relationships between topics.

**Connector Types:** Straight, Orthogonal, Bezier (when supported).

**Properties:** Stroke Color, Stroke Thickness, Connector Type.

Connectors must remain synchronized with their source and target topics.

### FR-12: Zoom and Pan

**Description:** Navigate large mind maps.

**Operations:** Zoom In, Zoom Out, Reset Zoom, Fit to Screen, Pan.

**Recommended Zoom Range:** 25%–300%

Support mouse and touch interactions according to platform capabilities.

### FR-13: Undo and Redo

**Description:** Reverse or reapply editing operations.

**Supported Operations:** Add Topic, Delete Topic, Rename Topic, Change Style, Change Branch Direction, Reorder Topic.

Undo and redo must update both the in-memory model and diagram.

### FR-14: Diagram View

**Description:** Display the visual mind map.

**Primary Control:** Syncfusion SfDiagram

**Features:** Nodes, Connectors, Selection, Editing, Layout, Zoom, Pan, Expand/Collapse.

### FR-15: Text View

**Description:** Display the mind map as a hierarchical topic list.

Example (Project Planning):

1. Requirements
   - Functional Requirements
   - Non-Functional Requirements
2. Design
   - UI Design
   - Architecture
3. Development
   - Frontend
   - Backend
4. Testing
   - Unit Testing
   - Integration Testing

**Expected Behavior:**

- Uses the same in-memory topic collection.
- Displays hierarchy accurately.
- Updates when topics change.
- Does not duplicate data.
- Switching views preserves current state.

### FR-16: Search Topics

**Description:** Search topics in the current mind map.

**Search Fields:** Topic Title, Description.

**Expected Behavior:**

- Filter matching topics.
- Display search results.
- Select a matching topic.
- Expand ancestors when required.
- Navigate to the selected topic.

### FR-17: Sample Mind Maps

**Description:** Provide predefined mind maps.

**Templates:**

1. Software Development
2. Project Planning
3. Product Roadmap
4. Learning Roadmap
5. Business Strategy

**Expected Behavior:**

- Display sample templates.
- Allow users to select a template.
- Load template data into memory.
- Render the mind map.
- Allow editing.

Editing a sample must not modify the original template definition.

### FR-18: Export Mind Map

**Description:** Export the current diagram.

**Formats:** PNG, SVG, PDF.

**Expected Behavior:**

- Export complete diagram content.
- Preserve colors.
- Preserve connectors.
- Preserve visible topic labels.
- Generate a valid output.
- Allow users to save or share the exported file.

Export files are standalone outputs and are not used to persist or restore application editing state.

### FR-19: In-Memory Mind Map Management

**Description:** Manage mind maps during the current application session.

**Operations:** Create, Select, Rename, Duplicate, Delete, Switch Between Maps.

**Expected Behavior:**

- All maps are stored in memory.
- Changes update the active map.
- Switching maps preserves current-session changes.
- No database operations occur.
- No automatic file persistence occurs.

---

## 8. Data Model

### MindMapDocument

Represents a complete mind map.

| Property | Type | Description |
|---|---|---|
| Id | string | Unique map ID |
| Name | string | Mind map name |
| RootTopicId | string | Central topic ID |
| Topics | ObservableCollection | Topic collection |
| LayoutSettings | MindMapLayoutSettings | Layout configuration |

### MindMapTopic

Represents a topic.

| Property | Type | Description |
|---|---|---|
| Id | string | Unique topic ID |
| ParentId | string? | Parent topic ID |
| Title | string | Topic name |
| Description | string | Topic description |
| BranchDirection | enum | Left, Right, Automatic |
| IsExpanded | bool | Branch visibility |
| SortOrder | int | Sibling order |
| Style | TopicStyle | Visual properties |

### TopicStyle

| Property | Type |
|---|---|
| BackgroundColor | string |
| TextColor | string |
| BorderColor | string |
| BorderThickness | double |
| FontSize | double |
| IsBold | bool |
| Shape | string |
| Opacity | double |

### MindMapLayoutSettings

| Property | Type |
|---|---|
| Orientation | enum |
| HorizontalSpacing | double |
| VerticalSpacing | double |
| ConnectorType | enum |
| ZoomLevel | double |

### In-Memory Repository

Use an application-level service containing:

- ObservableCollection of mind map documents.
- Active mind map reference.
- Selected topic reference.
- Current editing state.

The service should remain available throughout the application session.

### Data Management Rules

1. Models are the source of truth.
2. Diagram nodes are generated from topic models.
3. Changes update observable properties.
4. Topic relationships use IDs.
5. Multiple maps are supported in memory.
6. No SQLite.
7. No database.
8. No file persistence.
9. No automatic restoration after restart.

---

## 9. Application Screens

### Screen 1: Mind Map Editor (Hero Screen)

**Purpose:** Provide the primary interactive workspace.

**Desktop Layout:**

- **Header:** Application Name, Mind Map Name, New Mind Map, Sample Maps, Export.
- **Toolbar:** Add Topic, Add Subtopic, Add Sibling, Delete, Undo, Redo, Expand, Collapse, Zoom In, Zoom Out, Fit to Screen.
- **Main Canvas:** Syncfusion SfDiagram.
- **Properties Panel:** Topic Title, Description, Shape, Background Color, Text Color, Border Color, Font Size, Branch Direction, Connector Type.
- **Bottom Status Bar:** Current Zoom, Total Topics, Selected.
