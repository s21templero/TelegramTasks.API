namespace TelegramTasks.API.Presentation.Utils
{
    public static class ValidateGuid
    {
        public static bool BeValidGuidV7(string? id)
            => id is not null && 
            Guid.TryParse(id, out var guid) && 
            BeValidGuidV7(guid);
        public static bool BeValidGuidV7(Guid id)
            => !id.Equals(Guid.Empty) && id.Version.Equals(7);
        public static bool BeValidGuidV7OrNull(string? id)
            => id is null || BeValidGuidV7(id);
    }
}
