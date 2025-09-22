using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Novel_Generator.Model
{
    internal class CharacterSummary
    {
        public int Id { get; set; }  // 固定为 1
        public string Content { get; set; }  // 小说概要文本
    }
}
