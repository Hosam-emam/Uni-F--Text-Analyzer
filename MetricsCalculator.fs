namespace TextAnalyzer

open System

module MetricsCalculator =
    
    let countWords (words: string list) : int =
        words.Length

    let countSentences (sentences: string list) : int =
        sentences.Length

    let countParagraphs (paragraphs: string list) : int =
        paragraphs.Length

    let calculateAverageSentenceLength (sentences: string list) (totalWords: int) : float =
        match sentences with
        | [] -> 0.0
        | _ -> float totalWords / float sentences.Length

    let private countSyllables (word: string) : int =
        let vowels = "aeiouy"
        let mutable count = 0
        let mutable previousWasVowel = false
        
        for i = 0 to word.Length - 1 do
            let isVowel = vowels.Contains(word.[i])
            if isVowel && not previousWasVowel then
                count <- count + 1
            previousWasVowel <- isVowel
        
        if word.EndsWith("e") && count > 1 then
            count <- count - 1
        
        max count 1

    let calculateFleschReadingEase (sentences: string list) (words: string list) : float =
        match sentences, words with
        | [], _ | _, [] -> 0.0
        | _ ->
            let totalWords = float words.Length
            let totalSentences = float sentences.Length
            let totalSyllables = 
                words 
                |> List.sumBy countSyllables 
                |> float

            let score = 
                206.835 
                - (1.015 * (totalWords / totalSentences))
                - (84.6 * (totalSyllables / totalWords))
            
            Math.Round(score, 2)

    let computeStatistics (sentences: string list) (words: string list) (paragraphs: string list) : Domain.TextStats =
        let wordCount = countWords words
        let sentenceCount = countSentences sentences
        let paragraphCount = countParagraphs paragraphs
        let avgSentenceLength = calculateAverageSentenceLength sentences wordCount
        let readabilityScore = calculateFleschReadingEase sentences words

        {
            WordCount = wordCount
            SentenceCount = sentenceCount
            ParagraphCount = paragraphCount
            AverageSentenceLength = Math.Round(avgSentenceLength, 2)
            ReadabilityScore = readabilityScore
        }