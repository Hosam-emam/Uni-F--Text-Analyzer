namespace TextAnalyzer

open System
open System.IO
open System.Text.Json

module FileExporter =
    
    let private serializeToJson (report: Domain.AnalysisReport) : string =
        let options = JsonSerializerOptions()
        options.WriteIndented <- true
        JsonSerializer.Serialize(report, options)

    let exportToJson (report: Domain.AnalysisReport) (outputPath: string) : Result<string, string> =
        try
            let json = serializeToJson report
            File.WriteAllText(outputPath, json)
            Ok $"Report exported successfully to: {outputPath}"
        with
        | ex -> Error $"Export failed: {ex.Message}"

    let exportToJsonWithTimestamp (report: Domain.AnalysisReport) (directory: string) : Result<string, string> =
        try
            if not (Directory.Exists(directory)) then
                Directory.CreateDirectory(directory) |> ignore

            let timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            let fileName = $"TextAnalysis_{timestamp}.json"
            let fullPath = Path.Combine(directory, fileName)
            
            exportToJson report fullPath
        with
        | ex -> Error $"Export failed: {ex.Message}"

    let getDefaultExportPath () : string =
        let documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        Path.Combine(documentsPath, "TextAnalyzer")

    let exportReport (report: Domain.AnalysisReport) (outputPath: string option) : Result<string, string> =
        match outputPath with
        | Some path -> exportToJson report path
        | None -> exportToJsonWithTimestamp report (getDefaultExportPath())