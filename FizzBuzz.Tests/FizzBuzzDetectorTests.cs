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

    [Fact]
    public void TestBuzz() {
      var detector = new FizzBuzzDetector();
      var result = detector.getOverlappings("One two three four five");

      Assert.Equal("One two Fizz four Buzz", result.Output);
      Assert.Equal(2, result.Count);
    }

    [Fact]
    public void TestFizzBuzz() {
      var detector = new FizzBuzzDetector();
      var result = detector.getOverlappings(
          "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15");

      Assert.Equal(
          "1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz",
          result.Output);
      Assert.Equal(7, result.Count);
    }
    
  }
}