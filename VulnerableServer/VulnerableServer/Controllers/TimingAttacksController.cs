using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace VulnerableServer.Controllers
{
    public class TimingAttacksController : Controller
    {
        private string _secret = "cHl";

        [HttpPost("compare-hash-to-stored")]
        public async Task<IActionResult> CompareHashToStoredAsyn([FromBody] string str)
        {
            byte[] stored = UTF8Encoding.UTF8.GetBytes(_secret);
            byte[] computed = UTF8Encoding.UTF8.GetBytes(str);
            bool result = AreHashesEqual(stored, computed);
            return Ok(result);
        }

        private static bool AreHashesEqual(byte[] storedHash, byte[] computedHash)
        {
            if (storedHash.Length != computedHash.Length)
                return false;

            for (int i = 0; i < storedHash.Length; i++)
            {
                if (storedHash[i] != computedHash[i])
                    return false; // Exits early — leaks timing info
                Thread.Sleep(2); // Simulate some work to amplify timing differences
            }

            return true;
        }
    }
}
