/// GET .../index response.
public struct CorpusIndex: Codable, Equatable, Sendable {
    /// Raw table of contents.
    public var toc: JSONValue
    /// Section hierarchy.
    public var sections: IndexSections?
    /// Node type statistics.
    public var nodeTypes: [NodeTypeCount]

    private enum CodingKeys: String, CodingKey {
        case toc
        case sections
        case nodeTypes = "node_types"
    }

    public init(toc: JSONValue, sections: IndexSections? = nil, nodeTypes: [NodeTypeCount]) {
        self.toc = toc
        self.sections = sections
        self.nodeTypes = nodeTypes
    }
}
