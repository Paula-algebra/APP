using Krznaric_AADBDT.Patterns.Facade;

namespace Krznaric_AADBDT.Tests.Unit
{
    public class CleanHashtagsTests
    {
        [Theory]
        [InlineData("Sunset, Beach", "#sunset #beach")]
        [InlineData("#cat cat #CAT", "#cat")]
        [InlineData("   ", "")]
        [InlineData(null, "")]
        public void CleanHashtags_ReturnsCleanedText(string? input, string expected)
        {
            var result = PhotoFacade.CleanHashtags(input);

            Assert.Equal(expected, result);
        }
    }
}