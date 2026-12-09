using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Common;
using HtmlAgilityPack;

namespace Parser
{
    public class Program
    {
        static string latestJson = "[]";
        static void Main()
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите период обновления");
            int second = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите дату новости(dd.MM.yyyy)");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            HttpClient client = new HttpClient();

            Task.Run(() =>
            {
                TcpListener server = new TcpListener(5000);
                server.Start();

                while (true)
                {
                    using TcpClient client = server.AcceptTcpClient();
                    using NetworkStream stream = client.GetStream();

                    Byte[] data = Encoding.UTF8.GetBytes(latestJson);
                    stream.Write(data, 0, data.Length);
                }
            });
            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://ptpit.ru/?cat=16").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status" + response.StatusCode);
                Trace.WriteLine("html" + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'post')]");
                List<NewItem> newList = new List<NewItem>();
                foreach (var card in cards)
                {
                    var TitleNode = card.SelectSingleNode(".//h2[contains(@class, 'post-title')]/a");
                    var DescNode = card.SelectSingleNode(".//div[contains(@class, 'entry')]");
                    var DateNode = card.SelectSingleNode(".//span[contains(@class, 'meta-date')]/a");

                    if (TitleNode == null || DescNode == null || DateNode == null)
                        continue;

                    string title = WebUtility.HtmlDecode(TitleNode.InnerText.Trim());
                    string desc = WebUtility.HtmlDecode(DescNode.InnerText.Trim());
                    DateTime date = DateTime.Parse(DateNode.InnerText.Trim(), ru);
                    string link = TitleNode.GetAttributeValue("href", "");

                    if (Date.Day != date.Day || Date.Month != date.Month || Date.Year != date.Year)
                        continue;

                    Console.WriteLine($"{title} | {desc} | {date:dd.MM.yyyy} | {link}");
                    newList.Add(new NewItem(title, desc, date, link));
                }
                latestJson = JsonSerializer.Serialize(latestJson);
                Thread.Sleep(second *  1000);
            }
        }
    }
}