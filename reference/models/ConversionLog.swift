/// Log entry emitted by a conversion step.
public struct ConversionLog: Codable, Equatable, Sendable {
    /// Pipeline step.
    public var step: ConversionStepId
    /// Log message.
    public var text: String
    /// Severity level.
    public var tone: LogTone

    public init(step: ConversionStepId, text: String, tone: LogTone) {
        self.step = step
        self.text = text
        self.tone = tone
    }
}
