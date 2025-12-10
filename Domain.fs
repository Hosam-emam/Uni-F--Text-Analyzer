namespace TextAnalyzer

module Domain =
    
    type TextInput =
        | FileInput of string
        | ManualInput of string

    type TextStats = {
        WordCount: int
        SentenceCount: int
        ParagraphCount: int
        AverageSentenceLength: float
        ReadabilityScore: float
    }

    type WordFrequency = {
        Word: string
        Count: int
    }

    type AnalysisReport = {
        Stats: TextStats
        TopWords: WordFrequency list
        OriginalText: string
    }