namespace TextAnalyzer

open System
open System.IO
open System.Text
open TextAnalyzer.Domain

module InputHandlers =
    
    let validateEncoding (filePath: string) : bool =
        try
            use reader = new StreamReader(filePath, true)
            reader.Peek() |> ignore
            true
        with
        | _ -> false

    let loadFromFile (filePath: string) : Result<string, string> =
        try
            if not (File.Exists(filePath)) then
                Error "File does not exist"
            elif not (validateEncoding filePath) then
                Error "Invalid file encoding"
            else
                let content = File.ReadAllText(filePath, Encoding.UTF8)
                if String.IsNullOrWhiteSpace(content) then
                    Error "File is empty"
                else
                    Ok content
        with
        | ex -> Error $"Error reading file: {ex.Message}"

    let validateManualInput (text: string) : Result<string, string> =
        if String.IsNullOrWhiteSpace(text) then
            Error "Text cannot be empty"
        elif text.Length > 1000000 then
            Error "Text is too large (max 1MB)"
        else
            Ok text

    let getTextContent (input: Domain.TextInput) : Result<string, string> =
        match input with
        | Domain.FileInput path -> loadFromFile path
        | Domain.ManualInput text -> validateManualInput text