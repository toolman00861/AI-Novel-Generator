using Ai_Novel_Generator.Model;
using Ai_Novel_Generator.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Novel_Generator.Service
{
    public class ChapterService
    {
        private readonly ChapterRepository _chapterRepository;

        public ChapterService(ChapterRepository chapterRepository)
        {
            _chapterRepository = chapterRepository;
        }

        // 创建章节
        public void CreateChapter(int chapterIndex, string title, string content, string summary)
        {
            var chapter = new Chapter
            {
                ChapterIndex = chapterIndex,
                Title = title,
                Content = content,
                Summary = summary
            };
            _chapterRepository.AddChapter(chapter);
        }

        // 获取所有章节
        public List<Chapter> GetAllChapters()
        {
            return _chapterRepository.GetAllChapters();
        }

        // 获取章节详情
        public Chapter GetChapterById(int id)
        {
            return _chapterRepository.GetChapterById(id);
        }

        // 更新章节
        public void UpdateChapter(Chapter chapter)
        {
            _chapterRepository.UpdateChapter(chapter);
        }

        // 删除章节
        public void DeleteChapter(int id)
        {
            _chapterRepository.DeleteChapter(id);
        }
    }
}
