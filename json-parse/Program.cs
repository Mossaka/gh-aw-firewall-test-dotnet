using Newtonsoft.Json;

var data = new { Name = "AWF Test", Version = 1, Success = true };
string json = JsonConvert.SerializeObject(data, Formatting.Indented);
Console.WriteLine(json);

var parsed = JsonConvert.DeserializeObject<dynamic>(json);
Console.WriteLine($"Name: {parsed!.Name}, Success: {parsed.Success}");
