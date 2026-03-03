// See https://aka.ms/new-console-template for more information
using System.IO;
using System.Collections.Generic;
using System.IO.Enumeration;
using Newtonsoft.Json;

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        // The file name will contain the full path, so only check the end of it
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

var currentDirectory = Directory.GetCurrentDirectory();
var storesDir = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");

var salesFiles = FindFiles(storesDir);

var salesTotal = CalculateSalesTotal(salesFiles);

File.WriteAllText(Path.Combine(salesTotalDir, "totals.txt"), $"Sales Summary{Environment.NewLine}---------------------{Environment.NewLine}Total Sales: ${salesTotal.ToString("N2")}{Environment.NewLine}{Environment.NewLine}Details:{Environment.NewLine}");

GetInfo(salesFiles, salesTotalDir);

void GetInfo(IEnumerable<string> salesFiles, string salestotalDir)
{
    string[] stringArray = [];
    foreach (var file in salesFiles)
    {
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        if (data != null && data.Total > 0)
        {
            string folderName = Path.GetFileName(Path.GetDirectoryName(file) ?? "");
            string filename = Path.GetFileName(file);
            File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{folderName}  {filename}: ${data.Total.ToString("N2")}{Environment.NewLine}");
        }
    }
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;

    // READ FILES LOOP
    // Loop over each file path in salesFiles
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
record SalesData(double Total);

// var salesData = JsonConvert.DeserializeObject<SalesTotal>(salesJson);

// Console.WriteLine(salesData?.Total);

// var data = JsonConvert.DeserializeObject<SalesTotal>(salesJson);

// File.WriteAllText($"salesTotalDir{Path.DirectorySeparatorChar}totals.txt", data?.Total.ToString());


// data = JsonConvert.DeserializeObject<SalesTotal>(salesJson);

// File.AppendAllText($"salesTotalDir{Path.DirectorySeparatorChar}totals.txt", $"{Environment.NewLine}{data?.Total}");

// class SalesTotal
// {
//     public double Total { get; set; }
// }



// bool doesDirectoryExist = Directory.Exists(currentDirectory);
// Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "stores", "201", "newDir"));


// Console.WriteLine(Path.GetExtension("sales.json")); // outputs: .json
// File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), "greeting.txt"), "Hello World!");

