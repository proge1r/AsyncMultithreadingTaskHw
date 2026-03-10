using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Multithreading.Async.Operations.Models;

namespace Multithreading.Async.Operations.Services
{
    public class FileSearcher
    {
        public async Task<int> CountInFileAsync(string filePath, string word, CancellationToken token)
        {
            if (!File.Exists(filePath)) return 0;

            string content = await File.ReadAllTextAsync(filePath, token);
            return Regex.Matches(content, $@"\b{Regex.Escape(word)}\b", RegexOptions.IgnoreCase).Count;
        }

        public async Task<List<FileSearchReport>> SearchInDirectoryAsync(string dirPath, string word, CancellationToken token)
        {
            var reports = new List<FileSearchReport>();
            var files = Directory.GetFiles(dirPath, "*.*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                token.ThrowIfCancellationRequested();
                int count = await CountInFileAsync(file, word, token);
                if (count > 0)
                {
                    reports.Add(new FileSearchReport
                    {
                        FileName = Path.GetFileName(file),
                        FilePath = file,
                        Occurrences = count
                    });
                }
            }
            return reports;
        }
    }
}
