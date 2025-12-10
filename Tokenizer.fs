namespace TextAnalyzer

open System
open System.Text.RegularExpressions

module Tokenizer =
    
    let private sentencePattern = @"[.!?]+(?=\s+[A-Z]|\s*$)"
    let private wordPattern = @"\b[a-zA-Z]+\b"
    let private paragraphPattern = @"\n\s*\n"

    let splitIntoSentences (text: string) : string list =
        match text with
        | null | "" -> []
        | _ ->
            let regex = Regex(sentencePattern)
            let sentences = 
                regex.Split(text)
                |> Array.filter (fun s -> not (String.IsNullOrWhiteSpace(s)))
                |> Array.map (fun s -> s.Trim())
                |> Array.toList
            
            match sentences with
            | [] -> [text.Trim()]
            | _ -> sentences

    let splitIntoWords (text: string) : string list =
        match text with
        | null | "" -> []
        | _ ->
            let regex = Regex(wordPattern, RegexOptions.IgnoreCase)
            regex.Matches(text)
            |> Seq.cast<Match>
            |> Seq.map (fun m -> m.Value.ToLower())
            |> Seq.toList

    let splitIntoParagraphs (text: string) : string list =
        match text with
        | null | "" -> []
        | _ ->
            let regex = Regex(paragraphPattern)
            let paragraphs = 
                regex.Split(text)
                |> Array.filter (fun p -> not (String.IsNullOrWhiteSpace(p)))
                |> Array.map (fun p -> p.Trim())
                |> Array.toList
            
            match paragraphs with
            | [] -> [text.Trim()]
            | _ -> paragraphs

    let tokenizeText (text: string) =
        let sentences = splitIntoSentences text
        let words = splitIntoWords text
        let paragraphs = splitIntoParagraphs text
        (sentences, words, paragraphs)