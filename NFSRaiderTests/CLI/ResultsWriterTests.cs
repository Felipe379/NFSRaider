using NFSRaider;
using NFSRaider.Cli;
using System;
using System.IO;
using Xunit;

namespace NFSRaiderTests
{
    public class ResultsWriterTests
    {
        private class FlushCountingWriter : StringWriter
        {
            public int Flushes { get; private set; }

            public override void Flush()
            {
                Flushes++;
                base.Flush();
            }
        }

        [Fact]
        public void ShouldFlushAfterEachBatch()
        {
            var writer = new FlushCountingWriter();
            var results = new ResultsWriter(writer);

            results.Write(new[] { new RaiderResult { Value = "a" }, new RaiderResult { Value = "b" } });
            results.Write(new[] { new RaiderResult { Value = "c" } });

            Assert.Equal(2, writer.Flushes);
            Assert.Equal(3, writer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        }
    }
}
