/// State of a conversion pipeline step.
public struct ConversionStep: Codable, Equatable, Sendable {
    /// Step identifier.
    public var id: ConversionStepId
    /// Display title.
    public var title: String
    /// Current state.
    public var state: ConversionStepState
    /// Step logs.
    public var logs: [ConversionLog]

    public init(id: ConversionStepId, title: String, state: ConversionStepState, logs: [ConversionLog]) {
        self.id = id
        self.title = title
        self.state = state
        self.logs = logs
    }
}
