using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;
namespace CxPerium.BotTemplate.Dialogs
{
    public class MainDialog : WelcomeDialog
    {
    
        public override void RunDialog()
        {
            this.Messages.SendMessage("Hello World");


            var mediaFile = WhatsAppService.GetMedia(this.Activity.Image.Id, this.Activity.Image.MimeType);
            var res = DownloadMediaFile(mediaFile.Url);



           
        }

        public byte[] DownloadMediaFile(string mediaUrl)
        {
            //apikey ayar/whatsap / sağ üstte
            string apiKey = "EAAO4QF6HZBvYBOZBv5FPTgrMJXzbV8DWNOaNXtroF1B8aHx9KontkHZClaVRIlZCWnalsleMlbK9cj0eDRNcRcMcM8w6nZAAk4kcSmeQdox3DAjxT7QAFlPN25Pho3FXSN2xZBtTQYfPgpLwKvHZAqbUDBDeMCMKUJb5bb4lQcJVMAhGFZB8aLGFb6oW2BZBe41YQmX6pVpXZCYMTmg1ZCgAoz9aZBBKHhWq9WeykpKQLF5zZATiRkRI4DyFoZBaLYCBZA4";
    
            string downloadUrl = mediaUrl;

    
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                client.DefaultRequestHeaders.Add("User-Agent", "CXP/1.0");

                HttpResponseMessage response =  client.GetAsync(downloadUrl).Result;
                response.EnsureSuccessStatusCode();
    
                byte[] fileBytes =  response.Content.ReadAsByteArrayAsync().Result;
                return fileBytes;
    
                // await File.WriteAllBytesAsync(savePath, fileBytes);
    
                // Console.WriteLine($"File downloaded and saved to {savePath}");
            }
        }
    }

}
