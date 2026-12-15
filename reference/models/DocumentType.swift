/// Document type that drives conversion. Each value names a data file in contracts/document-types/v1/.
public enum DocumentType: String, Codable, Equatable, Sendable {
    case book = "book"
    case scripture = "scripture"
    case document = "document"
    case letter = "letter"
}
