using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Novel_Generator.Model
{
    public class Chapter
    {
        public int Id { get; set; }             // 主键，数据库自动生成
        public int ChapterIndex { get; set; }   // 章节序号
        public string Title { get; set; }       // 章节标题
        public string Content { get; set; }     // 章节内容
        public string Summary { get; set; }     // 章节概要
    }
}
