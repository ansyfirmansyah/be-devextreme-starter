namespace be_devextreme_starter.DTOs
{
    public class NavigationDTO
    {
        public required string Text { get; set; }
        public string? Path { get; set; }
        public required string Icon { get; set; }
        public bool? Expanded { get; set; } = null;
        public List<NavigationItems>? Items { get; set; } = null;
    }

    public class NavigationItems
    {
        public required string Text { get; set; }
        public required string Icon { get; set; }
        public string? Path { get; set; }
        public List<NavigationSubItems>? Items { get; set; } = null;
    }

    public class NavigationSubItems
    {
        public required string Text { get; set; }
        public required string Icon { get; set; }
        public string? Path { get; set; }
    }
}
