# TYY Editor Architecture — 0.1.0

## Architectural decisions

1. **Document model is canonical.** HTML and browser DOM are projections, never the persistence source of truth.
2. **Core is UI-independent.** Core and Document projects must not reference Blazor, ASP.NET Core, JavaScript interop or browser APIs.
3. **Explicit node types.** Every persisted child node has a stable `$type` discriminator.
4. **Validate at persistence boundaries.** Invalid trees are rejected before serialization and after deserialization.
5. **Stable node identity.** Each node has an ID independent of its current tree position.

## Initial projects

- `TYY.Editor.Core`: base node and container abstractions.
- `TYY.Editor.Document`: EMR document nodes, metadata, schema and JSON persistence.
- `TYY.Editor.Document.Tests`: schema and serialization tests.

## Version-one tree rules

| Parent | Allowed children |
|---|---|
| document | section |
| section | heading, paragraph, table |
| heading | text |
| paragraph | text |
| table | tableRow |
| tableRow | tableCell |
| tableCell | paragraph |

## Deliberate exclusions from 0.1.0

Selection, editing commands, transactions, undo/redo, browser input, pagination, printing, signature and audit history are later milestones. They must build on this document model rather than bypass it.

## EMR safety boundary

The sample metadata model is a technical scaffold, not a production patient-record schema. A production EMR must add authorization, tenant boundaries, encryption, audit logging, retention rules, signature verification and clinical workflow controls.
