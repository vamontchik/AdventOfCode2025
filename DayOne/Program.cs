var baseDir = Directory.GetCurrentDirectory();
var linesAsArray = await File.ReadAllLinesAsync(Path.Combine(baseDir, "input")).ConfigureAwait(false);
var position = 50;
var zeroCounts = 0;
foreach (var line in linesAsArray)
{
    if (line.Length <= 0)
        continue;
    
    var direction = line[0] == 'L' ? -1 : 1;
    _ = int.TryParse(line[1..], out var number);
    
    position += direction * number;

    switch (position)
    {
        case < 0:
        {
            while (position < 0)
            {
                position += 100;
            }

            break;
        }
        case >= 100:
        {
            while (position >= 100)
            {
                position -= 100;
            }

            break;
        }
    }
    
    if (position == 0)
        zeroCounts++;
}
Console.WriteLine(zeroCounts);