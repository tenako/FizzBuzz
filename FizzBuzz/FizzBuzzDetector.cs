using System;

namespace FizzBuzz {
  public class FizzBuzzDetector {
    private const int _minLength = 7;
    private const int _maxLength = 100;

    string output = "";
    int wordCount = 0;
    bool inWord = false;

    // Replaces words and counts the matches.
    public FizzBuzzResult getOverlappings(string input) {
      if (input == null) {
        throw new ArgumentNullException(nameof(input));
      }

      if (input.Length < _minLength || input.Length > _maxLength) {
        throw new ArgumentException("Invalid input length.");
      }

      // Count the words.
      for (int i = 0; i < input.Length; i++) {
        if (IsLetterOrDigit(input[i])) {
          if (!inWord) {
            wordCount++;
            inWord = true;
          }
        } else {
          inWord = false;
        }

        output += input[i];
      }

      return new FizzBuzzResult {
        Output = output,
        Count = 0
      };
    
    }
    private bool IsLetterOrDigit(char c) {
        return (c >= 'a' && c <= 'z') ||
         (c >= 'A' && c <= 'Z') ||
         (c >= '0' && c <= '9');
    }

  }
}