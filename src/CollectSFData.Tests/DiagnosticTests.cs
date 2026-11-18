// Licensed under the MIT License.

using CollectSFData.Common;
using FluentAssertions;
using Moq;
using System;
using Xunit;
using Xunit.Abstractions;

namespace CollectSFData.Tests
{
    /// <summary>
    /// Diagnostic tests to understand validation failures
    /// </summary>
    [
        Collection("TestAuditCollection")
    ]
    public class DiagnosticTests
    {
        private readonly ITestOutputHelper _output;

        public DiagnosticTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void Debug_ValidateTime_WithEmptyTimes()
        {
            // Arrange
            var mockTimeProvider = new Mock<ITimeProvider>();
            var now = DateTimeOffset.Now;
            var startTime = now.AddHours(-2).UtcDateTime; // DefaultStartTimeHours = -2
            var endTime = now.UtcDateTime;
            
            // The ConfigurationOptions constructor sets default timestamps
            // We need to mock ConvertToUtcTime for any timestamp format that might be generated
            mockTimeProvider.Setup(x => x.ConvertToUtcTime(It.IsAny<string>()))
                            .Returns<string>(timeString => 
                            {
                                _output.WriteLine($"ConvertToUtcTime called with: '{timeString}'");
                                // Try to parse the actual timestamp
                                if (DateTimeOffset.TryParse(timeString, out var parsed))
                                {
                                    var utc = parsed.UtcDateTime;
                                    // Return start time if it's roughly the start time, end time if roughly end time
                                    var timeDiffStart = Math.Abs((utc - startTime).TotalMinutes);
                                    var timeDiffEnd = Math.Abs((utc - endTime).TotalMinutes);
                                    _output.WriteLine($"Parsed UTC: {utc}, StartDiff: {timeDiffStart}min, EndDiff: {timeDiffEnd}min");
                                    return timeDiffStart < timeDiffEnd ? startTime : endTime;
                                }
                                return DateTime.MinValue;
                            });
            
            var config = new TestableConfigurationOptions(mockTimeProvider.Object)
            {
                StartTimeStamp = null,
                EndTimeStamp = null
            };

            _output.WriteLine($"StartTimeStamp: '{config.StartTimeStamp}'");
            _output.WriteLine($"EndTimeStamp: '{config.EndTimeStamp}'");
            _output.WriteLine($"HasValue(StartTimeStamp): {config.HasValue(config.StartTimeStamp)}");
            _output.WriteLine($"HasValue(EndTimeStamp): {config.HasValue(config.EndTimeStamp)}");

            // Act
            bool result = config.ValidateTime();

            // Assert
            _output.WriteLine($"ValidateTime result: {result}");
            result.Should().BeTrue();
        }

        [Theory]
        [InlineData("01/01/2023 05:00 -05:00", "01/01/2023 07:00 -05:00")]
        [InlineData("01/01/2023 10:00 +00:00", "01/01/2023 12:00 +00:00")]
        [InlineData("01/01/2023 15:30 +05:30", "01/01/2023 17:30 +05:30")]
        public void ValidateTime_WithEquivalentOffsets_PreservesUtcRange(string startTimeStamp, string endTimeStamp)
        {
            var startTime = new DateTime(2023, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var endTime = new DateTime(2023, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                StartTimeStamp = startTimeStamp,
                EndTimeStamp = endTimeStamp
            };

            _output.WriteLine($"StartTimeStamp: '{config.StartTimeStamp}'");
            _output.WriteLine($"EndTimeStamp: '{config.EndTimeStamp}'");
            _output.WriteLine($"StartTimeUtc: {config.StartTimeUtc}");
            _output.WriteLine($"EndTimeUtc: {config.EndTimeUtc}");
            _output.WriteLine($"HasValue(StartTimeStamp): {config.HasValue(config.StartTimeStamp)}");
            _output.WriteLine($"HasValue(EndTimeStamp): {config.HasValue(config.EndTimeStamp)}");

            bool result = config.ValidateTime();

            _output.WriteLine($"ValidateTime result: {result}");
            result.Should().BeTrue();
            config.StartTimeUtc.UtcDateTime.Should().Be(startTime);
            config.EndTimeUtc.UtcDateTime.Should().Be(endTime);
            config.ConvertToUtcTime(config.StartTimeStamp).Should().Be(startTime);
            config.ConvertToUtcTime(config.EndTimeStamp).Should().Be(endTime);
        }
    }
}