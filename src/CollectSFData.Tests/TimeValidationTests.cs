// Licensed under the MIT License.

using CollectSFData.Common;
using FluentAssertions;
using System;
using Xunit;

namespace CollectSFData.Tests
{
    /// <summary>
    /// Tests for ConfigurationOptions time-related validation methods including
    /// date parsing, time range validation, and edge cases.
    /// </summary>
    [Collection("TestAuditCollection")]
    public class TimeValidationTests
    {
        [Fact]
        public void ValidateTime_WithValidTimeRange_ReturnsTrue()
        {
            var startTime = new DateTime(2023, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var endTime = new DateTime(2023, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                StartTimeStamp = "2023-01-01T10:00:00Z",
                EndTimeStamp = "2023-01-01T12:00:00Z"
            };

            bool result = config.ValidateTime();

            result.Should().BeTrue();
            config.StartTimeUtc.UtcDateTime.Should().Be(startTime);
            config.EndTimeUtc.UtcDateTime.Should().Be(endTime);
        }

        [Fact]
        public void ValidateTime_WithStartTimeOnly_ReturnsFalse()
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                StartTimeStamp = "2023-01-01T10:00:00Z"
            };
            ((ConfigurationProperties)config).EndTimeStamp = "";

            bool result = config.ValidateTime();

            result.Should().BeFalse();
            config.StartTimeUtc.Year.Should().Be(2023);
            config.EndTimeStamp.Should().BeEmpty();
        }

        [Fact]
        public void ValidateTime_WithEndTimeOnly_ReturnsFalse()
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                EndTimeStamp = "2023-01-01T12:00:00Z"
            };
            ((ConfigurationProperties)config).StartTimeStamp = "";

            bool result = config.ValidateTime();

            result.Should().BeFalse();
            config.EndTimeUtc.Year.Should().Be(2023);
            config.StartTimeStamp.Should().BeEmpty();
        }

        [Fact]
        public void ValidateTime_WithInvalidStartTime_ReturnsFalse()
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                StartTimeStamp = "invalid-date",
                EndTimeStamp = "2023-01-01T12:00:00Z"
            };

            bool result = config.ValidateTime();

            result.Should().BeFalse();
            config.EndTimeUtc.Year.Should().Be(2023);
        }

        [Fact]
        public void ValidateTime_WithInvalidEndTime_ReturnsFalse()
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                StartTimeStamp = "2023-01-01T10:00:00Z",
                EndTimeStamp = "invalid-date"
            };

            bool result = config.ValidateTime();

            result.Should().BeFalse();
            config.StartTimeUtc.Year.Should().Be(2023);
        }

        [Theory]
        [InlineData("2023-01-01T12:00:00Z", "2023-01-01T10:00:00Z")]
        [InlineData("2023-01-01T12:00:00Z", "2023-01-01T12:00:00Z")]
        public void ValidateTime_WithEndTimeNotAfterStartTime_ReturnsFalse(string startTimeStamp, string endTimeStamp)
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false)
            {
                StartTimeStamp = startTimeStamp,
                EndTimeStamp = endTimeStamp
            };

            bool result = config.ValidateTime();

            result.Should().BeFalse();
            config.EndTimeUtc.Should().BeOnOrBefore(config.StartTimeUtc);
        }

        [Fact]
        public void ValidateTime_WithEmptyTimes_ReturnsTrue()
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false);
            ((ConfigurationProperties)config).StartTimeStamp = "";
            ((ConfigurationProperties)config).EndTimeStamp = "";

            bool result = config.ValidateTime();

            result.Should().BeTrue();
            config.StartTimeStamp.Should().BeEmpty();
            config.EndTimeStamp.Should().BeEmpty();
        }

        [Theory]
        [InlineData("2023-01-01T10:00:00", 1, 10)]
        [InlineData("2023-01-02", 2, 0)]
        [InlineData("01/02/2023", 2, 0)]
        public void ConvertToUtcTime_WithoutOffset_UsesLocalTime(string timeStamp, int day, int hour)
        {
            var localTime = new DateTime(2023, 1, day, hour, 0, 0, DateTimeKind.Unspecified);
            var expectedTime = TimeZoneInfo.ConvertTimeToUtc(localTime);
            var config = new ConfigurationOptions(loadDefaultConfig: false);

            var result = config.ConvertToUtcTime(timeStamp);

            result.Should().Be(expectedTime);
            result.Kind.Should().Be(DateTimeKind.Utc);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("invalid-date")]
        [InlineData("2023-13-01")]
        [InlineData("2023-01-32")]
        public void ConvertToUtcTime_InvalidFormats_ReturnsMinValue(string? invalidTime)
        {
            var config = new ConfigurationOptions(loadDefaultConfig: false);

            var result = config.ConvertToUtcTime(invalidTime);

            result.Should().Be(DateTime.MinValue);
        }
    }
}