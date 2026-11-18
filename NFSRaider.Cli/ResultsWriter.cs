using NFSRaider.Enums;
using NFSRaider.Results;
using System;
using System.Collections.Generic;
using System.IO;

namespace NFSRaider.Cli
{
    public class ResultsWriter
    {
        private static readonly ResultsColumn[] Columns = Enum.GetValues<ResultsColumn>();

        private readonly TextWriter _writer;
        private readonly object _lock = new object();

        public ResultsWriter(TextWriter writer)
        {
            _writer = writer;
        }

        public void WriteHeader()
        {
            lock (_lock)
            {
                _writer.WriteLine(ResultsFile.Header(Columns));
                _writer.Flush();
            }
        }

        public void WriteLines(IEnumerable<string> lines)
        {
            lock (_lock)
            {
                foreach (var line in lines)
                    _writer.WriteLine(line);

                _writer.Flush();
            }
        }

        public void Write(IEnumerable<RaiderResult> results)
        {
            lock (_lock)
            {
                foreach (var result in results)
                    _writer.WriteLine(ResultsFile.Line(result, Columns, ResultsFile.HashText(result.Hash, result.IsHash64, NumericBase.Hexadecimal)));

                _writer.Flush();
            }
        }
    }
}
