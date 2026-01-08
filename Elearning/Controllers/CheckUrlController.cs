using Elearning.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Elearning.Controllers
{
    [RoutePrefix("api/checkurl")]
    public class CheckUrlController : ApiController
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(120)
        };


        //private readonly string GOOGLE_API_KEY = "AIzaSyB2rAkmN_UzBTqO799u-ZUCzVv-f5TEVnU";

        //[HttpPost]
        //[Route("check")]
        //public async Task<IHttpActionResult> CheckUrl([FromBody] string url)
        //{
        //    if (string.IsNullOrEmpty(url))
        //        return BadRequest("Thiếu URL");

        //    string endpoint = $"https://safebrowsing.googleapis.com/v4/threatMatches:find?key={GOOGLE_API_KEY}";

        //    string payload = @"{
        //  ""client"": { ""clientId"": ""yourapp"", ""clientVersion"": ""1.0"" },
        //  ""threatInfo"": {
        //    ""threatTypes"": [""MALWARE"", ""SOCIAL_ENGINEERING"", ""UNWANTED_SOFTWARE""],
        //    ""platformTypes"": [""ANY_PLATFORM""],
        //    ""threatEntryTypes"": [""URL""],
        //    ""threatEntries"": [{ ""url"": """ + url + @""" }]
        //  }
        //}";

        //    var response = await _httpClient.PostAsync(endpoint, new StringContent(payload, Encoding.UTF8, "application/json"));
        //    string result = await response.Content.ReadAsStringAsync();

            
        //    var json = JObject.Parse(string.IsNullOrEmpty(result) ? "{}" : result);

        //    return Ok(json);
        //}



  
        //private static readonly string ApiKey =
        //    System.Configuration.ConfigurationManager.AppSettings["VirusTotalApiKey"];

        //[HttpPost]
        //[Route("checkv")]
        //public async Task<IHttpActionResult> CheckUrlgg([FromBody] string url)
        //{
        //    if (string.IsNullOrEmpty(url))
        //        return BadRequest("Thiếu URL");

        //    try
        //    {
        //        // 1. Gửi URL lên VirusTotal để scan
        //        var request = new HttpRequestMessage(HttpMethod.Post, "https://www.virustotal.com/api/v3/urls");
        //        var content = new MultipartFormDataContent
        //        {
        //            { new StringContent(url), "url" }
        //        };
        //        request.Content = content;
        //        request.Headers.Add("x-apikey", ApiKey);

        //        var response = await _httpClient.SendAsync(request);
        //        var scanJson = await response.Content.ReadAsStringAsync();

        //        if (!response.IsSuccessStatusCode)
        //            return Ok(new { StatusCode = response.StatusCode, Data = scanJson });

        //        // 2. Lấy ID phân tích
        //        dynamic scanResult = JObject.Parse(scanJson);
        //        string analysisId = scanResult.data.id;

        //        // 3. Polling kết quả (chờ tối đa ~30s)
        //        JObject resultObj = null;
        //        string status = "queued";
        //        for (int i = 0; i < 10; i++) // thử lại tối đa 10 lần
        //        {
        //            var resultRequest = new HttpRequestMessage(HttpMethod.Get, $"https://www.virustotal.com/api/v3/analyses/{analysisId}");
        //            resultRequest.Headers.Add("x-apikey", ApiKey);

        //            var resultResponse = await _httpClient.SendAsync(resultRequest);
        //            var resultJson = await resultResponse.Content.ReadAsStringAsync();
        //            resultObj = JObject.Parse(resultJson);

        //            status = resultObj["data"]?["attributes"]?["status"]?.ToString();
        //            if (status == "completed")
        //                break;

        //            await Task.Delay(3000); // đợi 3s rồi thử lại
        //        }

        //        // 4. Format lại kết quả
        //        var attributes = resultObj["data"]?["attributes"];
        //        var stats = attributes?["stats"];
        //        var results = attributes?["results"] as JObject;

        //        var engines = new JArray();
        //        if (results != null)
        //        {
        //            foreach (var item in results)
        //            {
        //                engines.Add(new JObject
        //                {
        //                    ["Engine"] = item.Key,
        //                    ["Category"] = item.Value["category"],
        //                    ["Result"] = item.Value["result"],
        //                    ["Method"] = item.Value["method"],
        //                    ["EngineUpdate"] = item.Value["engine_update"]
        //                });
        //            }
        //        }

        //        var formatted = new
        //        {
        //            Url = url,
        //            ScanId = analysisId,
        //            Status = status,
        //            ScanDate = attributes?["date"]?.ToString(),
        //            Stats = new
        //            {
        //                Harmless = stats?["harmless"],
        //                Malicious = stats?["malicious"],
        //                Suspicious = stats?["suspicious"],
        //                Undetected = stats?["undetected"],
        //                Timeout = stats?["timeout"]
        //            },
        //            Engines = engines
        //        };

        //        return Ok(formatted);
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}


        // gg ai
        //private static readonly string GGApiKey = ConfigurationManager.AppSettings["GoogleAIKey"];
        //[HttpPost]
        //[Route("api/gemini/ask")]
        //public async Task<IHttpActionResult> AskGemini([FromBody] string prompt)
        //{
        //    if (string.IsNullOrEmpty(prompt))
        //        return BadRequest("Thiếu prompt");

        //    if (string.IsNullOrEmpty(GGApiKey))
        //        return InternalServerError(new Exception("Chưa cấu hình GoogleAIKey trong Web.config"));

        //    try
        //    {
        //        //var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-pro:generateContent?key={GGApiKey}";
        //        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-lite:generateContent?key={GGApiKey}";


        //        //var payload = @"{
        //        //  ""contents"": [
        //        //    {
        //        //      ""role"": ""user"",
        //        //      ""parts"": [
        //        //        { ""text"": ""Bạn là chuyên gia về an toàn thông tin. Nhiệm vụ của bạn là phân tích và đánh giá mức độ an toàn của 1 URL mà tôi gửi. Bạn cần làm 3 bước: 
        //        //1. Phân tích các dấu hiệu từ URL (domain, giao thức, độ dài, chuỗi ký tự lạ, có giống phishing không...). 
        //        //2. Giải thích chi tiết vì sao URL an toàn hoặc không an toàn. 
        //        //3. Cuối cùng kết luận rõ ràng: 'SAFE' (an toàn) hoặc 'DANGEROUS' (nguy hiểm). 

        //        //Luôn trả về kết quả ở dạng JSON với cấu trúc:
        //        //{
        //        //  \""url\"": \""<URL kiểm tra>\"",
        //        //  \""analysis\"": \""<giải thích chi tiết>\"",
        //        //  \""conclusion\"": \""SAFE hoặc DANGEROUS\""
        //        //}"" }
        //        //      ]
        //        //    },
        //        //    {
        //        //      ""role"": ""user"",
        //        //      ""parts"": [
        //        //        { ""text"": """ + prompt + @""" }
        //        //      ]
        //        //    }
        //        //  ]
        //        //}";



        //        var payload = @"{
        //              ""contents"": [
        //                {
        //                  ""role"": ""user"",
        //                  ""parts"": [
        //                    { ""text"": ""Bạn là chuyên gia về an toàn thông tin. Nhiệm vụ của bạn là phân tích và đánh giá mức độ an toàn của 1 URL mà tôi gửi. 
        //            Bạn cần làm 3 bước: 
        //            1. Phân tích các dấu hiệu từ URL (domain, giao thức, độ dài, chuỗi ký tự lạ, có giống phishing không...). 
        //            2. Giải thích chi tiết vì sao URL an toàn hoặc không an toàn. 
        //            3. Kết luận rõ ràng: 'SAFE' (an toàn) hoặc 'DANGEROUS' (nguy hiểm). 

        //            ⚠️ Yêu cầu: Chỉ trả về đúng JSON với cấu trúc sau, không thêm bất kỳ chữ nào khác ngoài JSON:

        //            {
        //              \""url\"": \""<URL kiểm tra>\"",
        //              \""analysis\"": \""<giải thích chi tiết>\"",
        //              \""conclusion\"": \""SAFE hoặc DANGEROUS\""
        //            }"" }
        //                  ]
        //                },
        //                {
        //                  ""role"": ""user"",
        //                  ""parts"": [
        //                    { ""text"": """ + prompt + @""" }
        //                  ]
        //                }
        //              ],
        //              ""generationConfig"": {
        //                ""responseMimeType"": ""application/json""
        //              }
        //            }";







        //        HttpResponseMessage response = null;
        //        int retries = 5;
        //        int delay = 2000; // 2 giây

        //        for (int i = 0; i < retries; i++)
        //        {
        //            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
        //            {
        //                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        //                response = await _httpClient.SendAsync(request);
        //            }

        //            if (response.IsSuccessStatusCode)
        //                break;

        //            // Nếu model quá tải (503), thử lại sau delay
        //            if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable && i < retries - 1)
        //                await Task.Delay(delay);
        //        }

        //        var json = await response.Content.ReadAsStringAsync();

        //        return Ok(new
        //        {
        //            StatusCode = response.StatusCode,
        //            Data = json
        //        });
        //    }
        //    catch (TaskCanceledException)
        //    {
        //        return InternalServerError(new Exception("Request vượt quá thời gian 120 giây"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}




        private static readonly string GGApiKey = ConfigurationManager.AppSettings["GoogleAIKey"];
        [Authorize(Roles = "admin, giáo viên, học viên")]
        [HttpPost]
        [Route("api/gemini/ask")]
        public async Task<IHttpActionResult> AskGemini([FromBody] string prompt)
        {
            if (string.IsNullOrEmpty(prompt))
                return BadRequest("Thiếu prompt");

            if (string.IsNullOrEmpty(GGApiKey))
                return InternalServerError(new Exception("Chưa cấu hình GoogleAIKey trong Web.config"));

            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-lite:generateContent?key={GGApiKey}";

                var payload = @"{
                               ""contents"": [
                                 {
                                   ""role"": ""user"",
                                   ""parts"": [
                                     { ""text"": ""Bạn là chuyên gia an toàn thông tin. 
                    Hãy phân tích URL tôi gửi theo 3 bước:
                    1. Phân tích dấu hiệu từ URL (domain, giao thức, độ dài, ký tự lạ, phishing...). 
                    2. Giải thích chi tiết vì sao URL an toàn hoặc không an toàn. 
                    3. Kết luận rõ ràng: 'SAFE' hoặc 'DANGEROUS'. 

                    ⚠️ Chỉ trả về JSON đúng cấu trúc, không thêm chữ nào khác ngoài JSON:
                    {
                      \""url\"": \""<URL kiểm tra>\"",
                      \""analysis\"": \""<giải thích chi tiết>\"",
                      \""conclusion\"": \""SAFE hoặc DANGEROUS\""
                    }"" }
                                   ]
                                 },
                                 {
                                   ""role"": ""user"",
                                   ""parts"": [
                                     { ""text"": """ + prompt + @""" }
                                   ]
                                 }
                               ],
                               ""generationConfig"": {
                                 ""responseMimeType"": ""application/json""
                               }
                            }";

                HttpResponseMessage response = null;
                int retries = 5;
                int delay = 2000; // 2 giây

                for (int i = 0; i < retries; i++)
                {
                    using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                    {
                        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
                        response = await _httpClient.SendAsync(request);
                    }

                    if (response.IsSuccessStatusCode)
                        break;

                    if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable && i < retries - 1)
                        await Task.Delay(delay);
                }

                var json = await response.Content.ReadAsStringAsync();

               
                var outer = JsonConvert.DeserializeObject<JObject>(json);
                var innerJson = outer["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

               
                var result = JsonConvert.DeserializeObject<UrlAnalysisResult>(innerJson);

                return Ok(new
                {
                    StatusCode = response.StatusCode,
                    Data = result
                });
            }
            catch (TaskCanceledException)
            {
                return InternalServerError(new Exception("Request vượt quá thời gian 120 giây"));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // Class model để parse
        public class UrlAnalysisResult
        {
            public string url { get; set; }
            public string analysis { get; set; }
            public string conclusion { get; set; }
        }




    }
}
