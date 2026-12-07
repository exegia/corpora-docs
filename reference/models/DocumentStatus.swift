/// Processing status of a corpus document.
public enum DocumentStatus: String, Codable, Equatable, Sendable {
    case uploaded = "uploaded"
    case converted = "converted"
}
