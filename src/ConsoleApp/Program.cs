while (true)
{

    var input = Console.ReadLine();
    var isParsed = int.TryParse(input, out var intResult);
    Console.WriteLine($"{nameof(int.TryParse)}: {isParsed}? {intResult}");

    var parseResult = int.Parse(input);
    Console.WriteLine($"{nameof(int.Parse)}: {parseResult}");
    Console.WriteLine($"{parseResult} == {intResult}");

}
