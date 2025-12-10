open System
open TextAnalyzer
open TextAnalyzer.UI
open TextAnalyzer.Tests
open System.Windows.Forms

[<EntryPoint>]
[<STAThread>]
let main argv =
    
    printfn "Text Analyzer Application"
    printfn "========================\n"

    if argv.Length > 0 && argv.[0] = "--test" then
        printfn "Running test suite...\n"
        let allTestsPassed = TestSuite.validateAccuracy()
        if allTestsPassed then
            printfn "\nAll tests passed successfully!"
            0
        else
            printfn "\nSome tests failed. Please review the results above."
            1
    
    elif argv.Length > 0 && argv.[0] = "--cli" then
        printfn "CLI Mode\n"
        
        printf "Enter text file path (or press Enter for manual input): "
        let inputChoice = Console.ReadLine()
        
        let input =
            if String.IsNullOrWhiteSpace(inputChoice) then
                printf "Enter text to analyze: "
                let text = Console.ReadLine()
                Domain.ManualInput text
            else
                Domain.FileInput inputChoice
        
        match Analyzer.processInput input with
        | Ok report ->
            printfn "\n=== ANALYSIS RESULTS ===\n"
            printfn "Word Count: %d\n" report.Stats.WordCount
            printfn "Sentence Count: %d\n" report.Stats.SentenceCount
            printfn "Paragraph Count: %d\n" report.Stats.ParagraphCount
            printfn "Average Sentence Length: %.2f words\n" report.Stats.AverageSentenceLength
            printfn "Readability Score: %.2f\n" report.Stats.ReadabilityScore
            printfn "\nTop 10 Words:"
            report.TopWords |> List.iteri (fun i w ->
                printfn "%d. %s - %d occurrences" (i+1) w.Word w.Count
            )
            printf "\n"
            
            printf "\nExport to JSON? (y/n): "
            let exportChoice = Console.ReadLine()
            if exportChoice.ToLower() = "y" then
                printf "Enter output path (or press Enter for default): "
                let outputPath = Console.ReadLine()
                let exportPath = if String.IsNullOrWhiteSpace(outputPath) then None else Some outputPath
                
                match FileExporter.exportReport report exportPath with
                | Ok msg -> printfn "%s" msg
                | Error err -> printfn "Export failed: %s" err
            
            0
        | Error msg ->
            printfn "Error: %s" msg
            1
    
    else
        printfn "Starting GUI mode...\n"
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)
        
        use form = new MainForm()
        Application.Run(form)
        
        0
