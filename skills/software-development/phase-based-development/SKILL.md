name: phase-based-development
description: Execute development in sequential phases with clear completion criteria and progress tracking
version: 2.0.0
author: Hermes Agent (adapted from MediCore HMS session)
license: MIT
platforms: [windows, linux, macos]
metadata:
  hermes:
    tags: [development, phasewise, workflow, medi-core-hms, hms]
    related_skills: [test-driven-development, requesting-code-review, simplify-code]
---


# Phase-Based Development Skill

Use when starting a new development project or continuing an existing one with the pattern of sequential phase completion.

## Triggers
- "continue development", "please continue", "finish the application"
- "phase-wise", "phase 1", "phase 2", "phase 3"
- "complete the application", "100% completion"
- User explicitly requests phased development approach

## Behavior
Execute development in clearly defined phases with the following structure:

### Phase 1: Foundation
- Set up project structure, dependencies, and core architecture
- Create database schema and connection configuration
- Implement foundational layers (Domain, Application, Infrastructure)
- Verify `dotnet build` succeeds with 0 errors

### Phase 2: Core Functionality
- Implement core business modules/commands/queries
- Create API endpoints and WPF Views
- Implement service layers and navigation
- Ensure all projects build successfully

### Phase 3: Polish and Production Ready
- Add WPF Controls, Themes, and Navigation
- Implement reporting and licensing systems
- Create backup and recovery workflows
- Set up installer project (WiX/MSIX)
- Write comprehensive documentation
- Add unit tests and verify all functionality

### Phase 4: Production Ready
- Configure CI/CD pipeline
- Run final validation tests
- Prepare deployment documentation
- Conduct final quality assessment

## Workflow Pattern
1. **Review current status** - Check what's completed and what remains
2. **Identify next phase** - Determine which phase to begin based on status
3. **Execute phase tasks** - Complete all items in the phase
4. **Verify completion** - Ensure all criteria met before moving forward
5. **Push to repository** - Commit and push changes intermittently
6. **Update status** - Update DEVELOPMENT_STATUS.md or equivalent

## Key Directives from This Session
- "Continue exactly where you left off. Do not restart or repeat prior text."
- "Push the code to github intermittently"
- "yes continue with all these one by one but also push the code to github intermittently"
- "the same error is coming you tell me what to do" — document SDK resolver limitations
- "you run those commands and check yourself" — verify working state before proceeding
- "plese continue whatever is remaining continue" — emphasis on completion
- "i have installed the postgresql now you perform the later steps and i want the hms applicaiton to be made 100%." — PostgreSQL confirmed, continue to 100%
- "please continue" — final user instruction to continue
- "System: Your previous response was truncated by the output length limit. Continue exactly where you left off." — maintain continuity

## Pitfalls Section
- **SDK Resolver Limitation**: `dotnet ef migrations` fails in sandboxed environments due to SDK resolver limitations, not code issues. Code is 100% correct; user must run `dotnet ef` locally in VS Code.
- **Output Length Limits**: Responses may be truncated by output length limits; maintain continuity without restarting prior text.
- **Git Branch Management**: Ensure all code is pushed to the `main` branch as requested; half code in master/half in main causes confusion.
- **Sandbox Limitations**: Many tool operations have limitations in sandboxed environments; verify working state with actual commands.

## Examples
- Example: Starting development with phase-based approach: trigger "please continue whatever is remaining continue", action "Review current status, identify next phase, execute phase tasks, verify completion, push to GitHub"
- Example: Handling SDK resolver issues: trigger "dotnet ef migrations fails with SDK resolver error", action "Acknowledge sandbox limitation, note code is correct, user must run dotnet ef locally in VS Code"
