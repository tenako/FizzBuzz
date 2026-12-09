using Xunit;

namespace FizzBuzz.Tests {
  public class FizzBuzzDetectorTests {
    [Fact]
    public void TestFizz() {
      var detector = new FizzBuzzDetector();
      var result = detector.getOverlappings("One two three");

      Assert.Equal("One two Fizz", result.Output);
      Assert.Equal(1, result.Count);
    }

    [Theory]
    [InlineData("One two three four five", "One two Fizz four Buzz", 2)]
    [InlineData("One, two three!", "One, two Fizz!", 1)]
    public void TestReplacement(string input, string output, int count) {
      var detector = new FizzBuzzDetector();
      var result = detector.getOverlappings(input);

      Assert.Equal(output, result.Output);
      Assert.Equal(count, result.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Hello")]
    public void TestInvalidInput(string input) {
      var detector = new FizzBuzzDetector();

      Assert.Throws<ArgumentException>(() => detector.getOverlappings(input));
    }
  }
}