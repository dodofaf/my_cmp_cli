using NUnit.Framework;
using System;
using System.IO;
using my_cmp;

namespace my_cmp.tests
{
    [TestFixture]
    public class CmpTests
    {
        private string tempFile1;
        private string tempFile2;

        [SetUp]
        public void Setup()
        {
            tempFile1 = Path.GetTempFileName();
            tempFile2 = Path.GetTempFileName();
        }

        [TearDown]
        public void Teardown()
        {
            if (File.Exists(tempFile1)) File.Delete(tempFile1);
            if (File.Exists(tempFile2)) File.Delete(tempFile2);
        }

        [Test]
        public void IdenticalFiles_ReturnsExitCode0()
        {
            File.WriteAllText(tempFile1, "Hello\nWorld");
            File.WriteAllText(tempFile2, "Hello\nWorld");

            var output = new StringWriter();
            var error = new StringWriter();

            int exitCode = App.Run(new[] { tempFile1, tempFile2 }, Console.In, output, error);

            Assert.That(exitCode, Is.EqualTo(0));
            Assert.That(output.ToString(), Is.Empty);
            Assert.That(error.ToString(), Is.Empty);
        }

        [Test]
        public void DifferentFiles_ReturnsExitCode1AndStdout()
        {
            File.WriteAllText(tempFile1, "Hello\nWorld");
            File.WriteAllText(tempFile2, "Hello\nC#");

            var output = new StringWriter();
            var error = new StringWriter();

            int exitCode = App.Run(new[] { tempFile1, tempFile2 }, Console.In, output, error);

            Assert.That(exitCode, Is.EqualTo(1));
            Assert.That(output.ToString(), Does.Contain("differ"));
            Assert.That(error.ToString(), Is.Empty);
        }

        [Test]
        public void MissingArguments_ReturnsExitCode2AndStderr()
        {
            var output = new StringWriter();
            var error = new StringWriter();

            // Passing only one argument instead of two
            int exitCode = App.Run(new[] { tempFile1 }, Console.In, output, error);

            Assert.That(exitCode, Is.EqualTo(2));
            Assert.That(output.ToString(), Is.Empty);
            Assert.That(error.ToString(), Does.Contain("Usage").IgnoreCase);
        }

        [Test]
        public void NonExistentFile_ReturnsExitCode2AndStderr()
        {
            var output = new StringWriter();
            var error = new StringWriter();

            int exitCode = App.Run(new[] { tempFile1, "missing_file.txt" }, Console.In, output, error);

            Assert.That(exitCode, Is.EqualTo(2));
            Assert.That(output.ToString(), Is.Empty);
            Assert.That(error.ToString(), Does.Contain("No such file or directory"));
        }
    }
}
