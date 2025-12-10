namespace TextAnalyzer.UI

open System
open System.Windows.Forms
open System.Drawing
open TextAnalyzer

type MainForm() as this =
    inherit Form()

    let mutable currentReport : Domain.AnalysisReport option = None

    let inputTextBox = new TextBox(
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        Font = new Font("Consolas", 10.0f)
    )

    let resultsTextBox = new TextBox(
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        ReadOnly = true,
        Font = new Font("Consolas", 9.0f)
    )

    let loadFileButton = new Button(Text = "Load File", Width = 100, Height = 30)
    let analyzeButton = new Button(Text = "Analyze", Width = 100, Height = 30)
    let exportButton = new Button(Text = "Export JSON", Width = 100, Height = 30, Enabled = false)
    let clearButton = new Button(Text = "Clear", Width = 100, Height = 30)

    let statusLabel = new Label(
        Text = "Ready",
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = Padding(5),
        Dock = DockStyle.Fill
    )

    do
        this.Text <- "Text Analyzer"
        this.Size <- Size(1000, 700)
        this.StartPosition <- FormStartPosition.CenterScreen

        let mainPanel = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2)
        mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
        mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
        mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
        mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40.0f)) |> ignore

        let inputPanel = new Panel(Dock = DockStyle.Fill, Padding = Padding(5))
        let inputLabel = new Label(Text = "Input Text:", Dock = DockStyle.Top, Height = 20)
        inputPanel.Controls.Add(inputTextBox)
        inputPanel.Controls.Add(inputLabel)

        let resultsPanel = new Panel(Dock = DockStyle.Fill, Padding = Padding(5))
        let resultsLabel = new Label(Text = "Analysis Results:", Dock = DockStyle.Top, Height = 20)
        resultsPanel.Controls.Add(resultsTextBox)
        resultsPanel.Controls.Add(resultsLabel)

        let buttonPanel = new FlowLayoutPanel(
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = Padding(5)
        )
        buttonPanel.Controls.AddRange([| 
            loadFileButton :> Control
            analyzeButton :> Control
            exportButton :> Control
            clearButton :> Control
        |])

        let statusPanel = new Panel(Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle)
        statusPanel.Controls.Add(statusLabel)

        mainPanel.Controls.Add(inputPanel, 0, 0)
        mainPanel.Controls.Add(resultsPanel, 1, 0)
        mainPanel.Controls.Add(buttonPanel, 0, 1)
        mainPanel.Controls.Add(statusPanel, 1, 1)

        this.Controls.Add(mainPanel)

        loadFileButton.Click.Add(this.LoadFile)
        analyzeButton.Click.Add(this.AnalyzeText)
        exportButton.Click.Add(this.ExportResults)
        clearButton.Click.Add(this.ClearAll)

    member private this.UpdateStatus(message: string) =
        statusLabel.Text <- message

    member private this.LoadFile(_) =
        use openDialog = new OpenFileDialog(Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*")
        if openDialog.ShowDialog() = DialogResult.OK then
            match InputHandlers.loadFromFile openDialog.FileName with
            | Ok content ->
                inputTextBox.Text <- content
                this.UpdateStatus($"File loaded: {openDialog.FileName}")
            | Error msg ->
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore
                this.UpdateStatus("File load failed")

    member private this.AnalyzeText(_) =
        if String.IsNullOrWhiteSpace(inputTextBox.Text) then
            MessageBox.Show("Please enter text or load a file first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
        else
            try
                let report = Analyzer.analyzeText inputTextBox.Text
                currentReport <- Some report
                
                let results = 
                    $"=== TEXT STATISTICS ===\n\n" +
                    $"Word Count: {report.Stats.WordCount}\n" +
                    $"Sentence Count: {report.Stats.SentenceCount}\n" +
                    $"Paragraph Count: {report.Stats.ParagraphCount}\n" +
                    $"Average Sentence Length: {report.Stats.AverageSentenceLength} words\n" +
                    $"Readability Score (Flesch): {report.Stats.ReadabilityScore}\n\n" +
                    $"=== TOP 10 WORDS ===\n\n" +
                    (report.TopWords 
                     |> List.mapi (fun i w -> $"{i+1}. {w.Word} - {w.Count} occurrences")
                     |> String.concat "\n")

                resultsTextBox.Text <- results
                exportButton.Enabled <- true
                this.UpdateStatus("Analysis complete")
            with
            | ex ->
                MessageBox.Show($"Analysis error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore
                this.UpdateStatus("Analysis failed")

    member private this.ExportResults(_) =
        match currentReport with
        | Some report ->
            use saveDialog = new SaveFileDialog(
                Filter = "JSON Files (*.json)|*.json",
                DefaultExt = "json",
                FileName = $"TextAnalysis_{DateTime.Now:yyyyMMdd_HHmmss}.json"
            )
            if saveDialog.ShowDialog() = DialogResult.OK then
                match FileExporter.exportToJson report saveDialog.FileName with
                | Ok msg ->
                    MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
                    this.UpdateStatus("Export successful")
                | Error msg ->
                    MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore
                    this.UpdateStatus("Export failed")
        | None ->
            MessageBox.Show("No analysis results to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

    member private this.ClearAll(_) =
        inputTextBox.Clear()
        resultsTextBox.Clear()
        currentReport <- None
        exportButton.Enabled <- false
        this.UpdateStatus("Cleared")