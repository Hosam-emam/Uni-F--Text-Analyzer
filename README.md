## Project Overview

This project is a Text Analyzer written in F#. It provides a command-line interface (CLI) and a graphical user interface (GUI) to analyze text from either a file or manual input. The analysis includes various metrics such as word count, sentence count, paragraph count, average sentence length, and readability score. It also identifies the most frequent words in the text.

The project is structured into several modules, each responsible for a specific part of the analysis process:

-   **`Domain.fs`**: Defines the core data structures used throughout the application.
-   **`Tokenizer.fs`**: Splits the input text into sentences, words, and paragraphs.
-   **`MetricsCalculator.fs`**: Calculates various text metrics, including the Flesch Reading Ease score.
-   **`FrequencyAnalyzer.fs`**: Calculates word frequencies and identifies the top words.
-   **`FileExporter.fs`**: Exports the analysis report to a JSON file.
-   **`Program.fs`**: The main entry point of the application, which handles command-line arguments and launches the appropriate mode (CLI, GUI, or test).
-   **`UI/MainForm.fs`**: Implements the GUI for the application.
-   **`Tests/TestSuite.fs`**: Contains the test suite for the project.

## Building and Running

This is a .NET project. To build and run the project, you can use the `dotnet` command-line tool.

**Building the project:**

```sh
dotnet build
```

**Running the project:**

The application has three modes: CLI, GUI, and test.

*   **CLI Mode:**

    To run the application in CLI mode, use the `--cli` flag:

    ```sh
    dotnet run -- --cli
    ```

*   **GUI Mode:**

    To run the application in GUI mode, run the following command:

    ```sh
    dotnet run
    ```

*   **Test Mode:**

    To run the test suite, use the `--test` flag:

    ```sh
    dotnet run -- --test
    ```

## Development Conventions

The codebase is written in F# and follows standard F# conventions. The code is organized into modules, and the functions are generally pure and composable. The project uses the built-in .NET testing framework for testing.
