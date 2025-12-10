namespace TextAnalyzer.Tests

open System
open TextAnalyzer.Tokenizer
open TextAnalyzer.MetricsCalculator
open TextAnalyzer.FrequencyAnalyzer
open TextAnalyzer.InputHandlers
open TextAnalyzer.Domain

module TestSuite =
    
    type TestResult = {
        TestName: string
        Passed: bool
        Message: string
    }

    let private createTestResult name passed message = 
        { TestName = name; Passed = passed; Message = message }

    let testTokenization() : TestResult = 
        let testText = "Hello world. This is a test. How are you?"
        let (sentences, words, _) = TextAnalyzer.Tokenizer.tokenizeText testText
        
        let sentenceCountCorrect = sentences.Length = 3
        let wordCountCorrect = words.Length = 9
        
        if sentenceCountCorrect && wordCountCorrect then
            createTestResult "Tokenization" true $"Sentences: {sentences.Length}, Words: {words.Length}"
        else
            createTestResult "Tokenization" false $"Expected 3 sentences and 9 words, got {sentences.Length} sentences and {words.Length} words"

    let testMetricsCalculation() : TestResult = 
        let sentences = ["Hello world"; "This is a test"; "How are you"]
        let words = ["hello"; "world"; "this"; "is"; "a"; "test"; "how"; "are"; "you"]
        let paragraphs = ["Test paragraph"]
        
        let stats = TextAnalyzer.MetricsCalculator.computeStatistics sentences words paragraphs
        
        let wordCountCorrect = stats.WordCount = 9
        let sentenceCountCorrect = stats.SentenceCount = 3
        let avgLengthCorrect = stats.AverageSentenceLength = 3.0
        
        if wordCountCorrect && sentenceCountCorrect && avgLengthCorrect then
            createTestResult "Metrics Calculation" true "All metrics calculated correctly"
        else
            createTestResult "Metrics Calculation" false "Metrics calculation errors detected"

    let testFrequencyAnalysis() : TestResult = 
        let words = ["test"; "test"; "hello"; "world"; "test"; "hello"]
        let frequencies = TextAnalyzer.FrequencyAnalyzer.calculateWordFrequencies words
        
        let testCount = Map.tryFind "test" frequencies
        let helloCount = Map.tryFind "hello" frequencies
        
        match testCount, helloCount with
        | Some 3, Some 2 ->
            createTestResult "Frequency Analysis" true "Word frequencies calculated correctly"
        | _ ->
            createTestResult "Frequency Analysis" false "Word frequency calculation errors"

    let testInputValidation() : TestResult = 
        let emptyInput = TextAnalyzer.Domain.ManualInput ""
        let validInput = TextAnalyzer.Domain.ManualInput "Valid text content"
        
        let emptyResult = TextAnalyzer.InputHandlers.getTextContent emptyInput
        let validResult = TextAnalyzer.InputHandlers.getTextContent validInput
        
        match emptyResult, validResult with
        | Error _, Ok _ ->
            createTestResult "Input Validation" true "Input validation working correctly"
        | _ ->
            createTestResult "Input Validation" false "Input validation errors"

    let testReadabilityScore() : TestResult = 
        let sentences = ["The cat sat on the mat"]
        let words = ["the"; "cat"; "sat"; "on"; "the"; "mat"]
        
        let score = TextAnalyzer.MetricsCalculator.calculateFleschReadingEase sentences words
        
        if score > 0.0 && score <= 206.835 then
            createTestResult "Readability Score" true $"Flesch score: {score}"
        else
            createTestResult "Readability Score" false $"Invalid Flesch score: {score}"

    let testTopWordsExtraction() : TestResult = 
        let words = List.init 50 (fun i -> if i % 2 = 0 then "apple" else "banana")
        let topWords = TextAnalyzer.FrequencyAnalyzer.getTop10Words words
        
        if topWords.Length > 0 && topWords.[0].Count >= topWords.[topWords.Length - 1].Count then
            createTestResult "Top Words Extraction" true $"Extracted {topWords.Length} top words correctly"
        else
            createTestResult "Top Words Extraction" false "Top words not sorted correctly"

    let runAllTests() : TestResult list = 
        [
            testTokenization()
            testMetricsCalculation()
            testFrequencyAnalysis()
            testInputValidation()
            testReadabilityScore()
            testTopWordsExtraction()
        ]

    let printTestResults (results: TestResult list) : unit = 
        printfn "\n=== TEST RESULTS ===\n"
        results |> List.iter (fun r ->
            let status = if r.Passed then "[PASS]" else "[FAIL]"
            printfn "%s %s: %s" status r.TestName r.Message
        )
        
        let passedCount = results |> List.filter (fun r -> r.Passed) |> List.length
        let totalCount = results.Length
        printfn "\nPassed: %d/%d tests" passedCount totalCount

    let validateAccuracy() : bool = 
        let results = runAllTests()
        printTestResults results
        results |> List.forall (fun r -> r.Passed)