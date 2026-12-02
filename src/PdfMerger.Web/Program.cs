using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PdfMerger.Web;

// The app reads, merges and saves the files in the browser and talks to no server.
// The only service is the download, because it needs a small script (see wwwroot/js/pdf-merger.js).
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<FileDownloader>();

await builder.Build().RunAsync();
