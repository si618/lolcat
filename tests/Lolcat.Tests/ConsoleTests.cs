namespace Lolcat.Tests;

public sealed class ConsoleTests
{
    [Theory]
    [InlineData(EscapeSequence.Ansi)]
    [InlineData(EscapeSequence.Spectre)]
    public void GetCursorVisibility_CannotReadIt_ReturnsTrue(EscapeSequence escapeSequence)
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows can read the cursor's visibility");
        IConsole console = new Rainbow(new RainbowStyle(escapeSequence)).Console;

        bool visible = console.GetCursorVisibility();

        visible.ShouldBeTrue();
    }
}
