/// Index entry with resolved children.
public struct IndexItem: Codable, Equatable, Sendable {
    /// Section title.
    public var title: String
    /// Section reference.
    public var ref: String
    /// Node type.
    public var otype: String?
    /// Number of children.
    public var childCount: Int64?
    /// Node count.
    public var nodes: Int64?
    /// Word count.
    public var words: Int64?
    /// Children truncated.
    public var truncated: Bool?
    /// Child sections.
    public var children: [SectionEntry]

    private enum CodingKeys: String, CodingKey {
        case title
        case ref
        case otype
        case childCount = "child_count"
        case nodes
        case words
        case truncated
        case children
    }

    public init(title: String, ref: String, otype: String? = nil, childCount: Int64? = nil, nodes: Int64? = nil, words: Int64? = nil, truncated: Bool? = nil, children: [SectionEntry]) {
        self.title = title
        self.ref = ref
        self.otype = otype
        self.childCount = childCount
        self.nodes = nodes
        self.words = words
        self.truncated = truncated
        self.children = children
    }
}
