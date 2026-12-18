namespace OnlineDemo_PL.ViewModels
{
    /// <summary>Describes one labelled input rendered by the _AuthField partial.</summary>
    public class AuthFieldViewModel
    {
        public string Name { get; set; } = null!;
        public string Label { get; set; } = null!;
        public string Type { get; set; } = "text";
        public string? Value { get; set; }
        public string? Placeholder { get; set; }
        public string? Autocomplete { get; set; }
        public string? Rule { get; set; }
        public string? Error { get; set; }
        public IEnumerable<string>? Options { get; set; }
        public bool Required { get; set; } = true;
        public bool FullWidth { get; set; }
    }
}
