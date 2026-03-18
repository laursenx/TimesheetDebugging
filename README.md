# Timesheet Approval Service - Debugging Challenge

This repository is a **debugging exercise** for portfolio/internship preparation.

The system simulates a **timesheet registration and approval system** used in a Danish business context. Employees register hours per day and per project. Hours are approved weekly and later used for **monthly payroll and billing**.

## Purpose
The student should:
- understand an existing codebase
- find bugs in business logic, validation, and reporting
- fix the bugs
- update and add tests
- document which bugs were found and how they were fixed

## Important
The code contains **intentional bugs**. Some tests are correct, some reflect current bugs in the system.

## Technology
- C# / .NET
- ASP.NET Core Web API
- xUnit tests
- In-memory repositories (to keep focus on debugging)

## Business Context
The system is **not a payroll system** itself. It handles:
- daily time registration
- weekly approval
- reports on approved hours

The approved weekly data is later used for:
- monthly payroll
- client billing

## Debugging Scope
Bugs are spread across multiple layers:
- domain / business logic
- application services
- repository / filtering
- test expectations

## Suggested Workflow
1. Run tests
2. Identify symptoms
3. Read through the code and find root causes
4. Fix one bug at a time
5. Write or update tests
6. Document fixes in `DEBUG_REPORT.md`

## AI Disclosure
AI tools were used during this project.
