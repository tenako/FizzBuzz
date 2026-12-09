using FizzBuzz;

Console.WriteLine("Enter a text:");
string input = Console.ReadLine() ?? "";

var detector = new FizzBuzzDetector();

try {
  var result = detector.getOverlappings(input);

  Console.WriteLine("Output: " + result.Output);
  Console.WriteLine("Count: " + result.Count);
} catch (ArgumentException ex) {
  Console.WriteLine(ex.Message);
}