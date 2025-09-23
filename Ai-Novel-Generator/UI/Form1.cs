using Ai_Novel_Generator.Repository;
using Ai_Novel_Generator.Service;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ai_Novel_Generator
{
    public partial class MainForm : Form
    {
        public string ApiKey { get; private set; }
        public string SqliteDbPath { get; private set; } = "novel.db";
        public MainForm()
        {
            InitializeComponent();
        }


        // 异步测试方法
        public async Task TestAsync()
        {
            try
            {
                Console.WriteLine("初始化模块");

                var chapterService = new ChapterService(new ChapterRepository(SqliteDbPath));
                var summaryService = new SummaryService(new SummaryRepository(SqliteDbPath));
                var aiService = new AIService();

                var novelService = new NovelService(chapterService, summaryService, aiService);

                // 生成并保存章节
                // await novelService.GenerateAndSaveChapter(1, "第一章", "这是第一章的内容", genSummary: true);

                Console.WriteLine("发送AI消息");
                await aiService.SendAIMessage("写一段关于人工智能的介绍");  // 使用await异步调用

            }
            catch (Exception ex)
            {
                // 捕获并显示异常信息
                Console.WriteLine($"发生错误: {ex.Message}");
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await TestAsync();
        }
    }
}
