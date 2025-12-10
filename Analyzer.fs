namespace TextAnalyzer

module Analyzer =
    
    let analyzeText (text: string) : Domain.AnalysisReport =
        let (sentences, words, paragraphs) = Tokenizer.tokenizeText text
        
        let stats = MetricsCalculator.computeStatistics sentences words paragraphs
        let topWords = FrequencyAnalyzer.getTop10Words words
        
        {
            Stats = stats
            TopWords = topWords
            OriginalText = text
        }

    let processInput (input: Domain.TextInput) : Result<Domain.AnalysisReport, string> =
        match InputHandlers.getTextContent input with
        | Ok text -> Ok (analyzeText text)
        | Error msg -> Error msg

    let analyzeAndExport (input: Domain.TextInput) (exportPath: string option) : Result<string, string> =
        match processInput input with
        | Ok report ->
            match FileExporter.exportReport report exportPath with
            | Ok msg -> Ok msg
            | Error err -> Error err
        | Error msg -> Error msg