namespace Multithreading.Async.Operations.Models
{
    public class FileSearchReport
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int Occurrences { get; set; }
    }
}
