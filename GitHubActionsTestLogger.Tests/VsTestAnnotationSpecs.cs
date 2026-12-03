using System.Collections.Generic;
using System.IO;
using AwesomeAssertions;
using GitHubActionsTestLogger.Tests.VsTest;
using TestOutcome = Microsoft.VisualStudio.TestPlatform.ObjectModel.TestOutcome;

namespace GitHubActionsTestLogger.Tests;

public class VsTestAnnotationSpecs
{
    [Test]
    public void I_can_use_the_logger_to_produce_annotations_for_failed_tests()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(events, [], commandWriter, TextWriter.Null);

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage")
                .Build(),
            new TestResultBuilder().SetDisplayName("Test2").SetOutcome(TestOutcome.Passed).Build(),
            new TestResultBuilder().SetDisplayName("Test3").SetOutcome(TestOutcome.Skipped).Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().StartWith("::error ");
        output.Should().Contain("Test1");
        output.Should().Contain("ErrorMessage");

        output.Should().NotContain("Test2");
        output.Should().NotContain("Test3");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_source_information_extracted_from_exceptions()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(events, [], commandWriter, TextWriter.Null);

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("I can execute a command with buffering and cancel it immediately")
                .SetFullyQualifiedName(
                    "CliWrap.Tests.CancellationSpecs.I_can_execute_a_command_with_buffering_and_cancel_it_immediately()"
                )
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage")
                .SetErrorStackTrace(
                    """
                    at AwesomeAssertions.Execution.XUnit2TestFramework.Throw(String message)
                    at AwesomeAssertions.Execution.TestFrameworkProvider.Throw(String message)
                    at AwesomeAssertions.Execution.DefaultAssertionStrategy.HandleFailure(String message)
                    at AwesomeAssertions.Execution.AssertionScope.FailWith(Func`1 failReasonFunc)
                    at AwesomeAssertions.Execution.AssertionScope.FailWith(Func`1 failReasonFunc)
                    at AwesomeAssertions.Execution.AssertionScope.FailWith(String message, Object[] args)
                    at AwesomeAssertions.Primitives.BooleanAssertions.BeFalse(String because, Object[] becauseArgs)
                    at CliWrap.Tests.CancellationSpecs.I_can_execute_a_command_with_buffering_and_cancel_it_immediately() in /dir/CliWrap.Tests/CancellationSpecs.cs:line 75
                    """
                )
                .Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().StartWith("::error ");
        output.Should().Contain("file=/dir/CliWrap.Tests/CancellationSpecs.cs");
        output.Should().Contain("line=75");
        output.Should().Contain("I can execute a command with buffering and cancel it immediately");
        output.Should().Contain("ErrorMessage");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_source_information_extracted_from_async_exceptions()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(events, [], commandWriter, TextWriter.Null);

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("SendEnvelopeAsync_ItemRateLimit_DropsItem")
                .SetFullyQualifiedName(
                    "Sentry.Tests.Internals.Http.HttpTransportTests.SendEnvelopeAsync_ItemRateLimit_DropsItem()"
                )
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage")
                .SetErrorStackTrace(
                    """
                    at System.Net.Http.HttpContent.CheckDisposed()
                    at System.Net.Http.HttpContent.ReadAsStringAsync()
                    at Sentry.Tests.Internals.Http.HttpTransportTests.<SendEnvelopeAsync_ItemRateLimit_DropsItem>d__3.MoveNext() in /dir/Sentry.Tests/Internals/Http/HttpTransportTests.cs:line 187
                    --- End of stack trace from previous location where exception was thrown ---
                    at System.Runtime.CompilerServices.TaskAwaiter.ThrowForNonSuccess(Task task)
                    at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
                    --- End of stack trace from previous location where exception was thrown ---
                    at System.Runtime.CompilerServices.TaskAwaiter.ThrowForNonSuccess(Task task)
                    at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
                    --- End of stack trace from previous location where exception was thrown ---
                    at System.Runtime.CompilerServices.TaskAwaiter.ThrowForNonSuccess(Task task)
                    at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
                    """
                )
                .Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().StartWith("::error ");
        output.Should().Contain("file=/dir/Sentry.Tests/Internals/Http/HttpTransportTests.cs");
        output.Should().Contain("line=187");
        output.Should().Contain("SendEnvelopeAsync_ItemRateLimit_DropsItem");
        output.Should().Contain("ErrorMessage");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_the_test_name()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?>
            {
                ["annotations-title"] = "<@test>",
                ["annotations-message"] = "[@test]",
            },
            commandWriter,
            TextWriter.Null
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder().SetDisplayName("Test1").SetOutcome(TestOutcome.Failed).Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().Contain("<Test1>");
        output.Should().Contain("[Test1]");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_the_error_message()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?>
            {
                ["annotations-title"] = "<@test: @error>",
                ["annotations-message"] = "[@test: @error]",
            },
            commandWriter,
            TextWriter.Null
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorMessage("ErrorMessage")
                .Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().Contain("<Test1: ErrorMessage>");
        output.Should().Contain("[Test1: ErrorMessage]");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_the_error_stacktrace()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?>
            {
                ["annotations-title"] = "<@test: @trace>",
                ["annotations-message"] = "[@test: @trace]",
            },
            commandWriter,
            TextWriter.Null
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder()
                .SetDisplayName("Test1")
                .SetOutcome(TestOutcome.Failed)
                .SetErrorStackTrace("ErrorStackTrace")
                .Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().Contain("<Test1: ErrorStackTrace>");
        output.Should().Contain("[Test1: ErrorStackTrace]");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_the_target_framework_version()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?>
            {
                ["annotations-title"] = "<@test (@framework)>",
                ["annotations-message"] = "[@test (@framework)]",
            },
            commandWriter,
            TextWriter.Null
        );

        // Act
        events.SimulateTestRun(
            "FakeTests.dll",
            "FakeTargetFramework",
            new TestResultBuilder().SetDisplayName("Test1").SetOutcome(TestOutcome.Failed).Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().Contain("<Test1 (FakeTargetFramework)>");
        output.Should().Contain("[Test1 (FakeTargetFramework)]");

        TestContext.Current.OutputWriter.WriteLine(output);
    }

    [Test]
    public void I_can_use_the_logger_to_produce_annotations_that_include_line_breaks()
    {
        // Arrange
        using var commandWriter = new StringWriter();

        var events = new FakeTestLoggerEvents();
        var logger = new VsTestLogger();

        logger.Initialize(
            events,
            new Dictionary<string, string?> { ["annotations-message"] = "foo\\nbar" },
            commandWriter,
            TextWriter.Null
        );

        // Act
        events.SimulateTestRun(
            new TestResultBuilder().SetDisplayName("Test1").SetOutcome(TestOutcome.Failed).Build()
        );

        // Assert
        var output = commandWriter.ToString().Trim();

        output.Should().Contain("foo%0Abar");

        TestContext.Current.OutputWriter.WriteLine(output);
    }
}
