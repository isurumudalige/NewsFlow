using Microsoft.CognitiveServices.Speech;
using NewsFlow.Interfaces;
using System.Text;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace NewsFlow.Services
{
    public class TextToSpeechService : ITextToSpeechService
    {
        private readonly IConfiguration _configuration;

        public TextToSpeechService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<byte[]> GenerateSpeechAsync(string text)
        {
            try
            {
                var speechKey = _configuration["AzureSpeech:Key"];
                var region = _configuration["AzureSpeech:Region"];

                //test 1 throw new Exception( $"KeyNull={string.IsNullOrEmpty(speechKey)}, Region={region}");

                if (string.IsNullOrWhiteSpace(speechKey))
                {
                    throw new Exception("Speech key missing");
                }

                if (string.IsNullOrWhiteSpace(region))
                {
                    throw new Exception("Speech region missing");
                }

                var config = SpeechConfig.FromSubscription(speechKey, region);

                config.SpeechSynthesisVoiceName = "en-US-JennyNeural";
                using var synthesizer = new SpeechSynthesizer(config, null);

                var result = await synthesizer.SpeakTextAsync(text);


                if (result.Reason == ResultReason.Canceled)
                {
                    var details = SpeechSynthesisCancellationDetails.FromResult(result);

                    throw new Exception(
                        $"Canceled: {details.Reason}, " +
                        $"ErrorCode: {details.ErrorCode}, " +
                        $"ErrorDetails: {details.ErrorDetails}");
                }




                if (result.Reason != ResultReason.SynthesizingAudioCompleted)
                {
                    throw new Exception(
                        $"TTS Failed: {result.Reason}");
                }

                

                if (result.AudioData == null || result.AudioData.Length == 0)
                {
                    throw new Exception("No audio data returned.");
                }



                return result.AudioData;

                

            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"TTS Error: {ex.Message}\n" +
                    $"Inner: {ex.InnerException?.Message}",
                    ex);

            }

        }
    }
}
