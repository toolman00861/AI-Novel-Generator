using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Novel_Generator.Service
{
    public class NovelService
    {
        private readonly ChapterService _chapterService;
        private readonly SummaryService _summaryService;
        private readonly AIService _aiService;

        public NovelService(ChapterService chapterService, SummaryService summaryService, AIService aiService)
        {
            _chapterService = chapterService;
            _summaryService = summaryService;
            _aiService = aiService;
        }

        /// <summary>
        /// AI生成新章节，并自动更新概要
        /// </summary>
        /// <param name="chapterIndex"></param>
        /// <param name="title"></param>
        /// <param name="content"></param>
        /// <param name="chapterSummary"></param>
        /// <param name="genSummary">是否生成摘要</param>
        public void GenerateAndSaveChapter(int chapterIndex, string title, string content, bool genSummary = false)
        {
            // 创建新章节
            _chapterService.CreateChapter(chapterIndex, title, content, "");

            // 假设每次生成章节后都更新小说概要
            string novelSummary = "更新后的小说概要，内容需根据新章节调整。";
            _summaryService.SaveNovelSummary(novelSummary);
        }

        /// <summary>
        /// 添加新的章节，不更新概要，不使用AI自动生成
        /// </summary>
        /// <param name="chapterIndex"></param>
        /// <param name="title"></param>
        /// <param name="content"></param>
        /// <param name="chapterSummary"></param>
        public void AddChapter(int chapterIndex, string title, string content, string chapterSummary)
        {
            _chapterService.CreateChapter(chapterIndex, title, content, chapterSummary);
        }

        // 更新章节，并更新人物概要
        public void UpdateChapterAndCharacterSummary(int chapterId, string newTitle, string newContent, string newCharacterSummary)
        {
            // 获取旧章节信息
            var chapter = _chapterService.GetChapterById(chapterId);

            // 更新章节
            chapter.Title = newTitle;
            chapter.Content = newContent;
            _chapterService.UpdateChapter(chapter);

            // 更新人物概要
            _summaryService.SaveCharacterSummary(newCharacterSummary);
        }
    }
}
