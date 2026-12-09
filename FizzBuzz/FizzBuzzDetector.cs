using System;

namespace FizzBuzz {
  public class FizzBuzzDetector {
    private const int _minLength = 7;
    private const int _maxLength = 100;

    // Replaces words and counts the matches.
    public FizzBuzzResult getOverlappings(string input) {
      if (input == null) {
        throw new ArgumentNullException(nameof(input));
      }

      if (input.Length < _minLength || input.Length > _maxLength) {
        throw new ArgumentException("Invalid input length.");
      }

      return new FizzBuzzResult();
    }

    private bool IsLetterOrDigit(char c) {
        return (c >= 'a' && c <= 'z') ||
         (c >= 'A' && c <= 'Z') ||
         (c >= '0' && c <= '9');
    }

  }
}