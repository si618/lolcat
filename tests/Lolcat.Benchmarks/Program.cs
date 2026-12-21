try
{
    await BenchmarkRunner.RunAsync<MarkupBenchmarks>().ConfigureAwait(false);

    Report.Cleanup();

    return 0;
}
catch (Exception ex)
{
    AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);

    return -99;
}
