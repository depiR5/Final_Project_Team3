namespace Demo_BLL
{
    /// <summary>Fixed option lists taken from the design's store forms.</summary>
    public static class StoreOptions
    {
        public static readonly IReadOnlyList<string> Categories =
            new[] { "Accessories", "Fashion", "Home and living", "Food and drink", "Beauty", "Crafts" };

        public static readonly IReadOnlyList<string> Cities =
            new[] { "Cairo", "Alexandria", "Port Said", "Suez", "Damietta", "Dakahlia", "Sharqia", "Qalyubia", "Kafr El Sheikh", "Gharbia",
                "Monufia", "Beheira", "Ismailia", "Giza", "Beni Suef", "Fayoum", "Minya", "Asyut", "Sohag", "Qena", "Luxor", "Aswan", "Red Sea", "New Valley", "Matrouh", "North Sinai", "South Sinai" };

        /// <summary>Accent colour names; the presentation layer maps them to colours.</summary>
        public static readonly IReadOnlyList<string> Accents = new[] { "Forest", "Clay", "Blue" };

        public const string DefaultAccent = "Forest";
    }

    public static class StoreReviewStatus
    {
        public const string Draft = "Draft";
        public const string PendingReview = "Pending review";
        public const string NeedsInfo = "Needs info";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
    }
}
