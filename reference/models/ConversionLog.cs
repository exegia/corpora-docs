public record ConversionLog
{
    [JsonPropertyName("step")]
    public required ConversionStepId @step { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("tone")]
    public required LogTone @tone { get; init; }
}
