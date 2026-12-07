/// State of a conversion pipeline step.
public enum ConversionStepState: String, Codable, Equatable, Sendable {
    case pending = "pending"
    case active = "active"
    case completed = "completed"
    case failed = "failed"
}
