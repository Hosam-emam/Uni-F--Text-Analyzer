namespace TextAnalyzer

module FrequencyAnalyzer =
    
    let private stopWords = 
        Set.ofList [
            "the"; "be"; "to"; "of"; "and"; "a"; "in"; "that"; "have"; 
            "i"; "it"; "for"; "not"; "on"; "with"; "he"; "as"; "you"; 
            "do"; "at"; "this"; "but"; "his"; "by"; "from"; "they"; 
            "we"; "say"; "her"; "she"; "or"; "an"; "will"; "my"; "one"; 
            "all"; "would"; "there"; "their"; "what"; "so"; "up"; "out"; 
            "if"; "about"; "who"; "get"; "which"; "go"; "me"; "when"; 
            "make"; "can"; "like"; "time"; "no"; "just"; "him"; "know"; 
            "take"; "people"; "into"; "year"; "your"; "good"; "some"; 
            "could"; "them"; "see"; "other"; "than"; "then"; "now"; 
            "look"; "only"; "come"; "its"; "over"; "think"; "also"; 
            "back"; "after"; "use"; "two"; "how"; "our"; "work"; 
            "first"; "well"; "way"; "even"; "new"; "want"; "because"; 
            "any"; "these"; "give"; "day"; "most"; "us"
        ]

    let private isStopWord (word: string) : bool =
        stopWords.Contains(word.ToLower())

    let private filterStopWords (words: string list) : string list =
        words |> List.filter (fun w -> not (isStopWord w))

    let calculateWordFrequencies (words: string list) : Map<string, int> =
        words
        |> filterStopWords
        |> List.groupBy id
        |> List.map (fun (word, occurrences) -> (word, occurrences.Length))
        |> Map.ofList

    let getTopNWords (n: int) (words: string list) : Domain.WordFrequency list =
        words
        |> calculateWordFrequencies
        |> Map.toList
        |> List.sortByDescending snd
        |> List.truncate n
        |> List.map (fun (word, count) -> { Domain.Word = word; Domain.Count = count })

    let getTop10Words (words: string list) : Domain.WordFrequency list =
        getTopNWords 10 words