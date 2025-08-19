using Xunit;
using FluentValidation.Results;
using DomainServices.Helpers;
using System.Collections.Generic;

namespace UnitTests.DomainServices.Helpers
{
    public class ValidationMessageHelperTests
    {
        [Fact]
        public void CreateMessageFromFailures_WithSingleFailure_ReturnsFormattedMessage()
        {
            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("Property1", "Error1")
            };

            var result = ValidationMessageHelper.CreateMessageFromFailures(failures);

            Assert.Equal("Property1: Error1", result);
        }

        [Fact]
        public void CreateMessageFromFailures_WithMultipleFailures_ReturnsJoinedFormattedMessage()
        {
            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("Property1", "Error1"),
                new ValidationFailure("Property2", "Error2")
            };

            var result = ValidationMessageHelper.CreateMessageFromFailures(failures);

            Assert.Equal("Property1: Error1 | Property2: Error2", result);
        }

        [Fact]
        public void CreateMessageFromFailures_WithNoFailures_ReturnsEmptyString()
        {
            var failures = new List<ValidationFailure>();

            var result = ValidationMessageHelper.CreateMessageFromFailures(failures);

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void CreateMessageFromFailures_WithNullFailures_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ValidationMessageHelper.CreateMessageFromFailures(null));
        }
    }
}
