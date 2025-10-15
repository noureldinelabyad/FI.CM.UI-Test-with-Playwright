namespace PlaywrightUiTest;

using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;


public class TestSetups
{
    public static string Url { get; private set; }

    public static string VideoPath { get; private set; }

    public static string VideoName { get; private set; }

    public static int SlowMo { get; set; } = 0;

    public IPage Page { get; private set; }

    public IBrowserContext Context { get; private set; }

    private Lazy<Task<IBrowserContext>> LazyBrowserContext { get; }
        = new(() => GetBrowserContextAsync(SlowMo, VideoName));

    private Lazy<Task<IPage>> LazyMainPage { get; }
        = new(GetNewPageAsync);

    protected Task<IBrowserContext> GetContextAsync() => LazyBrowserContext.Value;

    protected Task<IPage> GetMainPageAsync() => LazyMainPage.Value;

    public static async Task<IBrowserContext> GetBrowserContextAsync(int slowMo, string videoName)
    {
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Args = new[] { "--ignore-certificate-errors" },
            Headless = false,
            SlowMo = slowMo

        });

        // Set the path to save videos to the build artifact staging directory
        var videoDir = Path.GetFullPath(VideoPath);

        Directory.CreateDirectory(videoDir);    // Ensure the directory exists

        var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true,
            RecordVideoDir = videoDir,
            RecordVideoSize = new RecordVideoSize() { Width = 1920, Height = 1032 }
        });

        return context;
    }

    public static async Task<IPage> GetNewPageAsync()
    {
        var setup = new TestSetups();
        var context = await setup.GetContextAsync();
        return await context.NewPageAsync();
    }

    [SetUp]
    protected async Task Setup()
    {
        Url = TestContext.Parameters.Get("url", "http://localhost:4200/");

        VideoPath = TestContext.Parameters.Get("videoPath", "videos/");

        // Set VideoName based on the current test name, to ensure each test has a unique video name
        VideoName = $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:dd.MM_HHmm}";

        // Create a new browser context and page for each test
        Context = await GetBrowserContextAsync(SlowMo, VideoName);

        Page = await Context.NewPageAsync();

        await Page.SetViewportSizeAsync(width: 1920, height: 1032);
    }

    [TearDown]
    public async Task Teardown()
    {
        if (Page != null)
        {
            await Page.CloseAsync();
        }

        if (Context != null)
        {
            await Context.CloseAsync();
        }

        try
        {
            // Find the recorded video file
            var videoFile = await Page.Video.PathAsync();

            var newVideoPath = Path.Combine(Path.GetFullPath(VideoPath)!, $"{VideoName}.webm");

            File.Move(videoFile, newVideoPath);

            Console.WriteLine($"Video renamed to: {newVideoPath}");


            ////
            //Dubg url in LAB
            //////
            // debug in LAB
            Page.Request += (_, e) => Console.WriteLine($"Request: {e.Url}");
            Page.Response += (_, e) => Console.WriteLine($"Response: {e.Url} - {e.Status}");
            Page.Console += (_, e) => Console.WriteLine($"Console log: {e.Text}");

            Page.RequestFailed += (_, e) => Console.WriteLine($"Request failed: {e.Url}");     // for debug in LAB
            ////////

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Video renaming failed with error: {ex.Message}");

        }
    }
}
