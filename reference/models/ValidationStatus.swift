/// Post-conversion validation verdict.
public enum ValidationStatus: String, Codable, Equatable, Sendable {
    case running = "running"
    case valid = "valid"
    case invalid = "invalid"
    case skipped = "skipped"
}
