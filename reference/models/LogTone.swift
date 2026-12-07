/// Severity of a conversion log line.
public enum LogTone: String, Codable, Equatable, Sendable {
    case info = "info"
    case success = "success"
    case error = "error"
}
