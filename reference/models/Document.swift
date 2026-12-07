/// A single document within a corpus.
public struct Document: Codable, Equatable, Sendable {
    /// Identity within its corpus.
    public var id: String
    /// Optional display title.
    public var title: String?
    /// Ordered document content.
    public var children: [Node]
    /// Descriptive properties.
    public var metadata: Metadata
    /// Origin and transformations of this document.
    public var provenance: [Provenance]

    public init(id: String, title: String? = nil, children: [Node], metadata: Metadata, provenance: [Provenance]) {
        self.id = id
        self.title = title
        self.children = children
        self.metadata = metadata
        self.provenance = provenance
    }
}
