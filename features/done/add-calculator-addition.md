
# 001 - Add calculator addition

## Goal

Add a minimal calculator behavior to the library.

## User story

As a developer,
I want to add two integers,
So that I can validate the agent workflow with a very small feature.

## Expected behavior

Calling:

```csharp
Calculator.Add(2, 3)
```
should return: 5

## Acceptance criteria
Create a Calculator class in the library project if it does not exist.
Add an Add(int left, int right) method.
Add a test proving that Calculator.Add(2, 3) returns 5.
Run dotnet test.
Move this file to features/done only if tests pass.

## Implementation notes

Implemented `Calculator.Add(int left, int right)` in the CoreBusiness library.
Added an xUnit test proving `Calculator.Add(2, 3)` returns `5`.
Added a standard solution file and targeted `net9.0` so the required root-level `dotnet test` command works with the installed .NET 9 SDK.
Validation passed with `dotnet test`.
