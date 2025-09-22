using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;


// Todo: 继续完善AIservice
namespace Ai_Novel_Generator.Service
{
    public class AIService
    {
        private readonly string _apiKey = "YOUR_OPENAI_API_KEY";
        private readonly HttpClient _httpClient;

        public AIService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        // 生成章节内容
        public async Task<string> GenerateChapterContentAsync(string prompt)
        {
            var requestBody = new
            {
                model = "gpt-4",  // 或者其他模型，如 gpt-3.5-turbo
                prompt = prompt,
                max_tokens = 500
            };

            var response = await PostRequest("https://api.openai.com/v1/completions", requestBody);
            return response;
        }

        // 生成摘要
        public async Task<string> GenerateSummaryAsync(string content)
        {
            var prompt = $"请为以下内容生成摘要：{content}";
            return await GenerateChapterContentAsync(prompt);
        }

        // 生成小说概要:根据之前的摘要，加上当前文章，生成摘要
        public async Task<string> GenerateNovelSummaryAsync(string content)
        {
            var prompt = $"请根据以下章节内容生成小说概要：{content}";
            return await GenerateChapterContentAsync(prompt);
        }

        // 发起 HTTP 请求到 OpenAI API
        private async Task<string> PostRequest(string url, object body)
        {
            try
            {
                // 序列化请求体
                var jsonBody = JsonConvert.SerializeObject(body);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                // 发送POST请求
                var response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode(); // 确保请求成功

                // 读取响应内容
                var responseJson = await response.Content.ReadAsStringAsync();

                Console.WriteLine("API响应: " + responseJson);

                // 动态解析JSON
                JObject jsonObject = JObject.Parse(responseJson);

                // 根据OpenAI API常见结构提取返回值（示例）
                // 假设需要获取choices数组中第一个元素的content
                string result = jsonObject["choices"]?[0]?["message"]?["content"]?.ToString();

                // 如果有嵌套结构，可逐层判断避免空引用
                if (string.IsNullOrEmpty(result))
                {
                    //  fallback：返回原始JSON或其他字段
                    result = jsonObject["error"]?["message"]?.ToString() ?? responseJson;
                }

                return result;
            }
            catch (Exception ex)
            {
                return $"请求错误: {ex.Message}";
            }
        }
    }
}
