namespace NewsFlow.Interfaces
{
    public interface ITextToSpeechService
    {
        Task<byte[]> GenerateSpeechAsync(string text);
    }
}
