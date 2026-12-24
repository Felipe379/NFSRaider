using NFSRaider.Keys;
using NFSRaider.Keys.MainKeys;
using NFSRaider.Keys.MainKeys.Tracks;
using NFSRaider.Keys.MainKeys.VltList;
using System;
using System.IO;
using System.Linq;
using Xunit;

namespace NFSRaider.Tests
{
    public class BuilderTests
    {
        private static void InTempDirectory(Action<string> test)
        {
            var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);

            try
            {
                test(root);
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Fact]
        public void ShouldUseTheKeysNextToTheExecutableWhenTheyExist()
        {
            InTempDirectory(root =>
            {
                var executableDirectory = Path.Combine(root, "app");
                Directory.CreateDirectory(Path.Combine(executableDirectory, "Keys"));
                Directory.CreateDirectory(Path.Combine(root, "NFSRaider", "Keys"));

                Assert.Equal(executableDirectory, Builder.FindKeysRoot(executableDirectory));
            });
        }

        [Fact]
        public void ShouldUseTheRepositoryKeysWhenThereAreNoKeysNextToTheExecutable()
        {
            InTempDirectory(root =>
            {
                var executableDirectory = Path.Combine(root, "NFSRaider.Cli", "bin", "Debug", "net8.0");
                Directory.CreateDirectory(executableDirectory);
                Directory.CreateDirectory(Path.Combine(root, "NFSRaider", "Keys"));

                Assert.Equal(Path.Combine(root, "NFSRaider"), Builder.FindKeysRoot(executableDirectory));
            });
        }

        [Fact]
        public void ShouldFallBackToTheExecutableFolderWhenNoKeysAreFound()
        {
            InTempDirectory(root =>
            {
                var executableDirectory = Path.Combine(root, "a", "b");
                Directory.CreateDirectory(executableDirectory);

                Assert.Equal(executableDirectory, Builder.FindKeysRoot(executableDirectory));
            });
        }

        [Fact]
        public void ShouldLoadEveryMainKeysBuilder()
        {
            var mainKeysBuilders = typeof(Builder).Assembly.GetTypes()
                .Where(type => type.IsSubclassOf(typeof(Builder)) && !type.IsAbstract && type.Namespace.StartsWith(typeof(BuildMainKeys).Namespace))
                .Except(new[] { typeof(BuildMainKeys), typeof(BuildTracks) });

            Assert.Empty(mainKeysBuilders.Except(BuildMainKeys.Builders.Select(builder => builder.GetType())));
        }

        [Fact]
        public void ShouldLoadTheRepositoryKeysWithoutACopyInTheOutputFolder()
        {
            Assert.False(Directory.Exists(Path.Combine(AppContext.BaseDirectory, "Keys")));
            Assert.NotEmpty(new BuildVlt().GetKeys());
        }
    }
}
