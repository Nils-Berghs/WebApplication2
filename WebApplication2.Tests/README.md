# WebApplication2.Tests

This is an xUnit test project demonstrating testing capabilities in VS Code with the C# Dev Kit.

## Project Structure

- **UnitTest1.cs** - Basic xUnit tests showcasing:
  - `[Fact]` attribute for simple test cases
  - `[Theory]` attribute with `[InlineData]` for parameterized tests
  - Common assertions (Assert.Equal, Assert.NotNull, etc.)
  - Temperature conversion testing

- **WeatherForecastDataTests.cs** - Advanced xUnit test patterns:
  - `[Theory]` with `[MemberData]` for complex test data
  - Collection assertions (Assert.All, Assert.NotEmpty)
  - Collection containment checks (Assert.Contains)
  - Type checking (Assert.IsType)

## Running Tests

### From VS Code:
1. The C# Dev Kit extension will automatically detect test cases
2. Look for the test explorer in the sidebar or use `Ctrl+Shift+T`
3. Click the play icon to run individual tests or entire test classes
4. View test results in the test explorer

### From Command Line:
```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test --verbosity detailed

# Run specific test class
dotnet test --filter "ClassName=WebApplication2.Tests.WeatherForecastTests"
```

## Key xUnit Features Demonstrated

- **Fact Tests** - Simple unit tests with a single expected outcome
- **Theory Tests** - Parameterized tests that run with multiple input sets
- **InlineData** - Inline test data for Theory tests
- **MemberData** - External test data source using TheoryData
- **Assertions** - Common assertions for validating behavior:
  - `Assert.Equal()` - Value equality
  - `Assert.NotNull()` - Null checks
  - `Assert.Contains()` - Collection membership
  - `Assert.All()` - Condition on all items
  - `Assert.True()/Assert.False()` - Boolean assertions
  - `Assert.IsType()` - Type checking

## Adding More Tests

To add new tests to demonstrate other features:

1. Create a new `.cs` file in the `WebApplication2.Tests` folder
2. Add test methods with `[Fact]` or `[Theory]` attributes
3. Use meaningful test names following the pattern: `MethodName_Scenario_ExpectedOutcome`
4. Run tests through the VS Code test explorer

## Dependencies

- **xunit** - The xUnit testing framework
- **xunit.runner.visualstudio** - VS Code test runner integration
- **Microsoft.NET.Test.Sdk** - Test SDK for .NET
