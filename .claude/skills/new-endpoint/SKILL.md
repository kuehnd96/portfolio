---
name: new-endpoint
description: Scaffold a new HTTP endpoint in this repo's style.
  Use when the user wants to add an endpoint, a route, a handler,
  or a new feature slice.
---

# New Endpoint

1. Read src/DavidKuehn.Portfolio.WebApi/Controllers/WorkExperienceController.cs first and copy its structure exactly.

2. Create models that the endpoint uses for requests and responses in src/DavidKuehn.Portfolio.Core/<feature>/Models.

3. Thread cancellation through every async call.

4. Add one integration test against a real database
   using Testcontainers.

5. Run the test command from CLAUDE.md and fix failures
   before finishing.

## Output

List each file with its path.
Explain each important implementation decision.

Don't touch files outside the feature folder without asking.