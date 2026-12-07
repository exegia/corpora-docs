/// Cross-reference to another corpus location.
public struct Reference: Codable, Equatable, Sendable {
    /// Target corpus.
    public var corpus: String
    /// Target document.
    public var document: String
    /// Target node, or the whole document.
    public var node: UInt64?
    /// Optional Unicode scalar range; requires a block node.
    public var range: TextRange?

    public init(corpus: String, document: String, node: UInt64? = nil, range: TextRange? = nil) {
        self.corpus = corpus
        self.document = document
        self.node = node
        self.range = range
    }
}
