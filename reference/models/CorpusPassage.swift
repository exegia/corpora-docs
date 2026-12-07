/// Text passage from a corpus.
public struct CorpusPassage: Codable, Equatable, Sendable {
    /// Passage reference.
    public var ref: String
    /// Plain text.
    public var text: String
    /// Node number.
    public var node: Int64?
    /// Tokenized form.
    public var tokens: [PassageToken]?

    public init(ref: String, text: String, node: Int64? = nil, tokens: [PassageToken]? = nil) {
        self.ref = ref
        self.text = text
        self.node = node
        self.tokens = tokens
    }
}
