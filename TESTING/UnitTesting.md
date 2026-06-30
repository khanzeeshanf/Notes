# C# Unit Testing - Complete Study Notes

## What is Unit Testing?
<img width="1024" height="1536" alt="ChatGPT Image Jun 30, 2026, 04_35_50 PM" src="https://github.com/user-attachments/assets/dbd49977-9e76-41d1-90b2-f0e60478a1a0" />
<img width="1024" height="1536" alt="ChatGPT Image Jun 30, 2026, 04_49_59 PM" src="https://github.com/user-attachments/assets/2aa767dd-1422-435a-ba22-f1afdd0f26f9" />

**Definition:** Unit Testing is a software testing technique where
individual units (smallest testable methods/functions) are tested in
isolation to verify they work correctly.

### Goals

-   Catch bugs early
-   Refactor with confidence
-   Improve code quality
-   Validate each unit independently

## Why Unit Testing?

Without tests: - Changes may break existing code. - Bugs reach
production. - Refactoring is risky.

With tests: - Execute in milliseconds. - Detect regressions
immediately. - Increase development confidence.

## Application Architecture Example

Mobile App → REST API → Game Manager + Database

REST API contains: - Controllers - Entities - Repositories - GameMatcher

A **Unit** is the smallest testable function (e.g., `CanOpen()`).

## Types of Testing

  Type          Purpose                               External Dependencies
  ------------- ------------------------------------- -----------------------
  Unit          Test single method                    No
  Integration   Test interaction between components   Yes
  End-to-End    Test entire application               Yes

Other testing: - Performance - Load - Smoke - Security - Acceptance -
Usability

## Unit Test Example

Method: `IncreaseExperience()`

### Arrange

Create initial data.

### Act

Call the method.

### Assert

Verify expected output.

## Isolation

Avoid real databases/services.

Use **Fake Repository**: - Faster - Reliable - No network dependency -
Easier setup

## Unit Testing Frameworks

### MSTest

-   Microsoft framework

### NUnit

-   Mature and popular

### xUnit

-   Modern .NET framework
-   Parallel execution
-   Used in ASP.NET Core, .NET Runtime, Entity Framework

## VS Code Setup

Install: - C# Dev Kit - C# Extension - IntelliCode - .NET Runtime
Install Tool

## TreasureChest Example

Property: - `IsLocked`

Method: - `CanOpen(bool hasKey)`

Logic: - Locked + No Key → False - Otherwise → True

## Create xUnit Project

CLI:

``` bash
dotnet new xunit -n GameLibrary.UnitTests
```

Add Project Reference to GameLibrary.

## AAA Pattern

### Arrange

``` csharp
var sut = new TreasureChest(true);
```

### Act

``` csharp
var result = sut.CanOpen(true);
```

### Assert

``` csharp
Assert.True(result);
```

Mark test with `[Fact]`.

## Running Tests

``` bash
dotnet test
```

Or use Test Explorer / Play button / Run Test at Cursor.

## Debugging

-   Breakpoints
-   Step Into (F11)
-   Step Over (F10)
-   Inspect variables

## Naming Convention

`MethodName_StateUnderTest_ExpectedBehavior`

Example:

`CanOpen_ChestIsLockedAndHasKey_ReturnsTrue`

## SUT

System Under Test.

``` csharp
var sut = new TreasureChest(true);
```

## Test Scenarios

  Locked   Has Key   Result
  -------- --------- --------
  Yes      Yes       True
  Yes      No        False
  No       Yes       True
  No       No        True

## Regression Testing

A complete unit test suite quickly detects regressions after code
changes.

## Refactoring with Confidence

Original:

``` csharp
if (IsLocked && !hasKey)
    return false;
return true;
```

Refactored:

``` csharp
return !IsLocked || hasKey;
```

Passing tests confirm behavior remains correct.

## Interview Questions

1.  What is Unit Testing?
2.  Unit vs Integration vs End-to-End?
3.  Why isolate dependencies?
4.  What is a Fake Repository?
5.  Why xUnit?
6.  Explain AAA.
7.  What is SUT?
8.  Why should tests be fast?
9.  What is regression testing?
10. Why test all scenarios?

## Quick Revision

-   Unit Test = Test one method in isolation.
-   Integration Test = Test component interaction.
-   End-to-End = Test complete application.
-   AAA = Arrange → Act → Assert.
-   SUT = System Under Test.
-   xUnit = Modern .NET testing framework.
-   Fake Repository = Replaces external dependencies.
-   `[Fact]` = xUnit test attribute.
-   Run tests: `dotnet test`.
-   Cover all logical scenarios.
