/// Origin of a corpus document.
public enum CorpusSource: String, Codable, Equatable, Sendable {
    case upload = "upload"
    case huggingface = "huggingface"
}
