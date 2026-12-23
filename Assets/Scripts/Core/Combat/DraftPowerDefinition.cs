namespace ChronoCoalition.Core.Combat
{
    public readonly struct DraftPowerDefinition
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string RaceId;
        public readonly GemShape GemShape;
        public readonly string AccentHex;
        public readonly string StatTag;
        public readonly string Description;
        public readonly int MaxStacks;

        public DraftPowerDefinition(
            string id,
            string title,
            string raceId,
            GemShape gemShape,
            string accentHex,
            string statTag,
            string description,
            int maxStacks = 3)
        {
            Id = id;
            Title = title;
            RaceId = raceId;
            GemShape = gemShape;
            AccentHex = accentHex;
            StatTag = statTag;
            Description = description;
            MaxStacks = maxStacks < 1 ? 1 : maxStacks;
        }
    }
}
