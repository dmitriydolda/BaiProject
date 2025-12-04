using System.Text;
using System.Text.Json;
using BaiProject.resources;

namespace BaiProject
{
    internal static class Program
    {
        public static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // var conversation = new Conversation();
            // await conversation.StartConversation();

            Embedder embedder = new Embedder();
            var embed = await embedder.Embed("Who is your creator?");


            var memoryRepository = new MemoryRepository();
            var memoryEntries = await memoryRepository.SearchAsync(embed.ToArray(), 30);

            foreach (var memoryEntry in memoryEntries)
            {
                Console.WriteLine(memoryEntry.Content);
            }
        }

        //     public static async Task Main(string[] args)
        //     {
        //         Console.OutputEncoding = Encoding.UTF8;
        //
        //         const string imagePath = "./../../../resources/img/image.png";
        //         var base64Image = ResizeImageToBase64(imagePath, 0.85, ImageFormat.Png);
        //
        //         var languageModelImageAnalyzer = new LanguageModelImageAnalyzer();
        //         Countdown(20);
        //         var response = await languageModelImageAnalyzer.Response(base64Image);
        //         
        //         Console.WriteLine(response);
        //         
        //     }
        //
        //
        //     private static async Task Countdown(int time)
        //     {
        //         for (var i = time; i >= 0; i--)
        //         {
        //             Console.Write($"\r⏳ Waiting... {i}s remaining ");
        //             await Task.Delay(1000);
        //         }
        //
        //         Console.WriteLine(" ⏲️ Timer finished.");
        //     }
        //
        //     private static BinaryData ResizeImageToBase64(string filePath, double scaleFactor, ImageFormat format)
        //     {
        //         using var originalImage = Image.FromFile(filePath);
        //         var newWidth = (int)(originalImage.Width * scaleFactor);
        //         var newHeight = (int)(originalImage.Height * scaleFactor);
        //
        //         var resizedImage = new Bitmap(newWidth, newHeight);
        //         using (var graphics = Graphics.FromImage(resizedImage))
        //         {
        //             graphics.CompositingQuality = CompositingQuality.HighQuality;
        //             graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        //             graphics.SmoothingMode = SmoothingMode.HighQuality;
        //
        //             graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
        //         }
        //
        //         using (var ms = new MemoryStream())
        //         {
        //             resizedImage.Save(ms, format);
        //             return new BinaryData(ms.ToArray());
        //         }

        //     }

        // }
    }
}