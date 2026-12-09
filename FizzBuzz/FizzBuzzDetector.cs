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

      string output = "";
      int wordCount = 0;
      int count = 0;
      bool inWord = false;
      bool replaceWord = false;

            for (int i = 0; i < input.Length; i++) {
        if (IsLetterOrDigit(input[i])) {
          if (!inWord) {
            wordCount++;
            inWord = true;
            replaceWord = true;

            // Check the word position.
            if (wordCount % 15 == 0) {
              output += "FizzBuzz";
              count++;
            } else if (wordCount % 3 == 0) {
              output += "Fizz";
              count++;
            } else if (wordCount % 5 == 0) {
              output += "Buzz";
              count++;
            } else {
              replaceWord = false;
            }
          }

          if (!replaceWord) {
            output += input[i];
          }
        } else {
          inWord = false;
          output += input[i];
        }
      }

      return new FizzBuzzResult {
        Output = output,
        Count = count
      };
    }

    private bool IsLetterOrDigit(char c) {
        return (c >= 'a' && c <= 'z') ||
         (c >= 'A' && c <= 'Z') ||
         (c >= '0' && c <= '9') ||
         c == '\'';
    }

  }
}