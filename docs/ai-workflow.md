# How this project is built with AI

WorkHarbor is written with [Claude Code](https://claude.com/claude-code). The owner decides what to build and how it should
work. AI agents write the code under written rules, and a change counts as done only after the checks pass.

```mermaid
flowchart LR
    A["Owner decides"] --> B["Written spec"]
    B --> C["Lead model writes a brief"]
    C --> D["Subagent writes the code"]
    D --> E["Lead model reviews the diff"]
    E --> F["Build, tests, real request"]
    F -->|fails| D
    F -->|passes| G["Owner reviews"]
```

## The parts

1. **Spec first.** Each feature starts as a list of decisions with reasons. Open questions stay marked as open and are
   not built. Example: [specialist setup](specs/specialist-setup.md).
2. **Rules the AI must follow.** Written rules cover architecture, persistence, API design, testing and dependency
   licences. They live in AiRoot, a separate workspace shared by all of the owner's projects, so every project follows
   one version. AiRoot is not part of this repository.
3. **Split roles.** A stronger model plans and reviews. A faster model writes the code, using agents specialised in .NET,
   React Native and testing. The reviewer agent has no editing tools, so it reports problems instead of quietly fixing
   them.
4. **Automatic checks.** Architecture tests enforce module boundaries, and every compiler or analyzer warning fails the
   build. CI runs the backend and app tests, the app linter and the typecheck, then starts the real API and tests it over
   HTTP.

## Decisions a prompt alone would not have made

- Working hours are stored as local time, not UTC, because clock changes would shift every schedule.
- Cities are matched by coordinates, because geocoders and city lists spell names differently.
- Libraries and map services were chosen only after checking that their licences allow free commercial use.

[Decisions](decisions.md) lists the rest with their costs.

## Limits of this approach

- AI code can look right and still be wrong, so diffs are reviewed and endpoints are called for real. Example: the app sent
  working hours as `09:00:00` where the API accepts `09:00`. All app tests passed, because they used a mocked API; opening
  the screen against the real one showed the error.