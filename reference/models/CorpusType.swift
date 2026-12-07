/// Manifest type in the corpora-py contract.
public enum CorpusType: String, Codable, Equatable, Sendable {
    case text = "text"
    case web = "web"
    case parallel = "parallel"
    case speech = "speech"
    case docs = "docs"
}
