using System.IO;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

string? currentDir = AppContext.BaseDirectory;
string targetFolder = "mslearn-dotnet-files";

while (currentDir != null && Path.GetFileName(currentDir) != targetFolder)
{
    currentDir = Directory.GetParent(currentDir)?.FullName;
}

string currentDirectory = currentDir ?? AppContext.BaseDirectory;

Console.WriteLine(currentDirectory);
var storesDirectory = Path.Combine(currentDirectory, "stores");
var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);
var salesFiles = FindFiles(storesDirectory);
var salesTotal = CalculateSalesTotal(salesFiles); 
File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");

GenerateSalesSummary(salesFiles, salesTotalDir);

foreach (var file in salesFiles)
{
    Console.WriteLine(file);
}

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        if (Path.GetFileName(file) == "sales.json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}


double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;

    foreach (var file in salesFiles)
    {      
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);

        // Parse the contents as JSON
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);

        // Add the amount found in the Total field to the salesTotal variable
        salesTotal += data?.Total ?? 0;
    }

    return salesTotal;
}

void GenerateSalesSummary(IEnumerable<string> salesFiles, string outputDirectory)
{
    StringBuilder reportBuilder = new StringBuilder();
    double grandTotal = 0;

    StringBuilder detailsBuilder = new StringBuilder();
    detailsBuilder.AppendLine("Details:");

    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        double fileTotal = data?.Total ?? 0;

        grandTotal += fileTotal;

        string fileName = Path.GetFileName(file);

        detailsBuilder.AppendLine($"  {fileName}: {fileTotal:C}");
    }

    reportBuilder.AppendLine("Sales Summary");
    reportBuilder.AppendLine("----------------------------");
    reportBuilder.AppendLine($"Total Sales: {grandTotal:C}");
    reportBuilder.AppendLine();
    reportBuilder.Append(detailsBuilder.ToString());

    string outputPath = Path.Combine(outputDirectory, "summary.txt");
    File.WriteAllText(outputPath, reportBuilder.ToString());
}
record SalesData (double Total);

