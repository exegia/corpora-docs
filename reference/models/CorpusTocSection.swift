/// One toc.yml section row (mirrors corpus-archive's CorpusSection).
public struct CorpusTocSection: Codable, Equatable, Sendable {
    /// Section title.
    public var title: String
    /// Node count.
    public var nodes: Int64?
    /// Word count.
    public var words: Int64?

    public init(title: String, nodes: Int64? = nil, words: Int64? = nil) {
        self.title = title
        self.nodes = nodes
        self.words = words
    }
}
