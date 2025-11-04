       var urls = new List<string>
        {
           "https://www.google.com/images/branding/googlelogo/2x/googlelogo_color_272x92dp.png",
            "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
            "https://jsonplaceholder.typicode.com/posts/1"            // Text file
        };

using var httpClient = new HttpClient();

var tasks = new List<Task>();

Console.WriteLine("🚀 Starting concurrent downloads...\n");

// ✅ Step 2: Start a download task for each URL
    foreach (var url in urls)
    {
        tasks.Add(DownloadFileAsync(httpClient, url));
    }

// ✅ Step 3: Wait for all downloads to complete
   await Task.WhenAll(tasks);

   Console.WriteLine("\n✅ All files downloaded successfully!");
        

        // ✅ Step 4: Download file asynchronously
static async Task DownloadFileAsync(HttpClient client, string url)
{
    try
    {
        Console.WriteLine($"⬇️  Starting download: {url}");

        // Download data as byte array
        var data = await client.GetByteArrayAsync(url);

        // Extract filename from URL or generate one
        var fileName = Path.GetFileName(new Uri(url).LocalPath);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = Guid.NewGuid().ToString();
        }

        // Save file to disk
        await File.WriteAllBytesAsync(fileName, data);

        Console.WriteLine($"✅ Downloaded and saved as: {fileName}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error downloading {url}: {ex.Message}");
    }
}