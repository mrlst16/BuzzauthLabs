using Attacks;
using Microsoft.Extensions.Configuration;
using System.Text;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string baseAddress = config["TimingAttack:BaseAddress"]
    ?? throw new InvalidOperationException("TimingAttack:BaseAddress is not configured.");

var attack = new TimingAttack(baseAddress);
byte[] bestGuess = attack.GuessKey(3);
string bestGuessStr = Encoding.UTF8.GetString(bestGuess);
Console.WriteLine(bestGuessStr);
Console.ReadLine();