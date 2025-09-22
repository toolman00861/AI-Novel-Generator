using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ai_Novel_Generator.Repository;

namespace Ai_Novel_Generator.Service
{
public class SummaryService
{
    private readonly SummaryRepository _summaryRepository;

    public SummaryService(SummaryRepository summaryRepository)
    {
        _summaryRepository = summaryRepository;
    }

    // 保存小说概要
    public void SaveNovelSummary(string summary)
    {
        _summaryRepository.SaveNovelSummary(summary);
    }

    // 获取小说概要
    public string GetNovelSummary()
    {
        return _summaryRepository.GetNovelSummary();
    }

    // 保存人物概要
    public void SaveCharacterSummary(string summary)
    {
        _summaryRepository.SaveCharacterSummary(summary);
    }

    // 获取人物概要
    public string GetCharacterSummary()
    {
        return _summaryRepository.GetCharacterSummary();
    }
}
}
