using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Cli
{
    public static class Program
    {
        public static async Task<int> Main(string[] args)
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

            var stdout = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false), 65536) { AutoFlush = false };
            using var stderr = new StreamWriter(Console.OpenStandardError(), new UTF8Encoding(false)) { AutoFlush = true };

            var exitCode = await CliApp.RunAsync(args, stdout, stderr, CancellationToken.None);

            try
            {
                stdout.Dispose();
            }
            catch (IOException)
            {
            }

            return exitCode;
        }
    }
}
