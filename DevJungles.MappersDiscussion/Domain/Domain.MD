# Sumo Website Domain

The site manages Sumo-related data:

- Wrestlers: unique by shikona (ring name), may have real name and country.
- Tournaments: scheduled events with a start and end date.
- Bouts: matches that happen within a tournament between two wrestlers, with a winner.

Basic logic and relations:

- A `Bout` belongs to exactly one `Tournament` (many-to-one).
- A `Bout` references two wrestlers: `EastWrestler` and `WestWrestler` (many-to-one two times).
- A `Bout` optionally references a `Winner` (one of the two wrestlers) or null if not decided.
- A `Wrestler` can participate in many `Bouts` and in many `Tournaments` through bouts.

Use cases and mapping approaches showcased in API:

- Some endpoints inject `DbContext` directly in Minimal API for quick demos.
- Some endpoints go through a `Service` that uses a `Repository` abstraction.
- Some endpoints use a `Service` that delegates to a `Query` (read-model) for projection.
- Some endpoints use only a `Service` (no repository exposure to API layer).

This mix demonstrates different mapping strategies and layering trade-offs.