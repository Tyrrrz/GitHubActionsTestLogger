using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using AwesomeAssertions;
using GitHubActionsTestLogger.Tests.VsTest;
using PowerKit;
using PowerKit.Extensions;
using TestOutcome = Microsoft.VisualStudio.TestPlatform.ObjectModel.TestOutcome;

namespace GitHubActionsTestLogger.Tests;

public class VsTestSummarySpecs
{
    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_includes_the_test_suite_name()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-allow-empty"] = "true" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun("TestProject.dll");

        // Assert
        var output = summaryWriter.ToString().Trim();

        output.Should().Contain("TestProject");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_includes_the_list_of_failed_tests()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(events, [], TextWriter.Null, summaryWriter);

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage1")
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test2")
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage2")
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test3")
                .SetFullyQualifiedName("TestProject.SomeTests.Test3")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage3")
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test4")
                .SetFullyQualifiedName("TestProject.SomeTests.Test4")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test5")
                .SetFullyQualifiedName("TestProject.SomeTests.Test5")
                .SetOutcome(TestOutcome.Skipped)
                .Build()
        );

        // Assert
        var output = summaryWriter.ToString().Trim();

        output.Should().Contain("Test1");
        output.Should().Contain("ErrorMessage1");
        output.Should().Contain("Test2");
        output.Should().Contain("ErrorMessage2");
        output.Should().Contain("Test3");
        output.Should().Contain("ErrorMessage3");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_includes_the_list_of_passed_tests()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-include-passed"] = "true" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test2")
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test3")
                .SetFullyQualifiedName("TestProject.SomeTests.Test3")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test4")
                .SetFullyQualifiedName("TestProject.SomeTests.Test4")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage4")
                .Build()
        );

        // Assert
        var output = summaryWriter.ToString().Trim();

        output.Should().Contain("Test1");
        output.Should().Contain("Test2");
        output.Should().Contain("Test3");
        output.Should().Contain("Test4");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_does_not_include_the_list_of_passed_tests()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-include-passed"] = "false" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test2")
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test3")
                .SetFullyQualifiedName("TestProject.SomeTests.Test3")
                .SetOutcome(TestOutcome.Passed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test4")
                .SetFullyQualifiedName("TestProject.SomeTests.Test4")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage4")
                .Build()
        );

        // Assert
        var output = summaryWriter.ToString().Trim();

        output.Should().NotContain("Test1");
        output.Should().NotContain("Test2");
        output.Should().NotContain("Test3");
        output.Should().Contain("Test4");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_includes_the_list_of_skipped_tests()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-include-skipped"] = "true" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Skipped)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test2")
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Skipped)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test3")
                .SetFullyQualifiedName("TestProject.SomeTests.Test3")
                .SetOutcome(TestOutcome.Skipped)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test4")
                .SetFullyQualifiedName("TestProject.SomeTests.Test4")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage4")
                .Build()
        );

        // Assert
        var output = summaryWriter.ToString().Trim();

        output.Should().Contain("Test1");
        output.Should().Contain("Test2");
        output.Should().Contain("Test3");
        output.Should().Contain("Test4");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_does_not_include_the_list_of_skipped_tests()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-include-skipped"] = "false" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Skipped)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test2")
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Skipped)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test3")
                .SetFullyQualifiedName("TestProject.SomeTests.Test3")
                .SetOutcome(TestOutcome.Skipped)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test4")
                .SetFullyQualifiedName("TestProject.SomeTests.Test4")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage4")
                .Build()
        );

        // Assert
        var output = summaryWriter.ToString().Trim();

        output.Should().NotContain("Test1");
        output.Should().NotContain("Test2");
        output.Should().NotContain("Test3");
        output.Should().Contain("Test4");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_includes_empty_test_runs()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-allow-empty"] = "true" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun();

        // Assert
        var output = summaryWriter.ToString().Trim();
        output.Should().Contain("⚪️");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_a_summary_that_does_not_include_empty_test_runs()
    {
        // Arrange
        using var summaryWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-allow-empty"] = "false" },
            TextWriter.Null,
            summaryWriter
        );

        // Act
        events.SimulateTestRun();

        // Assert
        var output = summaryWriter.ToString().Trim();
        output.Should().BeNullOrEmpty();

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public async Task I_can_try_to_use_the_logger_to_produce_a_summary_when_the_output_file_is_nearly_full_and_get_a_truncated_summary()
    {
        // Arrange
        using var summaryFile = TempFile.Create();

        const int prefillSize = 1024 * 1024 - 250;
        File.WriteAllZeroes(summaryFile.Path, prefillSize);

        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        // Use a file-backed StreamWriter so that the file path is exposed internally
        using var summaryFileStream = File.Open(
            summaryFile.Path,
            FileMode.Append,
            FileAccess.Write,
            FileShare.ReadWrite
        );

        using var summaryWriter = new StreamWriter(summaryFileStream);

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-include-passed"] = "true" },
            commandWriter,
            summaryWriter
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Failed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test2")
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Failed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test3")
                .SetFullyQualifiedName("TestProject.SomeTests.Test3")
                .SetOutcome(TestOutcome.Failed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName("Test4")
                .SetFullyQualifiedName("TestProject.SomeTests.Test4")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage4")
                .Build()
        );

        await summaryWriter.FlushAsync();
        await summaryWriter.DisposeAsync();

        // Assert
        var commandOutput = commandWriter.ToString();

        var summaryOutput = Encoding.UTF8.GetString(
            File.ReadAllBytes(summaryFile.Path, prefillSize)
        );

        commandOutput.Should().ContainAll("::warning", "truncated");
        summaryOutput.Should().NotBeNullOrWhiteSpace();

        TestContext.Current.OutputWriter.WriteLine("Command output:");
        TestContext.Current.OutputWriter.WriteLine(commandOutput);
        TestContext.Current.OutputWriter.WriteLine("Summary output:");
        TestContext.Current.OutputWriter.WriteLine(summaryOutput);
    }

    [Test]
    public async Task I_can_try_to_use_the_logger_to_produce_a_summary_when_the_output_file_is_nearly_full_and_content_contains_non_ascii_characters_and_get_a_truncated_summary_within_the_size_limit()
    {
        // Arrange
        using var summaryFile = TempFile.Create();

        const int prefillSize = 1024 * 1024 - 250;
        File.WriteAllZeroes(summaryFile.Path, prefillSize);

        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        // Use a file-backed StreamWriter so that the file path is exposed internally
        using var summaryFileStream = File.Open(
            summaryFile.Path,
            FileMode.Append,
            FileAccess.Write,
            FileShare.ReadWrite
        );

        using var summaryWriter = new StreamWriter(summaryFileStream);

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["summary-include-passed"] = "true" },
            commandWriter,
            summaryWriter
        );

        // Act
        // Use non-ASCII characters in test names (each Chinese character is 3 bytes in UTF-8,
        // so truncating by char count instead of byte count would exceed the size limit)
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName(new string('一', 100))
                .SetFullyQualifiedName("TestProject.SomeTests.Test1")
                .SetOutcome(TestOutcome.Failed)
                .Build(),
            new TestResultBuilder()
                .SetDisplayName(new string('二', 100))
                .SetFullyQualifiedName("TestProject.SomeTests.Test2")
                .SetOutcome(TestOutcome.Failed)
                .Build()
        );

        await summaryWriter.FlushAsync();

        // Assert
        var commandOutput = commandWriter.ToString();
        var summaryFileSize = new FileInfo(summaryFile.Path).Length;

        commandOutput.Should().ContainAll("::warning", "truncated");
        summaryFileSize.Should().BeLessThanOrEqualTo(1024 * 1024);

        TestContext.Current.OutputWriter.WriteLine($"Summary file size: {summaryFileSize}");
        TestContext.Current.OutputWriter.WriteLine("Command output:");
        TestContext.Current.OutputWriter.WriteLine(commandOutput);
    }
}
